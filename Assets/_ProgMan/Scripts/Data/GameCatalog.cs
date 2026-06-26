using System.Collections.Generic;
using ProgMan.Core;

namespace ProgMan.Data
{
    public static class GameCatalog
    {
        public static readonly IReadOnlyDictionary<string, FrogEvolutionDefinition> FrogEvolutions =
            new Dictionary<string, FrogEvolutionDefinition>
            {
                {
                    FrogEvolutionIds.BaseFrog,
                    new FrogEvolutionDefinition
                    {
                        Id = FrogEvolutionIds.BaseFrog,
                        Name = "Frog",
                        Element = FrogElements.Neutral,
                        Description = "Base frog.",
                        HpMultiplier = 1d,
                        AttackMultiplier = 1d,
                        DefenseMultiplier = 1d,
                        SkillIds = new List<string> { "hop_slam" }
                    }
                },
                {
                    FrogEvolutionIds.RainFrog,
                    new FrogEvolutionDefinition
                    {
                        Id = FrogEvolutionIds.RainFrog,
                        Name = "Rain Frog",
                        Element = FrogElements.Rain,
                        Description = "Stable rain evolution.",
                        HpMultiplier = 1.18d,
                        AttackMultiplier = 0.96d,
                        DefenseMultiplier = 1.08d,
                        SkillIds = new List<string> { "hop_slam", "rain_splash" }
                    }
                },
                {
                    FrogEvolutionIds.FireFrog,
                    new FrogEvolutionDefinition
                    {
                        Id = FrogEvolutionIds.FireFrog,
                        Name = "Fire Frog",
                        Element = FrogElements.Fire,
                        Description = "High attack fire evolution.",
                        HpMultiplier = 0.94d,
                        AttackMultiplier = 1.28d,
                        DefenseMultiplier = 0.9d,
                        SkillIds = new List<string> { "hop_slam", "ember_hop" }
                    }
                },
                {
                    FrogEvolutionIds.WoodFrog,
                    new FrogEvolutionDefinition
                    {
                        Id = FrogEvolutionIds.WoodFrog,
                        Name = "Wood Frog",
                        Element = FrogElements.Wood,
                        Description = "Durable wood evolution.",
                        HpMultiplier = 1.3d,
                        AttackMultiplier = 0.9d,
                        DefenseMultiplier = 1.22d,
                        SkillIds = new List<string> { "hop_slam", "leaf_guard" }
                    }
                }
            };

        public static readonly IReadOnlyDictionary<string, SkillDefinition> Skills =
            new Dictionary<string, SkillDefinition>
            {
                {
                    "hop_slam",
                    new SkillDefinition
                    {
                        Id = "hop_slam",
                        Name = "Hop Slam",
                        Description = "Base frog attack skill.",
                        CooldownMs = 3200,
                        DamageMultiplier = 1.35d,
                        TargetTeam = SkillTargetTeams.Enemy,
                        Priority = 1,
                        EffectType = SkillEffectTypes.Damage,
                        HitDelayMs = 210
                    }
                },
                {
                    "rain_splash",
                    new SkillDefinition
                    {
                        Id = "rain_splash",
                        Name = "Rain Splash",
                        Description = "Rain evolution sustain attack with a small self heal.",
                        CooldownMs = 4200,
                        DamageMultiplier = 0.95d,
                        TargetTeam = SkillTargetTeams.Enemy,
                        Priority = 20,
                        EffectType = SkillEffectTypes.SustainAttack,
                        HitDelayMs = 230,
                        SelfHealRatio = 0.35d
                    }
                },
                {
                    "ember_hop",
                    new SkillDefinition
                    {
                        Id = "ember_hop",
                        Name = "Ember Hop",
                        Description = "Fire evolution burst attack.",
                        CooldownMs = 3800,
                        DamageMultiplier = 1.75d,
                        TargetTeam = SkillTargetTeams.Enemy,
                        Priority = 30,
                        EffectType = SkillEffectTypes.BurstAttack,
                        HitDelayMs = 190
                    }
                },
                {
                    "leaf_guard",
                    new SkillDefinition
                    {
                        Id = "leaf_guard",
                        Name = "Leaf Guard",
                        Description = "Wood evolution guard attack that adds temporary damage reduction.",
                        CooldownMs = 5000,
                        DamageMultiplier = 1.05d,
                        TargetTeam = SkillTargetTeams.Enemy,
                        Priority = 25,
                        EffectType = SkillEffectTypes.GuardAttack,
                        HitDelayMs = 220,
                        GuardDurationMs = 2600,
                        GuardDamageReduction = 0.35d
                    }
                }
            };

