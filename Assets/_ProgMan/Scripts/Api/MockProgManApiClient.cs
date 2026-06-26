using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProgMan.Core;
using ProgMan.Data;
using ProgMan.Save;

namespace ProgMan.Api
{
    public sealed class MockProgManApiClient : IProgManApiClient
    {
        private ProgManSaveData save;
        private int revision;
        private readonly Dictionary<string, object> idempotencyCache = new Dictionary<string, object>();

        public AuthSession Session { get; private set; }

        public MockProgManApiClient(ProgManSaveData initialSave = null)
        {
            long nowMs = NowMs();
            save = initialSave ?? SaveFactory.CreateDefaultSaveData(GameModes.Normal, nowMs);
            revision = 1;
        }

        public Task<ApiResult<AuthSession>> LoginAsync(string deviceId, string platform)
        {
            Session = new AuthSession
            {
                PlayerId = string.IsNullOrEmpty(deviceId) ? "mock-player" : "mock-" + deviceId,
                AccessToken = "mock-access-token",
                RefreshToken = "mock-refresh-token",
                IsNewPlayer = revision <= 1
            };

            return Success(Session);
        }

        public Task<ApiResult<AuthSession>> RefreshAsync(string refreshToken)
        {
            if (Session == null)
            {
                return Failure<AuthSession>("not_logged_in", "Login before refresh.");
            }

            Session.AccessToken = "mock-access-token-" + revision;
            Session.RefreshToken = string.IsNullOrEmpty(refreshToken) ? Session.RefreshToken : refreshToken;
            return Success(Session);
        }

        public Task<ApiResult<BootstrapResult>> BootstrapAsync()
        {
            return Success(new BootstrapResult
            {
                PlayerId = Session != null ? Session.PlayerId : "mock-player",
                ContentVersion = "mock-content",
                MinClientVersion = ProgManApiConstants.ClientVersion,
                Save = CloneSave(save),
                PendingOfflineReward = CalculateOfflineReward(save),
                Revision = revision
            });
        }

        public Task<ApiResult<SaveLoadResult>> LoadSaveAsync()
        {
            return Success(new SaveLoadResult
            {
                Save = CloneSave(save),
                Revision = revision,
                ServerSavedAtMs = NowMs()
            });
        }

        public Task<ApiResult<SaveWriteResult>> SaveAsync(
            int expectedRevision,
            ProgManSaveData nextSave,
            string reason,
            string idempotencyKey = null)
        {
            return ReplayOrExecute(
                PendingSaveOperationTypes.Save,
                idempotencyKey,
                () =>
                {
                    ApiResult<SaveWriteResult> conflict = CheckRevision<SaveWriteResult>(expectedRevision);
                    if (conflict != null)
                    {
                        return conflict;
                    }

                    save = CloneSave(nextSave);
                    revision += 1;
                    return SuccessResult(new SaveWriteResult
                    {
                        Save = CloneSave(save),
                        Revision = revision,
                        ServerSavedAtMs = NowMs()
                    });
                });
        }

        public Task<ApiResult<BattleResultResponse>> SubmitBattleResultAsync(
            int expectedRevision,
            ProgManSaveData beforeSave,
            ProgManSaveData afterSave,
            BattleResultSummary summary,
            string idempotencyKey = null)
        {
            return ReplayOrExecute(
                PendingSaveOperationTypes.BattleResult,
                idempotencyKey,
                () =>
                {
                    ApiResult<BattleResultResponse> conflict = CheckRevision<BattleResultResponse>(expectedRevision);
                    if (conflict != null)
                    {
                        return conflict;
                    }

                    save = CloneSave(afterSave);
                    revision += 1;
                    return SuccessResult(new BattleResultResponse
                    {
                        Save = CloneSave(save),
                        Revision = revision,
                        Accepted = true,
                        ServerAdjustments = new List<ServerAdjustment>()
                    });
                });
        }

        public Task<ApiResult<RewardClaimResult>> ClaimRewardAsync(
            int expectedRevision,
            ProgManSaveData clientSave,
            string stageId,
            string idempotencyKey = null)
        {
            return ReplayOrExecute(
                PendingSaveOperationTypes.RewardClaim,
                idempotencyKey,
                () =>
                {
                    ApiResult<RewardClaimResult> conflict = CheckRevision<RewardClaimResult>(expectedRevision);
                    if (conflict != null)
                    {
                        return conflict;
                    }

                    ProgManSaveData workingSave = CloneSave(clientSave ?? save);
                    FrogCharacter frog = SaveFactory.CreateFrogFromSaveData(workingSave.Frog, workingSave.LotusHeart);
                    StageDefinition stage = GameCatalog.Stages.FirstOrDefault(candidate => candidate.Id == stageId) ??
                        StageService.GetStageForWave(GameCatalog.Stages, workingSave.Progress.Wave);
                    bool firstClear = !workingSave.Progress.ClearedStageIds.Contains(stage.Id);
                    LotusHeartClearResult memory = LotusHeartService.RecordStageClearMemory(frog, stage);
                    frog = memory.Frog;
                    StageClearReward reward = StageService.CalculateStageClearReward(stage, firstClear, GameCatalog.Bosses);
                    FrogExpResult expResult = FrogService.AddExperienceToFrog(frog, reward.RewardExp);
                    frog = expResult.Frog;
                    int nextGold = workingSave.Currencies.Gold + reward.RewardGold;
                    int nextWave = Math.Max(workingSave.Progress.Wave, StageService.GetStageProgressForWave(GameCatalog.Stages, workingSave.Progress.Wave).StageEndWave + 1);

                    long nowMs = NowMs();
                    save = SaveFactory.CreateSaveData(
                        workingSave.Mode,
                        frog,
                        nextWave,
                        new SaveCreateOptions
                        {
                            CreatedAtMs = workingSave.CreatedAtMs,
                            UpdatedAtMs = nowMs,
                            SavedAtMs = nowMs,
                            Gold = nextGold,
                            OfflineReward = workingSave.OfflineReward,
                            StageClearCounts = workingSave.Progress.StageClearCounts,
                            Companions = workingSave.Companions,
                            Equipment = workingSave.Equipment,
                            Tutorial = workingSave.Tutorial
                        });
                    revision += 1;

                    return SuccessResult(new RewardClaimResult
                    {
                        Save = CloneSave(save),
                        Revision = revision,
                        RewardGold = reward.RewardGold,
                        RewardExp = reward.RewardExp,
                        LevelsGained = expResult.LevelsGained
                    });
                });
        }

