using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    /// <summary>Displays a single skill entry inside the MonsterPreview popup.</summary>
    public class MonsterPreviewSkillRow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Skill Icon")]
        [SerializeField] private Image skillIcon;
        [SerializeField] private GameObject iconPlaceholder;

        [Header("Skill Info")]
        [SerializeField] private TextMeshProUGUI skillTypeText;
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI descriptionText;

        [Header("Cooldown")]
        [SerializeField] private GameObject cooldownContainer;
        [SerializeField] private TextMeshProUGUI cooldownText;

        [Header("Locked State")]
        [SerializeField] private GameObject lockedOverlay;
        [SerializeField] private TextMeshProUGUI lockedEvolutionText;

        private SkillData currentSkillData;
        private MonsterPreviewUI parentUI;

        /// <summary>Populates this row with the given SkillData.</summary>
        /// <param name="skillData">The skill to display.</param>
        /// <param name="isLocked">Whether the skill is locked at the current evolution stage.</param>
        /// <param name="requiredEvolutionStage">The stage required to unlock this skill.</param>
        public void Setup(SkillData skillData, MonsterPreviewUI previewUI, bool isLocked = false, int requiredEvolutionStage = 0)
        {
            if (skillData == null) return;

            currentSkillData = skillData;
            parentUI = previewUI;

            SetupIcon(skillData);
            SetupText(skillData);
            SetupCooldown(skillData);
            SetupLockedState(isLocked, requiredEvolutionStage);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (parentUI != null)
                parentUI.ShowSkillTooltip(currentSkillData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (parentUI != null)
                parentUI.HideSkillTooltip();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (parentUI != null)
                parentUI.ShowSkillTooltip(currentSkillData);
        }

        /// <summary>Sets the skill icon and placeholder visibility.</summary>
        private void SetupIcon(SkillData skillData)
        {
            bool hasIcon = skillData.Icon != null;

            if (skillIcon != null)
            {
                skillIcon.gameObject.SetActive(hasIcon);
                if (hasIcon)
                    skillIcon.sprite = skillData.Icon;
            }

            if (iconPlaceholder != null)
                iconPlaceholder.SetActive(!hasIcon);
        }

        /// <summary>Sets skill type badge, name and description.</summary>
        private void SetupText(SkillData skillData)
        {
            if (skillTypeText != null)
                skillTypeText.text = skillData.SkillType.ToString().ToUpper();

            if (skillNameText != null)
                skillNameText.text = skillData.SkillName;

            if (descriptionText != null)
                descriptionText.text = skillData.Description;
        }

        /// <summary>Shows the cooldown badge only for skills with a cooldown.</summary>
        private void SetupCooldown(SkillData skillData)
        {
            bool hasCooldown = skillData.CooldownTurns > 0;

            if (cooldownContainer != null)
                cooldownContainer.SetActive(hasCooldown);

            if (cooldownText != null && hasCooldown)
                cooldownText.text = $"{skillData.CooldownTurns} turn cooldown";
        }

        /// <summary>Shows or hides the locked overlay based on the current evolution stage.</summary>
        private void SetupLockedState(bool isLocked, int requiredEvolutionStage)
        {
            if (lockedOverlay != null)
                lockedOverlay.SetActive(isLocked);

            if (lockedEvolutionText != null && isLocked)
                lockedEvolutionText.text = $"Unlocks at Evolution {requiredEvolutionStage}";
        }
    }
}
