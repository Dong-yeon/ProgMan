using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ProgMan.Api;
using ProgMan.Core;
using ProgMan.Data;
using ProgMan.Save;
using UnityEngine;
using UnityEngine.UI;

namespace ProgMan.UI
{
    public enum MobileMainTab
    {
        Growth,
        Evolution,
        Stage,
        Equipment
    }

    public enum MobileRewardPopupAction
    {
        Close,
        ClaimStageReward
    }

    public sealed class MobileMainController : MonoBehaviour
    {
        [Header("Tabs")]
        public Button growthTabButton;
        public Button evolutionTabButton;
        public Button stageTabButton;
        public Button equipmentTabButton;
        public Text growthTabLabel;
        public Text evolutionTabLabel;
        public Text stageTabLabel;
        public Text equipmentTabLabel;
        public GameObject growthPanel;
        public GameObject evolutionPanel;
        public GameObject stagePanel;
        public GameObject equipmentPanel;

        [Header("Summary")]
        public Text titleLabel;
        public Text statusLabel;
        public Text goldLabel;

        [Header("Server")]
        public ProgManServerSyncService serverSync;
        public bool useServerSync;
        public Text syncStatusLabel;

        [Header("Growth")]
        public Text growthStatsLabel;
        public Text growthMemoryLabel;
        public Button trainButton;

        [Header("Evolution")]
        public Text evolutionBodyLabel;
        public Button rainEvolutionButton;
        public Button fireEvolutionButton;
        public Button woodEvolutionButton;

        [Header("Stage")]
        public Text stageBodyLabel;
        public Button rewardPopupButton;
        public Button offlineRewardPopupButton;

        [Header("Equipment")]
        public Text equipmentBodyLabel;
        public Button slotSelectButton;
        public Text slotSelectLabel;
        public Button buyButton;
        public Button swapButton;
        public Button enhanceButton;
        public Button sellButton;

        [Header("Popups")]
        public MobilePopupView rewardPopup;
        public MobilePopupView offlineRewardPopup;

        private ProgManSaveData save;
        private FrogCharacter frog;
        private int currentWave;
        private int gold;
        private long nowMs;
        private MobileMainTab selectedTab;
        private string selectedEquipmentSlot = EquipmentSlots.Weapon;
        private MobileRewardPopupAction rewardPopupAction = MobileRewardPopupAction.Close;
        private OfflineRewardResult pendingOfflineReward;
        private bool stageRewardClaimInFlight;
        private bool offlineRewardClaimInFlight;

        private readonly Color activeTabColor = new Color(0.32f, 0.62f, 0.48f, 1f);
        private readonly Color inactiveTabColor = new Color(0.12f, 0.16f, 0.18f, 1f);

        private void Awake()
        {
            nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            save = SaveFactory.CreateDefaultSaveData(GameModes.Normal, nowMs);
            save.OfflineReward.LastOfflineRewardAtMs = nowMs - 96L * 60L * 1000L;
            frog = SaveFactory.CreateFrogFromSaveData(save.Frog, save.LotusHeart);
            currentWave = save.Progress.Wave;
            gold = save.Currencies.Gold;
        }

        private async void Start()
        {
            BindButtons();
            SelectTab(MobileMainTab.Growth);
            RefreshAll();

            if (rewardPopup != null)
            {
                rewardPopup.Hide();
            }

            if (offlineRewardPopup != null)
            {
                offlineRewardPopup.Hide();
            }

            SetSyncStatus(IsServerSyncEnabled() ? "Connecting..." : "Local mode");
            await InitializeServerSyncAsync();
        }

        public void SelectGrowthTab()
        {
            SelectTab(MobileMainTab.Growth);
        }

        public void SelectEvolutionTab()
        {
            SelectTab(MobileMainTab.Evolution);
        }

        public void SelectStageTab()
        {
            SelectTab(MobileMainTab.Stage);
        }

        public void SelectEquipmentTab()
        {
            SelectTab(MobileMainTab.Equipment);
        }

        public void CycleEquipmentSlot()
        {
            int index = Array.IndexOf(EquipmentSlots.All, selectedEquipmentSlot);
            int next = (index + 1) % EquipmentSlots.All.Length;
            selectedEquipmentSlot = EquipmentSlots.All[next];
            RefreshEquipmentTab();
        }

