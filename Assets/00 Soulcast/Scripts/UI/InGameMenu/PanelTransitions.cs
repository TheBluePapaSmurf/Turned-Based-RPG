using UnityEngine;
using DG.Tweening;

namespace Soulcast.UI.InGameMenu
{
    public enum TransitionType
    {
        Fade,
        Scale,
        SlideFromRight,
        SlideFromLeft,
        SlideFromTop,
        SlideFromBottom,
        ScaleAndFade
    }

    public static class PanelTransitions
    {
        public static void AnimateIn(RectTransform rectTransform, CanvasGroup canvasGroup, TransitionType type, float duration, System.Action onComplete = null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;

            Sequence sequence = DOTween.Sequence();

            switch (type)
            {
                case TransitionType.Fade:
                    sequence.Append(canvasGroup.DOFade(1f, duration).SetEase(Ease.OutQuad));
                    break;

                case TransitionType.Scale:
                    rectTransform.localScale = Vector3.zero;
                    sequence.Append(rectTransform.DOScale(1f, duration).SetEase(Ease.OutBack));
                    sequence.Join(canvasGroup.DOFade(1f, duration * 0.5f));
                    break;

                case TransitionType.SlideFromRight:
                    Vector2 originalPos = rectTransform.anchoredPosition;
                    rectTransform.anchoredPosition = new Vector2(Screen.width, originalPos.y);
                    sequence.Append(rectTransform.DOAnchorPos(originalPos, duration).SetEase(Ease.OutQuad));
                    sequence.Join(canvasGroup.DOFade(1f, duration * 0.5f));
                    break;

                case TransitionType.SlideFromLeft:
                    originalPos = rectTransform.anchoredPosition;
                    rectTransform.anchoredPosition = new Vector2(-Screen.width, originalPos.y);
                    sequence.Append(rectTransform.DOAnchorPos(originalPos, duration).SetEase(Ease.OutQuad));
                    sequence.Join(canvasGroup.DOFade(1f, duration * 0.5f));
                    break;

                case TransitionType.SlideFromTop:
                    originalPos = rectTransform.anchoredPosition;
                    rectTransform.anchoredPosition = new Vector2(originalPos.x, Screen.height);
                    sequence.Append(rectTransform.DOAnchorPos(originalPos, duration).SetEase(Ease.OutQuad));
                    sequence.Join(canvasGroup.DOFade(1f, duration * 0.5f));
                    break;

                case TransitionType.SlideFromBottom:
                    originalPos = rectTransform.anchoredPosition;
                    rectTransform.anchoredPosition = new Vector2(originalPos.x, -Screen.height);
                    sequence.Append(rectTransform.DOAnchorPos(originalPos, duration).SetEase(Ease.OutQuad));
                    sequence.Join(canvasGroup.DOFade(1f, duration * 0.5f));
                    break;

                case TransitionType.ScaleAndFade:
                    rectTransform.localScale = Vector3.one * 0.8f;
                    sequence.Append(rectTransform.DOScale(1f, duration).SetEase(Ease.OutQuad));
                    sequence.Join(canvasGroup.DOFade(1f, duration).SetEase(Ease.OutQuad));
                    break;
            }

            sequence.SetUpdate(true);
            sequence.OnComplete(() =>
            {
                canvasGroup.interactable = true;
                onComplete?.Invoke();
            });
        }

        public static void AnimateOut(RectTransform rectTransform, CanvasGroup canvasGroup, TransitionType type, float duration, System.Action onComplete = null)
        {
            canvasGroup.interactable = false;

            Sequence sequence = DOTween.Sequence();

            switch (type)
            {
                case TransitionType.Fade:
                    sequence.Append(canvasGroup.DOFade(0f, duration).SetEase(Ease.InQuad));
                    break;

                case TransitionType.Scale:
                    sequence.Append(rectTransform.DOScale(0f, duration).SetEase(Ease.InBack));
                    sequence.Join(canvasGroup.DOFade(0f, duration * 0.5f));
                    break;

                case TransitionType.SlideFromRight:
                    Vector2 targetPos = new Vector2(-Screen.width, rectTransform.anchoredPosition.y);
                    sequence.Append(rectTransform.DOAnchorPos(targetPos, duration).SetEase(Ease.InQuad));
                    sequence.Join(canvasGroup.DOFade(0f, duration * 0.5f));
                    break;

                case TransitionType.SlideFromLeft:
                    targetPos = new Vector2(Screen.width, rectTransform.anchoredPosition.y);
                    sequence.Append(rectTransform.DOAnchorPos(targetPos, duration).SetEase(Ease.InQuad));
                    sequence.Join(canvasGroup.DOFade(0f, duration * 0.5f));
                    break;

                case TransitionType.SlideFromTop:
                    targetPos = new Vector2(rectTransform.anchoredPosition.x, -Screen.height);
                    sequence.Append(rectTransform.DOAnchorPos(targetPos, duration).SetEase(Ease.InQuad));
                    sequence.Join(canvasGroup.DOFade(0f, duration * 0.5f));
                    break;

                case TransitionType.SlideFromBottom:
                    targetPos = new Vector2(rectTransform.anchoredPosition.x, Screen.height);
                    sequence.Append(rectTransform.DOAnchorPos(targetPos, duration).SetEase(Ease.InQuad));
                    sequence.Join(canvasGroup.DOFade(0f, duration * 0.5f));
                    break;

                case TransitionType.ScaleAndFade:
                    sequence.Append(rectTransform.DOScale(0.8f, duration).SetEase(Ease.InQuad));
                    sequence.Join(canvasGroup.DOFade(0f, duration).SetEase(Ease.InQuad));
                    break;
            }

            sequence.SetUpdate(true);
            sequence.OnComplete(() => onComplete?.Invoke());
        }
    }
}
