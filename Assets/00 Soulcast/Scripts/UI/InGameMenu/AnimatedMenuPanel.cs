using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.UI.InGameMenu
{
    [RequireComponent(typeof(CanvasGroup), typeof(RectTransform))]
    public abstract class AnimatedMenuPanel : MenuPanel
    {
        [Header("Animation Settings")]
        [SerializeField] protected TransitionType openTransition = TransitionType.ScaleAndFade;
        [SerializeField] protected TransitionType closeTransition = TransitionType.ScaleAndFade;

        private RectTransform rectTransform;

        protected override void Awake()
        {
            base.Awake();
            rectTransform = GetComponent<RectTransform>();
        }

        public override void Open()
        {
            if (IsOpen) return;

            gameObject.SetActive(true);
            IsOpen = true;

            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = true;

            PanelTransitions.AnimateIn(rectTransform, canvasGroup, openTransition, fadeInDuration, () =>
            {
                canvasGroup.interactable = true;
                OnOpened();
            });

            OnOpen();
        }

        public override void Close()
        {
            if (!IsOpen) return;

            IsOpen = false;
            canvasGroup.interactable = false;

            PanelTransitions.AnimateOut(rectTransform, canvasGroup, closeTransition, fadeOutDuration, () =>
            {
                gameObject.SetActive(false);
                OnClosed();
            });

            OnClose();
        }
    }
}