        public void BuySelectedSlot()
        {
            BuyEquipmentForSlot(selectedEquipmentSlot);
        }

        public void SwapSelectedSlot()
        {
            string slot = selectedEquipmentSlot;
            EquipmentSaveData equipment = save.Equipment ?? EquipmentService.CreateDefaultEquipmentSaveData();
            List<EquipmentDefinition> owned = EquipmentService.GetOwnedInSlot(equipment, slot, GameCatalog.Equipment);
            if (owned.Count == 0)
            {
                ShowRewardPopup("Gear", "No " + slot + " gear owned yet.", "OK", MobileRewardPopupAction.Close);
                return;
            }

            // Cycle through owned items in the slot, then an unequipped state.
            string currentId = EquipmentService.GetEquippedId(equipment, slot, GameCatalog.Equipment);
            int currentIndex = currentId == null
                ? owned.Count
                : owned.FindIndex(definition => definition.Id == currentId);
            int nextIndex = (currentIndex + 1) % (owned.Count + 1);

            EquipmentEquipResult result = nextIndex == owned.Count
                ? EquipmentService.Unequip(equipment, slot, GameCatalog.Equipment)
                : EquipmentService.Equip(equipment, owned[nextIndex].Id, GameCatalog.Equipment);

            save.Equipment = result.State;
            PersistRuntimeState();
            RefreshAll();
            SyncCurrentSave("manual_save");
        }

        public void SellSelectedSlot()
        {
            string slot = selectedEquipmentSlot;
            EquipmentSaveData equipment = save.Equipment ?? EquipmentService.CreateDefaultEquipmentSaveData();
            string currentId = EquipmentService.GetEquippedId(equipment, slot, GameCatalog.Equipment);
            if (currentId == null)
            {
                ShowRewardPopup("Sell", "Equip " + slot + " gear to sell it.", "OK", MobileRewardPopupAction.Close);
                return;
            }

            EquipmentSellResult result = EquipmentService.Sell(equipment, gold, currentId, GameCatalog.Equipment);
            if (!result.Ok)
            {
                ShowRewardPopup("Sell", "Sell failed.", "OK", MobileRewardPopupAction.Close);
                return;
            }

            gold = result.RemainingGold;
            save.Equipment = result.State;
            PersistRuntimeState();
            RefreshAll();
            ShowRewardPopup(
                "Sell",
                "Sold " + result.Equipment.Name + ".\nGold +" + result.RefundGold + " (now " + gold + ")",
                "OK",
                MobileRewardPopupAction.Close);
            SyncCurrentSave("manual_save");
        }

        public void EnhanceSelectedSlot()
        {
            string slot = selectedEquipmentSlot;
            EquipmentSaveData equipment = save.Equipment ?? EquipmentService.CreateDefaultEquipmentSaveData();
            string currentId = EquipmentService.GetEquippedId(equipment, slot, GameCatalog.Equipment);
            if (currentId == null)
            {
                ShowRewardPopup("Enhance", "Equip " + slot + " gear first.", "OK", MobileRewardPopupAction.Close);
                return;
            }

            EquipmentEnhanceResult result = EquipmentService.Enhance(equipment, gold, currentId, GameCatalog.Equipment);
            if (!result.Ok)
            {
                ShowRewardPopup("Enhance", DescribeEnhanceFailure(result.Reason, currentId), "OK", MobileRewardPopupAction.Close);
                return;
            }

            gold = result.RemainingGold;
            save.Equipment = result.State;
            PersistRuntimeState();
            RefreshAll();
            ShowRewardPopup(
                "Enhance",
                result.Equipment.Name + " enhanced to +" + result.NewLevel + ".\nGold " + gold,
                "OK",
                MobileRewardPopupAction.Close);
            SyncCurrentSave("manual_save");
        }

        public void GainTrainingExp()
        {
            FrogExpResult result = FrogService.AddExperienceToFrog(frog, FrogService.GetExpToNextLevel(frog.Level));
            frog = result.Frog;
            PersistRuntimeState();
            RefreshAll();
            ShowRewardPopup("Growth Reward", "Training complete.\nLevel " + frog.Level + " reached.", "OK", MobileRewardPopupAction.Close);
            SyncCurrentSave("manual_save");
        }

