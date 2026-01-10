using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    public enum SkillType
    {
        Passive,
        Basic,
        Normal,
        Special
    }

    public enum TargetType
    {
        Enemy,
        Self,
        Team,
        AllEnemies,
        AllAllies,
        Everyone
    }

    public enum EffectType
    {
        Damage,
        Heal,
        Buff,
        Debuff,
        StatusEffect
    }

    public enum StatScalingType
    {
        Attack,
        Defense,
        Health,
        Speed
    }

    [Serializable]
    public class SkillEffect
    {
        [Header("Effect Type")]
        public EffectType effectType;
        
        [Header("Status Effect (for Buff/Debuff)")]
        public StatusEffectType statusEffect = StatusEffectType.None;
        
        [Header("Scaling")]
        [Range(0f, 10f)] public float scalingMultiplier = 1f;
        public StatScalingType scalingStat = StatScalingType.Attack;
        
        [Header("Application")]
        [Range(0, 100)] public int baseChance = 100;
        public int turnDuration = 0;
        
        public bool IsValid()
        {
            if (effectType == EffectType.Buff && !statusEffect.IsBuff() && statusEffect != StatusEffectType.None)
                return false;
            
            if (effectType == EffectType.Debuff && !statusEffect.IsDebuff() && statusEffect != StatusEffectType.None)
                return false;
            
            return true;
        }
        
        public string GetEffectDescription()
        {
            if (statusEffect != StatusEffectType.None)
            {
                return $"{effectType}: {statusEffect} - {statusEffect.GetDescription()}";
            }
            return effectType.ToString();
        }
    }

    [CreateAssetMenu(fileName = "New Skill", menuName = "Soul Casters/Data/Skill Data")]
    public class SkillData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string skillName;
        [SerializeField] private SkillType skillType;
        [SerializeField] [TextArea(3, 5)] private string description;

        [Header("Targeting")]
        [SerializeField] private TargetType targetType;
        [SerializeField] private int numberOfTargets = 1;

        [Header("Energy")]
        [SerializeField] private int energyCost = 0;
        [SerializeField] private int energyRegenPerTurn = 0;

        [Header("Effects")]
        [SerializeField] private List<SkillEffect> effects = new List<SkillEffect>();

        [Header("QTE Configuration")]
        [SerializeField] private bool requiresQTE = false;
        [SerializeField] private string qteType = "None";
        [Range(1, 5)] [SerializeField] private int qteDifficulty = 1;
        [SerializeField] private float qteTimeLimit = 2f;

        [Header("Visuals & Audio")]
        [SerializeField] private Sprite icon;
        [SerializeField] private GameObject skillEffectPrefab;
        [SerializeField] private AudioClip castSound;
        [SerializeField] private AudioClip impactSound;

        [Header("Passive Trigger (Passive Skills Only)")]
        [SerializeField] private string triggerCondition;

        public string SkillName => skillName;
        public SkillType SkillType => skillType;
        public string Description => description;
        public TargetType TargetType => targetType;
        public int NumberOfTargets => numberOfTargets;
        public int EnergyCost => energyCost;
        public int EnergyRegenPerTurn => energyRegenPerTurn;
        public List<SkillEffect> Effects => effects;
        public bool RequiresQTE => requiresQTE;
        public string QteType => qteType;
        public int QteDifficulty => qteDifficulty;
        public float QteTimeLimit => qteTimeLimit;
        public Sprite Icon => icon;
        public GameObject SkillEffectPrefab => skillEffectPrefab;
        public AudioClip CastSound => castSound;
        public AudioClip ImpactSound => impactSound;
        public string TriggerCondition => triggerCondition;

        public bool CanUseSkill(int currentEnergy)
        {
            if (skillType == SkillType.Passive)
                return false;

            return currentEnergy >= energyCost;
        }

        private void OnValidate()
        {
            if (skillType == SkillType.Passive)
            {
                energyCost = 0;
            }

            if (skillType == SkillType.Basic)
            {
                energyCost = 0;
            }
        }
    }
}
