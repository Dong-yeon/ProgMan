using System.Collections.Generic;

namespace ProgMan.Core
{
    public static class GameModes
    {
        public const string Normal = "normal";
        public const string Test = "test";

        public static bool IsValid(string value)
        {
            return value == Normal || value == Test;
        }
    }

    public static class FrogEvolutionIds
    {
        public const string BaseFrog = "base_frog";
        public const string RainFrog = "rain_frog";
        public const string FireFrog = "fire_frog";
        public const string WoodFrog = "wood_frog";

        public static readonly string[] All =
        {
            BaseFrog,
            RainFrog,
            FireFrog,
            WoodFrog
        };

        public static bool IsValid(string value)
        {
            return value == BaseFrog ||
                value == RainFrog ||
                value == FireFrog ||
                value == WoodFrog;
        }
    }

    public static class FrogElements
    {
        public const string Neutral = "neutral";
        public const string Rain = "rain";
        public const string Fire = "fire";
        public const string Wood = "wood";
    }

    public static class StageThemes
    {
        public const string RainForest = "rain_forest";
        public const string BurningCave = "burning_cave";
        public const string VineSwamp = "vine_swamp";
    }

    public static class StageTypes
    {
        public const string Normal = "normal";
        public const string Swarm = "swarm";
        public const string Boss = "boss";
        public const string Survival = "survival";
    }

    public static class StageClearConditions
    {
        public const string KillAll = "kill_all";
        public const string KillBoss = "kill_boss";
        public const string Survive = "survive";
    }

    public static class StageBonusTypes
    {
        public const string AttackUp = "attack_up";
        public const string SkillAreaUp = "skill_area_up";
        public const string DamageReduce = "damage_reduce";
        public const string ExpUp = "exp_up";
        public const string GoldUp = "gold_up";
    }

    public static class RegionIds
    {
        public const string RainForest = "rain_forest";
        public const string EmberCave = "ember_cave";
        public const string VineSwamp = "vine_swamp";
    }

    public static class SkillTargetTeams
    {
        public const string Enemy = "enemy";
        public const string Ally = "ally";
        public const string Self = "self";
    }

    public static class SkillEffectTypes
    {
        public const string Damage = "damage";
        public const string SustainAttack = "sustain_attack";
        public const string BurstAttack = "burst_attack";
        public const string GuardAttack = "guard_attack";
    }

    public sealed class LotusHeart
    {
        public int ReviveCount { get; set; }
        public Dictionary<string, int> MemoryExp { get; set; }
        public Dictionary<string, int> MemoryLevel { get; set; }
        public List<string> DefeatMemoryClaimed { get; set; }
        public List<string> ClearMemoryClaimed { get; set; }

        public LotusHeart()
        {
            MemoryExp = new Dictionary<string, int>();
            MemoryLevel = new Dictionary<string, int>();
            DefeatMemoryClaimed = new List<string>();
            ClearMemoryClaimed = new List<string>();
        }
    }

    public sealed class FrogCharacter
    {
        public string Id { get; set; }
        public string BaseName { get; set; }
        public int Level { get; set; }
        public int Exp { get; set; }
        public string EvolutionId { get; set; }
        public LotusHeart LotusHeart { get; set; }
        public int BaseHp { get; set; }
        public int BaseAttack { get; set; }
        public int BaseDefense { get; set; }
        public List<string> SkillIds { get; set; }

        public FrogCharacter()
        {
            Id = "frog-hero";
            BaseName = "Frog";
            EvolutionId = FrogEvolutionIds.BaseFrog;
            LotusHeart = new LotusHeart();
            SkillIds = new List<string>();
        }
    }

    public sealed class FrogEvolutionDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Element { get; set; }
        public string Description { get; set; }
        public double HpMultiplier { get; set; }
        public double AttackMultiplier { get; set; }
        public double DefenseMultiplier { get; set; }
        public List<string> SkillIds { get; set; }

