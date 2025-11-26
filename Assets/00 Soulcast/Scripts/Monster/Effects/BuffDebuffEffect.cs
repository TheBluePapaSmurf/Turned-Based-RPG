using UnityEngine;
using System.Collections.Generic;

namespace Soulcast.MonsterSystem
{
    [CreateAssetMenu(fileName = "New Buff Debuff Effect", menuName = "Monster System/Buff Debuff Effect")]
    public class BuffDebuffEffect : ScriptableObject
    {
        [Header("Basic Information")]
        public string effectName;

        [TextArea(2, 4)]
        public string description;

        public EffectType effectType;
        public EffectCategory category;

        [Header("Visual")]
        public Sprite icon;
        public Color effectColor = Color.white;
        public GameObject visualEffectPrefab;

        [Header("Duration")]
        public int duration = 3;
        public bool isPermanent = false;

        [Tooltip("If true, effect stacks when applied multiple times")]
        public bool canStack = false;

        [Header("Stat Modifications")]
        public List<StatModifierData> statModifiers = new List<StatModifierData>();

        [Header("Status Conditions")]
        public bool preventsAction = false;

        [Header("Damage/Heal Over Time (Percentage of Max HP)")]
        [Range(0f, 50f)]
        [Tooltip("Percentage of target's MAX HP dealt as damage per turn (0-50%)")]
        public float damagePerTurnPercent = 0f;

        [Range(0f, 25f)]
        [Tooltip("Percentage of target's MAX HP healed per turn (0-25%)")]
        public float healPerTurnPercent = 0f;

        [Header("Flat Damage/Heal Over Time (Optional)")]
        [Tooltip("Fixed damage per turn (used if damagePerTurnPercent is 0)")]
        public int damagePerTurnFlat = 0;

        [Tooltip("Fixed heal per turn (used if healPerTurnPercent is 0)")]
        public int healPerTurnFlat = 0;

        [Header("Special Properties")]
        public bool clearsOnDamage = false;
        public bool clearsOnAction = false;
        public int maxStacks = 1;

        [Header("Resistance & Immunity")]
        public List<ElementType> resistantElements = new List<ElementType>();
        public List<BuffDebuffEffect> preventsEffects = new List<BuffDebuffEffect>();

        public void ApplyTo(Monster target)
        {
            if (target == null) return;

            if (resistantElements.Contains(target.EntityData.GetCurrentElement()))
            {
                Debug.Log($"🛡️ {target.EntityData.entityName} resists {effectName} due to {target.EntityData.GetCurrentElement()} element!");
                return;
            }

            target.AddBuffDebuffEffect(this);
            Debug.Log($"✨ {effectName} applied to {target.EntityData.entityName}");
        }

        public void RemoveFrom(Monster target)
        {
            if (target == null) return;

            target.RemoveBuffDebuffEffect(this);
            Debug.Log($"💨 {effectName} removed from {target.EntityData.entityName}");
        }

        public string GetDisplayText()
        {
            List<string> effects = new List<string>();

            foreach (var modifier in statModifiers)
            {
                effects.Add(modifier.GetDisplayText());
            }

            if (damagePerTurnPercent > 0)
                effects.Add($"{damagePerTurnPercent:F1}% max HP damage per turn");
            else if (damagePerTurnFlat > 0)
                effects.Add($"{damagePerTurnFlat} damage per turn");

            if (healPerTurnPercent > 0)
                effects.Add($"{healPerTurnPercent:F1}% max HP healing per turn");
            else if (healPerTurnFlat > 0)
                effects.Add($"{healPerTurnFlat} healing per turn");

            if (preventsAction)
                effects.Add("Cannot act");

            return string.Join(", ", effects);
        }
    }

    [System.Serializable]
    public class StatModifierData
    {
        public StatType statType;
        public int modifierAmount;

        [Tooltip("If true, modifierAmount is a percentage. If false, it's a flat amount.")]
        public bool isPercentage = false;

        public int CalculateModifierValue(int baseStat)
        {
            if (isPercentage)
            {
                return Mathf.RoundToInt(baseStat * (modifierAmount / 100f));
            }
            else
            {
                return modifierAmount;
            }
        }

        public string GetDisplayText()
        {
            string prefix = modifierAmount >= 0 ? "+" : "";
            string suffix = isPercentage ? "%" : "";
            string statName = GetStatDisplayName();

            return $"{prefix}{modifierAmount}{suffix} {statName}";
        }

        private string GetStatDisplayName()
        {
            return statType switch
            {
                StatType.Attack => "ATK",
                StatType.Defense => "DEF",
                StatType.Speed => "SPD",
                StatType.HP => "HP",
                StatType.Energy => "Energy",
                _ => statType.ToString()
            };
        }
    }

    public enum EffectType
    {
        Buff,
        Debuff,
        Neutral
    }

    public enum EffectCategory
    {
        StatModifier,
        StatusCondition,
        Healing,
        Protection,
        Control
    }
}