        public void TryEvolveRain()
        {
            TryEvolve(FrogEvolutionIds.RainFrog);
        }

        public void TryEvolveFire()
        {
            TryEvolve(FrogEvolutionIds.FireFrog);
        }

        public void TryEvolveWood()
        {
            TryEvolve(FrogEvolutionIds.WoodFrog);
        }

        public void ShowStageRewardPopup()
        {
            StageDefinition stage = StageService.GetStageForWave(GameCatalog.Stages, currentWave);
            bool firstClear = !save.Progress.ClearedStageIds.Contains(stage.Id);
            StageClearReward reward = StageService.CalculateStageClearReward(
                stage,
                firstClear,
                GameCatalog.Bosses);
            string body =
                stage.Name + "\n" +
                "Gold +" + reward.RewardGold + "\n" +
                "EXP +" + reward.RewardExp + "\n" +
                "First clear: " + (firstClear ? "yes" : "no");

            ShowRewardPopup("Stage Reward", body, "Claim", MobileRewardPopupAction.ClaimStageReward);
        }

        public async void ClaimStageReward()
        {
            if (stageRewardClaimInFlight)
            {
                return;
            }

            stageRewardClaimInFlight = true;
            SetButtonInteractable(rewardPopup != null ? rewardPopup.primaryButton : null, false);
            StageDefinition stage = StageService.GetStageForWave(GameCatalog.Stages, currentWave);

            try
            {
                if (IsServerSyncEnabled())
                {
                    SetSyncStatus("Claiming stage reward...");
                    ApiResult<RewardClaimResult> serverResult = await serverSync.ClaimRewardAsync(save, stage.Id);
                    if (serverResult.Ok)
                    {
                        ApplySave(serverResult.Value.Save);
                        pendingOfflineReward = null;
                        RefreshAll();
                        ShowRewardPopup(
                            "Stage Reward",
                            "Claimed from server.\nGold +" + serverResult.Value.RewardGold +
                            "\nEXP +" + serverResult.Value.RewardExp,
                            "OK",
                            MobileRewardPopupAction.Close);
                        SetSyncStatus("Reward claimed. Revision " + serverSync.CurrentRevision);
                    }
                    else
                    {
                        ShowRewardPopup(
                            "Stage Reward",
                            FormatApiError(serverResult.Error),
                            "OK",
                            MobileRewardPopupAction.Close);
                    }

                    return;
                }

                bool firstClear = !save.Progress.ClearedStageIds.Contains(stage.Id);
                StageClearReward reward = StageService.CalculateStageClearReward(
                    stage,
                    firstClear,
                    GameCatalog.Bosses);
                LotusHeartClearResult memory = LotusHeartService.RecordStageClearMemory(frog, stage);
                frog = memory.Frog;
                FrogExpResult exp = FrogService.AddExperienceToFrog(frog, reward.RewardExp);
                frog = exp.Frog;
                gold += reward.RewardGold;
                currentWave += Math.Max(1, stage.MonsterCount);
                PersistRuntimeState();
                RefreshAll();

                if (rewardPopup != null)
                {
                    rewardPopup.Hide();
                }
            }
            finally
            {
                stageRewardClaimInFlight = false;
                SetButtonInteractable(rewardPopup != null ? rewardPopup.primaryButton : null, true);
            }
        }

        public async void ShowOfflineRewardPopup()
        {
            if (IsServerSyncEnabled())
            {
                SetSyncStatus("Previewing offline reward...");
                ApiResult<OfflineRewardPreviewResult> serverResult = await serverSync.PreviewOfflineRewardAsync(save);
                if (serverResult.Ok)
                {
                    pendingOfflineReward = serverResult.Value.Reward;
                    SetSyncStatus("Offline reward preview ready.");
                }
                else
                {
                    ShowOfflinePopup(
                        "Offline Reward",
                        "Preview failed.\n" + FormatApiError(serverResult.Error),
                        "OK");
                    return;
                }
            }
            else
            {
                RefreshOfflineReward();
            }

            if (pendingOfflineReward == null)
            {
                ShowOfflinePopup("Offline Reward", "No offline reward is available yet.", "OK");
                return;
            }

            string body =
                pendingOfflineReward.OfflineMinutes + " minutes\n" +
                "Base: " + pendingOfflineReward.BaseStageName + "\n" +
                "Gold +" + pendingOfflineReward.RewardGold + "\n" +
                "EXP +" + pendingOfflineReward.RewardExp;

            ShowOfflinePopup("Offline Reward", body, "Claim");
        }

