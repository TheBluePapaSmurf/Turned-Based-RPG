using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    public class SkillButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI energyCostText;
        [SerializeField] private GameObject tooltipPanel;
        [SerializeField] private TextMeshProUGUI tooltipText;
        [SerializeField] private GameObject disabledOverlay;

        [Header("Colors")]
        [SerializeField] private Color availableColor = Color.white;
        [SerializeField] private Color unavailableColor = Color.gray;

        private SkillData skill;
        private CombatantController caster;
        private bool isUsable = false;

        public SkillData Skill => skill;
        public System.Action<SkillData> OnSkillSelected;

        public void Initialize(SkillData skillData, CombatantController combatant)
        {
            skill = skillData;
            caster = combatant;

            if (button == null)
            {
                button = GetComponent<Button>();
            }

            if (button != null)
            {
                button.onClick.AddListener(OnButtonClicked);
            }

            if (skillNameText != null)
            {
                skillNameText.text = skill.SkillName;
            }

            if (energyCostText != null)
            {
                if (skill.EnergyCost > 0)
                {
                    energyCostText.text = skill.EnergyCost.ToString();
                }
                else
                {
                    energyCostText.text = "";
                }
            }

            if (iconImage != null)
            {
                if (skill.Icon != null)
                {
                    iconImage.sprite = skill.Icon;
                    iconImage.color = Color.white;
                    Debug.Log($"SkillButton: Set icon for {skill.SkillName} - Icon: {skill.Icon.name}");
                }
                else
                {
                    iconImage.sprite = null;
                    iconImage.color = new Color(0.5f, 0.7f, 1f, 0.5f);
                    Debug.LogWarning($"SkillButton: {skill.SkillName} has NO ICON!");
                }
            }
            else
            {
                Debug.LogError($"SkillButton: iconImage is NULL for {skill.SkillName}!");
            }

            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(false);
            }

            UpdateButton();
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnButtonClicked);
            }
        }

        public void UpdateButton()
        {
            if (caster == null || skill == null)
                return;

            isUsable = caster.CanUseSkill(skill);

            if (button != null)
            {
                button.interactable = isUsable;
            }

            if (iconImage != null)
            {
                iconImage.color = isUsable ? availableColor : unavailableColor;
            }

            if (disabledOverlay != null)
            {
                disabledOverlay.SetActive(!isUsable);
            }

            UpdateTooltip();
        }

        private void UpdateTooltip()
        {
            if (tooltipText != null && skill != null)
            {
                string tooltip = $"<b>{skill.SkillName}</b>\n\n";
                tooltip += $"{skill.Description}\n\n";
                tooltip += $"Type: {skill.SkillType}\n";
                tooltip += $"Target: {skill.TargetType}\n";

                if (skill.EnergyCost > 0)
                {
                    tooltip += $"Energy Cost: {skill.EnergyCost}\n";
                }

                if (skill.Effects != null && skill.Effects.Count > 0)
                {
                    tooltip += "\nEffects:\n";
                    foreach (var effect in skill.Effects)
                    {
                        tooltip += $"- {effect.GetEffectDescription()}\n";
                    }
                }

                if (!isUsable && caster != null)
                {
                    int currentEnergy = caster.CurrentEnergy;
                    if (currentEnergy < skill.EnergyCost)
                    {
                        tooltip += $"\n<color=red>Not enough energy ({currentEnergy}/{skill.EnergyCost})</color>";
                    }
                    else if (!caster.Monster.CanUseSkill())
                    {
                        tooltip += "\n<color=red>Cannot use skills (Silenced/Stunned)</color>";
                    }
                }

                tooltipText.text = tooltip;
            }
        }

        private void OnButtonClicked()
        {
            if (isUsable)
            {
                OnSkillSelected?.Invoke(skill);
                Debug.Log($"Skill selected: {skill.SkillName}");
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
