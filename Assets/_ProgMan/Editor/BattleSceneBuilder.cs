using System.IO;
using ProgMan.Api;
using ProgMan.Battle;
using ProgMan.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProgMan.Editor
{
    public static class BattleSceneBuilder
    {
        private const string Root = "Assets/_ProgMan";
        private const string ScenesPath = Root + "/Scenes";
        private const string PrefabsPath = Root + "/Prefabs";
        private const string ActorPrefabsPath = PrefabsPath + "/Actors";
        private const string UiPrefabsPath = PrefabsPath + "/UI";
        private const string GeneratedArtPath = Root + "/Art/Generated";
        private const string BattleScenePath = ScenesPath + "/Battle.unity";

        [MenuItem("ProgMan/Build Battle MVP Scene")]
        public static void BuildBattleMvpScene()
        {
            EnsureFolders();
            Sprite frogSprite = CreateSpriteAsset(
                GeneratedArtPath + "/frog_placeholder.png",
                new Color(0.44f, 0.84f, 0.56f),
                new Color(0.18f, 0.38f, 0.24f));
            Sprite monsterSprite = CreateSpriteAsset(
                GeneratedArtPath + "/monster_placeholder.png",
                new Color(0.86f, 0.68f, 0.36f),
                new Color(0.43f, 0.29f, 0.12f));

            GameObject frogPrefab = CreateActorPrefab(
                ActorPrefabsPath + "/Frog.prefab",
                "Frog Prefab",
                frogSprite,
                new Vector3(1.25f, 1.0f, 1f));
            GameObject monsterPrefab = CreateActorPrefab(
                ActorPrefabsPath + "/Monster.prefab",
                "Monster Prefab",
                monsterSprite,
                new Vector3(1.2f, 1.05f, 1f));
            GameObject hpBarPrefab = CreateHpBarPrefab(UiPrefabsPath + "/HpBar.prefab");
            GameObject damageTextPrefab = CreateDamageTextPrefab(UiPrefabsPath + "/DamageText.prefab");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Battle";

            Camera camera = CreateCamera();
            GameObject controllerObject = new GameObject("Battle Controller");
            BattleController controller = controllerObject.AddComponent<BattleController>();
            controller.worldCamera = camera;
            ProgManServerSyncService serverSync = new GameObject("Server Sync Service").AddComponent<ProgManServerSyncService>();
            serverSync.useMockClient = true;
            serverSync.platform = string.Empty;
            controller.serverSync = serverSync;
            controller.submitBattleResults = true;
            MobileAppLifecycleGuard lifecycleGuard = new GameObject("Mobile App Lifecycle Guard").AddComponent<MobileAppLifecycleGuard>();
            lifecycleGuard.serverSync = serverSync;
            lifecycleGuard.pauseFlushLimit = 4;
            MobileRuntimeDiagnostics runtimeDiagnostics = new GameObject("Mobile Runtime Diagnostics").AddComponent<MobileRuntimeDiagnostics>();
            runtimeDiagnostics.applyRecommendedRuntimeSettings = true;
            runtimeDiagnostics.showDiagnosticsLabel = false;

            ActorView frogView = CreateActorInstance(frogPrefab, "Frog", new Vector3(-2.35f, -0.45f, 0f));
            ActorView monsterView = CreateActorInstance(monsterPrefab, "Monster", new Vector3(2.35f, -0.45f, 0f));

            Canvas canvas = CreateCanvas();
            EnsureEventSystem();
            RectTransform hudRoot = CreatePanel("HUD", canvas.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -58f), new Vector2(0f, 116f));
            hudRoot.gameObject.AddComponent<Image>().color = new Color(0.06f, 0.08f, 0.1f, 0.78f);

            Text waveLabel = CreateText("Wave Label", hudRoot, "Wave 1", 24, TextAnchor.MiddleLeft);
            SetRect(waveLabel.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(24f, 20f), new Vector2(180f, 34f));

            Text stageLabel = CreateText("Stage Label", hudRoot, "Stage", 17, TextAnchor.MiddleLeft);
            SetRect(stageLabel.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(230f, 20f), new Vector2(-460f, 30f));

            HpBar frogHpBar = CreateHpBarInstance(hpBarPrefab, hudRoot, "Frog HP", new Vector2(24f, -24f));
            HpBar monsterHpBar = CreateHpBarInstance(hpBarPrefab, hudRoot, "Monster HP", new Vector2(-296f, -24f));
            SetTopRight(monsterHpBar.GetComponent<RectTransform>(), new Vector2(-24f, -24f), new Vector2(272f, 32f));

            Text logLabel = CreateText("Log Label", canvas.transform, "Battle ready.", 18, TextAnchor.MiddleCenter);
            SetRect(logLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 38f), new Vector2(620f, 36f));
            logLabel.color = new Color(0.94f, 0.96f, 0.9f);

            RectTransform damageTextRoot = CreatePanel("Damage Text Root", canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image damageRootImage = damageTextRoot.gameObject.AddComponent<Image>();
            damageRootImage.color = Color.clear;
            damageRootImage.raycastTarget = false;

            controller.frogView = frogView;
            controller.monsterView = monsterView;
            controller.frogHpBar = frogHpBar;
            controller.monsterHpBar = monsterHpBar;
            controller.waveLabel = waveLabel;
            controller.stageLabel = stageLabel;
            controller.logLabel = logLabel;
            controller.damageTextRoot = damageTextRoot;
            controller.damageTextPrefab = damageTextPrefab.GetComponent<DamageText>();

            EditorSceneManager.SaveScene(scene, BattleScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(BattleScenePath);
            Debug.Log("ProgMan Battle MVP scene generated at " + BattleScenePath);
        }

        private static void EnsureFolders()
        {
            CreateFolderIfMissing(Root, "Scenes");
            CreateFolderIfMissing(Root, "Prefabs");
            CreateFolderIfMissing(PrefabsPath, "Actors");
            CreateFolderIfMissing(PrefabsPath, "UI");
            CreateFolderIfMissing(Root, "Art");
            CreateFolderIfMissing(Root + "/Art", "Generated");
        }

        private static void CreateFolderIfMissing(string parent, string name)
        {
            string path = parent + "/" + name;
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static Sprite CreateSpriteAsset(string assetPath, Color fill, Color border)
        {
            if (!File.Exists(assetPath))
            {
                Texture2D texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
                for (int y = 0; y < 32; y += 1)
                {
                    for (int x = 0; x < 32; x += 1)
                    {
                        bool isBorder = x < 2 || y < 2 || x > 29 || y > 29;
                        texture.SetPixel(x, y, isBorder ? border : fill);
                    }
                }

                texture.Apply();
                File.WriteAllBytes(assetPath, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(assetPath);
            }

            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 32f;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static GameObject CreateActorPrefab(string prefabPath, string name, Sprite sprite, Vector3 scale)
        {
            GameObject root = new GameObject(name);
            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 10;
            root.transform.localScale = scale;
            root.AddComponent<AnimationStateController>();
            root.AddComponent<ActorView>();

            GameObject anchor = new GameObject("DamageAnchor");
            anchor.transform.SetParent(root.transform, false);
            anchor.transform.localPosition = new Vector3(0f, 0.82f, 0f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateHpBarPrefab(string prefabPath)
        {
            GameObject root = CreateUiObject("HpBar");
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(272f, 32f);
            Image background = root.AddComponent<Image>();
            background.color = new Color(0.08f, 0.1f, 0.12f, 0.92f);

            GameObject fillObject = CreateUiObject("Fill");
            fillObject.transform.SetParent(root.transform, false);
            RectTransform fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(3f, 3f);
            fillRect.offsetMax = new Vector2(-3f, -3f);
            Image fill = fillObject.AddComponent<Image>();
            fill.color = new Color(0.52f, 0.86f, 0.48f, 1f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 1f;

            Text label = CreateText("Label", root.transform, "HP", 15, TextAnchor.MiddleCenter);
            label.color = Color.white;
            SetRect(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            HpBar hpBar = root.AddComponent<HpBar>();
            hpBar.FillImage = fill;
            hpBar.Label = label;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateDamageTextPrefab(string prefabPath)
        {
            GameObject root = CreateUiObject("DamageText");
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(120f, 34f);
            CanvasGroup canvasGroup = root.AddComponent<CanvasGroup>();
            Text label = root.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 24;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.color = new Color(1f, 0.86f, 0.36f);

            DamageText damageText = root.AddComponent<DamageText>();
            damageText.Label = label;
            damageText.CanvasGroup = canvasGroup;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static Camera CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 3.2f;
            camera.backgroundColor = new Color(0.11f, 0.16f, 0.18f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            return camera;
        }

        private static ActorView CreateActorInstance(GameObject prefab, string name, Vector3 position)
        {
            GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            instance.name = name;
            instance.transform.position = position;
            return instance.GetComponent<ActorView>();
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject("Battle Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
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

        private static HpBar CreateHpBarInstance(GameObject prefab, Transform parent, string name, Vector2 anchoredPosition)
        {
            GameObject instance = PrefabUtility.InstantiatePrefab(prefab, parent) as GameObject;
            instance.name = name;
            RectTransform rect = instance.GetComponent<RectTransform>();
            SetTopLeft(rect, anchoredPosition, new Vector2(272f, 32f));
            return instance.GetComponent<HpBar>();
        }

        private static Text CreateText(string name, Transform parent, string text, int fontSize, TextAnchor alignment)
        {
            GameObject textObject = CreateUiObject(name);
            textObject.transform.SetParent(parent, false);
            Text label = textObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = Color.white;
            label.raycastTarget = false;
            return label;
        }

        private static RectTransform CreatePanel(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPosition,
            Vector2 sizeDelta)
        {
            GameObject panel = CreateUiObject(name);
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            return rect;
        }

        private static GameObject CreateUiObject(string name)
        {
            GameObject gameObject = new GameObject(name);
            gameObject.AddComponent<RectTransform>();
            return gameObject;
        }

        private static void SetTopLeft(RectTransform rect, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
        }

        private static void SetTopRight(RectTransform rect, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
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
    }
}
