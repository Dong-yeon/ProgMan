using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ProgMan.Editor
{
    public enum AndroidBuildValidationLevel
    {
        Pass,
        Warning,
        Fail
    }

    public sealed class AndroidBuildValidationItem
    {
        public string Key;
        public AndroidBuildValidationLevel Level;
        public string Message;
        public string Expected;
        public string Actual;
    }

    public sealed class AndroidBuildValidationReport
    {
        private readonly List<AndroidBuildValidationItem> items = new List<AndroidBuildValidationItem>();

        public IReadOnlyList<AndroidBuildValidationItem> Items
        {
            get { return items.AsReadOnly(); }
        }

        public bool IsReady
        {
            get { return FailCount == 0; }
        }

        public int FailCount { get; private set; }
        public int WarningCount { get; private set; }

        public void Add(
            string key,
            AndroidBuildValidationLevel level,
            string message,
            string expected,
            string actual)
        {
            if (level == AndroidBuildValidationLevel.Fail)
            {
                FailCount += 1;
            }
            else if (level == AndroidBuildValidationLevel.Warning)
            {
                WarningCount += 1;
            }

            items.Add(new AndroidBuildValidationItem
            {
                Key = key,
                Level = level,
                Message = message,
                Expected = expected,
                Actual = actual
            });
        }

        public string ToLogString()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("ProgMan Android MVP RC build validation");
            builder.AppendLine("Ready: " + IsReady + " / Fail: " + FailCount + " / Warning: " + WarningCount);
            foreach (AndroidBuildValidationItem item in items)
            {
                builder.AppendLine(
                    "- " + item.Level + " " + item.Key +
                    ": " + item.Message +
                    " (expected " + item.Expected + ", actual " + item.Actual + ")");
            }

            return builder.ToString();
        }
    }

    public static class AndroidBuildValidator
    {
        public const string RecommendedPackageName = "com.happyeon.progman";
        public const string RecommendedProductName = "ProgMan";

        [MenuItem("ProgMan/Android/Apply MVP RC Build Settings")]
        public static void ApplyMvpRcBuildSettings()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android,
                BuildTarget.Android);

            PlayerSettings.productName = RecommendedProductName;
            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Android,
                RecommendedPackageName);
            PlayerSettings.SetScriptingBackend(
                BuildTargetGroup.Android,
                ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            AssetDatabase.SaveAssets();
            Debug.Log(ValidateCurrentSettings().ToLogString());
        }

        [MenuItem("ProgMan/Android/Validate MVP RC Build Settings")]
        public static void ValidateMvpRcBuildSettings()
        {
            AndroidBuildValidationReport report = ValidateCurrentSettings();
            if (report.IsReady)
            {
                Debug.Log(report.ToLogString());
            }
            else
            {
                Debug.LogWarning(report.ToLogString());
            }
        }

        public static AndroidBuildValidationReport ValidateCurrentSettings()
        {
            AndroidBuildValidationReport report = new AndroidBuildValidationReport();
            report.Add(
                "build_target",
                EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android
                    ? AndroidBuildValidationLevel.Pass
                    : AndroidBuildValidationLevel.Fail,
                "Active build target should be Android for device QA.",
                BuildTarget.Android.ToString(),
                EditorUserBuildSettings.activeBuildTarget.ToString());
            report.Add(
                "scripting_backend",
                PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android) == ScriptingImplementation.IL2CPP
                    ? AndroidBuildValidationLevel.Pass
                    : AndroidBuildValidationLevel.Fail,
                "Android RC should use IL2CPP before device profiling.",
                ScriptingImplementation.IL2CPP.ToString(),
                PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android).ToString());
            report.Add(
                "architecture",
                HasArm64Only()
                    ? AndroidBuildValidationLevel.Pass
                    : AndroidBuildValidationLevel.Fail,
                "Android RC should target ARM64 only.",
                AndroidArchitecture.ARM64.ToString(),
                PlayerSettings.Android.targetArchitectures.ToString());
            report.Add(
                "orientation",
                PlayerSettings.defaultInterfaceOrientation == UIOrientation.Portrait
                    ? AndroidBuildValidationLevel.Pass
                    : AndroidBuildValidationLevel.Warning,
                "MVP mobile UI is authored for portrait layout.",
                UIOrientation.Portrait.ToString(),
                PlayerSettings.defaultInterfaceOrientation.ToString());
            report.Add(
                "package_name",
                !string.IsNullOrEmpty(PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android))
                    ? AndroidBuildValidationLevel.Pass
                    : AndroidBuildValidationLevel.Fail,
                "Android package name must be set before device install.",
                RecommendedPackageName,
                PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android));
            report.Add(
                "min_sdk",
                (int)PlayerSettings.Android.minSdkVersion >= (int)AndroidSdkVersions.AndroidApiLevel23
                    ? AndroidBuildValidationLevel.Pass
                    : AndroidBuildValidationLevel.Warning,
                "Min SDK should be high enough for the MVP Android target.",
                AndroidSdkVersions.AndroidApiLevel23.ToString(),
                PlayerSettings.Android.minSdkVersion.ToString());
            report.Add(
                "target_sdk",
                PlayerSettings.Android.targetSdkVersion == AndroidSdkVersions.AndroidApiLevelAuto
                    ? AndroidBuildValidationLevel.Pass
                    : AndroidBuildValidationLevel.Warning,
                "Target SDK should follow Unity's installed Android toolchain for RC builds.",
                AndroidSdkVersions.AndroidApiLevelAuto.ToString(),
                PlayerSettings.Android.targetSdkVersion.ToString());

            return report;
        }

        private static bool HasArm64Only()
        {
            AndroidArchitecture architectures = PlayerSettings.Android.targetArchitectures;
            return (architectures & AndroidArchitecture.ARM64) == AndroidArchitecture.ARM64 &&
                (architectures & ~AndroidArchitecture.ARM64) == 0;
        }
    }
}
