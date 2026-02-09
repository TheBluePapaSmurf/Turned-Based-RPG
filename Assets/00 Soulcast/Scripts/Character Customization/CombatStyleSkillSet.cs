using System;
using UnityEngine;
using Soulcast.Combat;
using Soulcast.Combat.Data;

namespace Soulcast.CharacterCustomization
{
    [Serializable]
    public class SkillSet
    {
        [Tooltip("Passive skill voor deze combat style")]
        public SkillData passiveSkill;
        
        [Tooltip("Basic attack skill (energie kosten: 0)")]
        public SkillData basicSkill;
        
        [Tooltip("Normal skill (energie kosten: 50-80)")]
        public SkillData normalSkill;
        
        [Tooltip("Special skill (energie kosten: 100+)")]
        public SkillData specialSkill;
    }

    [CreateAssetMenu(fileName = "CombatStyleSkillSet", menuName = "Soulcast/Character/Combat Style Skill Set")]
    public class CombatStyleSkillSet : ScriptableObject
    {
        [Header("Knight Skills")]
        [SerializeField] private SkillSet knightSkills;
        
        [Header("Berserker Skills")]
        [SerializeField] private SkillSet berserkerSkills;
        
        [Header("Assassin Skills")]
        [SerializeField] private SkillSet assassinSkills;
        
        [Header("Ranger Skills")]
        [SerializeField] private SkillSet rangerSkills;
        
        [Header("Wizard Skills")]
        [SerializeField] private SkillSet wizardSkills;
        
        [Header("Lancer Skills")]
        [SerializeField] private SkillSet lancerSkills;
        
        public SkillSet GetSkillSetForCombatStyle(CombatStyle combatStyle)
        {
            switch (combatStyle)
            {
                case CombatStyle.Knight:
                    return knightSkills;
                case CombatStyle.Berserker:
                    return berserkerSkills;
                case CombatStyle.Assassin:
                    return assassinSkills;
                case CombatStyle.Ranger:
                    return rangerSkills;
                case CombatStyle.Wizard:
                    return wizardSkills;
                case CombatStyle.Lancer:
                    return lancerSkills;
                default:
                    Debug.LogWarning($"Geen skill set gevonden voor combat style: {combatStyle}");
                    return null;
            }
        }
    }
}
