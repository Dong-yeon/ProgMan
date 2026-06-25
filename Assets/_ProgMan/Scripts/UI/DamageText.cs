using UnityEngine;
using UnityEngine.UI;

namespace ProgMan.UI
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class DamageText : MonoBehaviour
    {
        [SerializeField] private Text label;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float lifetimeSeconds = 0.85f;
        [SerializeField] private float riseDistance = 44f;

        private RectTransform rectTransform;
        private Vector2 startPosition;
        private float elapsedSeconds;

        public Text Label
        {
            get { return label; }
            set { label = value; }
        }

        public CanvasGroup CanvasGroup
        {
            get { return canvasGroup; }
            set { canvasGroup = value; }
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            if (label == null)
            {
                label = GetComponent<Text>();
            }

            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }
        }

        public void Show(int amount, Color color, bool isHeal = false)
        {
            if (rectTransform == null)
            {
                rectTransform = GetComponent<RectTransform>();
            }

            startPosition = rectTransform.anchoredPosition;
            elapsedSeconds = 0f;

            if (label != null)
            {
                label.text = isHeal ? "+" + amount : "-" + amount;
                label.color = color;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }
        }

        private void Update()
        {
            elapsedSeconds += Time.deltaTime;
            float t = lifetimeSeconds <= 0f ? 1f : Mathf.Clamp01(elapsedSeconds / lifetimeSeconds);

            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = startPosition + Vector2.up * (riseDistance * t);
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f - t;
            }

            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
}
