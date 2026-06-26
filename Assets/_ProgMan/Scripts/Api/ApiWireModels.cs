using System;
using System.Collections.Generic;
using ProgMan.Core;
using ProgMan.Save;

namespace ProgMan.Api
{
    [Serializable]
    public sealed class ApiEnvelopeDto<T>
    {
        public bool ok;
        public long serverTimeMs;
        public T data;
        public ApiErrorDto error;
    }

    [Serializable]
    public sealed class ApiErrorDto
    {
        public string code;
        public string message;
        public string details;
    }

    [Serializable]
    public sealed class StringIntEntryDto
    {
        public string key;
        public int value;
    }

    [Serializable]
    public sealed class StringStringEntryDto
    {
        public string key;
        public string value;
    }

    [Serializable]
    public sealed class DeviceLoginRequestDto
    {
        public string deviceId;
        public string platform;
        public string clientVersion;
    }

    [Serializable]
    public sealed class RefreshTokenRequestDto
    {
        public string refreshToken;
    }

    [Serializable]
    public sealed class AuthSessionDto
    {
        public string playerId;
        public string accessToken;
        public string refreshToken;
        public bool isNewPlayer;
    }

    [Serializable]
    public sealed class BootstrapResponseDto
    {
        public string playerId;
        public long serverTimeMs;
        public string contentVersion;
        public string minClientVersion;
        public ProgManSaveDto save;
        public OfflineRewardResultDto pendingOfflineReward;
        public int revision;
    }

    [Serializable]
    public sealed class SaveLoadResponseDto
    {
        public ProgManSaveDto save;
        public int revision;
        public long serverSavedAtMs;
    }

    [Serializable]
    public sealed class SaveWriteRequestDto
    {
        public int expectedRevision;
        public ProgManSaveDto save;
        public long clientSavedAtMs;
        public string reason;
    }

    [Serializable]
    public sealed class SaveWriteResponseDto
    {
        public ProgManSaveDto save;
        public int revision;
        public long serverSavedAtMs;
    }

    [Serializable]
    public sealed class OfflineRewardPreviewRequestDto
    {
        public ProgManSaveDto save;
        public long clientNowMs;
    }

    [Serializable]
    public sealed class OfflineRewardPreviewResponseDto
    {
        public OfflineRewardResultDto reward;
    }

    [Serializable]
    public sealed class OfflineRewardClaimRequestDto
    {
        public int expectedRevision;
        public ProgManSaveDto save;
        public long clientClaimedAtMs;
    }

    [Serializable]
    public sealed class OfflineRewardClaimResponseDto
    {
        public ProgManSaveDto save;
        public int revision;
        public RewardClaimDto claim;
    }

    [Serializable]
    public sealed class RewardClaimRequestDto
    {
        public int expectedRevision;
        public ProgManSaveDto save;
        public string stageId;
        public long clientClaimedAtMs;
    }

    [Serializable]
    public sealed class RewardClaimResponseDto
    {
        public ProgManSaveDto save;
        public int revision;
        public RewardClaimDto claim;
    }

    [Serializable]
    public sealed class BattleCheckpointRequestDto
    {
        public int expectedRevision;
        public ProgManSaveDto beforeSave;
        public ProgManSaveDto afterSave;
        public BattleResultSummaryDto summary;
    }

    [Serializable]
    public sealed class BattleCheckpointResponseDto
    {
        public ProgManSaveDto save;
        public int revision;
        public bool accepted;
        public List<ServerAdjustmentDto> serverAdjustments;
    }

    [Serializable]
    public sealed class BattleResultSummaryDto
    {
        public string mode;
        public int startWave;
        public int endWave;
        public List<string> clearedStageIds;
        public int frogLevelBefore;
        public int frogLevelAfter;
        public int goldDelta;
        public int expDelta;
        public long durationMs;
        public BattleEventCountsDto eventCounts;
    }

