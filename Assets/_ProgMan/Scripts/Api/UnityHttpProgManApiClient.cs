using System;
using System.Text;
using System.Threading.Tasks;
using ProgMan.Save;
using UnityEngine;
using UnityEngine.Networking;

namespace ProgMan.Api
{
    public sealed class UnityHttpProgManApiClient : IProgManApiClient
    {
        private readonly string baseUrl;
        private readonly int timeoutSeconds;

        public AuthSession Session { get; private set; }

        public UnityHttpProgManApiClient(string baseUrl, int timeoutSeconds = 15)
        {
            this.baseUrl = NormalizeBaseUrl(baseUrl);
            this.timeoutSeconds = Math.Max(1, timeoutSeconds);
        }

        public async Task<ApiResult<AuthSession>> LoginAsync(string deviceId, string platform)
        {
            DeviceLoginRequestDto request = new DeviceLoginRequestDto
            {
                deviceId = deviceId,
                platform = platform,
                clientVersion = ProgManApiConstants.ClientVersion
            };

            ApiResult<AuthSession> result = await SendAsync<DeviceLoginRequestDto, AuthSessionDto, AuthSession>(
                UnityWebRequest.kHttpVerbPOST,
                "/auth/device-login",
                request,
                null,
                ApiWireMapper.ToDomain);

            if (result.Ok)
            {
                Session = result.Value;
            }

            return result;
        }

        public async Task<ApiResult<AuthSession>> RefreshAsync(string refreshToken)
        {
            RefreshTokenRequestDto request = new RefreshTokenRequestDto
            {
                refreshToken = refreshToken
            };

            ApiResult<AuthSession> result = await SendAsync<RefreshTokenRequestDto, AuthSessionDto, AuthSession>(
                UnityWebRequest.kHttpVerbPOST,
                "/auth/refresh",
                request,
                null,
                ApiWireMapper.ToDomain);

            if (result.Ok)
            {
                Session = result.Value;
            }

            return result;
        }

        public Task<ApiResult<BootstrapResult>> BootstrapAsync()
        {
            return SendAsync<BootstrapResponseDto, BootstrapResult>(
                UnityWebRequest.kHttpVerbGET,
                "/game/bootstrap",
                null,
                ToBootstrapResult);
        }

        public Task<ApiResult<SaveLoadResult>> LoadSaveAsync()
        {
            return SendAsync<SaveLoadResponseDto, SaveLoadResult>(
                UnityWebRequest.kHttpVerbGET,
                "/save",
                null,
                ToSaveLoadResult);
        }

        public Task<ApiResult<SaveWriteResult>> SaveAsync(
            int expectedRevision,
            ProgManSaveData save,
            string reason,
            string idempotencyKey = null)
        {
            SaveWriteRequestDto request = new SaveWriteRequestDto
            {
                expectedRevision = expectedRevision,
                save = ApiWireMapper.ToDto(save),
                clientSavedAtMs = NowMs(),
                reason = string.IsNullOrEmpty(reason) ? "manual_save" : reason
            };

            return SendAsync<SaveWriteRequestDto, SaveWriteResponseDto, SaveWriteResult>(
                UnityWebRequest.kHttpVerbPUT,
                "/save",
                request,
                idempotencyKey,
                ToSaveWriteResult);
        }

        public Task<ApiResult<BattleResultResponse>> SubmitBattleResultAsync(
            int expectedRevision,
            ProgManSaveData beforeSave,
            ProgManSaveData afterSave,
            BattleResultSummary summary,
            string idempotencyKey = null)
        {
            BattleCheckpointRequestDto request = new BattleCheckpointRequestDto
            {
                expectedRevision = expectedRevision,
                beforeSave = ApiWireMapper.ToDto(beforeSave),
                afterSave = ApiWireMapper.ToDto(afterSave),
                summary = ApiWireMapper.ToDto(summary)
            };

            return SendAsync<BattleCheckpointRequestDto, BattleCheckpointResponseDto, BattleResultResponse>(
                UnityWebRequest.kHttpVerbPOST,
                "/battle/checkpoint",
                request,
                idempotencyKey,
                ToBattleResultResponse);
        }

        public Task<ApiResult<RewardClaimResult>> ClaimRewardAsync(
            int expectedRevision,
            ProgManSaveData save,
            string stageId,
            string idempotencyKey = null)
        {
            RewardClaimRequestDto request = new RewardClaimRequestDto
            {
                expectedRevision = expectedRevision,
                save = ApiWireMapper.ToDto(save),
                stageId = stageId,
                clientClaimedAtMs = NowMs()
            };

            return SendAsync<RewardClaimRequestDto, RewardClaimResponseDto, RewardClaimResult>(
                UnityWebRequest.kHttpVerbPOST,
                "/rewards/stage/claim",
                request,
                idempotencyKey,
                ToRewardClaimResult);
        }

