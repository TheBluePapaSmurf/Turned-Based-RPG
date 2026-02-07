using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace Soulcast.UI
{
    [RequireComponent(typeof(Button))]
    public class MenuButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Hover Settings")]
        [SerializeField] private float hoverScale = 1.1f;
        [SerializeField] private float hoverDuration = 0.2f;
        [SerializeField] private Ease hoverEase = Ease.OutBack;

        [Header("Click Settings")]
        [SerializeField] private float clickScale = 0.95f;
        [SerializeField] private float clickDuration = 0.1f;

        [Header("Punch Settings")]
        [SerializeField] private bool usePunchOnHover = true;
        [SerializeField] private float punchStrength = 0.3f;
        [SerializeField] private int punchVibrato = 10;
        [SerializeField] private float punchElasticity = 1f;

        private RectTransform rectTransform;
        private Button button;
        private Vector3 originalScale;
        private Tween currentTween;
        private bool isHovering;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            button = GetComponent<Button>();
            originalScale = rectTransform.localScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!button.interactable)
                return;

            isHovering = true;

            if (currentTween != null && currentTween.IsActive())
            {
                currentTween.Kill();
            }

            if (usePunchOnHover)
            {
                rectTransform.localScale = originalScale;
                currentTween = rectTransform.DOPunchScale(Vector3.one * punchStrength, hoverDuration, punchVibrato, punchElasticity);
            }
            else
            {
                currentTween = rectTransform.DOScale(originalScale * hoverScale, hoverDuration).SetEase(hoverEase);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!button.interactable)
                return;

            isHovering = false;

            if (currentTween != null && currentTween.IsActive())
            {
                currentTween.Kill();
            }

            currentTween = rectTransform.DOScale(originalScale, hoverDuration).SetEase(Ease.OutCubic);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!button.interactable)
                return;

            if (currentTween != null && currentTween.IsActive())
            {
                currentTween.Kill();
            }

            currentTween = rectTransform.DOScale(originalScale * clickScale, clickDuration).SetEase(Ease.InCubic);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!button.interactable)
                return;

            if (currentTween != null && currentTween.IsActive())
            {
                currentTween.Kill();
            }

            if (isHovering)
            {
                currentTween = rectTransform.DOScale(originalScale * hoverScale, clickDuration).SetEase(Ease.OutCubic);
            }
            else
            {
                currentTween = rectTransform.DOScale(originalScale, clickDuration).SetEase(Ease.OutCubic);
            }
        }

        private void OnDisable()
        {
            if (currentTween != null && currentTween.IsActive())
            {
                currentTween.Kill();
            }
            rectTransform.localScale = originalScale;
            isHovering = false;
        }

        private void OnDestroy()
        {
            if (currentTween != null && currentTween.IsActive())
            {
                currentTween.Kill();
            }
        }
    }
}
