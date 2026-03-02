using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.Core
{
    public class MeleeImpactDamageHandler : MonoBehaviour
    {
        private static MeleeImpactDamageHandler instance;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }

        private void OnEnable()
        {
            CombatEvents.OnMeleeImpact += HandleMeleeImpact;
        }

        private void OnDisable()
        {
            CombatEvents.OnMeleeImpact -= HandleMeleeImpact;
        }

        private void HandleMeleeImpact(CombatantController attacker, CombatantController target, SkillData skill)
        {
            if (attacker == null || target == null || skill == null)
                return;

            var effects = skill.GetEffects(attacker.Monster.Element);

            foreach (var effect in effects)
            {
                if (effect.effectType == EffectType.Damage)
                {
                    int damage = CalculateDamage(attacker, target, effect, out bool isCritical);
                    int passiveBonus = CalculatePassiveDamageBonus(attacker, target);
                    int totalDamage = damage + passiveBonus;

                    target.TakeDamage(totalDamage);
                    
                    CombatEvents.RaiseDamageDealt(attacker, target, skill, totalDamage, isCritical);
                }
            }
        }

        private int CalculateDamage(CombatantController attacker, CombatantController target, SkillEffect effect, out bool isCritical)
        {
            float baseDamage = CalculateBaseDamage(attacker, effect);
            
            isCritical = RollCriticalHit(attacker);
            if (isCritical)
            {
                baseDamage *= 1f + (attacker.Monster.Stats.FinalStats.criticalDamage / 100f);
            }

            float elementMultiplier = CalculateElementMultiplier(attacker, target);
            baseDamage *= elementMultiplier;

            float defense = target.Monster.Stats.FinalStats.defense;
            float damageReduction = defense / (defense + 1000f);
            float finalDamage = baseDamage * (1f - damageReduction);

            return Mathf.Max(1, Mathf.RoundToInt(finalDamage));
        }

        /// <summary>
        /// Checks if the attacker has a WhenHPHigherThanEnemy passive and, when the condition
        /// is met, returns bonus true damage scaled off the attacker's MAX HP.
        /// </summary>
        private int CalculatePassiveDamageBonus(CombatantController attacker, CombatantController target)
        {
            SkillData passiveSkill = attacker.Monster.MonsterData.PassiveSkill;
            if (passiveSkill == null)
                return 0;

            if (passiveSkill.PassiveTrigger != PassiveTriggerType.WhenHPHigherThanEnemy)
                return 0;

            float attackerHpPercent = attacker.Monster.Stats.HPPercent;
            float targetHpPercent = target.Monster.Stats.HPPercent;

            if (attackerHpPercent <= targetHpPercent)
                return 0;

            // Sum all Damage effects in the passive, scaling off the attacker's MAX HP
            float bonusDamage = 0f;
            foreach (SkillEffect passiveEffect in passiveSkill.Effects)
            {
                if (passiveEffect.effectType != EffectType.Damage)
                    continue;

                float maxHp = attacker.Monster.Stats.MaxHealth;
                bonusDamage += maxHp * passiveEffect.scalingMultiplier;
            }

            return Mathf.RoundToInt(bonusDamage);
        }

        private float CalculateBaseDamage(CombatantController caster, SkillEffect effect)
        {
            float statValue = effect.scalingStat switch
            {
                StatScalingType.Attack => caster.Monster.Stats.FinalStats.attack,
                StatScalingType.Defense => caster.Monster.Stats.FinalStats.defense,
                StatScalingType.Health => caster.Monster.Stats.FinalStats.healthPoints,
                StatScalingType.Speed => caster.Monster.Stats.FinalStats.speed,
                StatScalingType.CriticalRate => caster.Monster.Stats.FinalStats.criticalRate,
                StatScalingType.CriticalDamage => caster.Monster.Stats.FinalStats.criticalDamage,
                StatScalingType.Accuracy => caster.Monster.Stats.FinalStats.accuracy,
                StatScalingType.Resistance => caster.Monster.Stats.FinalStats.resistance,
                _ => caster.Monster.Stats.FinalStats.attack
            };

            return statValue * effect.scalingMultiplier;
        }

        private bool RollCriticalHit(CombatantController caster)
        {
            float critRate = caster.Monster.Stats.FinalStats.criticalRate;
            return Random.value * 100f < critRate;
        }

        private float CalculateElementMultiplier(CombatantController caster, CombatantController target)
        {
            var casterElement = caster.Monster.Element;
            var targetElement = target.Monster.Element;

            if (casterElement == ElementType.Neutral || targetElement == ElementType.Neutral)
            {
                return GameConstants.Elements.NeutralMultiplier;
            }

            if (HasElementAdvantage(casterElement, targetElement))
            {
                return GameConstants.Elements.AdvantageMultiplier;
            }

            if (HasElementAdvantage(targetElement, casterElement))
            {
                return GameConstants.Elements.DisadvantageMultiplier;
            }

            return GameConstants.Elements.NeutralMultiplier;
        }

        private bool HasElementAdvantage(ElementType attacker, ElementType defender)
        {
            return (attacker, defender) switch
            {
                (ElementType.Fire, ElementType.Wind) => true,
                (ElementType.Water, ElementType.Fire) => true,
                (ElementType.Earth, ElementType.Water) => true,
                (ElementType.Wind, ElementType.Earth) => true,
                (ElementType.Light, ElementType.Dark) => true,
                (ElementType.Dark, ElementType.Light) => true,
                _ => false
            };
        }
    }
}
