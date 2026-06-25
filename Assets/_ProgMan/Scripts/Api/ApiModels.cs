using System.Collections.Generic;
using ProgMan.Core;
using ProgMan.Save;

namespace ProgMan.Api
{
    public static class ProgManApiConstants
    {
        public const string DefaultBaseUrl = "http://localhost:8080";
        public const string ApiPrefix = "/api/v1";
        public const string ClientVersion = "unity-mvp-0.1.0";
    }

    public sealed class ApiError
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Details { get; set; }
    }

    public sealed class ApiResult<T>
    {
        public bool Ok { get; private set; }
        public long ServerTimeMs { get; private set; }
        public T Value { get; private set; }
        public ApiError Error { get; private set; }

        public static ApiResult<T> Success(T value, long serverTimeMs)
        {
            return new ApiResult<T>
            {
                Ok = true,
                Value = value,
                ServerTimeMs = serverTimeMs
            };
        }

        public static ApiResult<T> Failure(string code, string message, long serverTimeMs = 0L, string details = null)
        {
            return new ApiResult<T>
            {
                Ok = false,
                ServerTimeMs = serverTimeMs,
                Error = new ApiError
                {
                    Code = code,
                    Message = message,
                    Details = details
                }
            };
        }
    }

    public sealed class AuthSession
    {
        public string PlayerId { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public bool IsNewPlayer { get; set; }
    }

    public sealed class BootstrapResult
    {
        public string PlayerId { get; set; }
        public string ContentVersion { get; set; }
        public string MinClientVersion { get; set; }
        public ProgManSaveData Save { get; set; }
        public OfflineRewardResult PendingOfflineReward { get; set; }
        public int Revision { get; set; }
    }

    public sealed class SaveLoadResult
    {
        public ProgManSaveData Save { get; set; }
        public int Revision { get; set; }
        public long ServerSavedAtMs { get; set; }
    }

    public sealed class SaveWriteResult
    {
        public ProgManSaveData Save { get; set; }
        public int Revision { get; set; }
        public long ServerSavedAtMs { get; set; }
    }

    public sealed class BattleEventCounts
    {
        public int Damage { get; set; }
        public int Heal { get; set; }
        public int Death { get; set; }
        public int StageClear { get; set; }
        public int LotusMemory { get; set; }
    }

    public sealed class BattleResultSummary
    {
        public string Mode { get; set; }
        public int StartWave { get; set; }
        public int EndWave { get; set; }
        public List<string> ClearedStageIds { get; set; }
        public int FrogLevelBefore { get; set; }
        public int FrogLevelAfter { get; set; }
        public int GoldDelta { get; set; }
        public int ExpDelta { get; set; }
        public long DurationMs { get; set; }
        public BattleEventCounts EventCounts { get; set; }

        public BattleResultSummary()
        {
            ClearedStageIds = new List<string>();
            EventCounts = new BattleEventCounts();
        }
    }

    public sealed class ServerAdjustment
    {
        public string Field { get; set; }
        public string ClientValue { get; set; }
        public string ServerValue { get; set; }
        public string Reason { get; set; }
    }

    public sealed class BattleResultResponse
    {
        public ProgManSaveData Save { get; set; }
        public int Revision { get; set; }
        public bool Accepted { get; set; }
        public List<ServerAdjustment> ServerAdjustments { get; set; }

        public BattleResultResponse()
        {
            ServerAdjustments = new List<ServerAdjustment>();
        }
    }

    public sealed class RewardClaimResult
    {
        public ProgManSaveData Save { get; set; }
        public int Revision { get; set; }
        public int RewardGold { get; set; }
        public int RewardExp { get; set; }
        public List<int> LevelsGained { get; set; }

        public RewardClaimResult()
        {
            LevelsGained = new List<int>();
        }
    }

    public sealed class OfflineRewardPreviewResult
    {
        public OfflineRewardResult Reward { get; set; }
    }

    public sealed class OfflineRewardClaimResult
    {
        public ProgManSaveData Save { get; set; }
        public int Revision { get; set; }
        public int RewardGold { get; set; }
        public int RewardExp { get; set; }
        public List<int> LevelsGained { get; set; }

        public OfflineRewardClaimResult()
        {
            LevelsGained = new List<int>();
        }
    }
}
