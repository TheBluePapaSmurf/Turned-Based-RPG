using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.UI
{
    public class SkillPanel : MonoBehaviour
    {
        [Header("Skill Buttons")]
        [SerializeField] private SkillButton passiveButton;
        [SerializeField] private SkillButton skillButton1;
        [SerializeField] private SkillButton skillButton2;
        [SerializeField] private SkillButton skillButton3;

        [Header("Settings")]
        [SerializeField] private GameObject panelRoot;

        private CombatantController currentCombatant;
        private List<SkillButton> skillButtons;
        private PlayerActionController actionController;

        private void Awake()
        {
            skillButtons = new List<SkillButton> { skillButton1, skillButton2, skillButton3 };
            Hide();
        }

        public void SetActionController(PlayerActionController controller)
        {
            actionController = controller;
        }

        public void ShowSkillsForCombatant(CombatantController combatant)
        {
            currentCombatant = combatant;

            if (combatant == null || combatant.Team != CombatTeam.Player)
            {
                Hide();
                return;
            }

            List<SkillData> skills = GetActiveSkills(combatant);
            
            Debug.Log($"SkillPanel: Showing skills for {combatant.Name} - Found {skills.Count} skills");

            if (passiveButton != null)
            {
                if (combatant.Monster.MonsterData.PassiveSkill != null)
                {
                    passiveButton.gameObject.SetActive(true);
                    passiveButton.Initialize(combatant.Monster.MonsterData.PassiveSkill, combatant);
                    passiveButton.SetAsPassive(true);
                    passiveButton.UpdateButton();
                    Debug.Log($"SkillPanel: Passive skill initialized - {combatant.Monster.MonsterData.PassiveSkill.SkillName}");
                }
                else
                {
                    passiveButton.gameObject.SetActive(false);
                }
            }

            for (int i = 0; i < skillButtons.Count; i++)
            {
                if (i < skills.Count && skills[i] != null)
                {
                    skillButtons[i].gameObject.SetActive(true);
                    skillButtons[i].Initialize(skills[i], combatant);
                    skillButtons[i].SetAsPassive(false);
                    
                    if (actionController != null)
                    {
                        skillButtons[i].OnSkillSelected = actionController.OnSkillButtonClicked;
                        Debug.Log($"SkillPanel: Linked button {i} ({skills[i].SkillName}) to PlayerActionController");
                    }
                    else
                    {
                        Debug.LogWarning($"SkillPanel: ActionController is NULL! Cannot link button {i}");
                    }
                    
                    skillButtons[i].UpdateButton();
                }
                else
                {
                    skillButtons[i].gameObject.SetActive(false);
                }
            }

            Show();
        }

        private List<SkillData> GetActiveSkills(CombatantController combatant)
        {
            List<SkillData> skills = new List<SkillData>();

            Debug.Log($"[SkillPanel] Getting skills for {combatant.Name}:");
            Debug.Log($"[SkillPanel]   MonsterData: {(combatant.Monster.MonsterData != null ? "OK" : "NULL")}");
            if (combatant.Monster.MonsterData != null)
            {
                Debug.Log($"[SkillPanel]   BasicSkill: {(combatant.Monster.MonsterData.BasicSkill != null ? combatant.Monster.MonsterData.BasicSkill.SkillName : "NULL")}");
                Debug.Log($"[SkillPanel]   NormalSkill: {(combatant.Monster.MonsterData.NormalSkill != null ? combatant.Monster.MonsterData.NormalSkill.SkillName : "NULL")}");
                Debug.Log($"[SkillPanel]   SpecialSkill: {(combatant.Monster.MonsterData.SpecialSkill != null ? combatant.Monster.MonsterData.SpecialSkill.SkillName : "NULL")}");
            }

            if (combatant.Monster.MonsterData.BasicSkill != null)
                skills.Add(combatant.Monster.MonsterData.BasicSkill);

            if (combatant.Monster.MonsterData.NormalSkill != null)
                skills.Add(combatant.Monster.MonsterData.NormalSkill);

            if (combatant.Monster.MonsterData.SpecialSkill != null)
                skills.Add(combatant.Monster.MonsterData.SpecialSkill);

            return skills;
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        public void Show()
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);
        }

        public void UpdateButtons()
        {
            if (passiveButton != null && passiveButton.gameObject.activeSelf)
            {
                passiveButton.UpdateButton();
            }

            foreach (var button in skillButtons)
            {
                if (button.gameObject.activeSelf)
                {
                    button.UpdateButton();
                }
            }
        }

        public void HideAllTooltips()
        {
            if (passiveButton != null)
            {
                passiveButton.HideTooltip();
            }

            foreach (var button in skillButtons)
            {
                if (button != null)
                {
                    button.HideTooltip();
                }
            }
        }
    }
}