        public async void ClaimOfflineReward()
        {
            if (offlineRewardClaimInFlight)
            {
                return;
            }

            offlineRewardClaimInFlight = true;
            SetButtonInteractable(offlineRewardPopup != null ? offlineRewardPopup.primaryButton : null, false);
            try
            {
                if (IsServerSyncEnabled())
                {
                    SetSyncStatus("Claiming offline reward...");
                    ApiResult<OfflineRewardClaimResult> serverResult = await serverSync.ClaimOfflineRewardAsync(save);
                    if (serverResult.Ok)
                    {
                        ApplySave(serverResult.Value.Save);
                        pendingOfflineReward = null;
                        RefreshAll();
                        if (offlineRewardPopup != null)
                        {
                            offlineRewardPopup.Hide();
                        }

                        ShowRewardPopup(
                            "Offline Reward",
                            "Claimed from server.\nGold +" + serverResult.Value.RewardGold +
                            "\nEXP +" + serverResult.Value.RewardExp,
                            "OK",
                            MobileRewardPopupAction.Close);
                        SetSyncStatus("Offline reward claimed. Revision " + serverSync.CurrentRevision);
                    }
                    else
                    {
                        ShowOfflinePopup(
                            "Offline Reward",
                            FormatApiError(serverResult.Error),
                            "OK");
                    }

                    return;
                }

                RefreshOfflineReward();
                if (pendingOfflineReward == null)
                {
                    if (offlineRewardPopup != null)
                    {
                        offlineRewardPopup.Hide();
                    }

                    return;
                }

                FrogExpResult exp = FrogService.AddExperienceToFrog(frog, pendingOfflineReward.RewardExp);
                frog = exp.Frog;
                gold += pendingOfflineReward.RewardGold;
                save.OfflineReward.LastOfflineRewardAtMs = nowMs;
                PersistRuntimeState();
                pendingOfflineReward = null;
                RefreshAll();

                if (offlineRewardPopup != null)
                {
                    offlineRewardPopup.Hide();
                }
            }
            finally
            {
                offlineRewardClaimInFlight = false;
                SetButtonInteractable(offlineRewardPopup != null ? offlineRewardPopup.primaryButton : null, true);
            }
        }

        private void BindButtons()
        {
            Bind(growthTabButton, SelectGrowthTab);
            Bind(evolutionTabButton, SelectEvolutionTab);
            Bind(stageTabButton, SelectStageTab);
            Bind(equipmentTabButton, SelectEquipmentTab);
            Bind(slotSelectButton, CycleEquipmentSlot);
            Bind(buyButton, BuySelectedSlot);
            Bind(swapButton, SwapSelectedSlot);
            Bind(enhanceButton, EnhanceSelectedSlot);
            Bind(sellButton, SellSelectedSlot);
            Bind(trainButton, GainTrainingExp);
            Bind(rainEvolutionButton, TryEvolveRain);
            Bind(fireEvolutionButton, TryEvolveFire);
            Bind(woodEvolutionButton, TryEvolveWood);
            Bind(rewardPopupButton, ShowStageRewardPopup);
            Bind(offlineRewardPopupButton, ShowOfflineRewardPopup);

            if (rewardPopup != null)
            {
                Bind(rewardPopup.primaryButton, HandleRewardPopupPrimary);
                Bind(rewardPopup.closeButton, rewardPopup.Hide);
            }

            if (offlineRewardPopup != null)
            {
                Bind(offlineRewardPopup.primaryButton, ClaimOfflineReward);
                Bind(offlineRewardPopup.closeButton, offlineRewardPopup.Hide);
            }
        }

        private void Bind(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
        }

