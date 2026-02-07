using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

namespace Soulcast.UI
{
    public class MenuAnimationController : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float menuOpenDuration = 0.8f;
        [SerializeField] private float menuOpenDelay = 0.2f;
        [SerializeField] private Ease menuOpenEase = Ease.OutBack;

        [Header("Logo Animation")]
        [SerializeField] private RectTransform logoTransform;
        [SerializeField] private float logoSlideDistance = 100f;
        [SerializeField] private float logoFadeDuration = 0.5f;

        [Header("Button Container")]
        [SerializeField] private RectTransform buttonsContainer;
        [SerializeField] private float buttonAnimationDelay = 0.1f;

        [Header("Individual Buttons")]
        [SerializeField] private Button[] menuButtons;

        private CanvasGroup logoCanvasGroup;
        private CanvasGroup buttonsCanvasGroup;
        private Vector2 logoOriginalPosition;
        private Vector2 buttonsOriginalPosition;

        private void Awake()
        {
            SetupCanvasGroups();
            StoreOriginalPositions();
            SetInitialState();
        }

        private void Start()
        {
            PlayMenuOpenAnimation();
        }

        private void SetupCanvasGroups()
        {
            if (logoTransform != null)
            {
                logoCanvasGroup = logoTransform.GetComponent<CanvasGroup>();
                if (logoCanvasGroup == null)
                {
                    logoCanvasGroup = logoTransform.gameObject.AddComponent<CanvasGroup>();
                }
            }

            if (buttonsContainer != null)
            {
                buttonsCanvasGroup = buttonsContainer.GetComponent<CanvasGroup>();
                if (buttonsCanvasGroup == null)
                {
                    buttonsCanvasGroup = buttonsContainer.gameObject.AddComponent<CanvasGroup>();
                }
            }
        }

        private void StoreOriginalPositions()
        {
            if (logoTransform != null)
            {
                logoOriginalPosition = logoTransform.anchoredPosition;
            }

            if (buttonsContainer != null)
            {
                buttonsOriginalPosition = buttonsContainer.anchoredPosition;
            }
        }

        private void SetInitialState()
        {
            if (logoCanvasGroup != null)
            {
                logoCanvasGroup.alpha = 0f;
            }

            if (logoTransform != null)
            {
                logoTransform.anchoredPosition = logoOriginalPosition + Vector2.up * logoSlideDistance;
            }

            if (buttonsCanvasGroup != null)
            {
                buttonsCanvasGroup.alpha = 0f;
            }

            if (buttonsContainer != null)
            {
                buttonsContainer.localScale = Vector3.one * 0.8f;
            }
        }

        private void PlayMenuOpenAnimation()
        {
            Sequence menuSequence = DOTween.Sequence();

            if (logoTransform != null && logoCanvasGroup != null)
            {
                menuSequence.Append(logoTransform.DOAnchorPos(logoOriginalPosition, logoFadeDuration).SetEase(Ease.OutCubic));
                menuSequence.Join(logoCanvasGroup.DOFade(1f, logoFadeDuration).SetEase(Ease.InOutQuad));
            }

            if (buttonsContainer != null && buttonsCanvasGroup != null)
            {
                menuSequence.AppendInterval(menuOpenDelay);
                menuSequence.Append(buttonsContainer.DOScale(Vector3.one, menuOpenDuration).SetEase(menuOpenEase));
                menuSequence.Join(buttonsCanvasGroup.DOFade(1f, menuOpenDuration * 0.8f).SetEase(Ease.InOutQuad));
            }

            menuSequence.OnComplete(() =>
            {
                SetupButtonAnimations();
            });
        }

        private void SetupButtonAnimations()
        {
            if (menuButtons == null || menuButtons.Length == 0)
                return;

            foreach (Button button in menuButtons)
            {
                if (button == null)
                    continue;

                MenuButtonAnimator buttonAnimator = button.GetComponent<MenuButtonAnimator>();
                if (buttonAnimator == null)
                {
                    buttonAnimator = button.gameObject.AddComponent<MenuButtonAnimator>();
                }
            }
        }

        public void ResetMenuState()
        {
            DOTween.Kill(logoTransform);
            DOTween.Kill(buttonsContainer);

            SetInitialState();
        }

        private void OnDestroy()
        {
            DOTween.Kill(logoTransform);
            DOTween.Kill(buttonsContainer);
        }
    }
}
