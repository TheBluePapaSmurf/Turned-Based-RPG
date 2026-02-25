using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;
using Soulcast.Combat.Data;
using Soulcast.Combat.Utilities;
using Soulcast.Combat;

namespace Soulcast.UI
{
    public class SkillIconButton : MonoBehaviour, IPointerClickHandler
    {
        [Header("References")]
        [SerializeField] private Image skillIconImage;
        [SerializeField] private TextMeshProUGUI skillLevelText;
        [SerializeField] private GameObject emptySlotIndicator;

        private SkillData skillData;
        private ElementType elementType;

        public event Action<SkillData> OnSkillIconClicked;

        public SkillData SkillData => skillData;
        public ElementType ElementType => elementType;

        public void SetSkill(SkillData skill, ElementType element = ElementType.Neutral)
        {
            skillData = skill;
            elementType = element;

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (skillData == null)
            {
                ShowEmptySlot();
                return;
            }

            if (skillIconImage != null)
            {
                Sprite icon = skillData.GetIcon(elementType);
                if (icon != null)
                {
                    skillIconImage.sprite = icon;
                    skillIconImage.enabled = true;
                }
                else
                {
                    skillIconImage.enabled = false;
                }
            }

            if (skillLevelText != null)
            {
                int currentLevel = SkillLevelUtility.GetCurrentSkillLevel(skillData);
                skillLevelText.text = $"Lvl. {currentLevel}";
                skillLevelText.gameObject.SetActive(true);
            }

            if (emptySlotIndicator != null)
                emptySlotIndicator.SetActive(false);
        }

        private void ShowEmptySlot()
        {
            if (skillIconImage != null)
                skillIconImage.enabled = false;

            if (skillLevelText != null)
                skillLevelText.gameObject.SetActive(false);

            if (emptySlotIndicator != null)
                emptySlotIndicator.SetActive(true);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (skillData != null)
            {
                OnSkillIconClicked?.Invoke(skillData);
            }
        }

        public void UpdateLevel()
        {
            if (skillData != null && skillLevelText != null)
            {
                int currentLevel = SkillLevelUtility.GetCurrentSkillLevel(skillData);
                skillLevelText.text = $"Lvl. {currentLevel}";
            }
        }
    }
}
