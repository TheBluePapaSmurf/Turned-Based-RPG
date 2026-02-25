using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Soulcast.UI.InGameMenu
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class MenuPanel : MonoBehaviour
    {
        [Header("Panel References")]
        [SerializeField] protected Button closeButton;
        [SerializeField] protected CanvasGroup canvasGroup;

        [Header("Animation Settings")]
        [SerializeField] protected float fadeInDuration = 0.2f;
        [SerializeField] protected float fadeOutDuration = 0.15f;

        public MenuPanelData PanelData { get; private set; }
        public bool IsOpen { get; protected set; }

        protected virtual void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            if (closeButton != null)
                closeButton.onClick.AddListener(Close);

            // Don't force SetActive(false) here - it causes issues when Open() is called
            // on an inactive GameObject (SetActive triggers Awake, which then calls SetActive(false))
            // Instead, ensure panels are inactive by default in the scene/prefab
        }

        protected virtual void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Close);
        }

        public void Initialize(MenuPanelData data)
        {
            PanelData = data;
            OnInitialize();
        }

        public virtual void Open()
        {
            if (IsOpen) return;

            gameObject.SetActive(true);
            IsOpen = true;

            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = true;

            canvasGroup.DOFade(1f, fadeInDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    canvasGroup.interactable = true;
                    OnOpened();
                });

            OnOpen();
        }

        public virtual void Close()
        {
            if (!IsOpen) return;

            IsOpen = false;
            canvasGroup.interactable = false;

            canvasGroup.DOFade(0f, fadeOutDuration)
                .SetEase(Ease.InQuad)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    OnClosed();
                });

            OnClose();
        }

        protected virtual void OnInitialize() { }
        
        protected virtual void OnOpen() { }
        
        protected virtual void OnOpened() { }
        
        protected virtual void OnClose() { }
        
        protected virtual void OnClosed() { }

        public virtual void Refresh()
        {
            OnRefresh();
        }

        protected virtual void OnRefresh() { }
    }
}