        private void SelectTab(MobileMainTab tab)
        {
            selectedTab = tab;
            SetPanelActive(growthPanel, tab == MobileMainTab.Growth);
            SetPanelActive(evolutionPanel, tab == MobileMainTab.Evolution);
            SetPanelActive(stagePanel, tab == MobileMainTab.Stage);
            SetPanelActive(equipmentPanel, tab == MobileMainTab.Equipment);
            SetTabVisual(growthTabButton, growthTabLabel, tab == MobileMainTab.Growth);
            SetTabVisual(evolutionTabButton, evolutionTabLabel, tab == MobileMainTab.Evolution);
            SetTabVisual(stageTabButton, stageTabLabel, tab == MobileMainTab.Stage);
            SetTabVisual(equipmentTabButton, equipmentTabLabel, tab == MobileMainTab.Equipment);
        }

        private void SetPanelActive(GameObject panel, bool active)
        {
            if (panel != null)
            {
                panel.SetActive(active);
            }
        }

        private void SetTabVisual(Button button, Text label, bool active)
        {
            if (button != null)
            {
                Image image = button.GetComponent<Image>();
                if (image != null)
                {
                    image.color = active ? activeTabColor : inactiveTabColor;
                }
            }

            if (label != null)
            {
                label.color = active ? Color.white : new Color(0.72f, 0.78f, 0.72f, 1f);
            }
        }

        private void RefreshAll()
        {
            if (!IsServerSyncEnabled())
            {
                RefreshOfflineReward();
            }

            RefreshSummary();
            RefreshGrowthTab();
            RefreshEvolutionTab();
            RefreshStageTab();
            RefreshEquipmentTab();
            SelectTab(selectedTab);
        }

        private void RefreshSummary()
        {
            StageDefinition stage = StageService.GetStageForWave(GameCatalog.Stages, currentWave);

            if (titleLabel != null)
            {
                titleLabel.text = "ProgMan";
            }

            if (statusLabel != null)
            {
                statusLabel.text = "Lv." + frog.Level + " / " + frog.EvolutionId + " / Wave " + currentWave + " / " + stage.Name;
            }

            if (goldLabel != null)
            {
                goldLabel.text = "Gold " + gold;
            }
        }

        private void RefreshGrowthTab()
        {
            StageDefinition stage = StageService.GetStageForWave(GameCatalog.Stages, currentWave);
            ResolvedFrogStats stats = FrogService.ResolveFrogStats(
                frog,
                GameCatalog.FrogEvolutions,
                stage,
                GetCompanionBonuses(),
                GetEquipmentBonuses());

            if (growthStatsLabel != null)
            {
                growthStatsLabel.text =
                    "Level " + frog.Level + "\n" +
                    "EXP " + frog.Exp + " / " + FrogService.GetExpToNextLevel(frog.Level) + "\n" +
                    "HP " + stats.MaxHp + "\n" +
                    "Attack " + stats.Attack + "\n" +
                    "Defense " + stats.Defense;
            }

            if (growthMemoryLabel != null)
            {
                growthMemoryLabel.text =
                    "Lotus memory\n" +
                    "Base " + frog.LotusHeart.MemoryLevel[FrogEvolutionIds.BaseFrog] + " / " +
                    "Rain " + frog.LotusHeart.MemoryLevel[FrogEvolutionIds.RainFrog] + " / " +
                    "Fire " + frog.LotusHeart.MemoryLevel[FrogEvolutionIds.FireFrog] + " / " +
                    "Wood " + frog.LotusHeart.MemoryLevel[FrogEvolutionIds.WoodFrog];
            }
        }

        private void RefreshEvolutionTab()
        {
            bool canEvolve = FrogService.CanFrogEvolve(frog);
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Current: " + frog.EvolutionId);
            builder.AppendLine("Evolution unlock: Lv.10 base frog");
            builder.AppendLine(canEvolve ? "Choose one path." : "Not available yet.");
            builder.AppendLine();

            foreach (string evolutionId in new[] { FrogEvolutionIds.RainFrog, FrogEvolutionIds.FireFrog, FrogEvolutionIds.WoodFrog })
            {
                FrogEvolutionDefinition evolution = GameCatalog.FrogEvolutions[evolutionId];
                builder.AppendLine(evolution.Name + " / " + evolution.Element);
                builder.AppendLine("HP x" + evolution.HpMultiplier.ToString("0.00") +
                    "  ATK x" + evolution.AttackMultiplier.ToString("0.00") +
                    "  DEF x" + evolution.DefenseMultiplier.ToString("0.00"));
            }

            if (evolutionBodyLabel != null)
            {
                evolutionBodyLabel.text = builder.ToString();
            }

            SetButtonInteractable(rainEvolutionButton, canEvolve);
            SetButtonInteractable(fireEvolutionButton, canEvolve);
            SetButtonInteractable(woodEvolutionButton, canEvolve);
        }

