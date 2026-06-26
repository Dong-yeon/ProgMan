using ProgMan.Api;
using ProgMan.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProgMan.Editor
{
    public static class MainMobileSceneBuilder
    {
        private const string Root = "Assets/_ProgMan";
        private const string ScenesPath = Root + "/Scenes";
        private const string PrefabsPath = Root + "/Prefabs";
        private const string UiPrefabsPath = PrefabsPath + "/UI";
        private const string MainScenePath = ScenesPath + "/Main.unity";

        [MenuItem("ProgMan/Build Main Mobile UI Scene")]
        public static void BuildMainMobileUiScene()
        {
            EnsureFolders();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Main";

            CreateCamera();
            Canvas canvas = CreateCanvas();
            EnsureEventSystem();

            RectTransform safeRoot = CreatePanel(
                "Safe Area Root",
                canvas.transform,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                Theme.Background);
            safeRoot.gameObject.AddComponent<SafeAreaFitter>();

            MobileMainController controller = new GameObject("Mobile Main Controller").AddComponent<MobileMainController>();
            ProgManServerSyncService serverSync = new GameObject("Server Sync Service").AddComponent<ProgManServerSyncService>();
            serverSync.useMockClient = true;
            serverSync.platform = string.Empty;
            MobileAppLifecycleGuard lifecycleGuard = new GameObject("Mobile App Lifecycle Guard").AddComponent<MobileAppLifecycleGuard>();
            lifecycleGuard.serverSync = serverSync;
            lifecycleGuard.pauseFlushLimit = 4;
            MobileRuntimeDiagnostics runtimeDiagnostics = new GameObject("Mobile Runtime Diagnostics").AddComponent<MobileRuntimeDiagnostics>();
            runtimeDiagnostics.applyRecommendedRuntimeSettings = true;
            runtimeDiagnostics.showDiagnosticsLabel = false;

            RectTransform header = CreatePanel(
                "Header",
                safeRoot,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0f, -82f),
                new Vector2(0f, 164f),
                Theme.Header);
            Text title = CreateText("Title", header, "ProgMan", 42, TextAnchor.MiddleLeft, Theme.TextPrimary);
            SetRect(title.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34f, 28f), new Vector2(290f, 56f));
            Text status = CreateText("Status", header, "Lv.1 / base_frog / Wave 1", 22, TextAnchor.MiddleLeft, Theme.TextMuted);
            SetRect(status.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(34f, -30f), new Vector2(-260f, 42f));
            Text syncStatus = CreateText("Sync Status", header, "Mock server", 18, TextAnchor.MiddleLeft, Theme.Sync);
            SetRect(syncStatus.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(34f, -66f), new Vector2(-260f, 34f));
            Text gold = CreateText("Gold", header, "Gold 0", 25, TextAnchor.MiddleRight, Theme.Gold);
            SetRect(gold.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-34f, 0f), new Vector2(210f, 58f));

            RectTransform contentRoot = CreatePanel(
                "Content Root",
                safeRoot,
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0f, -54f),
                new Vector2(-48f, -332f),
                Color.clear);
            contentRoot.offsetMin = new Vector2(24f, 148f);
            contentRoot.offsetMax = new Vector2(-24f, -184f);

            RectTransform growthPanel = CreateContentPanel("Growth Panel", contentRoot);
            RectTransform evolutionPanel = CreateContentPanel("Evolution Panel", contentRoot);
            RectTransform stagePanel = CreateContentPanel("Stage Panel", contentRoot);
            RectTransform equipmentPanel = CreateContentPanel("Equipment Panel", contentRoot);

            BuildGrowthPanel(growthPanel, controller);
            BuildEvolutionPanel(evolutionPanel, controller);
            BuildStagePanel(stagePanel, controller);
            BuildEquipmentPanel(equipmentPanel, controller);

            RectTransform tabBar = CreatePanel(
                "Bottom Tab Bar",
                safeRoot,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 74f),
                new Vector2(0f, 148f),
                Theme.Header);
            Button growthTab = CreateButton("Growth Tab", tabBar, "Growth", 22, Theme.TabInactive, out Text growthTabLabel);
            Button evolutionTab = CreateButton("Evolution Tab", tabBar, "Evolution", 22, Theme.TabInactive, out Text evolutionTabLabel);
            Button stageTab = CreateButton("Stage Tab", tabBar, "Stage", 22, Theme.TabInactive, out Text stageTabLabel);
            Button equipmentTab = CreateButton("Equipment Tab", tabBar, "Gear", 22, Theme.TabInactive, out Text equipmentTabLabel);
            SetTabButton(growthTab.GetComponent<RectTransform>(), 0, 4);
            SetTabButton(evolutionTab.GetComponent<RectTransform>(), 1, 4);
            SetTabButton(stageTab.GetComponent<RectTransform>(), 2, 4);
            SetTabButton(equipmentTab.GetComponent<RectTransform>(), 3, 4);

            MobilePopupView rewardPopup = CreatePopup(
                "Reward Popup",
                safeRoot,
                "Reward",
                "Reward details.",
                "Claim");
            MobilePopupView offlinePopup = CreatePopup(
                "Offline Reward Popup",
                safeRoot,
                "Offline Reward",
                "Offline reward details.",
                "Claim");

            controller.titleLabel = title;
            controller.statusLabel = status;
            controller.goldLabel = gold;
            controller.serverSync = serverSync;
            controller.useServerSync = true;
            controller.syncStatusLabel = syncStatus;
            controller.growthPanel = growthPanel.gameObject;
            controller.evolutionPanel = evolutionPanel.gameObject;
            controller.stagePanel = stagePanel.gameObject;
            controller.equipmentPanel = equipmentPanel.gameObject;
            controller.growthTabButton = growthTab;
            controller.evolutionTabButton = evolutionTab;
            controller.stageTabButton = stageTab;
            controller.equipmentTabButton = equipmentTab;
            controller.growthTabLabel = growthTabLabel;
            controller.evolutionTabLabel = evolutionTabLabel;
            controller.stageTabLabel = stageTabLabel;
            controller.equipmentTabLabel = equipmentTabLabel;
            controller.rewardPopup = rewardPopup;
            controller.offlineRewardPopup = offlinePopup;

            SaveReusablePopupPrefab(rewardPopup.gameObject, UiPrefabsPath + "/RewardPopup.prefab");
            SaveReusablePopupPrefab(offlinePopup.gameObject, UiPrefabsPath + "/OfflineRewardPopup.prefab");

            EditorSceneManager.SaveScene(scene, MainScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath);
            Debug.Log("ProgMan Main mobile UI scene generated at " + MainScenePath);
        }

        private static void BuildGrowthPanel(RectTransform panel, MobileMainController controller)
        {
            CreateSectionTitle(panel, "Growth");
            Text stats = CreateText("Growth Stats", panel, "Stats", 30, TextAnchor.UpperLeft, Theme.TextPrimary);
            SetRect(stats.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, -92f), new Vector2(-40f, -260f));
            Text memory = CreateText("Growth Memory", panel, "Memory", 22, TextAnchor.UpperLeft, Theme.TextMuted);
            SetRect(memory.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, -320f), new Vector2(-40f, -520f));
            Button train = CreateButton("Train Button", panel, "Train", 26, Theme.Action, out _);
            SetBottomButton(train.GetComponent<RectTransform>(), 0);

            controller.growthStatsLabel = stats;
            controller.growthMemoryLabel = memory;
            controller.trainButton = train;
        }

        private static void BuildEvolutionPanel(RectTransform panel, MobileMainController controller)
        {
            CreateSectionTitle(panel, "Evolution");
            Text body = CreateText("Evolution Body", panel, "Evolution info", 22, TextAnchor.UpperLeft, Theme.TextPrimary);
            SetRect(body.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, -90f), new Vector2(-40f, -430f));

            Button rain = CreateButton("Rain Evolution Button", panel, "Rain", 24, Theme.Action, out _);
            Button fire = CreateButton("Fire Evolution Button", panel, "Fire", 24, Theme.Warning, out _);
            Button wood = CreateButton("Wood Evolution Button", panel, "Wood", 24, Theme.Wood, out _);
            SetBottomButton(rain.GetComponent<RectTransform>(), 0);
            SetBottomButton(fire.GetComponent<RectTransform>(), 1);
            SetBottomButton(wood.GetComponent<RectTransform>(), 2);

            controller.evolutionBodyLabel = body;
            controller.rainEvolutionButton = rain;
            controller.fireEvolutionButton = fire;
            controller.woodEvolutionButton = wood;
        }

        private static void BuildStagePanel(RectTransform panel, MobileMainController controller)
        {
            CreateSectionTitle(panel, "Stage");
            Text body = CreateText("Stage Body", panel, "Stage info", 27, TextAnchor.UpperLeft, Theme.TextPrimary);
            SetRect(body.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, -96f), new Vector2(-40f, -360f));

            Button reward = CreateButton("Reward Button", panel, "Stage Reward", 24, Theme.Action, out _);
            Button offline = CreateButton("Offline Button", panel, "Offline Reward", 24, Theme.Accent, out _);
            SetBottomButton(reward.GetComponent<RectTransform>(), 0);
            SetBottomButton(offline.GetComponent<RectTransform>(), 1);

            controller.stageBodyLabel = body;
            controller.rewardPopupButton = reward;
            controller.offlineRewardPopupButton = offline;
        }

        private static void BuildEquipmentPanel(RectTransform panel, MobileMainController controller)
        {
            CreateSectionTitle(panel, "Gear");
            Text body = CreateText("Equipment Body", panel, "Equipment info", 23, TextAnchor.UpperLeft, Theme.TextPrimary);
            SetRect(body.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, -90f), new Vector2(-40f, -430f));

            Button slot = CreateButton("Slot Select Button", panel, "Slot: Weapon", 18, Theme.Accent, out Text slotLabel);
            Button buy = CreateButton("Buy Button", panel, "Buy", 20, Theme.Warning, out _);
            Button swap = CreateButton("Swap Button", panel, "Swap", 20, Theme.Wood, out _);
            Button enhance = CreateButton("Enhance Button", panel, "Enhance", 20, Theme.Action, out _);
            Button sell = CreateButton("Sell Button", panel, "Sell", 20, Theme.Warning, out _);
            SetBottomButton(slot.GetComponent<RectTransform>(), 0, 5);
            SetBottomButton(buy.GetComponent<RectTransform>(), 1, 5);
            SetBottomButton(swap.GetComponent<RectTransform>(), 2, 5);
            SetBottomButton(enhance.GetComponent<RectTransform>(), 3, 5);
            SetBottomButton(sell.GetComponent<RectTransform>(), 4, 5);

            controller.equipmentBodyLabel = body;
            controller.slotSelectButton = slot;
            controller.slotSelectLabel = slotLabel;
            controller.buyButton = buy;
            controller.swapButton = swap;
            controller.enhanceButton = enhance;
            controller.sellButton = sell;
        }

        private static MobilePopupView CreatePopup(
            string name,
            Transform parent,
            string title,
            string body,
            string primaryLabel)
        {
            RectTransform overlay = CreatePanel(
                name,
                parent,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                new Color(0f, 0f, 0f, 0.58f));

            RectTransform dialog = CreatePanel(
                "Dialog",
                overlay,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(820f, 560f),
                Theme.Panel);
            Image dialogImage = dialog.GetComponent<Image>();
            dialogImage.raycastTarget = true;

            Text titleText = CreateText("Title", dialog, title, 34, TextAnchor.MiddleLeft, Theme.TextPrimary);
            SetRect(titleText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -58f), new Vector2(-72f, 72f));
            titleText.rectTransform.offsetMin = new Vector2(36f, titleText.rectTransform.offsetMin.y);
            titleText.rectTransform.offsetMax = new Vector2(-124f, titleText.rectTransform.offsetMax.y);

            Text bodyText = CreateText("Body", dialog, body, 26, TextAnchor.UpperLeft, Theme.TextMuted);
            SetRect(bodyText.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, -30f), new Vector2(-72f, -190f));
            bodyText.rectTransform.offsetMin = new Vector2(36f, 150f);
            bodyText.rectTransform.offsetMax = new Vector2(-36f, -124f);

            Button primary = CreateButton("Primary Button", dialog, primaryLabel, 26, Theme.Action, out Text primaryText);
            SetRect(primary.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-190f, 70f), new Vector2(280f, 86f));
            Button close = CreateButton("Close Button", dialog, "Close", 24, Theme.TabInactive, out _);
            SetRect(close.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(176f, 70f), new Vector2(280f, 86f));

            MobilePopupView popup = overlay.gameObject.AddComponent<MobilePopupView>();
            popup.titleText = titleText;
            popup.bodyText = bodyText;
            popup.primaryButton = primary;
            popup.primaryButtonText = primaryText;
            popup.closeButton = close;
            overlay.gameObject.SetActive(false);
            return popup;
        }

        private static void CreateSectionTitle(RectTransform parent, string title)
        {
            Text label = CreateText(title + " Title", parent, title, 38, TextAnchor.MiddleLeft, Theme.TextPrimary);
            SetRect(label.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -44f), new Vector2(-40f, 78f));
        }

        private static RectTransform CreateContentPanel(string name, Transform parent)
        {
            RectTransform panel = CreatePanel(
                name,
                parent,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                Theme.Panel);
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;
            return panel;
        }

        private static void EnsureFolders()
        {
            CreateFolderIfMissing(Root, "Scenes");
            CreateFolderIfMissing(Root, "Prefabs");
            CreateFolderIfMissing(PrefabsPath, "UI");
        }

        private static void CreateFolderIfMissing(string parent, string name)
        {
            string path = parent + "/" + name;
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 9.6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Theme.Background;
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject("Main Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static RectTransform CreatePanel(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            Color color)
        {
            GameObject panelObject = CreateUiObject(name);
            panelObject.transform.SetParent(parent, false);
            RectTransform rect = panelObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            if (color.a > 0f)
            {
                Image image = panelObject.AddComponent<Image>();
                image.color = color;
            }

            return rect;
        }

        private static Text CreateText(
            string name,
            Transform parent,
            string text,
            int fontSize,
            TextAnchor alignment,
            Color color)
        {
            GameObject textObject = CreateUiObject(name);
            textObject.transform.SetParent(parent, false);
            Text label = textObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = color;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            return label;
        }

        private static Button CreateButton(
            string name,
            Transform parent,
            string text,
            int fontSize,
            Color color,
            out Text label)
        {
            GameObject buttonObject = CreateUiObject(name);
            buttonObject.transform.SetParent(parent, false);
            Image image = buttonObject.AddComponent<Image>();
            image.color = color;
            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;

            label = CreateText("Label", buttonObject.transform, text, fontSize, TextAnchor.MiddleCenter, Theme.TextPrimary);
            SetRect(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return button;
        }

        private static GameObject CreateUiObject(string name)
        {
            GameObject gameObject = new GameObject(name);
            gameObject.AddComponent<RectTransform>();
            return gameObject;
        }

        private static void SetRect(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPosition,
            Vector2 sizeDelta)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
        }

        private static void SetTabButton(RectTransform rect, int index, int count)
        {
            float min = index / (float)count;
            float max = (index + 1) / (float)count;
            rect.anchorMin = new Vector2(min, 0f);
            rect.anchorMax = new Vector2(max, 1f);
            rect.offsetMin = new Vector2(10f, 18f);
            rect.offsetMax = new Vector2(-10f, -18f);
        }

        private static void SetBottomButton(RectTransform rect, int index, int count = 3)
        {
            float width = 1f / count;
            rect.anchorMin = new Vector2(index * width, 0f);
            rect.anchorMax = new Vector2((index + 1) * width, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 34f);
            rect.offsetMin = new Vector2(10f, 34f);
            rect.offsetMax = new Vector2(-10f, 118f);
        }

        private static void SaveReusablePopupPrefab(GameObject popup, string prefabPath)
        {
            bool wasActive = popup.activeSelf;
            popup.SetActive(true);
            PrefabUtility.SaveAsPrefabAsset(popup, prefabPath);
            popup.SetActive(wasActive);
        }

        private static class Theme
        {
            public static readonly Color Background = new Color(0.07f, 0.1f, 0.11f, 1f);
            public static readonly Color Header = new Color(0.09f, 0.13f, 0.15f, 1f);
            public static readonly Color Panel = new Color(0.12f, 0.17f, 0.17f, 1f);
            public static readonly Color TabInactive = new Color(0.12f, 0.16f, 0.18f, 1f);
            public static readonly Color Action = new Color(0.32f, 0.62f, 0.48f, 1f);
            public static readonly Color Accent = new Color(0.24f, 0.48f, 0.72f, 1f);
            public static readonly Color Warning = new Color(0.75f, 0.42f, 0.3f, 1f);
            public static readonly Color Wood = new Color(0.36f, 0.56f, 0.33f, 1f);
            public static readonly Color Gold = new Color(0.96f, 0.77f, 0.34f, 1f);
            public static readonly Color Sync = new Color(0.44f, 0.72f, 0.9f, 1f);
            public static readonly Color TextPrimary = new Color(0.94f, 0.96f, 0.9f, 1f);
            public static readonly Color TextMuted = new Color(0.68f, 0.76f, 0.72f, 1f);
        }
    }
}
