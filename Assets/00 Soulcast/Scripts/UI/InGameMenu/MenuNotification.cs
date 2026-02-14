using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

namespace Soulcast.UI.InGameMenu
{
    public class MenuNotification : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image background;

        [Header("Settings")]
        [SerializeField] private float displayDuration = 2f;
        [SerializeField] private float fadeInDuration = 0.3f;
        [SerializeField] private float fadeOutDuration = 0.3f;
        [SerializeField] private Color errorColor = Color.red;
        [SerializeField] private Color infoColor = Color.blue;
        [SerializeField] private Color successColor = Color.green;

        private void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            gameObject.SetActive(false);
        }

        public void Show(string message, NotificationType type = NotificationType.Info)
        {
            if (messageText != null)
                messageText.text = message;

            if (background != null)
            {
                background.color = type switch
                {
                    NotificationType.Error => errorColor,
                    NotificationType.Success => successColor,
                    _ => infoColor
                };
            }

            gameObject.SetActive(true);
            canvasGroup.alpha = 0f;

            canvasGroup.DOKill();
            
            var sequence = DOTween.Sequence();
            sequence.Append(canvasGroup.DOFade(1f, fadeInDuration).SetEase(Ease.OutQuad))
                    .AppendInterval(displayDuration)
                    .Append(canvasGroup.DOFade(0f, fadeOutDuration).SetEase(Ease.InQuad))
                    .OnComplete(() => gameObject.SetActive(false))
                    .SetUpdate(true);
        }
    }

    public enum NotificationType
    {
        Info,
        Success,
        Error
    }
}