        public Task<ApiResult<OfflineRewardPreviewResult>> PreviewOfflineRewardAsync(ProgManSaveData save)
        {
            OfflineRewardPreviewRequestDto request = new OfflineRewardPreviewRequestDto
            {
                save = ApiWireMapper.ToDto(save),
                clientNowMs = NowMs()
            };

            return SendAsync<OfflineRewardPreviewRequestDto, OfflineRewardPreviewResponseDto, OfflineRewardPreviewResult>(
                UnityWebRequest.kHttpVerbPOST,
                "/rewards/offline/preview",
                request,
                null,
                dto => new OfflineRewardPreviewResult
                {
                    Reward = ApiWireMapper.ToDomain(dto != null ? dto.reward : null)
                });
        }

        public Task<ApiResult<OfflineRewardClaimResult>> ClaimOfflineRewardAsync(
            int expectedRevision,
            ProgManSaveData save,
            string idempotencyKey = null)
        {
            OfflineRewardClaimRequestDto request = new OfflineRewardClaimRequestDto
            {
                expectedRevision = expectedRevision,
                save = ApiWireMapper.ToDto(save),
                clientClaimedAtMs = NowMs()
            };

            return SendAsync<OfflineRewardClaimRequestDto, OfflineRewardClaimResponseDto, OfflineRewardClaimResult>(
                UnityWebRequest.kHttpVerbPOST,
                "/rewards/offline/claim",
                request,
                idempotencyKey,
                ToOfflineRewardClaimResult);
        }

        private async Task<ApiResult<TDomain>> SendAsync<TResponseDto, TDomain>(
            string method,
            string path,
            string idempotencyKey,
            Func<TResponseDto, TDomain> map)
        {
            return await SendJsonAsync<TResponseDto, TDomain>(
                method,
                path,
                null,
                idempotencyKey,
                map);
        }

        private async Task<ApiResult<TDomain>> SendAsync<TRequestDto, TResponseDto, TDomain>(
            string method,
            string path,
            TRequestDto requestDto,
            string idempotencyKey,
            Func<TResponseDto, TDomain> map)
            where TRequestDto : class
        {
            string requestJson = requestDto == null ? null : JsonUtility.ToJson(requestDto);
            return await SendJsonAsync<TResponseDto, TDomain>(
                method,
                path,
                requestJson,
                idempotencyKey,
                map);
        }

        private async Task<ApiResult<TDomain>> SendJsonAsync<TResponseDto, TDomain>(
            string method,
            string path,
            string requestJson,
            string idempotencyKey,
            Func<TResponseDto, TDomain> map)
        {
            string url = baseUrl + ProgManApiConstants.ApiPrefix + path;
            using (UnityWebRequest request = new UnityWebRequest(url, method))
            {
                request.timeout = timeoutSeconds;
                request.downloadHandler = new DownloadHandlerBuffer();

                if (!string.IsNullOrEmpty(requestJson))
                {
                    byte[] bodyBytes = Encoding.UTF8.GetBytes(requestJson);
                    request.uploadHandler = new UploadHandlerRaw(bodyBytes);
                    request.uploadHandler.contentType = "application/json";
                }

                ApplyHeaders(request, idempotencyKey);
                UnityWebRequestAsyncOperation operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    await Task.Yield();
                }

                string responseText = request.downloadHandler != null
                    ? request.downloadHandler.text
                    : null;
                bool transportFailed = HasTransportFailure(request);

                if (transportFailed && string.IsNullOrEmpty(responseText))
                {
                    return ApiResult<TDomain>.Failure(
                        GetHttpErrorCode(request),
                        "Request failed with HTTP " + request.responseCode + ": " + request.error,
                        NowMs());
                }

                ApiEnvelopeDto<TResponseDto> envelope;
                try
                {
                    envelope = JsonUtility.FromJson<ApiEnvelopeDto<TResponseDto>>(responseText);
                }
                catch (Exception exception)
                {
                    return ApiResult<TDomain>.Failure(
                        transportFailed ? GetHttpErrorCode(request) : "parse_error",
                        exception.Message,
                        NowMs(),
                        responseText);
                }

                if (envelope == null)
                {
                    return ApiResult<TDomain>.Failure(
                        transportFailed ? GetHttpErrorCode(request) : "empty_response",
                        "The server returned an empty or invalid envelope.",
                        NowMs(),
                        responseText);
                }

                if (!envelope.ok)
                {
                    return ApiResult<TDomain>.Failure(
                        envelope.error != null && !string.IsNullOrEmpty(envelope.error.code)
                            ? envelope.error.code
                            : "server_error",
                        envelope.error != null ? envelope.error.message : "Server returned an error.",
                        envelope.serverTimeMs,
                        envelope.error != null ? envelope.error.details : responseText);
                }

                if (transportFailed)
                {
                    return ApiResult<TDomain>.Failure(
                        GetHttpErrorCode(request),
                        "Request failed with HTTP " + request.responseCode + ": " + request.error,
                        envelope.serverTimeMs,
                        responseText);
                }

                TDomain value = map != null ? map(envelope.data) : default(TDomain);
                return ApiResult<TDomain>.Success(value, envelope.serverTimeMs);
            }
        }

