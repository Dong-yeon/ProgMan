using UnityEngine;
using UnityEngine.UI;

namespace ProgMan.UI
{
    public sealed class HpBar : MonoBehaviour
    {
        [SerializeField] private Image fillImage;
        [SerializeField] private Text label;

        public Image FillImage
        {
            get { return fillImage; }
            set { fillImage = value; }
        }

        public Text Label
        {
            get { return label; }
            set { label = value; }
        }

        public void SetValue(string displayName, int currentHp, int maxHp)
        {
            int safeMax = Mathf.Max(1, maxHp);
            int safeCurrent = Mathf.Clamp(currentHp, 0, safeMax);

            if (fillImage != null)
            {
                fillImage.fillAmount = (float)safeCurrent / safeMax;
            }

            if (label != null)
            {
                label.text = string.Format("{0}  {1}/{2}", displayName, safeCurrent, safeMax);
            }
        }
    }
}
