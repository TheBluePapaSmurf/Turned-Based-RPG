using System;
using System.Collections.Generic;
using UnityEngine;
using Soulcast.Combat.QTE;
using Soulcast.Combat.VFX;

namespace Soulcast.Combat.Data
{
    public enum SkillType
    {
        Passive,
        Basic,
        Normal,
        Special
    }

    public enum SkillRangeType
    {
        Ranged,
        Melee
    }

    public enum TargetType
    {
        Enemy,
        Self,
        Team,
        AllEnemies,
        AllAllies,
        Everyone,
        LowestHPAlly,
        HighestHPAlly
    }

    public enum EffectType
    {
        Damage,
        Heal,
        Buff,
        Debuff,
        StatusEffect,
        Cleanse
    }

    public enum StatScalingType
    {
        Attack,
        Defense,
        Health,
        Speed,
        CriticalRate,
        CriticalDamage,
        Accuracy,
        Resistance
    }

    public enum PassiveTriggerType
    {
        AlwaysActive,
        OnBattleStart,
        OnTurnStart,
        OnTurnEnd,
        WhenAttacked,
        WhenAttacking,
        OnKill,
        OnAllyDeath,
        WhenHPHigh,
        WhenHPLow,
        WhenFullHP,
        WhenCriticalHP
    }

    [Flags]
    public enum CombatStyleFilter
    {
        None = 0,
        Knight = 1 << 0,
        Berserker = 1 << 1,
        Assassin = 1 << 2,
        Ranger = 1 << 3,
        Wizard = 1 << 4,
        Lancer = 1 << 5,
        All = Knight | Berserker | Assassin | Ranger | Wizard | Lancer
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
        
        [Header("Stacking")]
        public bool canStack = false;
        [Range(1, 99)] public int maxStacks = 1;
        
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
        [ReadOnly]
        [SerializeField] private string skillId;
        [Tooltip("Basis naam (wordt overschreven door elemental variants indien aanwezig)")]
        [SerializeField] private string skillName;
        [SerializeField] private SkillType skillType;
        [Tooltip("Basis beschrijving (wordt overschreven door elemental variants indien aanwezig)")]
        [SerializeField] [TextArea(3, 5)] private string description;

        [Header("Elemental Variants (Optioneel)")]
        [Tooltip("Elemental skill variants - past naam, beschrijving, icon, VFX en effects aan per element")]
        [SerializeField] private ElementalSkillVariantData elementalVariants;

        [Header("Combat Style Compatibility")]
        [Tooltip("Welke combat styles kunnen deze skill gebruiken (selecteer meerdere voor universal skills)")]
        [SerializeField] private CombatStyleFilter allowedCombatStyles = CombatStyleFilter.All;

        [Header("Targeting")]
        [SerializeField] private TargetType targetType;
        [SerializeField] private int numberOfTargets = 1;
        [SerializeField] private SkillRangeType rangeType = SkillRangeType.Ranged;

        [Header("Multi-Hit Configuration")]
        [Tooltip("Aantal keren dat deze skill damage/effects toepast (1 = single hit, 5 = vijf hits)")]
        [Range(1, 10)]
        [SerializeField] private int numberOfHits = 1;

        [Header("Energy")]
        [SerializeField] private int energyCost = 0;
        [SerializeField] private int energyRegenPerTurn = 0;

        [Header("Effects")]
        [SerializeField] private List<SkillEffect> effects = new List<SkillEffect>();

        [Header("QTE Configuration")]
        [Tooltip("Bepaal of deze skill een QTE (Quick Time Event) vereist")]
        [SerializeField] private bool requiresQTE = false;
        [Tooltip("Type QTE event voor deze skill")]
        [SerializeField] private QTEType qteType = QTEType.None;
        [Range(1, 5)] [SerializeField] private int qteDifficulty = 1;
        [SerializeField] private float qteTimeLimit = 2f;
        [Tooltip("Unique Meta ID voor animation events (bijv. 'Fireball_QTE1')")]
        [SerializeField] private string qteMetaId = "";

        [Header("Cinematic Configuration")]
        [Tooltip("Gebruik een cinematic camera tijdens deze skill")]
        [SerializeField] private bool useCinematic = false;
        [Tooltip("Unique ID van de cinematic (bijv. 'DragonBreath_CloseUp')")]
        [SerializeField] private string cinematicId = "";
        [Tooltip("Naam van de bone om op te focussen (leeg = root)")]
        [SerializeField] private string targetBoneName = "";
        [Tooltip("Custom blend duration voor deze cinematic")]
        [SerializeField] private bool useCustomBlendDuration = false;
        [SerializeField] [Range(0f, 2f)] private float customBlendDuration = 0.5f;
        [Tooltip("Trigger camera shake bij impact")]
        [SerializeField] private bool useCameraShake = false;
        [SerializeField] [Range(0f, 5f)] private float shakeAmplitude = 1f;

        [Header("Visuals")]
        [Tooltip("Standaard icon (wordt overschreven door elemental variant indien aanwezig)")]
        [SerializeField] private Sprite icon;

        [Header("VFX Configuration")]
        [Tooltip("Standaard VFX configuratie (gebruikt wanneer geen elemental variant beschikbaar is)")]
        [SerializeField] private VFXConfigurationData vfxConfiguration;

        [Header("Passive Trigger (Passive Skills Only)")]
        [SerializeField] private PassiveTriggerType passiveTrigger = PassiveTriggerType.AlwaysActive;
        [SerializeField] [Range(0, 100)] private int hpThresholdPercent = 50;

