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
                    float passiveMultiplier = CalculatePassiveDamageMultiplier(attacker, target);
                    int multipliedDamage = Mathf.Max(1, Mathf.RoundToInt(damage * passiveMultiplier));
                    int passiveBonus = CalculatePassiveDamageBonus(attacker, target);
                    int totalDamage = multipliedDamage + passiveBonus;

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
        /// Geeft een multiplicatieve damage multiplier terug op basis van Buff (AttackBuff) passive effects.
        /// Wanneer de passive trigger actief is en een Buff/AttackBuff effect aanwezig is,
        /// wordt de scalingMultiplier als directe damage multiplier toegepast (bijv. 2.0 = x2 damage).
        /// </summary>
        private float CalculatePassiveDamageMultiplier(CombatantController attacker, CombatantController target)
        {
            SkillData passiveSkill = attacker.Monster.MonsterData.PassiveSkill;
            if (passiveSkill == null)
                return 1f;

            ElementType attackerElement = attacker.Monster.Element;
            float attackerHpPercent = attacker.Monster.Stats.HPPercent;
            float targetHpPercent = target.Monster.Stats.HPPercent;

            bool conditionMet = passiveSkill.GetPassiveTrigger(attackerElement) switch
            {
                PassiveTriggerType.WhenHPHigherThanEnemy => attackerHpPercent > targetHpPercent,
                PassiveTriggerType.WhenHPLowerThanEnemy => attackerHpPercent < targetHpPercent,
                _ => false
            };

            if (!conditionMet)
                return 1f;

            float multiplier = 1f;
            foreach (SkillEffect passiveEffect in passiveSkill.GetEffects(attackerElement))
            {
                if (passiveEffect.effectType == EffectType.Buff && passiveEffect.statusEffect == StatusEffectType.AttackBuff)
                {
                    multiplier *= passiveEffect.scalingMultiplier;
                }
            }

            if (multiplier != 1f)
                Debug.Log($"[MeleeImpactDamageHandler] Passive multiplier active on {attacker.Name}: x{multiplier}");

            return multiplier;
        }

        /// <summary>
        /// Geeft flat bonus schade terug op basis van Damage passive effects.
        /// </summary>
        private int CalculatePassiveDamageBonus(CombatantController attacker, CombatantController target)
        {
            SkillData passiveSkill = attacker.Monster.MonsterData.PassiveSkill;
            if (passiveSkill == null)
                return 0;

            ElementType attackerElement = attacker.Monster.Element;
            float attackerHpPercent = attacker.Monster.Stats.HPPercent;
            float targetHpPercent = target.Monster.Stats.HPPercent;

            bool conditionMet = passiveSkill.GetPassiveTrigger(attackerElement) switch
            {
                PassiveTriggerType.WhenHPHigherThanEnemy => attackerHpPercent > targetHpPercent,
                PassiveTriggerType.WhenHPLowerThanEnemy => attackerHpPercent < targetHpPercent,
                _ => false
            };

            if (!conditionMet)
                return 0;

            float bonusDamage = 0f;
            foreach (SkillEffect passiveEffect in passiveSkill.GetEffects(attackerElement))
            {
                if (passiveEffect.effectType != EffectType.Damage)
                    continue;

                float statValue = passiveEffect.scalingStat switch
                {
                    StatScalingType.Attack => attacker.Monster.Stats.FinalStats.attack,
                    StatScalingType.Defense => attacker.Monster.Stats.FinalStats.defense,
                    StatScalingType.Health => attacker.Monster.Stats.MaxHealth,
                    StatScalingType.Speed => attacker.Monster.Stats.FinalStats.speed,
                    StatScalingType.CriticalRate => attacker.Monster.Stats.FinalStats.criticalRate,
                    StatScalingType.CriticalDamage => attacker.Monster.Stats.FinalStats.criticalDamage,
                    StatScalingType.Accuracy => attacker.Monster.Stats.FinalStats.accuracy,
                    StatScalingType.Resistance => attacker.Monster.Stats.FinalStats.resistance,
                    _ => attacker.Monster.Stats.FinalStats.attack
                };

                bonusDamage += statValue * passiveEffect.scalingMultiplier;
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