        private void RefreshStageTab()
        {
            StageDefinition stage = StageService.GetStageForWave(GameCatalog.Stages, currentWave);
            StageProgress progress = StageService.GetStageProgressForWave(GameCatalog.Stages, currentWave);
            bool bonusActive = StageService.IsStageBonusActive(frog, stage);
            if (!IsServerSyncEnabled())
            {
                RefreshOfflineReward();
            }

            if (stageBodyLabel != null)
            {
                stageBodyLabel.text =
                    stage.Name + "\n" +
                    "Wave " + currentWave + " / " + progress.StageStartWave + "-" + progress.StageEndWave + "\n" +
                    "Recommended " + stage.RecommendedEvolutionId + "\n" +
                    "Bonus " + stage.BonusType + " x" + stage.BonusValue.ToString("0.##") + "\n" +
                    "Active " + (bonusActive ? "yes" : "no") + "\n" +
                    "Offline " + (pendingOfflineReward != null ? pendingOfflineReward.OfflineMinutes + " min ready" : "none");
            }
        }

        private void RefreshEquipmentTab()
        {
            if (slotSelectLabel != null)
            {
                slotSelectLabel.text = "Slot: " + UppercaseFirst(selectedEquipmentSlot);
            }

            if (equipmentBodyLabel == null)
            {
                return;
            }

            EquipmentSaveData equipment = save.Equipment ?? EquipmentService.CreateDefaultEquipmentSaveData();
            string slot = selectedEquipmentSlot;
            AggregatedEquipmentBonuses bonuses = EquipmentService.CalculateEquipmentBonuses(
                equipment,
                GameCatalog.Equipment);

            string equippedId = EquipmentService.GetEquippedId(equipment, slot, GameCatalog.Equipment);
            EquipmentDefinition equipped = equippedId != null && GameCatalog.Equipment.ContainsKey(equippedId)
                ? GameCatalog.Equipment[equippedId]
                : null;
            int equippedLevel = EquipmentService.GetEnhancementLevel(equipment, equippedId);
            List<EquipmentDefinition> owned = EquipmentService.GetOwnedInSlot(equipment, slot, GameCatalog.Equipment);
            EquipmentDefinition next = EquipmentService.GetNextPurchasableInSlot(equipment, slot, GameCatalog.Equipment);

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Gold " + gold);
            builder.AppendLine(
                "Total ATK +" + bonuses.FlatAttack + "/" + FormatPercent(bonuses.AttackPercent) +
                "  HP +" + bonuses.FlatHp + "/" + FormatPercent(bonuses.HpPercent) +
                "  DEF +" + bonuses.FlatDefense + "/" + FormatPercent(bonuses.DefensePercent));
            builder.AppendLine();
            builder.AppendLine("Equipped: " + (equipped != null
                ? equipped.Name + " +" + equippedLevel
                : "none"));
            builder.AppendLine("Owned (" + owned.Count + "): " + (owned.Count > 0
                ? string.Join(", ", owned.ConvertAll(definition =>
                    definition.Name + "+" + EquipmentService.GetEnhancementLevel(equipment, definition.Id)))
                : "none"));
            builder.AppendLine("Buy next: " + (next != null
                ? next.Name + " (" + next.Price + "g)"
                : "all owned"));

            bool canEnhance = equipped != null && equippedLevel < EquipmentService.MaxEnhancementLevel;
            if (equipped != null)
            {
                builder.AppendLine("Enhance: " + (equippedLevel >= EquipmentService.MaxEnhancementLevel
                    ? "+" + equippedLevel + " (max)"
                    : "+" + equippedLevel + " -> +" + (equippedLevel + 1) +
                      " (" + EquipmentService.GetEnhanceCost(equipped, equippedLevel) + "g)"));
                builder.AppendLine("Sell: +" + EquipmentService.GetSellRefund(equipped, equippedLevel) + "g");
            }

            equipmentBodyLabel.text = builder.ToString();

            SetButtonInteractable(buyButton, next != null);
            SetButtonInteractable(swapButton, owned.Count > 0);
            SetButtonInteractable(enhanceButton, canEnhance);
            SetButtonInteractable(sellButton, equipped != null);
        }

