using System;
using System.Threading.Tasks;
using ProgMan.Save;
using UnityEngine;

namespace ProgMan.Api
{
    public sealed class ProgManServerSyncService : MonoBehaviour
    {
        [Header("Client")]
        public bool useMockClient = true;
        public string baseUrl = ProgManApiConstants.DefaultBaseUrl;
        public int timeoutSeconds = 15;

        [Header("Login")]
        public string deviceIdOverride;
        public string platform = "windows_editor";

        [Header("Pending Saves")]
        public bool retryPendingWritesOnLogin = true;
        public int maxPendingFlushCount = 8;

        public AuthSession Session { get; private set; }
        public ProgManSaveData CurrentSave { get; private set; }
        public int CurrentRevision { get; private set; }
        public int ClientRevision { get; private set; }
        public int PendingSaveCount { get { return pendingQueue != null ? pendingQueue.Count : 0; } }
        public string ContentVersion { get; private set; }
        public string LastStatus { get; private set; }
        public ApiErrorDisplayModel LastErrorDisplay { get; private set; }

        private IProgManApiClient client;
        private PendingSaveQueue pendingQueue;
        private bool isFlushingPending;

        public IProgManApiClient Client
        {
            get
            {
                EnsureClient();
                return client;
            }
        }

        private void Awake()
        {
            EnsureClient();
            EnsurePendingQueue();
        }

        public void UseClient(IProgManApiClient customClient)
        {
            client = customClient;
            Session = customClient != null ? customClient.Session : null;
            CurrentRevision = 0;
            CurrentSave = null;
            SetStatus("Custom API client assigned.");
        }

        public void UsePendingQueue(PendingSaveQueue queue)
        {
            pendingQueue = queue ?? new PendingSaveQueue();
            ClientRevision = Math.Max(ClientRevision, pendingQueue.ClientRevision);
            SetStatus("Pending save queue assigned. Pending " + PendingSaveCount + ".");
        }

