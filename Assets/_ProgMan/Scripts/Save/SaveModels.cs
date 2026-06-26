using System.Collections.Generic;
using ProgMan.Core;

namespace ProgMan.Save
{
    public static class SaveConstants
    {
        public const int SaveDataVersion = 5;
        public const string LegacySaveKey = "progman:v2:save";
        public const string ActiveModeSaveKey = "progman:save:activeMode";
    }

    public sealed class FrogSaveData
    {
        public string Id { get; set; }
        public string BaseName { get; set; }
        public int Level { get; set; }
        public int Exp { get; set; }
        public string EvolutionId { get; set; }
        public int BaseHp { get; set; }
        public int BaseAttack { get; set; }
        public int BaseDefense { get; set; }
        public List<string> SkillIds { get; set; }

        public FrogSaveData()
        {
            SkillIds = new List<string>();
        }
    }

    public sealed class LotusHeartSaveData
    {
        public int ReviveCount { get; set; }
        public Dictionary<string, int> MemoryExp { get; set; }
        public Dictionary<string, int> MemoryLevel { get; set; }
        public List<string> DefeatMemoryClaimed { get; set; }
        public List<string> ClearMemoryClaimed { get; set; }

        public LotusHeartSaveData()
        {
            MemoryExp = new Dictionary<string, int>();
            MemoryLevel = new Dictionary<string, int>();
            DefeatMemoryClaimed = new List<string>();
            ClearMemoryClaimed = new List<string>();
        }
    }

    public sealed class ProgressSaveData
    {
        public int Wave { get; set; }
        public string CurrentStageId { get; set; }
        public List<string> ClearedStageIds { get; set; }
        public Dictionary<string, int> StageClearCounts { get; set; }

        public ProgressSaveData()
        {
            ClearedStageIds = new List<string>();
            StageClearCounts = new Dictionary<string, int>();
        }
    }

    public sealed class CurrencySaveData
    {
        public int Gold { get; set; }
    }

    public sealed class OfflineRewardSaveData
    {
        public long LastOfflineRewardAtMs { get; set; }
    }

    public sealed class TutorialSaveData
    {
        public List<string> CompletedStepIds { get; set; }
        public List<string> DismissedStepIds { get; set; }
        public bool Disabled { get; set; }

        public TutorialSaveData()
        {
            CompletedStepIds = new List<string>();
            DismissedStepIds = new List<string>();
        }
    }

    public sealed class ProgManSaveData
    {
        public int Version { get; set; }
        public string Mode { get; set; }
        public long CreatedAtMs { get; set; }
        public long UpdatedAtMs { get; set; }
        public long SavedAtMs { get; set; }
        public FrogSaveData Frog { get; set; }
        public LotusHeartSaveData LotusHeart { get; set; }
        public ProgressSaveData Progress { get; set; }
        public CurrencySaveData Currencies { get; set; }
        public OfflineRewardSaveData OfflineReward { get; set; }
        public CompanionSaveData Companions { get; set; }
        public EquipmentSaveData Equipment { get; set; }
        public TutorialSaveData Tutorial { get; set; }
    }
}