    [Serializable]
    public sealed class BattleEventCountsDto
    {
        public int damage;
        public int heal;
        public int death;
        public int stage_clear;
        public int lotus_memory;
    }

    [Serializable]
    public sealed class ServerAdjustmentDto
    {
        public string field;
        public string clientValue;
        public string serverValue;
        public string reason;
    }

    [Serializable]
    public sealed class RewardClaimDto
    {
        public int rewardGold;
        public int rewardExp;
        public List<int> levelsGained;
    }

    [Serializable]
    public sealed class OfflineRewardResultDto
    {
        public long elapsedMs;
        public long cappedElapsedMs;
        public int offlineMinutes;
        public int rewardGold;
        public int rewardExp;
        public int goldPerMinute;
        public int expPerMinute;
        public string baseStageId;
        public string baseStageName;
        public int baseStageNumber;
        public bool cappedByMaxTime;
        public long calculatedAtMs;
    }

    [Serializable]
    public sealed class ProgManSaveDto
    {
        public int version;
        public string mode;
        public long createdAtMs;
        public long updatedAtMs;
        public long savedAtMs;
        public FrogSaveDto frog;
        public LotusHeartSaveDto lotusHeart;
        public ProgressSaveDto progress;
        public CurrencySaveDto currencies;
        public OfflineRewardSaveDto offlineReward;
        public CompanionSaveDto companions;
        public EquipmentSaveDto equipment;
        public TutorialSaveDto tutorial;
    }

    [Serializable]
    public sealed class FrogSaveDto
    {
        public string id;
        public string baseName;
        public int level;
        public int exp;
        public string evolutionId;
        public int baseHp;
        public int baseAttack;
        public int baseDefense;
        public List<string> skillIds;
    }

    [Serializable]
    public sealed class LotusHeartSaveDto
    {
        public int reviveCount;
        public List<StringIntEntryDto> memoryExp;
        public List<StringIntEntryDto> memoryLevel;
        public List<string> defeatMemoryClaimed;
        public List<string> clearMemoryClaimed;
    }

    [Serializable]
    public sealed class ProgressSaveDto
    {
        public int wave;
        public string currentStageId;
        public List<string> clearedStageIds;
        public List<StringIntEntryDto> stageClearCounts;
    }

    [Serializable]
    public sealed class CurrencySaveDto
    {
        public int gold;
    }

    [Serializable]
    public sealed class OfflineRewardSaveDto
    {
        public long lastOfflineRewardAtMs;
    }

    [Serializable]
    public sealed class CompanionSaveDto
    {
        public List<string> unlockedCompanionIds;
        public List<string> equippedCompanionIds;
    }

    [Serializable]
    public sealed class EquipmentSaveDto
    {
        public List<string> ownedEquipmentIds;
        public List<StringStringEntryDto> equippedBySlot;
        public List<StringIntEntryDto> enhancementLevels;
    }

    [Serializable]
    public sealed class TutorialSaveDto
    {
        public List<string> completedStepIds;
        public List<string> dismissedStepIds;
        public bool disabled;
    }

    public static class ApiWireMapper
    {
        public static AuthSession ToDomain(AuthSessionDto dto)
        {
            return new AuthSession
            {
                PlayerId = dto != null ? dto.playerId : null,
                AccessToken = dto != null ? dto.accessToken : null,
                RefreshToken = dto != null ? dto.refreshToken : null,
                IsNewPlayer = dto != null && dto.isNewPlayer
            };
        }

        public static AuthSessionDto ToDto(AuthSession session)
        {
            return new AuthSessionDto
            {
                playerId = session != null ? session.PlayerId : null,
                accessToken = session != null ? session.AccessToken : null,
                refreshToken = session != null ? session.RefreshToken : null,
                isNewPlayer = session != null && session.IsNewPlayer
            };
        }

