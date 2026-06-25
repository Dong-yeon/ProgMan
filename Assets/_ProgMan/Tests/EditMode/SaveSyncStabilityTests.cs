using System.Threading.Tasks;
using NUnit.Framework;
using ProgMan.Api;
using ProgMan.Core;
using ProgMan.Data;
using ProgMan.Save;
using UnityEngine;

namespace ProgMan.Tests
{
    public sealed class SaveSyncStabilityTests
    {
        [Test]
        public void PendingSaveQueue_PersistsQueuedSaveAcrossRestart()
        {
            InMemoryPendingSaveQueueStore store = new InMemoryPendingSaveQueueStore();
            PendingSaveQueue firstQueue = new PendingSaveQueue(store);
            ProgManSaveData save = SaveFactory.CreateDefaultSaveData(GameModes.Normal, 1000L);
            save.Currencies.Gold = 77;

            int clientRevision = firstQueue.ReserveClientRevision();
            firstQueue.EnqueueOrReplaceSave(3, clientRevision, save, "manual_save", 2000L);

            PendingSaveQueue restoredQueue = new PendingSaveQueue(store);

            Assert.AreEqual(1, restoredQueue.Count);
            Assert.AreEqual(clientRevision, restoredQueue.ClientRevision);
            Assert.AreEqual(PendingSaveOperationTypes.Save, restoredQueue.Operations[0].operationType);
            Assert.AreEqual(3, restoredQueue.Operations[0].expectedRevision);
            Assert.AreEqual(77, ApiWireMapper.ToDomain(restoredQueue.Operations[0].save).Currencies.Gold);
        }

        [Test]
        public void PendingSaveQueue_BlocksDuplicateOfflineRewardClaim()
        {
            InMemoryPendingSaveQueueStore store = new InMemoryPendingSaveQueueStore();
            PendingSaveQueue queue = new PendingSaveQueue(store);
            ProgManSaveData save = SaveFactory.CreateDefaultSaveData(GameModes.Normal, 1000L);

            PendingSaveOperation first = queue.EnqueueOfflineRewardClaim(
                1,
                queue.ReserveClientRevision(),
                save,
                2000L);
            PendingSaveOperation second = queue.EnqueueOfflineRewardClaim(
                1,
                queue.ReserveClientRevision(),
                save,
                3000L);

            Assert.AreEqual(1, queue.Count);
            Assert.AreEqual(first.operationId, second.operationId);
            Assert.IsTrue(queue.HasPendingOfflineRewardClaim());
        }

        [Test]
        public async Task MockApiClient_ReplaysRewardClaimWithSameIdempotencyKey()
        {
            MockProgManApiClient api = new MockProgManApiClient();
            await api.LoginAsync("device", "editor");
            ApiResult<SaveLoadResult> load = await api.LoadSaveAsync();
            string stageId = load.Value.Save.Progress.CurrentStageId;

            ApiResult<RewardClaimResult> first = await api.ClaimRewardAsync(
                load.Value.Revision,
                load.Value.Save,
                stageId,
                "stable-key");
            ApiResult<RewardClaimResult> replay = await api.ClaimRewardAsync(
                load.Value.Revision,
                load.Value.Save,
                stageId,
                "stable-key");
            ApiResult<RewardClaimResult> conflict = await api.ClaimRewardAsync(
                load.Value.Revision,
                load.Value.Save,
                stageId,
                "different-key");

            Assert.IsTrue(first.Ok);
            Assert.IsTrue(replay.Ok);
            Assert.AreEqual(first.Value.Revision, replay.Value.Revision);
            Assert.AreEqual(first.Value.RewardGold, replay.Value.RewardGold);
            Assert.IsFalse(conflict.Ok);
            Assert.AreEqual("save_conflict", conflict.Error.Code);
        }

        [Test]
        public void ApiErrorClassifier_MapsRetryableAndConflictForUi()
        {
            ApiErrorDisplayModel network = ApiErrorClassifier.ToDisplayModel(new ApiError
            {
                Code = "network_unreachable",
                Message = "offline"
            });
            ApiErrorDisplayModel conflict = ApiErrorClassifier.ToDisplayModel(new ApiError
            {
                Code = "save_conflict",
                Message = "old save"
            });

            Assert.AreEqual(ApiErrorCategory.Network, network.Category);
            Assert.IsTrue(network.Retryable);
            Assert.IsFalse(network.BlocksRewardClaim);
            Assert.AreEqual(ApiErrorCategory.Conflict, conflict.Category);
            Assert.IsFalse(conflict.Retryable);
            Assert.IsTrue(conflict.BlocksRewardClaim);
        }

