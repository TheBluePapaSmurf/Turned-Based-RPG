using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;
using Soulcast.Combat.Data;
using Soulcast.Combat;

namespace Soulcast.Inventory.UI
{
    public class MonsterSkillSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public event Action<MonsterSkillSlot, SkillData> OnPointerEnterEvent;
        public event Action<MonsterSkillSlot, SkillData> OnPointerExitEvent;

        [Header("UI References")]
        [SerializeField] private Image skillIcon;
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private GameObject emptyState;

        private SkillData currentSkill;
        private ElementType currentElementType = ElementType.Neutral;

        public ElementType CurrentElementType => currentElementType;

        public void SetSkill(SkillData skill, ElementType elementType = ElementType.Neutral)
        {
            currentSkill = skill;
            currentElementType = elementType;

            if (skill == null)
            {
                ShowEmptyState();
            }
            else
            {
                ShowSkill(skill, elementType);
            }
        }

        private void ShowSkill(SkillData skill, ElementType elementType)
        {
            if (emptyState != null)
                emptyState.SetActive(false);

            if (skillIcon != null)
            {
                skillIcon.enabled = true;
                skillIcon.sprite = skill.GetIcon(elementType);
            }

            if (skillNameText != null)
            {
                skillNameText.text = skill.GetSkillName(elementType);
            }
        }

        private void ShowEmptyState()
        {
            if (emptyState != null)
                emptyState.SetActive(true);

            if (skillIcon != null)
                skillIcon.enabled = false;

            if (skillNameText != null)
                skillNameText.text = "Empty";
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnPointerEnterEvent?.Invoke(this, currentSkill);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnPointerExitEvent?.Invoke(this, currentSkill);
        }
    }
}
