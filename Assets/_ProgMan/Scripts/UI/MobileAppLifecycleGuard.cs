using System;
using System.Threading.Tasks;
using ProgMan.Api;
using UnityEngine;
using UnityEngine.UI;

namespace ProgMan.UI
{
    public sealed class MobileAppLifecycleGuard : MonoBehaviour
    {
        [Header("Sync")]
        public ProgManServerSyncService serverSync;
        public bool autoFindServerSync = true;
        public int pauseFlushLimit = 4;

        [Header("Lifecycle")]
        public bool flushPendingWritesOnPause = true;
        public bool flushPendingWritesOnFocusLost;
        public bool savePlayerPrefsOnPause = true;

        [Header("Optional QA Label")]
        public Text lifecycleStatusLabel;

        public string LastLifecycleStatus { get; private set; }
        public bool IsFlushing { get; private set; }

        private void Awake()
        {
            EnsureServerSync();
            SetLifecycleStatus("App lifecycle guard ready.");
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                PersistPlayerPrefs();
                if (flushPendingWritesOnPause)
                {
                    FlushPendingWrites("pause");
                }
            }
            else
            {
                SetLifecycleStatus("App resumed.");
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus || !flushPendingWritesOnFocusLost)
            {
                return;
            }

            PersistPlayerPrefs();
            FlushPendingWrites("focus_lost");
        }

        private void OnApplicationQuit()
        {
            PersistPlayerPrefs();
            SetLifecycleStatus("App quitting. Pending saves persisted: " + GetPendingSaveCount() + ".");
        }

        public async void FlushPendingWrites(string reason)
        {
            await FlushPendingWritesAsync(reason);
        }

        public async Task<ApiResult<int>> FlushPendingWritesAsync(string reason)
        {
            EnsureServerSync();
            if (serverSync == null)
            {
                ApiResult<int> unavailable = ApiResult<int>.Failure(
                    "sync_unavailable",
                    "Server sync service is not assigned.",
                    NowMs());
                SetLifecycleStatus("Lifecycle flush skipped: sync unavailable.");
                return unavailable;
            }

            if (IsFlushing)
            {
                SetLifecycleStatus("Lifecycle flush already running.");
                return ApiResult<int>.Success(0, NowMs());
            }

            if (serverSync.PendingSaveCount <= 0)
            {
                SetLifecycleStatus("Lifecycle flush skipped: no pending saves.");
                return ApiResult<int>.Success(0, NowMs());
            }

            IsFlushing = true;
            int previousLimit = serverSync.maxPendingFlushCount;
            serverSync.maxPendingFlushCount = Math.Max(1, pauseFlushLimit);
            SetLifecycleStatus("Lifecycle flush started: " + reason + ".");

            try
            {
                ApiResult<int> result = await serverSync.FlushPendingSavesAsync();
                PersistPlayerPrefs();
                if (result.Ok)
                {
                    SetLifecycleStatus(
                        "Lifecycle flush synced " + result.Value +
                        ". Pending " + serverSync.PendingSaveCount + ".");
                }
                else
                {
                    ApiErrorDisplayModel display = ApiErrorClassifier.ToDisplayModel(result.Error);
                    SetLifecycleStatus("Lifecycle flush deferred: " + display.Title + ".");
                }

                return result;
            }
            catch (Exception exception)
            {
                PersistPlayerPrefs();
                ApiResult<int> failure = ApiResult<int>.Failure(
                    "lifecycle_flush_failed",
                    exception.Message,
                    NowMs());
                SetLifecycleStatus("Lifecycle flush deferred: " + exception.Message);
                return failure;
            }
            finally
            {
                serverSync.maxPendingFlushCount = previousLimit;
                IsFlushing = false;
            }
        }

        private void EnsureServerSync()
        {
            if (serverSync != null || !autoFindServerSync)
            {
                return;
            }

            serverSync = FindObjectOfType<ProgManServerSyncService>();
        }

        private int GetPendingSaveCount()
        {
            return serverSync != null ? serverSync.PendingSaveCount : 0;
        }

        private void PersistPlayerPrefs()
        {
            if (savePlayerPrefsOnPause)
            {
                PlayerPrefs.Save();
            }
        }

        private void SetLifecycleStatus(string status)
        {
            LastLifecycleStatus = status;
            if (lifecycleStatusLabel != null)
            {
                lifecycleStatusLabel.text = status;
            }

            Debug.Log("[ProgMan Lifecycle] " + status);
        }

        private static long NowMs()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }
}