        public static ProgManSaveDto ToDto(ProgManSaveData save)
        {
            if (save == null)
            {
                return null;
            }

            return new ProgManSaveDto
            {
                version = save.Version,
                mode = save.Mode,
                createdAtMs = save.CreatedAtMs,
                updatedAtMs = save.UpdatedAtMs,
                savedAtMs = save.SavedAtMs,
                frog = new FrogSaveDto
                {
                    id = save.Frog.Id,
                    baseName = save.Frog.BaseName,
                    level = save.Frog.Level,
                    exp = save.Frog.Exp,
                    evolutionId = save.Frog.EvolutionId,
                    baseHp = save.Frog.BaseHp,
                    baseAttack = save.Frog.BaseAttack,
                    baseDefense = save.Frog.BaseDefense,
                    skillIds = save.Frog.SkillIds == null ? new List<string>() : new List<string>(save.Frog.SkillIds)
                },
                lotusHeart = new LotusHeartSaveDto
                {
                    reviveCount = save.LotusHeart.ReviveCount,
                    memoryExp = ToEntries(save.LotusHeart.MemoryExp),
                    memoryLevel = ToEntries(save.LotusHeart.MemoryLevel),
                    defeatMemoryClaimed = Copy(save.LotusHeart.DefeatMemoryClaimed),
                    clearMemoryClaimed = Copy(save.LotusHeart.ClearMemoryClaimed)
                },
                progress = new ProgressSaveDto
                {
                    wave = save.Progress.Wave,
                    currentStageId = save.Progress.CurrentStageId,
                    clearedStageIds = Copy(save.Progress.ClearedStageIds),
                    stageClearCounts = ToEntries(save.Progress.StageClearCounts)
                },
                currencies = new CurrencySaveDto
                {
                    gold = save.Currencies.Gold
                },
                offlineReward = new OfflineRewardSaveDto
                {
                    lastOfflineRewardAtMs = save.OfflineReward.LastOfflineRewardAtMs
                },
                companions = new CompanionSaveDto
                {
                    unlockedCompanionIds = Copy(save.Companions.UnlockedCompanionIds),
                    equippedCompanionIds = Copy(save.Companions.EquippedCompanionIds)
                },
                equipment = new EquipmentSaveDto
                {
                    ownedEquipmentIds = save.Equipment == null
                        ? new List<string>()
                        : Copy(save.Equipment.OwnedEquipmentIds),
                    equippedBySlot = ToStringEntries(save.Equipment == null ? null : save.Equipment.EquippedBySlot),
                    enhancementLevels = ToEntries(save.Equipment == null ? null : save.Equipment.EnhancementLevels)
                },
                tutorial = new TutorialSaveDto
                {
                    completedStepIds = Copy(save.Tutorial.CompletedStepIds),
                    dismissedStepIds = Copy(save.Tutorial.DismissedStepIds),
                    disabled = save.Tutorial.Disabled
                }
            };
        }

