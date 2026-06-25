using UnityEngine;

namespace ProgMan.UI
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            ApplySafeArea();
        }

        private void Update()
        {
            if (lastSafeArea != Screen.safeArea ||
                lastScreenSize.x != Screen.width ||
                lastScreenSize.y != Screen.height)
            {
                ApplySafeArea();
            }
        }

        private void ApplySafeArea()
        {
            if (rectTransform == null)
            {
                rectTransform = GetComponent<RectTransform>();
            }

            Vector2 anchorMin;
            Vector2 anchorMax;
            Rect safeArea = Screen.safeArea;
            CalculateAnchors(
                safeArea,
                Screen.width,
                Screen.height,
                out anchorMin,
                out anchorMax);

            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            lastSafeArea = safeArea;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        }

        public static void CalculateAnchors(
            Rect safeArea,
            int screenWidth,
            int screenHeight,
            out Vector2 anchorMin,
            out Vector2 anchorMax)
        {
            int safeScreenWidth = Mathf.Max(1, screenWidth);
            int safeScreenHeight = Mathf.Max(1, screenHeight);
            Rect clampedSafeArea = safeArea.width <= 0f || safeArea.height <= 0f
                ? new Rect(0f, 0f, safeScreenWidth, safeScreenHeight)
                : safeArea;

            anchorMin = new Vector2(
                Mathf.Clamp01(clampedSafeArea.xMin / safeScreenWidth),
                Mathf.Clamp01(clampedSafeArea.yMin / safeScreenHeight));
            anchorMax = new Vector2(
                Mathf.Clamp01(clampedSafeArea.xMax / safeScreenWidth),
                Mathf.Clamp01(clampedSafeArea.yMax / safeScreenHeight));

            if (anchorMax.x < anchorMin.x)
            {
                anchorMax.x = anchorMin.x;
            }

            if (anchorMax.y < anchorMin.y)
            {
                anchorMax.y = anchorMin.y;
            }
        }
    }
}
