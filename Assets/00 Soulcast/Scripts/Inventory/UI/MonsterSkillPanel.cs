using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Combat;

namespace Soulcast.Inventory.UI
{
    public class MonsterSkillPanel : MonoBehaviour
    {
        [Header("Skill Slots")]
        [SerializeField] private MonsterSkillSlot passiveSkillSlot;
        [SerializeField] private MonsterSkillSlot basicSkillSlot;
        [SerializeField] private MonsterSkillSlot normalSkillSlot;
        [SerializeField] private MonsterSkillSlot specialSkillSlot;

        [Header("Skill Tooltip")]
        [SerializeField] private GameObject skillTooltip;
        [SerializeField] private SkillTooltipUI tooltipUI;

        private List<MonsterSkillSlot> allSkillSlots = new List<MonsterSkillSlot>();

        private void Awake()
        {
            InitializeSkillSlots();
            
            if (skillTooltip != null)
                skillTooltip.SetActive(false);
        }

        private void InitializeSkillSlots()
        {
            allSkillSlots.Clear();
            
            if (passiveSkillSlot != null) allSkillSlots.Add(passiveSkillSlot);
            if (basicSkillSlot != null) allSkillSlots.Add(basicSkillSlot);
            if (normalSkillSlot != null) allSkillSlots.Add(normalSkillSlot);
            if (specialSkillSlot != null) allSkillSlots.Add(specialSkillSlot);

            foreach (var slot in allSkillSlots)
            {
                slot.OnPointerEnterEvent += OnSkillSlotHoverEnter;
                slot.OnPointerExitEvent += OnSkillSlotHoverExit;
            }
        }

        public void UpdateSkills(MonsterInstance monster)
        {
            if (monster == null)
            {
                ClearSkills();
                return;
            }

            var data = monster.MonsterData;
            ElementType elementType = monster.Element;
            
            Debug.Log($"[MonsterSkillPanel] Updating skills for {monster.MonsterName} (Element: {elementType}):");
            Debug.Log($"[MonsterSkillPanel]   PassiveSkill: {(data.PassiveSkill != null ? data.PassiveSkill.GetSkillName(elementType) : "NULL")}");
            Debug.Log($"[MonsterSkillPanel]   BasicSkill: {(data.BasicSkill != null ? data.BasicSkill.GetSkillName(elementType) : "NULL")}");
            Debug.Log($"[MonsterSkillPanel]   NormalSkill: {(data.NormalSkill != null ? data.NormalSkill.GetSkillName(elementType) : "NULL")}");
            Debug.Log($"[MonsterSkillPanel]   SpecialSkill: {(data.SpecialSkill != null ? data.SpecialSkill.GetSkillName(elementType) : "NULL")}");

            if (passiveSkillSlot != null)
                passiveSkillSlot.SetSkill(data.PassiveSkill, elementType);
            
            if (basicSkillSlot != null)
                basicSkillSlot.SetSkill(data.BasicSkill, elementType);
            
            if (normalSkillSlot != null)
                normalSkillSlot.SetSkill(data.NormalSkill, elementType);
            
            if (specialSkillSlot != null)
                specialSkillSlot.SetSkill(data.SpecialSkill, elementType);
        }

        private void ClearSkills()
        {
            foreach (var slot in allSkillSlots)
            {
                slot.SetSkill(null);
            }
        }

        private void OnSkillSlotHoverEnter(MonsterSkillSlot slot, SkillData skill)
        {
            if (skill != null && skillTooltip != null && tooltipUI != null)
            {
                skillTooltip.SetActive(true);
                ElementType elementType = slot.CurrentElementType;
                tooltipUI.ShowSkill(skill, elementType);
                PositionTooltipNearSlot(slot);
            }
        }

        private void OnSkillSlotHoverExit(MonsterSkillSlot slot, SkillData skill)
        {
            if (skillTooltip != null)
            {
                skillTooltip.SetActive(false);
            }
        }

        private void PositionTooltipNearSlot(MonsterSkillSlot slot)
        {
            if (skillTooltip == null || slot == null) return;

            RectTransform tooltipRect = skillTooltip.GetComponent<RectTransform>();
            RectTransform slotRect = slot.GetComponent<RectTransform>();

            if (tooltipRect == null || slotRect == null) return;

            Vector3 slotPosition = slotRect.position;
            tooltipRect.position = slotPosition + new Vector3(-200f, 100f, 0f);
        }

        private void OnDestroy()
        {
            foreach (var slot in allSkillSlots)
            {
                slot.OnPointerEnterEvent -= OnSkillSlotHoverEnter;
                slot.OnPointerExitEvent -= OnSkillSlotHoverExit;
            }
        }
    }
}