        public static readonly IReadOnlyDictionary<string, BossDefinition> Bosses =
            new Dictionary<string, BossDefinition>
            {
                {
                    "cloud_toad",
                    new BossDefinition
                    {
                        Id = "cloud_toad",
                        Name = "Cloud Toad",
                        Description = "Rain region boss.",
                        Element = FrogElements.Rain,
                        RecommendedEvolutionId = FrogEvolutionIds.RainFrog,
                        HpMultiplier = 2.7d,
                        AttackMultiplier = 1.22d,
                        DefenseMultiplier = 1.18d,
                        BossAttackCooldownMs = 1900,
                        FirstClearRewardMultiplier = 3d,
                        RepeatClearRewardMultiplier = 1.5d,
                        SpriteSheetId = "leaf_dummy"
                    }
                },
                {
                    "volcanic_lizard",
                    new BossDefinition
                    {
                        Id = "volcanic_lizard",
                        Name = "Volcanic Lizard",
                        Description = "Fire region boss.",
                        Element = FrogElements.Fire,
                        RecommendedEvolutionId = FrogEvolutionIds.FireFrog,
                        HpMultiplier = 3d,
                        AttackMultiplier = 1.34d,
                        DefenseMultiplier = 1.12d,
                        BossAttackCooldownMs = 1750,
                        FirstClearRewardMultiplier = 3d,
                        RepeatClearRewardMultiplier = 1.5d,
                        SpriteSheetId = "leaf_dummy"
                    }
                },
                {
                    "thornroot_golem",
                    new BossDefinition
                    {
                        Id = "thornroot_golem",
                        Name = "Thornroot Golem",
                        Description = "Wood region boss.",
                        Element = FrogElements.Wood,
                        RecommendedEvolutionId = FrogEvolutionIds.WoodFrog,
                        HpMultiplier = 3.2d,
                        AttackMultiplier = 1.28d,
                        DefenseMultiplier = 1.28d,
                        BossAttackCooldownMs = 2050,
                        FirstClearRewardMultiplier = 3d,
                        RepeatClearRewardMultiplier = 1.5d,
                        SpriteSheetId = "leaf_dummy"
                    }
                }
            };

        public static readonly IReadOnlyDictionary<string, MonsterDefinition> Monsters =
            new Dictionary<string, MonsterDefinition>
            {
                {
                    MonsterService.TrainingMonsterId,
                    new MonsterDefinition
                    {
                        Id = MonsterService.TrainingMonsterId,
                        Name = "Leaf Dummy",
                        Description = "Training monster.",
                        Element = FrogElements.Wood,
                        Hp = 70,
                        Attack = 12,
                        Defense = 2,
                        MoveSpeed = 18d,
                        AttackRange = 92d,
                        AttackCooldownMs = 1600,
                        ExpReward = 34,
                        SpriteSheetId = "leaf_dummy"
                    }
                },
                {
                    "rain_sprite",
                    new MonsterDefinition
                    {
                        Id = "rain_sprite",
                        Name = "Rain Sprite",
                        Description = "Quick rain forest spirit.",
                        Element = FrogElements.Rain,
                        Hp = 64,
                        Attack = 13,
                        Defense = 2,
                        MoveSpeed = 22d,
                        AttackRange = 92d,
                        AttackCooldownMs = 1500,
                        ExpReward = 36,
                        SpriteSheetId = "leaf_dummy"
                    }
                },
                {
                    "ember_imp",
                    new MonsterDefinition
                    {
                        Id = "ember_imp",
                        Name = "Ember Imp",
                        Description = "Aggressive cave fire imp.",
                        Element = FrogElements.Fire,
                        Hp = 60,
                        Attack = 16,
                        Defense = 1,
                        MoveSpeed = 24d,
                        AttackRange = 92d,
                        AttackCooldownMs = 1400,
                        ExpReward = 38,
                        SpriteSheetId = "leaf_dummy"
                    }
                },
                {
                    "vine_crawler",
                    new MonsterDefinition
                    {
                        Id = "vine_crawler",
                        Name = "Vine Crawler",
                        Description = "Sturdy swamp crawler.",
                        Element = FrogElements.Wood,
                        Hp = 84,
                        Attack = 11,
                        Defense = 4,
                        MoveSpeed = 16d,
                        AttackRange = 92d,
                        AttackCooldownMs = 1700,
                        ExpReward = 36,
                        SpriteSheetId = "leaf_dummy"
                    }
                }
            };

