using Soulcast.Combat.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    public class StatusEffectIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI durationText;
        [SerializeField] private TextMeshProUGUI stackText;
        [SerializeField] private GameObject tooltipPanel;
        [SerializeField] private TextMeshProUGUI tooltipText;

        [Header("Settings")]
        [SerializeField] private Color buffColor = new Color(0.3f, 0.8f, 0.3f);
        [SerializeField] private Color debuffColor = new Color(0.8f, 0.3f, 0.3f);

        private StatusEffect currentEffect;

        public void Initialize(StatusEffect effect)
        {
            currentEffect = effect;
            UpdateEffect(effect);

            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(false);
            }
        }

        public void UpdateEffect(StatusEffect effect)
        {
            currentEffect = effect;

            if (durationText != null)
            {
                durationText.text = effect.RemainingTurns.ToString();
            }

            if (stackText != null)
            {
                if (effect.StackCount > 1)
                {
                    stackText.gameObject.SetActive(true);
                    stackText.text = $"x{effect.StackCount}";
                }
                else
                {
                    stackText.gameObject.SetActive(false);
                }
            }

            if (iconImage != null)
            {
                iconImage.color = effect.Type.IsBuff() ? buffColor : debuffColor;
            }

            UpdateTooltip();
        }

        private void UpdateTooltip()
        {
            if (tooltipText != null && currentEffect != null)
            {
                tooltipText.text = currentEffect.ToString();
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (tooltipPanel != null)
            {
                UpdateTooltip();
                tooltipPanel.SetActive(true);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(false);
            }
        }
    }
}
