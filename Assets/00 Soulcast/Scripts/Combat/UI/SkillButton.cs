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
        [SerializeField] private TextMeshProUGUI tooltipTitleText;
        [SerializeField] private TextMeshProUGUI tooltipDescriptionText;
        [SerializeField] private TextMeshProUGUI tooltipEnergyCostText;
        [SerializeField] private GameObject disabledOverlay;

        [Header("Colors")]
        [SerializeField] private Color availableColor = Color.white;
        [SerializeField] private Color unavailableColor = Color.gray;
        [SerializeField] private Color passiveColor = new Color(0.7f, 0.9f, 1f, 1f);

        private SkillData skill;
        private CombatantController caster;
        private ElementType elementType = ElementType.Neutral;
        private bool isUsable = false;
        private bool isPassive = false;

        public SkillData Skill => skill;
        public System.Action<SkillData> OnSkillSelected;

        public void SetAsPassive(bool passive)
        {
            isPassive = passive;
        }

        public void Initialize(SkillData skillData, CombatantController combatant)
        {
            skill = skillData;
            caster = combatant;
            elementType = combatant != null && combatant.Monster != null ? combatant.Monster.Element : ElementType.Neutral;

            Debug.Log($"SkillButton.Initialize: GameObject={gameObject.name}, Skill={skill.GetSkillName(elementType)}, Element={elementType}");

            if (button == null)
            {
                button = GetComponent<Button>();
            }

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OnButtonClicked);
            }

            if (skillNameText != null)
            {
                skillNameText.text = skill.GetSkillName(elementType);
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
                Sprite icon = skill.GetIcon(elementType);
                if (icon != null)
                {
                    iconImage.sprite = icon;
                    iconImage.color = Color.white;
                    Debug.Log($"SkillButton: Set icon for {skill.GetSkillName(elementType)} - Icon: {icon.name}");
                }
                else
                {
                    iconImage.sprite = null;
                    iconImage.color = new Color(0.5f, 0.7f, 1f, 0.5f);
                    Debug.LogWarning($"SkillButton: {skill.GetSkillName(elementType)} has NO ICON!");
                }
            }
            else
            {
                Debug.LogError($"SkillButton: iconImage is NULL for {skill.GetSkillName(elementType)}!");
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

            if (isPassive)
            {
                isUsable = false;

                if (button != null)
                {
                    button.interactable = false;
                }

                if (iconImage != null)
                {
                    iconImage.color = passiveColor;
                }

                if (disabledOverlay != null)
                {
                    disabledOverlay.SetActive(false);
                }
            }
            else
            {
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
            }

            UpdateTooltip();
        }

        private void UpdateTooltip()
        {
            if (skill == null)
                return;

            if (tooltipTitleText != null)
            {
                tooltipTitleText.text = skill.GetSkillName(elementType);
            }

            if (tooltipEnergyCostText != null)
            {
                if (isPassive || skill.EnergyCost == 0)
                {
                    tooltipEnergyCostText.text = "";
                }
                else
                {
                    tooltipEnergyCostText.text = skill.EnergyCost.ToString();
                }
            }

            if (tooltipDescriptionText != null)
            {
                string tooltip = $"<b>{skill.GetSkillName(elementType)}</b>\n\n";
                tooltip += $"{skill.GetDescription(elementType)}\n\n";
                
                if (isPassive)
                {
                    tooltip += "<color=#88DDFF>PASSIVE</color>\n";
                    tooltip += $"Trigger: {GetPassiveTriggerText(skill.PassiveTrigger)}\n";
                }
                else
                {
                    tooltip += $"Type: {skill.SkillType}\n";
                    tooltip += $"Target: {skill.TargetType}\n";

                    if (skill.EnergyCost > 0)
                    {
                        tooltip += $"Energy Cost: {skill.EnergyCost}\n";
                    }
                }

                if (skill.Effects != null && skill.Effects.Count > 0)
                {
                    tooltip += "\nEffects:\n";
                    foreach (var effect in skill.Effects)
                    {
                        tooltip += $"- {effect.GetEffectDescription()}\n";
                    }
                }

                if (!isPassive && !isUsable && caster != null)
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

                tooltipDescriptionText.text = tooltip;
            }
        }

        private void OnButtonClicked()
        {
            if (isUsable)
            {
                OnSkillSelected?.Invoke(skill);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (tooltipPanel != null && skill != null)
            {
                UpdateTooltip();
                tooltipPanel.SetActive(true);
                Debug.Log($"Showing tooltip for {skill.SkillName}");
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(false);
            }
        }

        public void HideTooltip()
        {
            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(false);
            }
        }

        private string GetPassiveTriggerText(PassiveTriggerType trigger)
        {
            return trigger switch
            {
                PassiveTriggerType.AlwaysActive => "Always Active",
                PassiveTriggerType.OnBattleStart => "At Battle Start",
                PassiveTriggerType.OnTurnStart => "At Turn Start",
                PassiveTriggerType.OnTurnEnd => "At Turn End",
                PassiveTriggerType.WhenAttacked => "When Attacked",
                PassiveTriggerType.WhenAttacking => "When Attacking",
                PassiveTriggerType.OnKill => "On Kill",
                PassiveTriggerType.OnAllyDeath => "When Ally Dies",
                PassiveTriggerType.WhenHPHigh => "When HP High",
                PassiveTriggerType.WhenHPLow => "When HP Low",
                PassiveTriggerType.WhenFullHP => "When Full HP",
                PassiveTriggerType.WhenCriticalHP => "When Critical HP",
                _ => trigger.ToString()
            };
        }
    }
}
