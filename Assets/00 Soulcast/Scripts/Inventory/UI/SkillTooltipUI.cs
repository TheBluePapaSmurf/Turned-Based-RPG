using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class SkillTooltipUI : MonoBehaviour
    {
        [Header("Skill Info")]
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI skillTypeText;
        [SerializeField] private Image skillIcon;

        [Header("Skill Details")]
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private TextMeshProUGUI cooldownText;
        [SerializeField] private TextMeshProUGUI energyCostText;

        [Header("Effects")]
        [SerializeField] private TextMeshProUGUI effectsText;

        public void ShowSkill(SkillData skill)
        {
            if (skill == null)
            {
                HideTooltip();
                return;
            }

            if (skillNameText != null)
                skillNameText.text = skill.SkillName;

            if (skillTypeText != null)
                skillTypeText.text = GetSkillTypeText(skill.SkillType);

            if (skillIcon != null)
                skillIcon.sprite = skill.Icon;

            if (descriptionText != null)
                descriptionText.text = skill.Description;

            if (cooldownText != null)
                cooldownText.text = "No Cooldown";

            if (energyCostText != null)
            {
                if (skill.EnergyCost > 0)
                    energyCostText.text = $"{skill.EnergyCost}";
                else
                    energyCostText.text = "0";
            }

            if (effectsText != null)
            {
                effectsText.text = FormatEffects(skill);
            }
        }

        private string GetSkillTypeText(SkillType type)
        {
            return type switch
            {
                SkillType.Passive => "Passive",
                SkillType.Basic => "Basic",
                SkillType.Normal => "Normal",
                SkillType.Special => "Special",
                _ => "Unknown"
            };
        }

        private string FormatEffects(SkillData skill)
        {
            if (skill.Effects == null || skill.Effects.Count == 0)
                return "No additional effects";

            string effectsText = "";

            foreach (var effect in skill.Effects)
            {
                effectsText += $"• {effect.GetEffectDescription()}\n";
            }

            return effectsText.TrimEnd();
        }

        private void HideTooltip()
        {
            gameObject.SetActive(false);
        }
    }
}