        private void ApplyHeaders(UnityWebRequest request, string idempotencyKey)
        {
            request.SetRequestHeader("Accept", "application/json");
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("X-Client-Version", ProgManApiConstants.ClientVersion);
            request.SetRequestHeader("X-Save-Version", SaveConstants.SaveDataVersion.ToString());

            if (Session != null && !string.IsNullOrEmpty(Session.AccessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + Session.AccessToken);
            }

            if (!string.IsNullOrEmpty(idempotencyKey))
            {
                request.SetRequestHeader("X-Idempotency-Key", idempotencyKey);
            }
        }

        private static BootstrapResult ToBootstrapResult(BootstrapResponseDto dto)
        {
            return new BootstrapResult
            {
                PlayerId = dto != null ? dto.playerId : null,
                ContentVersion = dto != null ? dto.contentVersion : null,
                MinClientVersion = dto != null ? dto.minClientVersion : null,
                Save = ApiWireMapper.ToDomain(dto != null ? dto.save : null),
                PendingOfflineReward = ApiWireMapper.ToDomain(dto != null ? dto.pendingOfflineReward : null),
                Revision = dto != null ? dto.revision : 0
            };
        }

        private static SaveLoadResult ToSaveLoadResult(SaveLoadResponseDto dto)
        {
            return new SaveLoadResult
            {
                Save = ApiWireMapper.ToDomain(dto != null ? dto.save : null),
                Revision = dto != null ? dto.revision : 0,
                ServerSavedAtMs = dto != null ? dto.serverSavedAtMs : 0L
            };
        }

        private static SaveWriteResult ToSaveWriteResult(SaveWriteResponseDto dto)
        {
            return new SaveWriteResult
            {
                Save = ApiWireMapper.ToDomain(dto != null ? dto.save : null),
                Revision = dto != null ? dto.revision : 0,
                ServerSavedAtMs = dto != null ? dto.serverSavedAtMs : 0L
            };
        }

        private static BattleResultResponse ToBattleResultResponse(BattleCheckpointResponseDto dto)
        {
            return new BattleResultResponse
            {
                Save = ApiWireMapper.ToDomain(dto != null ? dto.save : null),
                Revision = dto != null ? dto.revision : 0,
                Accepted = dto != null && dto.accepted,
                ServerAdjustments = ApiWireMapper.ToDomain(dto != null ? dto.serverAdjustments : null)
            };
        }

        private static RewardClaimResult ToRewardClaimResult(RewardClaimResponseDto dto)
        {
            RewardClaimDto claim = dto != null ? dto.claim : null;
            return new RewardClaimResult
            {
                Save = ApiWireMapper.ToDomain(dto != null ? dto.save : null),
                Revision = dto != null ? dto.revision : 0,
                RewardGold = claim != null ? claim.rewardGold : 0,
                RewardExp = claim != null ? claim.rewardExp : 0,
                LevelsGained = claim != null && claim.levelsGained != null
                    ? claim.levelsGained
                    : new System.Collections.Generic.List<int>()
            };
        }

        private static OfflineRewardClaimResult ToOfflineRewardClaimResult(OfflineRewardClaimResponseDto dto)
        {
            RewardClaimDto claim = dto != null ? dto.claim : null;
            return new OfflineRewardClaimResult
            {
                Save = ApiWireMapper.ToDomain(dto != null ? dto.save : null),
                Revision = dto != null ? dto.revision : 0,
                RewardGold = claim != null ? claim.rewardGold : 0,
                RewardExp = claim != null ? claim.rewardExp : 0,
                LevelsGained = claim != null && claim.levelsGained != null
                    ? claim.levelsGained
                    : new System.Collections.Generic.List<int>()
            };
        }

        private static string NormalizeBaseUrl(string value)
        {
            string resolved = string.IsNullOrEmpty(value)
                ? ProgManApiConstants.DefaultBaseUrl
                : value.Trim();
            return resolved.EndsWith("/", StringComparison.Ordinal)
                ? resolved.Substring(0, resolved.Length - 1)
                : resolved;
        }

        private static bool HasTransportFailure(UnityWebRequest request)
        {
#if UNITY_2020_2_OR_NEWER
            return request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError ||
                request.result == UnityWebRequest.Result.DataProcessingError;
#else
            return request.isNetworkError || request.isHttpError;
#endif
        }

        private static string GetHttpErrorCode(UnityWebRequest request)
        {
            if (request.responseCode == 401L || request.responseCode == 403L)
            {
                return "auth_required";
            }

            if (request.responseCode == 409L)
            {
                return "save_conflict";
            }

            if (request.responseCode == 429L)
            {
                return "rate_limited";
            }

            if (request.responseCode >= 500L)
            {
                return "server_unavailable";
            }

            if (request.responseCode == 0L)
            {
                return "network_unreachable";
            }

            return "http_error";
        }

        private static long NowMs()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }
}
