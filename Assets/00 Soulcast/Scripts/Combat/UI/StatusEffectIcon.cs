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
            
            ApplyDropShadow(durationText);
            ApplyDropShadow(stackText);
            
            UpdateEffect(effect);

            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(false);
            }
        }

        private void ApplyDropShadow(TextMeshProUGUI textComponent)
        {
            if (textComponent == null) return;
            
            if (textComponent.fontSharedMaterial != null)
            {
                textComponent.fontSharedMaterial = new Material(textComponent.fontSharedMaterial);
                textComponent.fontSharedMaterial.EnableKeyword("UNDERLAY_ON");
                textComponent.fontSharedMaterial.SetColor("_UnderlayColor", Color.black);
                textComponent.fontSharedMaterial.SetFloat("_UnderlaySoftness", 0f);
                textComponent.fontSharedMaterial.SetFloat("_UnderlayOffsetX", 0.5f);
                textComponent.fontSharedMaterial.SetFloat("_UnderlayOffsetY", -0.5f);
                textComponent.fontSharedMaterial.SetFloat("_UnderlayDilate", 0f);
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