        public Task<ApiResult<OfflineRewardPreviewResult>> PreviewOfflineRewardAsync(ProgManSaveData clientSave)
        {
            return Success(new OfflineRewardPreviewResult
            {
                Reward = CalculateOfflineReward(clientSave ?? save)
            });
        }

        public Task<ApiResult<OfflineRewardClaimResult>> ClaimOfflineRewardAsync(
            int expectedRevision,
            ProgManSaveData clientSave,
            string idempotencyKey = null)
        {
            return ReplayOrExecute(
                PendingSaveOperationTypes.OfflineRewardClaim,
                idempotencyKey,
                () =>
                {
                    ApiResult<OfflineRewardClaimResult> conflict = CheckRevision<OfflineRewardClaimResult>(expectedRevision);
                    if (conflict != null)
                    {
                        return conflict;
                    }

                    ProgManSaveData workingSave = CloneSave(clientSave ?? save);
                    OfflineRewardResult reward = CalculateOfflineReward(workingSave);
                    if (reward == null)
                    {
                        return SuccessResult(new OfflineRewardClaimResult
                        {
                            Save = CloneSave(workingSave),
                            Revision = revision,
                            RewardGold = 0,
                            RewardExp = 0,
                            LevelsGained = new List<int>()
                        });
                    }

                    FrogCharacter frog = SaveFactory.CreateFrogFromSaveData(workingSave.Frog, workingSave.LotusHeart);
                    FrogExpResult expResult = FrogService.AddExperienceToFrog(frog, reward.RewardExp);
                    frog = expResult.Frog;
                    long nowMs = NowMs();
                    workingSave.OfflineReward.LastOfflineRewardAtMs = nowMs;

                    save = SaveFactory.CreateSaveData(
                        workingSave.Mode,
                        frog,
                        workingSave.Progress.Wave,
                        new SaveCreateOptions
                        {
                            CreatedAtMs = workingSave.CreatedAtMs,
                            UpdatedAtMs = nowMs,
                            SavedAtMs = nowMs,
                            Gold = workingSave.Currencies.Gold + reward.RewardGold,
                            OfflineReward = workingSave.OfflineReward,
                            StageClearCounts = workingSave.Progress.StageClearCounts,
                            Companions = workingSave.Companions,
                            Equipment = workingSave.Equipment,
                            Tutorial = workingSave.Tutorial
                        });
                    revision += 1;

                    return SuccessResult(new OfflineRewardClaimResult
                    {
                        Save = CloneSave(save),
                        Revision = revision,
                        RewardGold = reward.RewardGold,
                        RewardExp = reward.RewardExp,
                        LevelsGained = expResult.LevelsGained
                    });
                });
        }

        private ApiResult<T> CheckRevision<T>(int expectedRevision)
        {
            if (expectedRevision != revision)
            {
                return ApiResult<T>.Failure(
                    "save_conflict",
                    "Expected revision " + expectedRevision + " but server has " + revision + ".",
                    NowMs());
            }

            return null;
        }

        private OfflineRewardResult CalculateOfflineReward(ProgManSaveData targetSave)
        {
            return OfflineRewardCalculator.CalculateOfflineReward(
                targetSave.OfflineReward.LastOfflineRewardAtMs,
                NowMs(),
                GameCatalog.Stages,
                GameCatalog.Regions,
                targetSave.Progress.ClearedStageIds,
                CompanionService.EmptyBonuses());
        }

        private ProgManSaveData CloneSave(ProgManSaveData source)
        {
            return ApiWireMapper.ToDomain(ApiWireMapper.ToDto(source));
        }

        private Task<ApiResult<T>> Success<T>(T value)
        {
            return Task.FromResult(ApiResult<T>.Success(value, NowMs()));
        }

        private ApiResult<T> SuccessResult<T>(T value)
        {
            return ApiResult<T>.Success(value, NowMs());
        }

        private Task<ApiResult<T>> Failure<T>(string code, string message)
        {
            return Task.FromResult(ApiResult<T>.Failure(code, message, NowMs()));
        }

        private Task<ApiResult<T>> ReplayOrExecute<T>(
            string operationType,
            string idempotencyKey,
            Func<ApiResult<T>> execute)
        {
            if (string.IsNullOrEmpty(idempotencyKey))
            {
                return Task.FromResult(execute());
            }

            string cacheKey = operationType + ":" + idempotencyKey;
            object cached;
            if (idempotencyCache.TryGetValue(cacheKey, out cached))
            {
                return Task.FromResult((ApiResult<T>)cached);
            }

            ApiResult<T> result = execute();
            if (result.Ok)
            {
                idempotencyCache[cacheKey] = result;
            }

            return Task.FromResult(result);
        }

        private static long NowMs()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }
}