        public FrogEvolutionDefinition()
        {
            SkillIds = new List<string>();
        }
    }

    public sealed class SkillDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CooldownMs { get; set; }
        public double DamageMultiplier { get; set; }
        public string TargetTeam { get; set; }
        public int Priority { get; set; }
        public string EffectType { get; set; }
        public int HitDelayMs { get; set; }
        public double SelfHealRatio { get; set; }
        public int GuardDurationMs { get; set; }
        public double GuardDamageReduction { get; set; }
    }

    public sealed class SkillUseResult
    {
        public SkillDefinition Skill { get; set; }
        public int Damage { get; set; }
        public int SelfHeal { get; set; }
        public int GuardDurationMs { get; set; }
        public double GuardDamageReduction { get; set; }
        public bool Applied { get; set; }
    }

    public sealed class ResolvedFrogStats
    {
        public string Name { get; set; }
        public string Element { get; set; }
        public int MaxHp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int MemoryLevel { get; set; }
        public double MemoryBonusMultiplier { get; set; }
        public double SkillDamageMultiplier { get; set; }
        public double DamageReduction { get; set; }
        public List<string> SkillIds { get; set; }

        public ResolvedFrogStats()
        {
            SkillIds = new List<string>();
        }
    }

    public sealed class StageDefinition
    {
        public string Id { get; set; }
        public int StageNumber { get; set; }
        public string RegionId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Theme { get; set; }
        public string Type { get; set; }
        public string RecommendedEvolutionId { get; set; }
        public string BonusType { get; set; }
        public double BonusValue { get; set; }
        public List<string> MonsterIds { get; set; }
        public bool IsBossStage { get; set; }
        public string ClearCondition { get; set; }
        public string BossId { get; set; }
        public int MonsterCount { get; set; }
        public double MonsterHpMultiplier { get; set; }
        public double MonsterAttackMultiplier { get; set; }
        public int RewardGold { get; set; }
        public int RewardExp { get; set; }

        public StageDefinition()
        {
            MonsterIds = new List<string>();
        }
    }

    public sealed class BossDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Element { get; set; }
        public string RecommendedEvolutionId { get; set; }
        public double HpMultiplier { get; set; }
        public double AttackMultiplier { get; set; }
        public double DefenseMultiplier { get; set; }
        public int BossAttackCooldownMs { get; set; }
        public double FirstClearRewardMultiplier { get; set; }
        public double RepeatClearRewardMultiplier { get; set; }
        public string SpriteSheetId { get; set; }
    }

    public sealed class MonsterDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Element { get; set; }
        public string RecommendedEvolutionId { get; set; }
        public int Hp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public double MoveSpeed { get; set; }
        public double AttackRange { get; set; }
        public int AttackCooldownMs { get; set; }
        public int ExpReward { get; set; }
        public bool IsBoss { get; set; }
        public string BossId { get; set; }
        public string SpriteSheetId { get; set; }
    }

    public sealed class RegionUnlockRequirement
    {
        public string Type { get; set; }
        public string StageId { get; set; }
    }

    public sealed class RegionDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Theme { get; set; }
        public List<string> RecommendedEvolutionIds { get; set; }
        public List<string> StageIds { get; set; }
        public string BossStageId { get; set; }
        public RegionUnlockRequirement UnlockRequirement { get; set; }
        public string BackgroundKey { get; set; }

        public RegionDefinition()
        {
            RecommendedEvolutionIds = new List<string>();
            StageIds = new List<string>();
        }
    }

    public sealed class BattleActor
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Team { get; set; }
        public string Role { get; set; }
        public string Element { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double BaseY { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public double SkillDamageMultiplier { get; set; }
        public double DamageReduction { get; set; }
        public double MoveSpeed { get; set; }
        public double AttackRange { get; set; }
        public string State { get; set; }
        public string Direction { get; set; }
        public string TargetId { get; set; }
        public int AttackCooldownMs { get; set; }
        public int SkillCooldownMs { get; set; }
        public double RenderOffsetY { get; set; }
        public List<string> SkillIds { get; set; }
        public bool IsBoss { get; set; }
        public string BossId { get; set; }
        public string Description { get; set; }
        public string RecommendedEvolutionId { get; set; }

        public BattleActor()
        {
            SkillIds = new List<string>();
        }
    }

    public sealed class AggregatedCompanionBonuses
    {
        public double AttackPercent { get; set; }
        public double HpPercent { get; set; }
        public double DefensePercent { get; set; }
        public double GoldGainPercent { get; set; }
        public double ExpGainPercent { get; set; }
        public double SkillDamagePercent { get; set; }
        public double OfflineRewardPercent { get; set; }
    }

    public sealed class CompanionEffect
    {
        public string Type { get; set; }
        public double Value { get; set; }
    }

    public sealed class CompanionDefinition
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<CompanionEffect> Effects { get; set; }

        public CompanionDefinition()
        {
            Effects = new List<CompanionEffect>();
        }
    }

    public sealed class CompanionSaveData
    {
        public List<string> UnlockedCompanionIds { get; set; }
        public List<string> EquippedCompanionIds { get; set; }

        public CompanionSaveData()
        {
            UnlockedCompanionIds = new List<string>();
            EquippedCompanionIds = new List<string>();
        }
    }

    public static class EquipmentSlots
    {
        public const string Weapon = "weapon";
        public const string Armor = "armor";
        public const string Accessory = "accessory";

        public static readonly string[] All =
        {
            Weapon,
            Armor,
            Accessory
        };

        public static bool IsValid(string value)
        {
            return value == Weapon || value == Armor || value == Accessory;
        }
    }

    public sealed class EquipmentDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Slot { get; set; }
        public string Rarity { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public int FlatHp { get; set; }
        public int FlatAttack { get; set; }
        public int FlatDefense { get; set; }
        public double HpPercent { get; set; }
        public double AttackPercent { get; set; }
        public double DefensePercent { get; set; }
    }

    public sealed class EquipmentSaveData
    {
        public List<string> OwnedEquipmentIds { get; set; }
        public Dictionary<string, string> EquippedBySlot { get; set; }
        public Dictionary<string, int> EnhancementLevels { get; set; }

        public EquipmentSaveData()
        {
            OwnedEquipmentIds = new List<string>();
            EquippedBySlot = new Dictionary<string, string>();
            EnhancementLevels = new Dictionary<string, int>();
        }
    }

    public sealed class AggregatedEquipmentBonuses
    {
        public int FlatHp { get; set; }
        public int FlatAttack { get; set; }
        public int FlatDefense { get; set; }
        public double HpPercent { get; set; }
        public double AttackPercent { get; set; }
        public double DefensePercent { get; set; }
    }

    public sealed class EquipmentPurchaseResult
    {
        public bool Ok { get; set; }
        public string Reason { get; set; }
        public EquipmentSaveData State { get; set; }
        public int RemainingGold { get; set; }
        public EquipmentDefinition Equipment { get; set; }
        public bool Equipped { get; set; }
    }

    public sealed class EquipmentEquipResult
    {
        public bool Ok { get; set; }
        public string Reason { get; set; }
        public EquipmentSaveData State { get; set; }
    }

    public sealed class EquipmentEnhanceResult
    {
        public bool Ok { get; set; }
        public string Reason { get; set; }
        public EquipmentSaveData State { get; set; }
        public int RemainingGold { get; set; }
        public int NewLevel { get; set; }
        public EquipmentDefinition Equipment { get; set; }
    }

    public sealed class EquipmentDropResult
    {
        public bool Dropped { get; set; }
        public EquipmentDefinition Equipment { get; set; }
        public EquipmentSaveData State { get; set; }
        public bool Equipped { get; set; }
    }

    public sealed class EquipmentSellResult
    {
        public bool Ok { get; set; }
        public string Reason { get; set; }
        public EquipmentSaveData State { get; set; }
        public int RemainingGold { get; set; }
        public int RefundGold { get; set; }
        public EquipmentDefinition Equipment { get; set; }
    }
}