        public static ProgManSaveData ToDomain(ProgManSaveDto dto)
        {
            if (dto == null)
            {
                return null;
            }

            ProgManSaveData save = new ProgManSaveData
            {
                Version = dto.version,
                Mode = dto.mode,
                CreatedAtMs = dto.createdAtMs,
                UpdatedAtMs = dto.updatedAtMs,
                SavedAtMs = dto.savedAtMs,
                Frog = new FrogSaveData
                {
                    Id = dto.frog.id,
                    BaseName = dto.frog.baseName,
                    Level = dto.frog.level,
                    Exp = dto.frog.exp,
                    EvolutionId = dto.frog.evolutionId,
                    BaseHp = dto.frog.baseHp,
                    BaseAttack = dto.frog.baseAttack,
                    BaseDefense = dto.frog.baseDefense,
                    SkillIds = Copy(dto.frog.skillIds)
                },
                LotusHeart = new LotusHeartSaveData
                {
                    ReviveCount = dto.lotusHeart.reviveCount,
                    MemoryExp = ToDictionary(dto.lotusHeart.memoryExp),
                    MemoryLevel = ToDictionary(dto.lotusHeart.memoryLevel),
                    DefeatMemoryClaimed = Copy(dto.lotusHeart.defeatMemoryClaimed),
                    ClearMemoryClaimed = Copy(dto.lotusHeart.clearMemoryClaimed)
                },
                Progress = new ProgressSaveData
                {
                    Wave = dto.progress.wave,
                    CurrentStageId = dto.progress.currentStageId,
                    ClearedStageIds = Copy(dto.progress.clearedStageIds),
                    StageClearCounts = ToDictionary(dto.progress.stageClearCounts)
                },
                Currencies = new CurrencySaveData
                {
                    Gold = dto.currencies.gold
                },
                OfflineReward = new OfflineRewardSaveData
                {
                    LastOfflineRewardAtMs = dto.offlineReward.lastOfflineRewardAtMs
                },
                Companions = new CompanionSaveData
                {
                    UnlockedCompanionIds = Copy(dto.companions.unlockedCompanionIds),
                    EquippedCompanionIds = Copy(dto.companions.equippedCompanionIds)
                },
                Equipment = dto.equipment == null
                    ? new EquipmentSaveData()
                    : new EquipmentSaveData
                    {
                        OwnedEquipmentIds = Copy(dto.equipment.ownedEquipmentIds),
                        EquippedBySlot = ToStringDictionary(dto.equipment.equippedBySlot),
                        EnhancementLevels = ToDictionary(dto.equipment.enhancementLevels)
                    },
                Tutorial = new TutorialSaveData
                {
                    CompletedStepIds = Copy(dto.tutorial.completedStepIds),
                    DismissedStepIds = Copy(dto.tutorial.dismissedStepIds),
                    Disabled = dto.tutorial.disabled
                }
            };

            SaveValidationResult validation = SaveValidator.ValidateSaveData(save, save.SavedAtMs);
            return validation.Ok ? validation.Save : save;
        }

        public static OfflineRewardResultDto ToDto(OfflineRewardResult reward)
        {
            if (reward == null)
            {
                return null;
            }

            return new OfflineRewardResultDto
            {
                elapsedMs = reward.ElapsedMs,
                cappedElapsedMs = reward.CappedElapsedMs,
                offlineMinutes = reward.OfflineMinutes,
                rewardGold = reward.RewardGold,
                rewardExp = reward.RewardExp,
                goldPerMinute = reward.GoldPerMinute,
                expPerMinute = reward.ExpPerMinute,
                baseStageId = reward.BaseStageId,
                baseStageName = reward.BaseStageName,
                baseStageNumber = reward.BaseStageNumber,
                cappedByMaxTime = reward.CappedByMaxTime,
                calculatedAtMs = reward.CalculatedAtMs
            };
        }

        public static OfflineRewardResult ToDomain(OfflineRewardResultDto dto)
        {
            if (dto == null)
            {
                return null;
            }

            return new OfflineRewardResult
            {
                ElapsedMs = dto.elapsedMs,
                CappedElapsedMs = dto.cappedElapsedMs,
                OfflineMinutes = dto.offlineMinutes,
                RewardGold = dto.rewardGold,
                RewardExp = dto.rewardExp,
                GoldPerMinute = dto.goldPerMinute,
                ExpPerMinute = dto.expPerMinute,
                BaseStageId = dto.baseStageId,
                BaseStageName = dto.baseStageName,
                BaseStageNumber = dto.baseStageNumber,
                CappedByMaxTime = dto.cappedByMaxTime,
                CalculatedAtMs = dto.calculatedAtMs
            };
        }

