using System;
using System.Collections.Generic;
using ProgMan.Api;
using ProgMan.Core;
using ProgMan.Data;
using ProgMan.Save;
using ProgMan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ProgMan.Battle
{
    public sealed class BattleController : MonoBehaviour
    {
        [Header("Actors")]
        public ActorView frogView;
        public ActorView monsterView;

        [Header("HUD")]
        public HpBar frogHpBar;
        public HpBar monsterHpBar;
        public Text waveLabel;
        public Text stageLabel;
        public Text logLabel;

        [Header("Feedback")]
        public DamageText damageTextPrefab;
        public RectTransform damageTextRoot;
        public Camera worldCamera;

        [Header("Battle")]
        public int startingWave = 1;
        public bool autoStart = true;
        public float frogAttackSeconds = 1.15f;
        public float monsterAttackSeconds = 1.45f;
        public float spawnDelaySeconds = 0.65f;
        public float retryDelaySeconds = 2.0f;
        public float skillOpeningDelaySeconds = 0.8f;

        [Header("Server")]
        public ProgManServerSyncService serverSync;
        public bool submitBattleResults;

        private FrogCharacter frog;
        private BattleActor frogActor;
        private BattleActor monsterActor;
        private MonsterDefinition currentMonster;
        private StageDefinition currentStage;
        private int wave;
        private float frogAttackTimer;
        private float frogSkillTimer;
        private float monsterAttackTimer;
        private float spawnTimer;
        private float retryTimer;
        private float frogGuardTimer;
        private double frogGuardDamageReduction;
        private bool monsterDefeated;
        private bool frogDefeated;
        private ProgManSaveData battleStartSave;
        private int battleStartWave;
        private int battleStartFrogLevel;
        private int battleGoldDelta;
        private int battleExpDelta;
        private int battleDamageEvents;
        private int battleHealEvents;
        private int battleDeathEvents;
        private int battleStageClearEvents;
        private int battleLotusMemoryEvents;
        private long battleStartedAtMs;
        private EquipmentSaveData battleEquipment;
        private int battleEquipmentDrops;

        private void Start()
        {
            if (worldCamera == null)
            {
                worldCamera = Camera.main;
            }

            if (autoStart)
            {
                StartBattle(startingWave);
            }
        }

        private void Update()
        {
            if (frogActor == null || monsterActor == null)
            {
                return;
            }

            UpdateTimedSkillEffects();

            if (frogDefeated)
            {
                retryTimer -= Time.deltaTime;
                if (retryTimer <= 0f)
                {
                    int retryWave = StageService.GetStageStartWave(GameCatalog.Stages, wave);
                    StartBattle(retryWave);
                }

                return;
            }

            if (monsterDefeated)
            {
                spawnTimer -= Time.deltaTime;
                if (spawnTimer <= 0f)
                {
                    wave += 1;
                    SpawnMonsterForCurrentWave();
                }

                return;
            }

            frogAttackTimer -= Time.deltaTime;
            frogSkillTimer -= Time.deltaTime;
            monsterAttackTimer -= Time.deltaTime;

            if (frogSkillTimer <= 0f && TryPerformFrogSkill())
            {
                frogAttackTimer = Mathf.Max(frogAttackTimer, 0.35f);
                return;
            }

            if (frogAttackTimer <= 0f)
            {
                frogAttackTimer = frogAttackSeconds;
                PerformAttack(frogActor, monsterActor, frogView, monsterView, true);
            }

            if (!monsterDefeated && monsterAttackTimer <= 0f)
            {
                monsterAttackTimer = Mathf.Max(0.2f, monsterActor.AttackCooldownMs / 1000f);
                PerformAttack(monsterActor, frogActor, monsterView, frogView, false);
            }
        }

        public void StartBattle(int startWave)
        {
            ProgManSaveData sourceSave = GetCurrentBattleSave();
            bool hasSourceSave = sourceSave != null &&
                sourceSave.Frog != null &&
                sourceSave.LotusHeart != null &&
                sourceSave.Progress != null;
            wave = Mathf.Max(1, hasSourceSave ? sourceSave.Progress.Wave : startWave);
            frog = hasSourceSave
                ? SaveFactory.CreateFrogFromSaveData(sourceSave.Frog, sourceSave.LotusHeart)
                : FrogService.CreateInitialFrogCharacter(GameModes.Normal);
            StartBattleResultWindow(wave, frog, hasSourceSave ? sourceSave : null);
            currentStage = StageService.GetStageForWave(GameCatalog.Stages, wave);
            ResolvedFrogStats stats = FrogService.ResolveFrogStats(
                frog,
                GameCatalog.FrogEvolutions,
                currentStage,
                GetCompanionBonuses(),
                GetEquipmentBonuses());

            frogActor = new BattleActor
            {
                Id = frog.Id,
                Name = stats.Name,
                Team = "ally",
                Role = "hero",
                Element = stats.Element,
                Hp = stats.MaxHp,
                MaxHp = stats.MaxHp,
                Attack = stats.Attack,
                Defense = stats.Defense,
                SkillDamageMultiplier = stats.SkillDamageMultiplier,
                DamageReduction = stats.DamageReduction,
                AttackCooldownMs = Mathf.RoundToInt(frogAttackSeconds * 1000f),
                SkillCooldownMs = 3200,
                State = "idle",
                Direction = "right",
                SkillIds = stats.SkillIds
            };
            frogActor.SkillCooldownMs = SkillService.GetCooldownMs(
                SkillService.SelectSkill(frogActor, GameCatalog.Skills),
                frogActor.SkillCooldownMs);

            if (frogView != null)
            {
                frogView.Configure(frogActor, new Color(0.44f, 0.84f, 0.56f), true);
            }

            frogAttackTimer = 0.35f;
            frogSkillTimer = Mathf.Max(0.1f, skillOpeningDelaySeconds);
            frogGuardTimer = 0f;
            frogGuardDamageReduction = 0d;
            monsterAttackTimer = monsterAttackSeconds;
            frogDefeated = false;
            monsterDefeated = false;
            SpawnMonsterForCurrentWave();
            Log("Battle started.");
        }

        private ProgManSaveData GetCurrentBattleSave()
        {
            return serverSync != null ? serverSync.CurrentSave : null;
        }

        private AggregatedCompanionBonuses GetCompanionBonuses()
        {
            ProgManSaveData source = GetCurrentBattleSave();
            return source != null && source.Companions != null
                ? CompanionService.CalculateCompanionBonuses(source.Companions, GameCatalog.Companions)
                : CompanionService.EmptyBonuses();
        }

        private AggregatedEquipmentBonuses GetEquipmentBonuses()
        {
            ProgManSaveData source = GetCurrentBattleSave();
            return source != null && source.Equipment != null
                ? EquipmentService.CalculateEquipmentBonuses(source.Equipment, GameCatalog.Equipment)
                : EquipmentService.EmptyBonuses();
        }

        private void SpawnMonsterForCurrentWave()
        {
            currentStage = StageService.GetStageForWave(GameCatalog.Stages, wave);
            RefreshFrogActorStatsPreservingHp();
            currentMonster = MonsterService.CreateMonsterForWave(
                wave,
                currentStage,
                GameCatalog.Monsters,
                GameCatalog.Bosses);
            monsterActor = new BattleActor
            {
                Id = currentMonster.Id,
                Name = currentMonster.Name,
                Team = "enemy",
                Role = "monster",
                Element = currentMonster.Element,
                Hp = currentMonster.Hp,
                MaxHp = currentMonster.Hp,
                Attack = currentMonster.Attack,
                Defense = currentMonster.Defense,
                MoveSpeed = currentMonster.MoveSpeed,
                AttackRange = currentMonster.AttackRange,
                AttackCooldownMs = currentMonster.AttackCooldownMs > 0
                    ? currentMonster.AttackCooldownMs
                    : 1600,
                State = "idle",
                Direction = "left",
                IsBoss = currentMonster.IsBoss,
                BossId = currentMonster.BossId,
                Description = currentMonster.Description,
                RecommendedEvolutionId = currentMonster.RecommendedEvolutionId
            };

            if (monsterView != null)
            {
                Color tint = currentMonster.IsBoss
                    ? new Color(0.9f, 0.42f, 0.31f)
                    : new Color(0.86f, 0.68f, 0.36f);
                monsterView.Configure(monsterActor, tint, false);
            }

            monsterDefeated = false;
            monsterAttackTimer = Mathf.Max(0.2f, monsterActor.AttackCooldownMs / 1000f);
            UpdateHud();
            Log("Wave " + wave + " spawned.");
        }

        private void PerformAttack(
            BattleActor attacker,
            BattleActor defender,
            ActorView attackerView,
            ActorView defenderView,
            bool attackerFacesRight)
        {
            if (attacker == null || defender == null || defender.Hp <= 0)
            {
                return;
            }

            int damage = DamageFormula.CalculateBasicAttackDamage(
                attacker,
                defender,
                ElementService.GetAdvantageMultiplier(attacker.Element, defender.Element),
                GetActiveDamageReduction(defender));
            ApplyDamage(
                attacker,
                defender,
                attackerView,
                defenderView,
                attackerFacesRight,
                damage);
        }

        private bool TryPerformFrogSkill()
        {
            if (frogActor == null || monsterActor == null || monsterActor.Hp <= 0)
            {
                return false;
            }

            SkillDefinition skill = SkillService.SelectSkill(frogActor, GameCatalog.Skills);
            if (skill == null)
            {
                frogSkillTimer = 1f;
                return false;
            }

            SkillUseResult result = SkillService.ResolveSkillUse(
                frogActor,
                monsterActor,
                skill,
                0d,
                ElementService.GetAdvantageMultiplier(frogActor.Element, monsterActor.Element));
            frogSkillTimer = SkillService.GetCooldownMs(skill, frogActor.SkillCooldownMs) / 1000f;
            if (!result.Applied)
            {
                return false;
            }

            ApplyDamage(
                frogActor,
                monsterActor,
                frogView,
                monsterView,
                true,
                result.Damage);

            if (result.SelfHeal > 0 && frogActor != null && frogActor.Hp > 0)
            {
                int beforeHeal = frogActor.Hp;
                frogActor.Hp = Mathf.Min(frogActor.MaxHp, frogActor.Hp + result.SelfHeal);
                int appliedHeal = frogActor.Hp - beforeHeal;
                if (appliedHeal > 0)
                {
                    battleHealEvents += 1;
                    if (frogView != null)
                    {
                        SpawnDamageText(frogView.DamageAnchor, appliedHeal, true);
                    }
                }
            }

            if (result.GuardDurationMs > 0 && result.GuardDamageReduction > 0d)
            {
                frogGuardTimer = result.GuardDurationMs / 1000f;
                frogGuardDamageReduction = result.GuardDamageReduction;
            }

            Log(skill.Name + " used: -" + result.Damage +
                (result.SelfHeal > 0 ? ", heal +" + result.SelfHeal : "") +
                (result.GuardDurationMs > 0 ? ", guard" : ""));
            UpdateHud();
            return true;
        }

        private void ApplyDamage(
            BattleActor attacker,
            BattleActor defender,
            ActorView attackerView,
            ActorView defenderView,
            bool attackerFacesRight,
            int damage)
        {
            defender.Hp = Mathf.Max(0, defender.Hp - damage);
            if (damage > 0)
            {
                battleDamageEvents += 1;
            }

            if (attackerView != null)
            {
                attackerView.PlayAttack(attackerFacesRight);
            }

            if (defenderView != null)
            {
                if (defender.Hp <= 0)
                {
                    defenderView.PlayDead(!attackerFacesRight);
                }
                else
                {
                    defenderView.PlayHit(!attackerFacesRight);
                }

                SpawnDamageText(defenderView.DamageAnchor, damage, false);
            }

            if (defender.Hp <= 0)
            {
                HandleDefeat(defender);
            }

            UpdateHud();
        }

        private void UpdateTimedSkillEffects()
        {
            if (frogGuardTimer <= 0f)
            {
                frogGuardDamageReduction = 0d;
                return;
            }

            frogGuardTimer -= Time.deltaTime;
            if (frogGuardTimer <= 0f)
            {
                frogGuardTimer = 0f;
                frogGuardDamageReduction = 0d;
            }
        }

        private double GetActiveDamageReduction(BattleActor defender)
        {
            double reduction = defender != null ? defender.DamageReduction : 0d;
            if (defender == frogActor && frogGuardTimer > 0f)
            {
                reduction += frogGuardDamageReduction;
            }

            return Numeric.Clamp(reduction, 0d, 0.85d);
        }

        private void HandleDefeat(BattleActor defender)
        {
            if (defender.Team == "enemy")
            {
                monsterDefeated = true;
                spawnTimer = spawnDelaySeconds;
                FrogExpResult expResult = FrogService.AddExperienceToFrog(frog, currentMonster.ExpReward);
                frog = expResult.Frog;
                battleExpDelta += currentMonster.ExpReward;
                TryRollEquipmentDrop();
                RefreshFrogActorStatsPreservingHp();

                StageProgress progress = StageService.GetStageProgressForWave(GameCatalog.Stages, wave);
                if (wave == progress.StageEndWave)
                {
                    LotusHeartClearResult memory = LotusHeartService.RecordStageClearMemory(frog, progress.Stage);
                    frog = memory.Frog;
                    StageClearReward reward = StageService.CalculateStageClearReward(
                        progress.Stage,
                        memory.IsFirstClear,
                        GameCatalog.Bosses);
                    FrogExpResult stageExpResult = FrogService.AddExperienceToFrog(frog, reward.RewardExp);
                    frog = stageExpResult.Frog;
                    battleGoldDelta += reward.RewardGold;
                    battleExpDelta += reward.RewardExp;
                    battleStageClearEvents += 1;
                    if (memory.MemoryGain > 0)
                    {
                        battleLotusMemoryEvents += 1;
                    }

                    RefreshFrogActorStatsPreservingHp();
                    Log("Stage clear: +" + reward.RewardExp + " EXP, +" + reward.RewardGold + " gold." +
                        (battleEquipmentDrops > 0 ? " Drops x" + battleEquipmentDrops + "." : ""));
                    SubmitBattleResult(progress);
                }
                else
                {
                    Log("Monster defeated: +" + currentMonster.ExpReward + " EXP.");
                }
            }
            else
            {
                frogDefeated = true;
                retryTimer = retryDelaySeconds;
                battleDeathEvents += 1;
                LotusHeartDefeatResult memory = LotusHeartService.RecordLotusHeartDefeat(frog, currentStage);
                frog = memory.Frog;
                Log("Defeated. Retrying from stage start...");
            }
        }

        private void RefreshFrogActorStatsPreservingHp()
        {
            if (frogActor == null || frog == null)
            {
                return;
            }

            ResolvedFrogStats stats = FrogService.ResolveFrogStats(
                frog,
                GameCatalog.FrogEvolutions,
                currentStage,
                GetCompanionBonuses(),
                GetEquipmentBonuses());
            float hpRatio = frogActor.MaxHp > 0
                ? Mathf.Clamp01((float)frogActor.Hp / frogActor.MaxHp)
                : 1f;

            frogActor.Name = stats.Name;
            frogActor.MaxHp = stats.MaxHp;
            frogActor.Hp = Mathf.Max(1, Mathf.RoundToInt(stats.MaxHp * hpRatio));
            frogActor.Attack = stats.Attack;
            frogActor.Defense = stats.Defense;
            frogActor.SkillDamageMultiplier = stats.SkillDamageMultiplier;
            frogActor.DamageReduction = stats.DamageReduction;
            frogActor.SkillIds = stats.SkillIds;
            frogActor.SkillCooldownMs = SkillService.GetCooldownMs(
                SkillService.SelectSkill(frogActor, GameCatalog.Skills),
                frogActor.SkillCooldownMs);
        }

        private void SpawnDamageText(Transform anchor, int amount, bool isHeal)
        {
            if (damageTextPrefab == null || damageTextRoot == null || anchor == null)
            {
                return;
            }

            DamageText instance = Instantiate(damageTextPrefab, damageTextRoot);
            RectTransform instanceRect = instance.GetComponent<RectTransform>();
            Vector3 screenPoint = worldCamera != null
                ? worldCamera.WorldToScreenPoint(anchor.position)
                : anchor.position;
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                damageTextRoot,
                screenPoint,
                null,
                out localPoint);
            instanceRect.anchoredPosition = localPoint;
            instance.Show(amount, isHeal ? Color.green : new Color(1f, 0.86f, 0.36f), isHeal);
        }

        private void UpdateHud()
        {
            if (frogHpBar != null && frogActor != null)
            {
                frogHpBar.SetValue(frogActor.Name, frogActor.Hp, frogActor.MaxHp);
            }

            if (monsterHpBar != null && monsterActor != null)
            {
                monsterHpBar.SetValue(monsterActor.Name, monsterActor.Hp, monsterActor.MaxHp);
            }

            if (waveLabel != null)
            {
                waveLabel.text = "Wave " + wave;
            }

            if (stageLabel != null && currentStage != null)
            {
                bool bonusActive = StageService.IsStageBonusActive(frog, currentStage);
                stageLabel.text = currentStage.Name + " / recommended " +
                    currentStage.RecommendedEvolutionId +
                    (bonusActive ? " / bonus active" : "") +
                    (frogGuardTimer > 0f ? " / guard " + frogGuardTimer.ToString("0.0") + "s" : "");
            }
        }

        private void Log(string message)
        {
            if (logLabel != null)
            {
                logLabel.text = message;
            }
        }

        private void StartBattleResultWindow(int startWave, FrogCharacter startFrog, ProgManSaveData startSave)
        {
            battleStartedAtMs = NowMs();
            battleStartWave = Mathf.Max(1, startWave);
            battleStartFrogLevel = startFrog != null ? startFrog.Level : 1;
            battleGoldDelta = 0;
            battleExpDelta = 0;
            battleDamageEvents = 0;
            battleHealEvents = 0;
            battleDeathEvents = 0;
            battleStageClearEvents = 0;
            battleLotusMemoryEvents = 0;
            battleStartSave = startSave ?? SaveFactory.CreateSaveData(
                GameModes.Normal,
                startFrog,
                battleStartWave,
                new SaveCreateOptions
                {
                    CreatedAtMs = battleStartedAtMs,
                    UpdatedAtMs = battleStartedAtMs,
                    SavedAtMs = battleStartedAtMs
                });
            battleEquipment = EquipmentService.SanitizeEquipmentSaveData(
                battleStartSave.Equipment,
                GameCatalog.Equipment);
            battleEquipmentDrops = 0;
        }

        private void TryRollEquipmentDrop()
        {
            if (battleEquipment == null || currentMonster == null)
            {
                return;
            }

            EquipmentDropResult drop = EquipmentDropService.RollDrop(
                battleEquipment,
                currentMonster.IsBoss,
                UnityEngine.Random.value,
                UnityEngine.Random.value,
                GameCatalog.Equipment);

            if (drop.Dropped)
            {
                battleEquipment = drop.State;
                battleEquipmentDrops += 1;
                Log("Equipment drop: " + drop.Equipment.Name + (drop.Equipped ? " (equipped)" : "") + ".");
                CheckpointBattleEquipment();
            }
        }

        // Persist dropped gear immediately so a mid-stage defeat or app kill does
        // not lose it. SaveAsync advances the server revision, and the later
        // stage-clear submit reads that same revision, so they do not conflict.
        private async void CheckpointBattleEquipment()
        {
            if (!submitBattleResults || serverSync == null || battleStartSave == null || battleEquipment == null)
            {
                return;
            }

            long nowMs = NowMs();
            ProgManSaveData checkpoint = SaveFactory.CreateSaveData(
                battleStartSave.Mode,
                frog,
                wave,
                new SaveCreateOptions
                {
                    CreatedAtMs = battleStartSave.CreatedAtMs,
                    UpdatedAtMs = nowMs,
                    SavedAtMs = nowMs,
                    Gold = battleStartSave.Currencies.Gold + battleGoldDelta,
                    OfflineReward = battleStartSave.OfflineReward,
                    StageClearCounts = battleStartSave.Progress.StageClearCounts,
                    Companions = battleStartSave.Companions,
                    Equipment = battleEquipment,
                    Tutorial = battleStartSave.Tutorial
                });

            ApiResult<SaveWriteResult> result = await serverSync.SaveAsync(checkpoint, "battle_drop_checkpoint");
            if (result.Ok)
            {
                Log("Drops secured (checkpoint saved).");
            }
        }

        private async void SubmitBattleResult(StageProgress progress)
        {
            if (!submitBattleResults || serverSync == null || battleStartSave == null)
            {
                return;
            }

            long nowMs = NowMs();
            ProgManSaveData afterSave = SaveFactory.CreateSaveData(
                GameModes.Normal,
                frog,
                wave + 1,
                new SaveCreateOptions
                {
                    CreatedAtMs = battleStartSave.CreatedAtMs,
                    UpdatedAtMs = nowMs,
                    SavedAtMs = nowMs,
                    Gold = battleGoldDelta,
                    OfflineReward = battleStartSave.OfflineReward,
                    StageClearCounts = battleStartSave.Progress.StageClearCounts,
                    Companions = battleStartSave.Companions,
                    Equipment = battleEquipment ?? battleStartSave.Equipment,
                    Tutorial = battleStartSave.Tutorial
                });
            BattleResultSummary summary = new BattleResultSummary
            {
                Mode = GameModes.Normal,
                StartWave = battleStartWave,
                EndWave = wave,
                ClearedStageIds = new List<string> { progress.Stage.Id },
                FrogLevelBefore = battleStartFrogLevel,
                FrogLevelAfter = frog.Level,
                GoldDelta = battleGoldDelta,
                ExpDelta = battleExpDelta,
                DurationMs = Math.Max(0L, nowMs - battleStartedAtMs),
                EventCounts = new BattleEventCounts
                {
                    Damage = battleDamageEvents,
                    Heal = battleHealEvents,
                    Death = battleDeathEvents,
                    StageClear = battleStageClearEvents,
                    LotusMemory = battleLotusMemoryEvents
                }
            };

            Log("Submitting battle result...");
            ApiResult<BattleResultResponse> result = await serverSync.SubmitBattleResultAsync(
                battleStartSave,
                afterSave,
                summary);

            if (result.Ok)
            {
                Log(result.Value.Accepted ? "Battle result synced." : "Battle result adjusted by server.");
                StartBattleResultWindow(wave + 1, frog, result.Value.Save);
            }
            else
            {
                Log("Battle result sync failed: " + FormatApiError(result.Error));
            }
        }

        private static string FormatApiError(ApiError error)
        {
            if (error == null)
            {
                return "unknown API error";
            }

            return string.IsNullOrEmpty(error.Code)
                ? error.Message
                : error.Code + ": " + error.Message;
        }

        private static long NowMs()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }
}