        private static string DescribeEnhanceFailure(string reason, string equipmentId)
        {
            string name = GameCatalog.Equipment.ContainsKey(equipmentId)
                ? GameCatalog.Equipment[equipmentId].Name
                : "Gear";

            if (reason == EquipmentPurchaseReasons.MaxLevel)
            {
                return name + " is already at max enhancement.";
            }

            if (reason == EquipmentPurchaseReasons.NotEnoughGold)
            {
                return "Not enough gold to enhance " + name + ".";
            }

            return "Enhance failed.";
        }

        private void BuyEquipmentForSlot(string slot)
        {
            EquipmentSaveData equipment = save.Equipment ?? EquipmentService.CreateDefaultEquipmentSaveData();
            EquipmentDefinition next = EquipmentService.GetNextPurchasableInSlot(
                equipment,
                slot,
                GameCatalog.Equipment);
            if (next == null)
            {
                ShowRewardPopup("Shop", "All " + slot + " gear already owned.", "OK", MobileRewardPopupAction.Close);
                return;
            }

            EquipmentPurchaseResult result = EquipmentService.Purchase(
                equipment,
                gold,
                next.Id,
                GameCatalog.Equipment);
            if (!result.Ok)
            {
                ShowRewardPopup("Shop", DescribePurchaseFailure(result.Reason, next), "OK", MobileRewardPopupAction.Close);
                return;
            }

            gold = result.RemainingGold;
            save.Equipment = result.State;
            PersistRuntimeState();
            RefreshAll();
            ShowRewardPopup(
                "Shop",
                "Bought " + next.Name + ".\n" +
                (result.Equipped ? "Equipped automatically." : "Added to inventory.") + "\n" +
                "Gold " + gold,
                "OK",
                MobileRewardPopupAction.Close);
            SyncCurrentSave("manual_save");
        }

        private static string DescribePurchaseFailure(string reason, EquipmentDefinition definition)
        {
            if (reason == EquipmentPurchaseReasons.NotEnoughGold)
            {
                return "Not enough gold. " + definition.Name + " costs " + definition.Price + "g.";
            }

            if (reason == EquipmentPurchaseReasons.AlreadyOwned)
            {
                return definition.Name + " is already owned.";
            }

            return "Purchase failed.";
        }

        private AggregatedCompanionBonuses GetCompanionBonuses()
        {
            return save != null && save.Companions != null
                ? CompanionService.CalculateCompanionBonuses(save.Companions, GameCatalog.Companions)
                : CompanionService.EmptyBonuses();
        }

        private AggregatedEquipmentBonuses GetEquipmentBonuses()
        {
            return save != null && save.Equipment != null
                ? EquipmentService.CalculateEquipmentBonuses(save.Equipment, GameCatalog.Equipment)
                : EquipmentService.EmptyBonuses();
        }

        private static string FormatPercent(double value)
        {
            return Mathf.RoundToInt((float)(value * 100d)) + "%";
        }

        private static string UppercaseFirst(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            return char.ToUpperInvariant(value[0]) + value.Substring(1);
        }

        private void RefreshOfflineReward()
        {
            nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            pendingOfflineReward = OfflineRewardCalculator.CalculateOfflineReward(
                save.OfflineReward.LastOfflineRewardAtMs,
                nowMs,
                GameCatalog.Stages,
                GameCatalog.Regions,
                save.Progress.ClearedStageIds,
                CompanionService.EmptyBonuses());
        }

        private void TryEvolve(string evolutionId)
        {
            if (!FrogService.CanFrogEvolve(frog))
            {
                ShowRewardPopup("Evolution", "Reach Lv.10 as base frog first.", "OK", MobileRewardPopupAction.Close);
                return;
            }

            frog = FrogService.EvolveFrog(frog, evolutionId, GameCatalog.FrogEvolutions);
            PersistRuntimeState();
            RefreshAll();
            ShowRewardPopup("Evolution", "Changed to " + GameCatalog.FrogEvolutions[evolutionId].Name + ".", "OK", MobileRewardPopupAction.Close);
            SyncCurrentSave("manual_save");
        }