        public static BattleResultSummaryDto ToDto(BattleResultSummary summary)
        {
            if (summary == null)
            {
                return null;
            }

            BattleEventCounts counts = summary.EventCounts ?? new BattleEventCounts();
            return new BattleResultSummaryDto
            {
                mode = summary.Mode,
                startWave = summary.StartWave,
                endWave = summary.EndWave,
                clearedStageIds = Copy(summary.ClearedStageIds),
                frogLevelBefore = summary.FrogLevelBefore,
                frogLevelAfter = summary.FrogLevelAfter,
                goldDelta = summary.GoldDelta,
                expDelta = summary.ExpDelta,
                durationMs = summary.DurationMs,
                eventCounts = new BattleEventCountsDto
                {
                    damage = counts.Damage,
                    heal = counts.Heal,
                    death = counts.Death,
                    stage_clear = counts.StageClear,
                    lotus_memory = counts.LotusMemory
                }
            };
        }

        public static BattleResultSummary ToDomain(BattleResultSummaryDto dto)
        {
            if (dto == null)
            {
                return null;
            }

            return new BattleResultSummary
            {
                Mode = dto.mode,
                StartWave = dto.startWave,
                EndWave = dto.endWave,
                ClearedStageIds = Copy(dto.clearedStageIds),
                FrogLevelBefore = dto.frogLevelBefore,
                FrogLevelAfter = dto.frogLevelAfter,
                GoldDelta = dto.goldDelta,
                ExpDelta = dto.expDelta,
                DurationMs = dto.durationMs,
                EventCounts = new BattleEventCounts
                {
                    Damage = dto.eventCounts != null ? dto.eventCounts.damage : 0,
                    Heal = dto.eventCounts != null ? dto.eventCounts.heal : 0,
                    Death = dto.eventCounts != null ? dto.eventCounts.death : 0,
                    StageClear = dto.eventCounts != null ? dto.eventCounts.stage_clear : 0,
                    LotusMemory = dto.eventCounts != null ? dto.eventCounts.lotus_memory : 0
                }
            };
        }

        public static List<ServerAdjustment> ToDomain(List<ServerAdjustmentDto> dtos)
        {
            List<ServerAdjustment> adjustments = new List<ServerAdjustment>();
            if (dtos == null)
            {
                return adjustments;
            }

            foreach (ServerAdjustmentDto dto in dtos)
            {
                adjustments.Add(new ServerAdjustment
                {
                    Field = dto.field,
                    ClientValue = dto.clientValue,
                    ServerValue = dto.serverValue,
                    Reason = dto.reason
                });
            }

            return adjustments;
        }

        private static List<StringIntEntryDto> ToEntries(Dictionary<string, int> dictionary)
        {
            List<StringIntEntryDto> entries = new List<StringIntEntryDto>();
            if (dictionary == null)
            {
                return entries;
            }

            foreach (KeyValuePair<string, int> pair in dictionary)
            {
                entries.Add(new StringIntEntryDto
                {
                    key = pair.Key,
                    value = pair.Value
                });
            }

            return entries;
        }

        private static Dictionary<string, int> ToDictionary(List<StringIntEntryDto> entries)
        {
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            if (entries == null)
            {
                return dictionary;
            }

            foreach (StringIntEntryDto entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.key))
                {
                    dictionary[entry.key] = entry.value;
                }
            }

            return dictionary;
        }

        private static List<StringStringEntryDto> ToStringEntries(Dictionary<string, string> dictionary)
        {
            List<StringStringEntryDto> entries = new List<StringStringEntryDto>();
            if (dictionary == null)
            {
                return entries;
            }

            foreach (KeyValuePair<string, string> pair in dictionary)
            {
                entries.Add(new StringStringEntryDto
                {
                    key = pair.Key,
                    value = pair.Value
                });
            }

            return entries;
        }

        private static Dictionary<string, string> ToStringDictionary(List<StringStringEntryDto> entries)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (entries == null)
            {
                return dictionary;
            }

            foreach (StringStringEntryDto entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.key))
                {
                    dictionary[entry.key] = entry.value;
                }
            }

            return dictionary;
        }

        private static List<string> Copy(List<string> values)
        {
            return values == null ? new List<string>() : new List<string>(values);
        }
    }
}
