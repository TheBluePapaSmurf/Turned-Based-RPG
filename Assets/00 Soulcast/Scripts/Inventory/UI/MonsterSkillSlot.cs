using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;
using Soulcast.Combat.Data;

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

        public void SetSkill(SkillData skill)
        {
            currentSkill = skill;

            if (skill == null)
            {
                ShowEmptyState();
            }
            else
            {
                ShowSkill(skill);
            }
        }

        private void ShowSkill(SkillData skill)
        {
            if (emptyState != null)
                emptyState.SetActive(false);

            if (skillIcon != null)
            {
                skillIcon.enabled = true;
                skillIcon.sprite = skill.Icon;
            }

            if (skillNameText != null)
            {
                skillNameText.text = skill.SkillName;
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