        public string SkillId => skillId;
        public string SkillName => skillName;
        public SkillType SkillType => skillType;
        public string Description => description;
        public CombatStyleFilter AllowedCombatStyles => allowedCombatStyles;
        public TargetType TargetType => targetType;
        public int NumberOfTargets => numberOfTargets;
        public SkillRangeType RangeType => rangeType;
        public int NumberOfHits => numberOfHits;
        public int EnergyCost => energyCost;
        public int EnergyRegenPerTurn => energyRegenPerTurn;
        public List<SkillEffect> Effects => effects;
        public bool RequiresQTE => requiresQTE;
        public QTEType QteType => qteType;
        public int QteDifficulty => qteDifficulty;
        public float QteTimeLimit => qteTimeLimit;
        public string QteMetaId => qteMetaId;
        public Sprite Icon => icon;
        public VFXConfigurationData VFXConfiguration => vfxConfiguration;
        public ElementalSkillVariantData ElementalVariants => elementalVariants;
        public PassiveTriggerType PassiveTrigger => passiveTrigger;
        public int HpThresholdPercent => hpThresholdPercent;
        public bool UseCinematic => useCinematic;
        public string CinematicId => cinematicId;
        public string TargetBoneName => targetBoneName;
        public float BlendDuration => useCustomBlendDuration ? customBlendDuration : 0.5f;
        public bool UseCameraShake => useCameraShake;
        public float ShakeAmplitude => shakeAmplitude;

        public string GetSkillName(ElementType elementType = ElementType.Neutral)
        {
            if (elementalVariants != null)
            {
                return elementalVariants.GetSkillName(elementType, skillName);
            }
            return skillName;
        }

        public string GetDescription(ElementType elementType = ElementType.Neutral)
        {
            if (elementalVariants != null)
            {
                return elementalVariants.GetDescription(elementType, description);
            }
            return description;
        }

        public Sprite GetIcon(ElementType elementType = ElementType.Neutral)
        {
            if (elementalVariants != null)
            {
                return elementalVariants.GetIcon(elementType, icon);
            }
            return icon;
        }

        public VFXConfigurationData GetVFXConfiguration(ElementType elementType = ElementType.Neutral)
        {
            if (elementalVariants != null)
            {
                var elementalVFX = elementalVariants.GetVFXConfiguration(elementType);
                if (elementalVFX != null)
                    return elementalVFX;
            }
            
            return vfxConfiguration;
        }

        public List<SkillEffect> GetEffects(ElementType elementType = ElementType.Neutral)
        {
            if (elementalVariants != null)
            {
                return elementalVariants.GetEffects(elementType, effects);
            }
            return effects;
        }

        public string TriggerCondition
        {
            get
            {
                return passiveTrigger switch
                {
                    PassiveTriggerType.WhenHPHigh => $"When HP > {hpThresholdPercent}%",
                    PassiveTriggerType.WhenHPLow => $"When HP < {hpThresholdPercent}%",
                    PassiveTriggerType.AlwaysActive => "Always Active",
                    PassiveTriggerType.OnBattleStart => "At Battle Start",
                    PassiveTriggerType.OnTurnStart => "At Turn Start",
                    PassiveTriggerType.OnTurnEnd => "At Turn End",
                    PassiveTriggerType.WhenAttacked => "When Attacked",
                    PassiveTriggerType.WhenAttacking => "When Attacking",
                    PassiveTriggerType.OnKill => "On Kill",
                    PassiveTriggerType.OnAllyDeath => "On Ally Death",
                    PassiveTriggerType.WhenFullHP => "When HP = 100%",
                    PassiveTriggerType.WhenCriticalHP => "When HP < 25%",
                    _ => "Unknown"
                };
            }
        }

        public bool CanUseSkill(int currentEnergy)
        {
            if (skillType == SkillType.Passive)
                return false;

            return currentEnergy >= energyCost;
        }

        public bool IsCompatibleWithCombatStyle(CombatStyle combatStyle)
        {
            CombatStyleFilter styleFlag = ConvertCombatStyleToFilter(combatStyle);
            return (allowedCombatStyles & styleFlag) != 0;
        }

        private CombatStyleFilter ConvertCombatStyleToFilter(CombatStyle combatStyle)
        {
            return combatStyle switch
            {
                CombatStyle.Knight => CombatStyleFilter.Knight,
                CombatStyle.Berserker => CombatStyleFilter.Berserker,
                CombatStyle.Assassin => CombatStyleFilter.Assassin,
                CombatStyle.Ranger => CombatStyleFilter.Ranger,
                CombatStyle.Wizard => CombatStyleFilter.Wizard,
                CombatStyle.Lancer => CombatStyleFilter.Lancer,
                _ => CombatStyleFilter.None
            };
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(skillId))
            {
                GenerateUniqueId();
            }

            if (skillType == SkillType.Passive)
            {
                energyCost = 0;
                requiresQTE = false;
            }

            if (skillType == SkillType.Basic)
            {
                energyCost = 0;
            }

            if (!requiresQTE)
            {
                qteType = QTEType.None;
            }
            else if (qteType == QTEType.None && requiresQTE)
            {
                qteType = QTEType.Tapping;
            }

            if (requiresQTE)
            {
                qteDifficulty = Mathf.Clamp(qteDifficulty, 1, 5);
                qteTimeLimit = Mathf.Max(qteTimeLimit, 0.5f);
            }
        }

        private void Reset()
        {
            GenerateUniqueId();
        }

        private void GenerateUniqueId()
        {
            skillId = $"SKILL_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}
