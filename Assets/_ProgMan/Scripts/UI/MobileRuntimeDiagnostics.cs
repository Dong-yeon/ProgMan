using System;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.UI;

namespace ProgMan.UI
{
    public enum MobileRuntimeHealth
    {
        Good,
        Warning,
        Critical
    }

    [Serializable]
    public sealed class MobileRuntimeSnapshot
    {
        public int FrameCount;
        public float AverageFrameMs;
        public float WorstFrameMs;
        public float AllocatedMemoryMb;
        public MobileRuntimeHealth Health;
        public string Message;
    }

    public static class MobileRuntimeBudget
    {
        public const int TargetFrameRate = 60;
        public const float WarningFrameMs = 33.4f;
        public const float CriticalFrameMs = 50f;
        public const float WarningAllocatedMemoryMb = 256f;
        public const float CriticalAllocatedMemoryMb = 512f;

        public static MobileRuntimeHealth Evaluate(
            float averageFrameMs,
            float worstFrameMs,
            float allocatedMemoryMb)
        {
            if (averageFrameMs >= CriticalFrameMs ||
                worstFrameMs >= CriticalFrameMs ||
                allocatedMemoryMb >= CriticalAllocatedMemoryMb)
            {
                return MobileRuntimeHealth.Critical;
            }

            if (averageFrameMs >= WarningFrameMs ||
                worstFrameMs >= WarningFrameMs ||
                allocatedMemoryMb >= WarningAllocatedMemoryMb)
            {
                return MobileRuntimeHealth.Warning;
            }

            return MobileRuntimeHealth.Good;
        }

        public static MobileRuntimeSnapshot CreateSnapshot(
            int frameCount,
            float elapsedSeconds,
            float worstFrameMs,
            float allocatedMemoryMb)
        {
            int safeFrameCount = Math.Max(1, frameCount);
            float safeElapsedSeconds = Mathf.Max(0.0001f, elapsedSeconds);
            float averageFrameMs = safeElapsedSeconds * 1000f / safeFrameCount;
            MobileRuntimeHealth health = Evaluate(
                averageFrameMs,
                worstFrameMs,
                allocatedMemoryMb);

            return new MobileRuntimeSnapshot
            {
                FrameCount = safeFrameCount,
                AverageFrameMs = averageFrameMs,
                WorstFrameMs = worstFrameMs,
                AllocatedMemoryMb = allocatedMemoryMb,
                Health = health,
                Message = CreateMessage(health)
            };
        }

        public static string FormatSnapshot(MobileRuntimeSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return "Runtime: collecting";
            }

            float fps = snapshot.AverageFrameMs <= 0f
                ? 0f
                : 1000f / snapshot.AverageFrameMs;
            return string.Format(
                "Runtime {0} / {1:0} FPS / worst {2:0.0} ms / mem {3:0} MB",
                snapshot.Health,
                fps,
                snapshot.WorstFrameMs,
                snapshot.AllocatedMemoryMb);
        }

        private static string CreateMessage(MobileRuntimeHealth health)
        {
            if (health == MobileRuntimeHealth.Critical)
            {
                return "Frame or memory budget is outside the Android RC limit.";
            }

            if (health == MobileRuntimeHealth.Warning)
            {
                return "Frame or memory budget is near the Android RC limit.";
            }

            return "Runtime budget is inside the Android RC target.";
        }
    }

    public sealed class MobileRuntimeDiagnostics : MonoBehaviour
    {
        [Header("Runtime")]
        public bool applyRecommendedRuntimeSettings = true;
        public int targetFrameRate = MobileRuntimeBudget.TargetFrameRate;
        public float sampleWindowSeconds = 1f;

        [Header("Optional QA Label")]
        public bool showDiagnosticsLabel;
        public Text diagnosticsLabel;

        public MobileRuntimeSnapshot LastSnapshot { get; private set; }

        private int frameCount;
        private float elapsedSeconds;
        private float worstFrameMs;

        private void Awake()
        {
            if (applyRecommendedRuntimeSettings)
            {
                ApplyRecommendedRuntimeSettings(targetFrameRate);
            }

            RefreshDiagnosticsLabel();
        }

        private void Update()
        {
            float deltaMs = Mathf.Max(0f, Time.unscaledDeltaTime * 1000f);
            frameCount += 1;
            elapsedSeconds += Time.unscaledDeltaTime;
            worstFrameMs = Mathf.Max(worstFrameMs, deltaMs);

            if (elapsedSeconds < Mathf.Max(0.1f, sampleWindowSeconds))
            {
                return;
            }

            LastSnapshot = MobileRuntimeBudget.CreateSnapshot(
                frameCount,
                elapsedSeconds,
                worstFrameMs,
                GetAllocatedMemoryMb());
            frameCount = 0;
            elapsedSeconds = 0f;
            worstFrameMs = 0f;
            RefreshDiagnosticsLabel();
        }

        public static void ApplyRecommendedRuntimeSettings(int requestedFrameRate)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = Mathf.Clamp(requestedFrameRate, 30, 120);
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private static float GetAllocatedMemoryMb()
        {
            return Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);
        }

        private void RefreshDiagnosticsLabel()
        {
            if (diagnosticsLabel == null)
            {
                return;
            }

            diagnosticsLabel.gameObject.SetActive(showDiagnosticsLabel);
            diagnosticsLabel.text = MobileRuntimeBudget.FormatSnapshot(LastSnapshot);
        }
    }
}
