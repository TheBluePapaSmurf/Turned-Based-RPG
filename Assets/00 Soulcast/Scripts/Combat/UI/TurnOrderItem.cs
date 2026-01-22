using Soulcast.Combat.Core;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Soulcast.Combat.UI
{
    public class TurnOrderItem : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Image portraitImage;
        [SerializeField] private Image frameImage;
        [SerializeField] private Image glowImage;
        [SerializeField] private Image teamIndicator;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Visual Settings")]
        [SerializeField] private Color playerTeamColor = new Color(0.3f, 0.6f, 1f);
        [SerializeField] private Color enemyTeamColor = new Color(1f, 0.3f, 0.3f);
        [SerializeField] private float glowPulseDuration = 1f;
        [SerializeField] private float glowMinAlpha = 0.5f;
        [SerializeField] private float glowMaxAlpha = 1f;

        private CombatantController currentCombatant;
        private Sequence glowSequence;
        private bool isCurrentTurn = false;
        private bool isFirstUpdate = true;

        public void UpdateDisplay(
            CombatantController combatant,
            bool isCurrent,
            float scale,
            Color glowColor)
        {
            currentCombatant = combatant;
            isCurrentTurn = isCurrent;

            UpdatePortrait(combatant);
            UpdateTeamIndicator(combatant);
            UpdateScale(scale);
            UpdateGlow(glowColor, isCurrent);

            isFirstUpdate = false;
        }

        private void UpdatePortrait(CombatantController combatant)
        {
            if (portraitImage == null || combatant == null)
            {
                return;
            }

            Sprite portrait = combatant.Monster?.Icon;
            if (portrait != null)
            {
                portraitImage.sprite = portrait;
                portraitImage.enabled = true;
            }
            else
            {
                portraitImage.enabled = false;
            }
        }

        private void UpdateTeamIndicator(CombatantController combatant)
        {
            if (teamIndicator == null || combatant == null)
            {
                return;
            }

            Color teamColor = combatant.Team == CombatTeam.Player ? playerTeamColor : enemyTeamColor;
            teamIndicator.color = teamColor;
        }

        private void UpdateScale(float targetScale)
        {
            RectTransform rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                if (isFirstUpdate)
                {
                    rectTransform.localScale = Vector3.one * targetScale;
                }
                else
                {
                    rectTransform.DOScale(Vector3.one * targetScale, 0.3f)
                        .SetEase(Ease.OutBack);
                }
            }
        }

        private void UpdateGlow(Color glowColor, bool isCurrent)
        {
            if (glowImage == null)
            {
                return;
            }

            glowSequence?.Kill();

            glowImage.color = glowColor;

            if (isCurrent)
            {
                glowSequence = DOTween.Sequence();
                glowSequence.Append(
                    glowImage.DOFade(glowMaxAlpha, glowPulseDuration * 0.5f)
                        .SetEase(Ease.InOutSine)
                );
                glowSequence.Append(
                    glowImage.DOFade(glowMinAlpha, glowPulseDuration * 0.5f)
                        .SetEase(Ease.InOutSine)
                );
                glowSequence.SetLoops(-1);
            }
            else
            {
                glowImage.DOFade(0.3f, 0.3f);
            }
        }

        public void PlayHighlightAnimation()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.DOFade(1f, 0.5f).SetEase(Ease.OutQuad);
            }

            RectTransform rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                Vector3 originalScale = rectTransform.localScale;
                rectTransform.localScale = originalScale * 1.3f;
                rectTransform.DOScale(originalScale, 0.5f)
                    .SetEase(Ease.OutElastic);
            }
        }

        private void OnDestroy()
        {
            glowSequence?.Kill();
        }
    }
}