        public static readonly IReadOnlyList<StageDefinition> Stages =
            new List<StageDefinition>
            {
                new StageDefinition
                {
                    Id = "stage_1_rain_forest",
                    StageNumber = 1,
                    RegionId = RegionIds.RainForest,
                    Name = "Rain Forest 1",
                    Description = "Opening rain forest stage.",
                    Theme = StageThemes.RainForest,
                    Type = StageTypes.Normal,
                    RecommendedEvolutionId = FrogEvolutionIds.RainFrog,
                    BonusType = StageBonusTypes.SkillAreaUp,
                    BonusValue = 1.18d,
                    MonsterIds = new List<string> { "rain_sprite", "vine_crawler" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.KillAll,
                    MonsterCount = 3,
                    MonsterHpMultiplier = 1d,
                    MonsterAttackMultiplier = 1d,
                    RewardGold = 28,
                    RewardExp = 90
                },
                new StageDefinition
                {
                    Id = "stage_2_burning_cave",
                    StageNumber = 2,
                    RegionId = RegionIds.RainForest,
                    Name = "Rain Forest 2",
                    Description = "Rain forest swarm stage.",
                    Theme = StageThemes.RainForest,
                    Type = StageTypes.Swarm,
                    RecommendedEvolutionId = FrogEvolutionIds.RainFrog,
                    BonusType = StageBonusTypes.SkillAreaUp,
                    BonusValue = 1.2d,
                    MonsterIds = new List<string> { "rain_sprite", "vine_crawler" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.KillAll,
                    MonsterCount = 4,
                    MonsterHpMultiplier = 1.08d,
                    MonsterAttackMultiplier = 1.04d,
                    RewardGold = 40,
                    RewardExp = 140
                },
                new StageDefinition
                {
                    Id = "stage_3_vine_swamp",
                    StageNumber = 3,
                    RegionId = RegionIds.RainForest,
                    Name = "Rain Forest 3",
                    Description = "Rain forest survival stage.",
                    Theme = StageThemes.RainForest,
                    Type = StageTypes.Survival,
                    RecommendedEvolutionId = FrogEvolutionIds.WoodFrog,
                    BonusType = StageBonusTypes.DamageReduce,
                    BonusValue = 0.14d,
                    MonsterIds = new List<string> { "vine_crawler", "rain_sprite" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.Survive,
                    MonsterCount = 5,
                    MonsterHpMultiplier = 1.18d,
                    MonsterAttackMultiplier = 1.12d,
                    RewardGold = 54,
                    RewardExp = 210
                },
                new StageDefinition
                {
                    Id = "stage_4_deep_rain_forest",
                    StageNumber = 4,
                    RegionId = RegionIds.RainForest,
                    Name = "Rain Forest Boss",
                    Description = "Rain forest boss stage.",
                    Theme = StageThemes.RainForest,
                    Type = StageTypes.Boss,
                    RecommendedEvolutionId = FrogEvolutionIds.RainFrog,
                    BonusType = StageBonusTypes.SkillAreaUp,
                    BonusValue = 1.28d,
                    MonsterIds = new List<string> { "cloud_toad" },
                    IsBossStage = true,
                    ClearCondition = StageClearConditions.KillBoss,
                    BossId = "cloud_toad",
                    MonsterCount = 1,
                    MonsterHpMultiplier = 1.35d,
                    MonsterAttackMultiplier = 1.16d,
                    RewardGold = 86,
                    RewardExp = 220
                },
                new StageDefinition
                {
                    Id = "stage_5_ember_bridge",
                    StageNumber = 5,
                    RegionId = RegionIds.EmberCave,
                    Name = "Ember Cave 1",
                    Description = "Opening ember cave stage.",
                    Theme = StageThemes.BurningCave,
                    Type = StageTypes.Normal,
                    RecommendedEvolutionId = FrogEvolutionIds.FireFrog,
                    BonusType = StageBonusTypes.AttackUp,
                    BonusValue = 1.18d,
                    MonsterIds = new List<string> { "ember_imp", "rain_sprite" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.KillAll,
                    MonsterCount = 3,
                    MonsterHpMultiplier = 1.28d,
                    MonsterAttackMultiplier = 1.18d,
                    RewardGold = 62,
                    RewardExp = 94
                },
                new StageDefinition
                {
                    Id = "stage_6_root_guardian",
                    StageNumber = 6,
                    RegionId = RegionIds.EmberCave,
                    Name = "Ember Cave 2",
                    Description = "Ember cave swarm stage.",
                    Theme = StageThemes.BurningCave,
                    Type = StageTypes.Swarm,
                    RecommendedEvolutionId = FrogEvolutionIds.RainFrog,
                    BonusType = StageBonusTypes.SkillAreaUp,
                    BonusValue = 1.24d,
                    MonsterIds = new List<string> { "ember_imp", "rain_sprite" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.KillAll,
                    MonsterCount = 4,
                    MonsterHpMultiplier = 1.32d,
                    MonsterAttackMultiplier = 1.2d,
                    RewardGold = 72,
                    RewardExp = 112
                },
                new StageDefinition
                {
                    Id = "stage_7_rain_mirror_grove",
                    StageNumber = 7,
                    RegionId = RegionIds.EmberCave,
                    Name = "Ember Cave 3",
                    Description = "Ember cave normal stage.",
                    Theme = StageThemes.BurningCave,
                    Type = StageTypes.Normal,
                    RecommendedEvolutionId = FrogEvolutionIds.FireFrog,
                    BonusType = StageBonusTypes.AttackUp,
                    BonusValue = 1.22d,
                    MonsterIds = new List<string> { "ember_imp", "vine_crawler" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.KillAll,
                    MonsterCount = 3,
                    MonsterHpMultiplier = 1.46d,
                    MonsterAttackMultiplier = 1.28d,
                    RewardGold = 84,
                    RewardExp = 128
                },
                new StageDefinition
                {
                    Id = "stage_8_molten_den",
                    StageNumber = 8,
                    RegionId = RegionIds.EmberCave,
                    Name = "Ember Cave Boss",
                    Description = "Ember cave boss stage.",
                    Theme = StageThemes.BurningCave,
                    Type = StageTypes.Boss,
                    RecommendedEvolutionId = FrogEvolutionIds.FireFrog,
                    BonusType = StageBonusTypes.AttackUp,
                    BonusValue = 1.28d,
                    MonsterIds = new List<string> { "volcanic_lizard" },
                    IsBossStage = true,
                    ClearCondition = StageClearConditions.KillBoss,
                    BossId = "volcanic_lizard",
                    MonsterCount = 1,
                    MonsterHpMultiplier = 1.72d,
                    MonsterAttackMultiplier = 1.42d,
                    RewardGold = 118,
                    RewardExp = 176
                },
                new StageDefinition
                {
                    Id = "stage_9_ancient_vine_core",
                    StageNumber = 9,
                    RegionId = RegionIds.VineSwamp,
                    Name = "Vine Swamp 1",
                    Description = "Opening vine swamp stage.",
                    Theme = StageThemes.VineSwamp,
                    Type = StageTypes.Survival,
                    RecommendedEvolutionId = FrogEvolutionIds.WoodFrog,
                    BonusType = StageBonusTypes.DamageReduce,
                    BonusValue = 0.2d,
                    MonsterIds = new List<string> { "vine_crawler", "ember_imp" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.Survive,
                    MonsterCount = 5,
                    MonsterHpMultiplier = 1.6d,
                    MonsterAttackMultiplier = 1.42d,
                    RewardGold = 104,
                    RewardExp = 158
                },
                new StageDefinition
                {
                    Id = "stage_10_thorn_pond",
                    StageNumber = 10,
                    RegionId = RegionIds.VineSwamp,
                    Name = "Vine Swamp 2",
                    Description = "Vine swamp normal stage.",
                    Theme = StageThemes.VineSwamp,
                    Type = StageTypes.Normal,
                    RecommendedEvolutionId = FrogEvolutionIds.WoodFrog,
                    BonusType = StageBonusTypes.DamageReduce,
                    BonusValue = 0.22d,
                    MonsterIds = new List<string> { "vine_crawler", "ember_imp" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.KillAll,
                    MonsterCount = 3,
                    MonsterHpMultiplier = 1.68d,
                    MonsterAttackMultiplier = 1.5d,
                    RewardGold = 118,
                    RewardExp = 176
                },
                new StageDefinition
                {
                    Id = "stage_11_dry_wood_prison",
                    StageNumber = 11,
                    RegionId = RegionIds.VineSwamp,
                    Name = "Vine Swamp 3",
                    Description = "Vine swamp normal stage.",
                    Theme = StageThemes.VineSwamp,
                    Type = StageTypes.Normal,
                    RecommendedEvolutionId = FrogEvolutionIds.FireFrog,
                    BonusType = StageBonusTypes.AttackUp,
                    BonusValue = 1.24d,
                    MonsterIds = new List<string> { "vine_crawler", "ember_imp" },
                    IsBossStage = false,
                    ClearCondition = StageClearConditions.KillAll,
                    MonsterCount = 3,
                    MonsterHpMultiplier = 1.78d,
                    MonsterAttackMultiplier = 1.56d,
                    RewardGold = 132,
                    RewardExp = 196
                },
                new StageDefinition
                {
                    Id = "stage_12_oldwood_heart",
                    StageNumber = 12,
                    RegionId = RegionIds.VineSwamp,
                    Name = "Vine Swamp Boss",
                    Description = "Vine swamp boss stage.",
                    Theme = StageThemes.VineSwamp,
                    Type = StageTypes.Boss,
                    RecommendedEvolutionId = FrogEvolutionIds.WoodFrog,
                    BonusType = StageBonusTypes.DamageReduce,
                    BonusValue = 0.26d,
                    MonsterIds = new List<string> { "thornroot_golem" },
                    IsBossStage = true,
                    ClearCondition = StageClearConditions.KillBoss,
                    BossId = "thornroot_golem",
                    MonsterCount = 1,
                    MonsterHpMultiplier = 2.05d,
                    MonsterAttackMultiplier = 1.62d,
                    RewardGold = 165,
                    RewardExp = 245
                }
            };

        public static readonly IReadOnlyList<RegionDefinition> Regions =
            new List<RegionDefinition>
            {
                new RegionDefinition
                {
                    Id = RegionIds.RainForest,
                    Name = "Rain Forest",
                    Description = "First region.",
                    Theme = StageThemes.RainForest,
                    RecommendedEvolutionIds = new List<string>
                    {
                        FrogEvolutionIds.RainFrog,
                        FrogEvolutionIds.WoodFrog
                    },
                    StageIds = new List<string>
                    {
                        "stage_1_rain_forest",
                        "stage_2_burning_cave",
                        "stage_3_vine_swamp",
                        "stage_4_deep_rain_forest"
                    },
                    BossStageId = "stage_4_deep_rain_forest",
                    BackgroundKey = "rain_forest"
                },
                new RegionDefinition
                {
                    Id = RegionIds.EmberCave,
                    Name = "Ember Cave",
                    Description = "Second region.",
                    Theme = StageThemes.BurningCave,
                    RecommendedEvolutionIds = new List<string>
                    {
                        FrogEvolutionIds.FireFrog,
                        FrogEvolutionIds.RainFrog
                    },
                    StageIds = new List<string>
                    {
                        "stage_5_ember_bridge",
                        "stage_6_root_guardian",
                        "stage_7_rain_mirror_grove",
                        "stage_8_molten_den"
                    },
                    BossStageId = "stage_8_molten_den",
                    UnlockRequirement = new RegionUnlockRequirement
                    {
                        Type = "clear_boss_stage",
                        StageId = "stage_4_deep_rain_forest"
                    },
                    BackgroundKey = "ember_cave"
                },
                new RegionDefinition
                {
                    Id = RegionIds.VineSwamp,
                    Name = "Vine Swamp",
                    Description = "Third region.",
                    Theme = StageThemes.VineSwamp,
                    RecommendedEvolutionIds = new List<string>
                    {
                        FrogEvolutionIds.WoodFrog,
                        FrogEvolutionIds.FireFrog
                    },
                    StageIds = new List<string>
                    {
                        "stage_9_ancient_vine_core",
                        "stage_10_thorn_pond",
                        "stage_11_dry_wood_prison",
                        "stage_12_oldwood_heart"
                    },
                    BossStageId = "stage_12_oldwood_heart",
                    UnlockRequirement = new RegionUnlockRequirement
                    {
                        Type = "clear_boss_stage",
                        StageId = "stage_8_molten_den"
                    },
                    BackgroundKey = "vine_swamp"
                }
            };

        public static readonly IReadOnlyDictionary<string, EquipmentDefinition> Equipment =
            new Dictionary<string, EquipmentDefinition>
            {
                {
                    "wpn_acorn_dagger",
                    new EquipmentDefinition
                    {
                        Id = "wpn_acorn_dagger",
                        Name = "Acorn Dagger",
                        Slot = EquipmentSlots.Weapon,
                        Rarity = "common",
                        Description = "A sharpened acorn. Light attack boost.",
                        Price = 60,
                        FlatAttack = 6
                    }
                },
                {
                    "wpn_thorn_spear",
                    new EquipmentDefinition
                    {
                        Id = "wpn_thorn_spear",
                        Name = "Thorn Spear",
                        Slot = EquipmentSlots.Weapon,
                        Rarity = "rare",
                        Description = "Vine-bound spear. Strong attack boost.",
                        Price = 240,
                        FlatAttack = 16,
                        AttackPercent = 0.05d
                    }
                },
                {
                    "arm_bark_vest",
                    new EquipmentDefinition
                    {
                        Id = "arm_bark_vest",
                        Name = "Bark Vest",
                        Slot = EquipmentSlots.Armor,
                        Rarity = "common",
                        Description = "Hardened bark plate. Light defense and HP.",
                        Price = 70,
                        FlatHp = 40,
                        FlatDefense = 3
                    }
                },
                {
                    "arm_moss_plate",
                    new EquipmentDefinition
                    {
                        Id = "arm_moss_plate",
                        Name = "Moss Plate",
                        Slot = EquipmentSlots.Armor,
                        Rarity = "rare",
                        Description = "Living moss armor. Strong HP and defense.",
                        Price = 260,
                        FlatHp = 120,
                        FlatDefense = 9,
                        HpPercent = 0.05d
                    }
                },
                {
                    "acc_dew_amulet",
                    new EquipmentDefinition
                    {
                        Id = "acc_dew_amulet",
                        Name = "Dew Amulet",
                        Slot = EquipmentSlots.Accessory,
                        Rarity = "common",
                        Description = "A bead of morning dew. Small HP and defense.",
                        Price = 80,
                        FlatDefense = 2,
                        HpPercent = 0.03d
                    }
                },
                {
                    "acc_ember_stone",
                    new EquipmentDefinition
                    {
                        Id = "acc_ember_stone",
                        Name = "Ember Stone",
                        Slot = EquipmentSlots.Accessory,
                        Rarity = "rare",
                        Description = "A warm ember core. Strong attack focus.",
                        Price = 300,
                        FlatAttack = 8,
                        AttackPercent = 0.06d
                    }
                }
            };

        public static readonly IReadOnlyDictionary<string, CompanionDefinition> Companions =
            new Dictionary<string, CompanionDefinition>
            {
                {
                    "support_rain_frog",
                    new CompanionDefinition
                    {
                        Id = "support_rain_frog",
                        Name = "Rain Echo",
                        Type = "support_frog",
                        Description = "Small skill damage support.",
                        Effects = new List<CompanionEffect>
                        {
                            new CompanionEffect
                            {
                                Type = CompanionEffectTypes.SkillDamagePercent,
                                Value = 0.03d
                            }
                        }
                    }
                },
                {
                    "support_fire_frog",
                    new CompanionDefinition
                    {
                        Id = "support_fire_frog",
                        Name = "Fire Spark",
                        Type = "support_frog",
                        Description = "Small attack support.",
                        Effects = new List<CompanionEffect>
                        {
                            new CompanionEffect
                            {
                                Type = CompanionEffectTypes.AttackPercent,
                                Value = 0.05d
                            }
                        }
                    }
                },
                {
                    "support_wood_frog",
                    new CompanionDefinition
                    {
                        Id = "support_wood_frog",
                        Name = "Wood Leaf",
                        Type = "support_frog",
                        Description = "Small HP support.",
                        Effects = new List<CompanionEffect>
                        {
                            new CompanionEffect
                            {
                                Type = CompanionEffectTypes.HpPercent,
                                Value = 0.05d
                            }
                        }
                    }
                },
                {
                    "pet_snail",
                    new CompanionDefinition
                    {
                        Id = "pet_snail",
                        Name = "Snail",
                        Type = "pet",
                        Description = "Small gold support.",
                        Effects = new List<CompanionEffect>
                        {
                            new CompanionEffect
                            {
                                Type = CompanionEffectTypes.GoldGainPercent,
                                Value = 0.03d
                            }
                        }
                    }
                },
                {
                    "pet_firefly",
                    new CompanionDefinition
                    {
                        Id = "pet_firefly",
                        Name = "Firefly",
                        Type = "pet",
                        Description = "Small exp support.",
                        Effects = new List<CompanionEffect>
                        {
                            new CompanionEffect
                            {
                                Type = CompanionEffectTypes.ExpGainPercent,
                                Value = 0.03d
                            }
                        }
                    }
                }
            };
    }
}