        private void SetButtonInteractable(Button button, bool interactable)
        {
            if (button != null)
            {
                button.interactable = interactable;
            }
        }

        private void HandleRewardPopupPrimary()
        {
            if (rewardPopupAction == MobileRewardPopupAction.ClaimStageReward)
            {
                ClaimStageReward();
                return;
            }

            if (rewardPopup != null)
            {
                rewardPopup.Hide();
            }
        }

        private void ShowRewardPopup(
            string title,
            string body,
            string primaryLabel,
            MobileRewardPopupAction action)
        {
            rewardPopupAction = action;

            if (rewardPopup != null)
            {
                rewardPopup.Show(title, body, primaryLabel);
            }
        }

        private void ShowOfflinePopup(string title, string body, string primaryLabel)
        {
            if (offlineRewardPopup != null)
            {
                offlineRewardPopup.Show(title, body, primaryLabel);
            }
        }

        private void PersistRuntimeState()
        {
            nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            save = SaveFactory.CreateSaveData(
                save.Mode,
                frog,
                currentWave,
                new SaveCreateOptions
                {
                    CreatedAtMs = save.CreatedAtMs,
                    UpdatedAtMs = nowMs,
                    SavedAtMs = nowMs,
                    Gold = gold,
                    OfflineReward = save.OfflineReward,
                    StageClearCounts = save.Progress.StageClearCounts,
                    Companions = save.Companions,
                    Equipment = save.Equipment,
                    Tutorial = save.Tutorial
                });
            currentWave = save.Progress.Wave;
        }

        private async Task InitializeServerSyncAsync()
        {
            if (!IsServerSyncEnabled())
            {
                return;
            }

            ApiResult<AuthSession> login = await serverSync.LoginAsync();
            if (!login.Ok)
            {
                SetSyncStatus("Login failed: " + FormatApiError(login.Error));
                return;
            }

            ApiResult<BootstrapResult> bootstrap = await serverSync.BootstrapAsync();
            if (!bootstrap.Ok)
            {
                SetSyncStatus("Bootstrap failed: " + FormatApiError(bootstrap.Error));
                return;
            }

            if (bootstrap.Value != null && bootstrap.Value.Save != null)
            {
                ApplySave(bootstrap.Value.Save);
                pendingOfflineReward = bootstrap.Value.PendingOfflineReward;
                RefreshAll();
            }

            SetSyncStatus("Online. Revision " + serverSync.CurrentRevision);
        }

        private async void SyncCurrentSave(string reason)
        {
            if (!IsServerSyncEnabled() || save == null)
            {
                return;
            }

            SetSyncStatus("Saving...");
            ApiResult<SaveWriteResult> result = await serverSync.SaveAsync(save, reason);
            if (result.Ok)
            {
                ApplySave(result.Value.Save);
                RefreshAll();
                SetSyncStatus("Saved. Revision " + serverSync.CurrentRevision);
            }
            else
            {
                SetSyncStatus("Save sync issue: " + FormatApiError(result.Error));
            }
        }

        private bool IsServerSyncEnabled()
        {
            return useServerSync && serverSync != null;
        }

        private void ApplySave(ProgManSaveData nextSave)
        {
            nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            SaveValidationResult validation = SaveValidator.ValidateSaveData(nextSave, nowMs);
            save = validation.Ok ? validation.Save : nextSave;
            if (save == null)
            {
                save = SaveFactory.CreateDefaultSaveData(GameModes.Normal, nowMs);
            }

            frog = SaveFactory.CreateFrogFromSaveData(save.Frog, save.LotusHeart);
            currentWave = save.Progress.Wave;
            gold = save.Currencies.Gold;
        }

        private void SetSyncStatus(string status)
        {
            if (syncStatusLabel != null)
            {
                syncStatusLabel.text = status;
            }
        }

        private static string FormatApiError(ApiError error)
        {
            ApiErrorDisplayModel display = ApiErrorClassifier.ToDisplayModel(error);
            return display.Title + "\n" + display.Message;
        }
    }
}