        [Test]
        public async Task ServerSync_RestoresQueuedSaveAfterRestartAndFlushes()
        {
            InMemoryPendingSaveQueueStore store = new InMemoryPendingSaveQueueStore();
            FailOnceApiClient client = new FailOnceApiClient();

            GameObject firstObject = new GameObject("sync-first");
            ProgManServerSyncService firstService = firstObject.AddComponent<ProgManServerSyncService>();
            firstService.retryPendingWritesOnLogin = false;
            firstService.UseClient(client);
            firstService.UsePendingQueue(new PendingSaveQueue(store));

            await firstService.LoginAsync();
            await firstService.LoadSaveAsync();
            ProgManSaveData save = ApiWireMapper.ToDomain(ApiWireMapper.ToDto(firstService.CurrentSave));
            save.Currencies.Gold = 123;

            ApiResult<SaveWriteResult> failedSave = await firstService.SaveAsync(save, "manual_save");

            Assert.IsFalse(failedSave.Ok);
            Assert.AreEqual("network_unreachable", failedSave.Error.Code);
            Assert.AreEqual(1, firstService.PendingSaveCount);
            Object.DestroyImmediate(firstObject);

            GameObject secondObject = new GameObject("sync-second");
            ProgManServerSyncService secondService = secondObject.AddComponent<ProgManServerSyncService>();
            secondService.retryPendingWritesOnLogin = false;
            secondService.UseClient(client);
            secondService.UsePendingQueue(new PendingSaveQueue(store));

            await secondService.LoginAsync();
            await secondService.LoadSaveAsync();
            ApiResult<int> flush = await secondService.FlushPendingSavesAsync();

            Assert.IsTrue(flush.Ok);
            Assert.AreEqual(1, flush.Value);
            Assert.AreEqual(0, secondService.PendingSaveCount);
            Assert.AreEqual(2, secondService.CurrentRevision);
            Assert.AreEqual(123, secondService.CurrentSave.Currencies.Gold);
            Object.DestroyImmediate(secondObject);
        }

        private sealed class FailOnceApiClient : IProgManApiClient
        {
            private readonly MockProgManApiClient inner = new MockProgManApiClient();
            private bool failNextSave = true;

            public AuthSession Session { get { return inner.Session; } }

            public Task<ApiResult<AuthSession>> LoginAsync(string deviceId, string platform)
            {
                return inner.LoginAsync(deviceId, platform);
            }

            public Task<ApiResult<AuthSession>> RefreshAsync(string refreshToken)
            {
                return inner.RefreshAsync(refreshToken);
            }

            public Task<ApiResult<BootstrapResult>> BootstrapAsync()
            {
                return inner.BootstrapAsync();
            }

            public Task<ApiResult<SaveLoadResult>> LoadSaveAsync()
            {
                return inner.LoadSaveAsync();
            }

            public Task<ApiResult<SaveWriteResult>> SaveAsync(
                int expectedRevision,
                ProgManSaveData save,
                string reason,
                string idempotencyKey = null)
            {
                if (failNextSave)
                {
                    failNextSave = false;
                    return Task.FromResult(ApiResult<SaveWriteResult>.Failure(
                        "network_unreachable",
                        "Simulated offline save.",
                        0L));
                }

                return inner.SaveAsync(expectedRevision, save, reason, idempotencyKey);
            }

            public Task<ApiResult<BattleResultResponse>> SubmitBattleResultAsync(
                int expectedRevision,
                ProgManSaveData beforeSave,
                ProgManSaveData afterSave,
                BattleResultSummary summary,
                string idempotencyKey = null)
            {
                return inner.SubmitBattleResultAsync(
                    expectedRevision,
                    beforeSave,
                    afterSave,
                    summary,
                    idempotencyKey);
            }

            public Task<ApiResult<RewardClaimResult>> ClaimRewardAsync(
                int expectedRevision,
                ProgManSaveData save,
                string stageId,
                string idempotencyKey = null)
            {
                return inner.ClaimRewardAsync(expectedRevision, save, stageId, idempotencyKey);
            }

            public Task<ApiResult<OfflineRewardPreviewResult>> PreviewOfflineRewardAsync(ProgManSaveData save)
            {
                return inner.PreviewOfflineRewardAsync(save);
            }

            public Task<ApiResult<OfflineRewardClaimResult>> ClaimOfflineRewardAsync(
                int expectedRevision,
                ProgManSaveData save,
                string idempotencyKey = null)
            {
                return inner.ClaimOfflineRewardAsync(expectedRevision, save, idempotencyKey);
            }
        }
    }
}
