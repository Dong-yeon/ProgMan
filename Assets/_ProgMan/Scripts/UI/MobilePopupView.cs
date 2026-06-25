using UnityEngine;
using UnityEngine.UI;

namespace ProgMan.UI
{
    public sealed class MobilePopupView : MonoBehaviour
    {
        public Text titleText;
        public Text bodyText;
        public Button primaryButton;
        public Text primaryButtonText;
        public Button closeButton;

        public void Show(string title, string body, string primaryLabel)
        {
            gameObject.SetActive(true);

            if (titleText != null)
            {
                titleText.text = title;
            }

            if (bodyText != null)
            {
                bodyText.text = body;
            }

            if (primaryButtonText != null)
            {
                primaryButtonText.text = primaryLabel;
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