        public async Task<ApiResult<AuthSession>> LoginAsync()
        {
            EnsureClient();
            ApiResult<AuthSession> result = await client.LoginAsync(GetDeviceId(), GetPlatform());
            if (result.Ok)
            {
                Session = result.Value;
                SetStatus("Login complete.");
                if (retryPendingWritesOnLogin && !isFlushingPending)
                {
                    await FlushPendingSavesAsync();
                }
            }
            else
            {
                SetErrorStatus("Login failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<AuthSession>> RefreshAsync()
        {
            EnsureClient();
            string refreshToken = Session != null ? Session.RefreshToken : null;
            ApiResult<AuthSession> result = await client.RefreshAsync(refreshToken);
            if (result.Ok)
            {
                Session = result.Value;
                SetStatus("Session refreshed.");
            }
            else
            {
                SetErrorStatus("Refresh failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<BootstrapResult>> BootstrapAsync()
        {
            ApiResult<AuthSession> auth = await EnsureAuthenticatedAsync();
            if (!auth.Ok)
            {
                return FailureFrom<BootstrapResult, AuthSession>(auth);
            }

            ApiResult<BootstrapResult> result = await client.BootstrapAsync();
            if (result.Ok)
            {
                ContentVersion = result.Value.ContentVersion;
                ApplyServerSave(result.Value.Save, result.Value.Revision);
                SetStatus("Bootstrap complete. Revision " + CurrentRevision + ".");
                if (retryPendingWritesOnLogin && !isFlushingPending)
                {
                    await FlushPendingSavesAsync();
                }
            }
            else
            {
                SetErrorStatus("Bootstrap failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<SaveLoadResult>> LoadSaveAsync()
        {
            ApiResult<AuthSession> auth = await EnsureAuthenticatedAsync();
            if (!auth.Ok)
            {
                return FailureFrom<SaveLoadResult, AuthSession>(auth);
            }

            ApiResult<SaveLoadResult> result = await client.LoadSaveAsync();
            if (result.Ok)
            {
                ApplyServerSave(result.Value.Save, result.Value.Revision);
                SetStatus("Save loaded. Revision " + CurrentRevision + ".");
            }
            else
            {
                SetErrorStatus("Load failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<SaveWriteResult>> SaveAsync(ProgManSaveData save, string reason)
        {
            ApiResult<SaveWriteResult> ready = await EnsureWriteReadyAsync<SaveWriteResult>();
            if (ready != null)
            {
                return ready;
            }

            EnsurePendingQueue();
            int expectedRevision = CurrentRevision;
            int clientRevision = ReserveClientRevision();
            string idempotencyKey = Guid.NewGuid().ToString("N");
            ApiResult<SaveWriteResult> result = await client.SaveAsync(
                expectedRevision,
                save,
                reason,
                idempotencyKey);
            if (result.Ok)
            {
                ApplyServerSave(result.Value.Save, result.Value.Revision);
                SetStatus("Save synced. Revision " + CurrentRevision + ".");
            }
            else if (ApiErrorClassifier.IsRetryable(result.Error))
            {
                pendingQueue.EnqueueOrReplaceSave(
                    expectedRevision,
                    clientRevision,
                    save,
                    reason,
                    NowMs());
                SetErrorStatus("Save queued", result.Error);
            }
            else
            {
                SetErrorStatus("Save failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<BattleResultResponse>> SubmitBattleResultAsync(
            ProgManSaveData beforeSave,
            ProgManSaveData afterSave,
            BattleResultSummary summary)
        {
            ApiResult<BattleResultResponse> ready = await EnsureWriteReadyAsync<BattleResultResponse>();
            if (ready != null)
            {
                return ready;
            }

            EnsurePendingQueue();
            int expectedRevision = CurrentRevision;
            int clientRevision = ReserveClientRevision();
            string idempotencyKey = Guid.NewGuid().ToString("N");
            ApiResult<BattleResultResponse> result = await client.SubmitBattleResultAsync(
                CurrentRevision,
                beforeSave,
                afterSave,
                summary,
                idempotencyKey);
            if (result.Ok)
            {
                ApplyServerSave(result.Value.Save, result.Value.Revision);
                SetStatus(result.Value.Accepted
                    ? "Battle result accepted. Revision " + CurrentRevision + "."
                    : "Battle result adjusted. Revision " + CurrentRevision + ".");
            }
            else if (ApiErrorClassifier.IsRetryable(result.Error))
            {
                pendingQueue.EnqueueBattleResult(
                    expectedRevision,
                    clientRevision,
                    beforeSave,
                    afterSave,
                    summary,
                    NowMs());
                SetErrorStatus("Battle result queued", result.Error);
            }
            else
            {
                SetErrorStatus("Battle result failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<RewardClaimResult>> ClaimRewardAsync(ProgManSaveData save, string stageId)
        {
            ApiResult<RewardClaimResult> ready = await EnsureWriteReadyAsync<RewardClaimResult>();
            if (ready != null)
            {
                return ready;
            }

            EnsurePendingQueue();
            if (pendingQueue.HasPendingRewardClaim(stageId))
            {
                ApiResult<RewardClaimResult> duplicate = ApiResult<RewardClaimResult>.Failure(
                    "pending_reward_claim",
                    "Stage reward claim is already pending.",
                    NowMs());
                SetErrorStatus("Reward claim blocked", duplicate.Error);
                return duplicate;
            }

            int expectedRevision = CurrentRevision;
            int clientRevision = ReserveClientRevision();
            string idempotencyKey = Guid.NewGuid().ToString("N");
            ApiResult<RewardClaimResult> result = await client.ClaimRewardAsync(
                expectedRevision,
                save,
                stageId,
                idempotencyKey);
            if (result.Ok)
            {
                ApplyServerSave(result.Value.Save, result.Value.Revision);
                SetStatus("Reward claimed. Revision " + CurrentRevision + ".");
            }
            else if (ApiErrorClassifier.IsRetryable(result.Error))
            {
                pendingQueue.EnqueueRewardClaim(
                    expectedRevision,
                    clientRevision,
                    save,
                    stageId,
                    NowMs());
                SetErrorStatus("Reward claim queued", result.Error);
            }
            else
            {
                SetErrorStatus("Reward claim failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<OfflineRewardPreviewResult>> PreviewOfflineRewardAsync(ProgManSaveData save)
        {
            ApiResult<AuthSession> auth = await EnsureAuthenticatedAsync();
            if (!auth.Ok)
            {
                return FailureFrom<OfflineRewardPreviewResult, AuthSession>(auth);
            }

            ApiResult<OfflineRewardPreviewResult> result = await client.PreviewOfflineRewardAsync(save);
            if (result.Ok)
            {
                SetStatus("Offline reward preview ready.");
            }
            else
            {
                SetErrorStatus("Offline reward preview failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<OfflineRewardClaimResult>> ClaimOfflineRewardAsync(ProgManSaveData save)
        {
            ApiResult<OfflineRewardClaimResult> ready = await EnsureWriteReadyAsync<OfflineRewardClaimResult>();
            if (ready != null)
            {
                return ready;
            }

            EnsurePendingQueue();
            if (pendingQueue.HasPendingOfflineRewardClaim())
            {
                ApiResult<OfflineRewardClaimResult> duplicate = ApiResult<OfflineRewardClaimResult>.Failure(
                    "pending_offline_reward_claim",
                    "Offline reward claim is already pending.",
                    NowMs());
                SetErrorStatus("Offline reward claim blocked", duplicate.Error);
                return duplicate;
            }

            int expectedRevision = CurrentRevision;
            int clientRevision = ReserveClientRevision();
            string idempotencyKey = Guid.NewGuid().ToString("N");
            ApiResult<OfflineRewardClaimResult> result = await client.ClaimOfflineRewardAsync(
                expectedRevision,
                save,
                idempotencyKey);
            if (result.Ok)
            {
                ApplyServerSave(result.Value.Save, result.Value.Revision);
                SetStatus("Offline reward claimed. Revision " + CurrentRevision + ".");
            }
            else if (ApiErrorClassifier.IsRetryable(result.Error))
            {
                pendingQueue.EnqueueOfflineRewardClaim(
                    expectedRevision,
                    clientRevision,
                    save,
                    NowMs());
                SetErrorStatus("Offline reward claim queued", result.Error);
            }
            else
            {
                SetErrorStatus("Offline reward claim failed", result.Error);
            }

            return result;
        }

        public async Task<ApiResult<int>> FlushPendingSavesAsync()
        {
            if (isFlushingPending)
            {
                return ApiResult<int>.Success(0, NowMs());
            }

            isFlushingPending = true;
            try
            {
            EnsureClient();
            EnsurePendingQueue();

            if (pendingQueue.Count == 0)
            {
                return ApiResult<int>.Success(0, NowMs());
            }

            ApiResult<AuthSession> auth = await EnsureAuthenticatedAsync();
            if (!auth.Ok)
            {
                return FailureFrom<int, AuthSession>(auth);
            }

            if (CurrentRevision <= 0)
            {
                ApiResult<SaveLoadResult> load = await LoadSaveAsync();
                if (!load.Ok)
                {
                    return FailureFrom<int, SaveLoadResult>(load);
                }
            }

            int flushed = 0;
            int max = Math.Max(1, maxPendingFlushCount);
            while (pendingQueue.Count > 0 && flushed < max)
            {
                PendingSaveOperation operation = pendingQueue.Peek();
                if (operation == null)
                {
                    break;
                }

                if (operation.expectedRevision != CurrentRevision)
                {
                    ApiResult<int> conflict = ApiResult<int>.Failure(
                        "save_conflict",
                        "Pending write expected revision " + operation.expectedRevision +
                        " but current revision is " + CurrentRevision + ".",
                        NowMs());
                    SetErrorStatus("Pending save conflict", conflict.Error);
                    return conflict;
                }

                pendingQueue.MarkAttempt(operation.operationId, NowMs());
                ApiResult<ProgManSaveData> applyResult = await FlushOneOperationAsync(operation);
                if (!applyResult.Ok)
                {
                    if (!ApiErrorClassifier.IsRetryable(applyResult.Error))
                    {
                        SetErrorStatus("Pending save stopped", applyResult.Error);
                    }
                    else
                    {
                        SetErrorStatus("Pending save still queued", applyResult.Error);
                    }

                    return FailureFrom<int, ProgManSaveData>(applyResult);
                }

                pendingQueue.Remove(operation.operationId);
                flushed += 1;
            }

            SetStatus("Pending saves flushed: " + flushed + ". Remaining " + pendingQueue.Count + ".");
            return ApiResult<int>.Success(flushed, NowMs());
            }
            finally
            {
                isFlushingPending = false;
            }
        }

        private async Task<ApiResult<AuthSession>> EnsureAuthenticatedAsync()
        {
            EnsureClient();
            if (Session != null && !string.IsNullOrEmpty(Session.AccessToken))
            {
                return ApiResult<AuthSession>.Success(Session, NowMs());
            }

            return await LoginAsync();
        }

        private async Task<ApiResult<T>> EnsureWriteReadyAsync<T>()
        {
            ApiResult<AuthSession> auth = await EnsureAuthenticatedAsync();
            if (!auth.Ok)
            {
                return FailureFrom<T, AuthSession>(auth);
            }

            if (CurrentRevision > 0)
            {
                EnsurePendingQueue();
                if (pendingQueue.Count > 0 && !isFlushingPending)
                {
                    ApiResult<int> flush = await FlushPendingSavesAsync();
                    if (!flush.Ok)
                    {
                        return FailureFrom<T, int>(flush);
                    }
                }

                return null;
            }

            ApiResult<SaveLoadResult> load = await LoadSaveAsync();
            if (!load.Ok)
            {
                return FailureFrom<T, SaveLoadResult>(load);
            }

            EnsurePendingQueue();
            if (pendingQueue.Count > 0 && !isFlushingPending)
            {
                ApiResult<int> flush = await FlushPendingSavesAsync();
                if (!flush.Ok)
                {
                    return FailureFrom<T, int>(flush);
                }
            }

            return null;
        }

        private void EnsureClient()
        {
            if (client != null)
            {
                return;
            }

            client = useMockClient
                ? (IProgManApiClient)new MockProgManApiClient()
                : new UnityHttpProgManApiClient(baseUrl, timeoutSeconds);
        }

        private void EnsurePendingQueue()
        {
            if (pendingQueue != null)
            {
                return;
            }

            pendingQueue = new PendingSaveQueue(new PlayerPrefsPendingSaveQueueStore());
            ClientRevision = Math.Max(ClientRevision, pendingQueue.ClientRevision);
        }

        private void ApplyServerSave(ProgManSaveData save, int revision)
        {
            if (save != null)
            {
                CurrentSave = save;
            }

            CurrentRevision = Math.Max(0, revision);
            EnsurePendingQueue();
            pendingQueue.SyncClientRevisionFloor(CurrentRevision);
            ClientRevision = Math.Max(ClientRevision, pendingQueue.ClientRevision);
        }

        private int ReserveClientRevision()
        {
            EnsurePendingQueue();
            ClientRevision = pendingQueue.ReserveClientRevision();
            return ClientRevision;
        }

        private string GetDeviceId()
        {
            if (!string.IsNullOrEmpty(deviceIdOverride))
            {
                return deviceIdOverride;
            }

            string deviceId = SystemInfo.deviceUniqueIdentifier;
            return string.IsNullOrEmpty(deviceId) || deviceId == SystemInfo.unsupportedIdentifier
                ? "unity-" + Application.platform
                : deviceId;
        }

        private string GetPlatform()
        {
            return string.IsNullOrEmpty(platform)
                ? Application.platform.ToString().ToLowerInvariant()
                : platform;
        }

        private void SetStatus(string status)
        {
            LastErrorDisplay = null;
            LastStatus = status;
            Debug.Log("[ProgMan API] " + status);
        }

        private void SetErrorStatus(string prefix, ApiError error)
        {
            LastErrorDisplay = ApiErrorClassifier.ToDisplayModel(error);
            LastStatus = prefix + ": " + LastErrorDisplay.Message;
            Debug.LogWarning("[ProgMan API] " + LastStatus);
        }

        private async Task<ApiResult<ProgManSaveData>> FlushOneOperationAsync(PendingSaveOperation operation)
        {
            if (operation.operationType == PendingSaveOperationTypes.Save)
            {
                ApiResult<SaveWriteResult> result = await client.SaveAsync(
                    operation.expectedRevision,
                    ApiWireMapper.ToDomain(operation.save),
                    operation.reason,
                    operation.idempotencyKey);
                if (!result.Ok)
                {
                    return FailureFrom<ProgManSaveData, SaveWriteResult>(result);
                }

                ApplyServerSave(result.Value.Save, result.Value.Revision);
                return ApiResult<ProgManSaveData>.Success(result.Value.Save, result.ServerTimeMs);
            }

            if (operation.operationType == PendingSaveOperationTypes.BattleResult)
            {
                ApiResult<BattleResultResponse> result = await client.SubmitBattleResultAsync(
                    operation.expectedRevision,
                    ApiWireMapper.ToDomain(operation.beforeSave),
                    ApiWireMapper.ToDomain(operation.afterSave),
                    ApiWireMapper.ToDomain(operation.battleSummary),
                    operation.idempotencyKey);
                if (!result.Ok)
                {
                    return FailureFrom<ProgManSaveData, BattleResultResponse>(result);
                }

                ApplyServerSave(result.Value.Save, result.Value.Revision);
                return ApiResult<ProgManSaveData>.Success(result.Value.Save, result.ServerTimeMs);
            }

            if (operation.operationType == PendingSaveOperationTypes.RewardClaim)
            {
                ApiResult<RewardClaimResult> result = await client.ClaimRewardAsync(
                    operation.expectedRevision,
                    ApiWireMapper.ToDomain(operation.save),
                    operation.stageId,
                    operation.idempotencyKey);
                if (!result.Ok)
                {
                    return FailureFrom<ProgManSaveData, RewardClaimResult>(result);
                }

                ApplyServerSave(result.Value.Save, result.Value.Revision);
                return ApiResult<ProgManSaveData>.Success(result.Value.Save, result.ServerTimeMs);
            }

            if (operation.operationType == PendingSaveOperationTypes.OfflineRewardClaim)
            {
                ApiResult<OfflineRewardClaimResult> result = await client.ClaimOfflineRewardAsync(
                    operation.expectedRevision,
                    ApiWireMapper.ToDomain(operation.save),
                    operation.idempotencyKey);
                if (!result.Ok)
                {
                    return FailureFrom<ProgManSaveData, OfflineRewardClaimResult>(result);
                }

                ApplyServerSave(result.Value.Save, result.Value.Revision);
                return ApiResult<ProgManSaveData>.Success(result.Value.Save, result.ServerTimeMs);
            }

            return ApiResult<ProgManSaveData>.Failure(
                "invalid_save",
                "Unknown pending save operation type: " + operation.operationType,
                NowMs());
        }

        private static ApiResult<T> FailureFrom<T, TSource>(ApiResult<TSource> source)
        {
            ApiError error = source != null ? source.Error : null;
            return ApiResult<T>.Failure(
                error != null && !string.IsNullOrEmpty(error.Code) ? error.Code : "api_error",
                error != null ? error.Message : "API request failed.",
                source != null ? source.ServerTimeMs : NowMs(),
                error != null ? error.Details : null);
        }

        private static string FormatError(ApiError error)
        {
            if (error == null)
            {
                return "unknown";
            }

            return string.IsNullOrEmpty(error.Code)
                ? error.Message
                : error.Code + " - " + error.Message;
        }

        private static long NowMs()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }
}
