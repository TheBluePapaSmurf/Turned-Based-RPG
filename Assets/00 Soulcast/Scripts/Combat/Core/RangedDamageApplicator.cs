using UnityEngine;
using Soulcast.Combat.Data;
using System.Collections.Generic;
using System.Linq;

namespace Soulcast.Combat.Core
{
    /// <summary>
    /// Defers ranged skill hit application until animation events fire via SKILL_HIT.
    /// Mirrors the MeleeDamageApplicator pattern for ranged attacks.
    /// </summary>
    public class RangedDamageApplicator : MonoBehaviour
    {
        private Dictionary<string, RangedSkillContext> pendingRangedSkills = new Dictionary<string, RangedSkillContext>();

        private class RangedSkillContext
        {
            public CombatantController caster;
            public List<CombatantController> targets;
            public SkillData skill;
            public SkillExecutionResult result;
            public int hitsRemaining;
        }

        private void OnEnable()
        {
            CombatEvents.OnRangedImpact += HandleRangedImpact;
        }

        private void OnDisable()
        {
            CombatEvents.OnRangedImpact -= HandleRangedImpact;
        }

        /// <summary>
        /// Registers a ranged skill context so hits can be applied one-by-one via animation events.
        /// </summary>
        public void RegisterRangedSkill(
            CombatantController caster,
            List<CombatantController> targets,
            SkillData skill,
            SkillExecutionResult result)
        {
            if (skill.RangeType != SkillRangeType.Ranged)
            {
                Debug.LogWarning($"[RangedDamageApplicator] Skill {skill.SkillName} is not a ranged skill!");
                return;
            }

            string contextKey = BuildContextKey(caster, skill);
            int totalHits = Mathf.Max(1, skill.NumberOfHits);

            pendingRangedSkills[contextKey] = new RangedSkillContext
            {
                caster = caster,
                targets = targets,
                skill = skill,
                result = result,
                hitsRemaining = totalHits
            };

            Debug.Log($"[RangedDamageApplicator] Registered '{skill.SkillName}' with {totalHits} hits for {caster.Name}");
        }

        private void HandleRangedImpact(CombatantController attacker, CombatantController target, SkillData skill)
        {
            RangedSkillContext context = FindContextForImpact(attacker, skill);

            if (context == null)
            {
                Debug.LogWarning($"[RangedDamageApplicator] No pending context found for '{skill.SkillName}' from {attacker.Name}");
                return;
            }

            if (!target.IsAlive)
            {
                Debug.Log($"[RangedDamageApplicator] Target {target.Name} is already dead, skipping hit");
                context.hitsRemaining--;
                CheckAndRemoveContext(context);
                return;
            }

            Debug.Log($"[RangedDamageApplicator] Applying ranged hit from {attacker.Name} to {target.Name} ({context.hitsRemaining} hits remaining)");

            ApplyRangedDamage(context, target);

            context.hitsRemaining--;
            CheckAndRemoveContext(context);
        }

        /// <summary>
        /// Applies all damage effects from the skill to the target for a single hit,
        /// then applies any lifesteal effects based on the total damage dealt.
        /// </summary>
        private void ApplyRangedDamage(RangedSkillContext context, CombatantController target)
        {
            int totalDamageDealt = 0;
            foreach (var effect in context.skill.Effects)
            {
                if (effect.effectType == EffectType.Damage)
                {
                    totalDamageDealt += ApplyDamageEffect(context.caster, target, effect, context.skill, context.result);
                }
            }

            if (totalDamageDealt > 0)
            {
                ApplyLifestealEffects(context.caster, context.skill, totalDamageDealt);
            }
        }

        /// <summary>
        /// Healt de caster voor een percentage van de daadwerkelijk toegebrachte schade,
        /// op basis van alle Lifesteal effects in de skill.
        /// </summary>
        private void ApplyLifestealEffects(CombatantController caster, SkillData skill, int damageDealt)
        {
            foreach (var effect in skill.Effects)
            {
                if (effect.effectType != EffectType.Lifesteal)
                    continue;

                int healAmount = Mathf.RoundToInt(damageDealt * effect.scalingMultiplier);
                if (healAmount <= 0)
                    continue;

                caster.Heal(healAmount);
                Debug.Log($"[RangedDamageApplicator] Lifesteal: {caster.Name} healed {healAmount} HP ({effect.scalingMultiplier * 100f:F0}% of {damageDealt})");
            }
        }

        private int ApplyDamageEffect(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillData skill,
            SkillExecutionResult result)
        {
            float baseDamage = CalculateBaseDamage(caster, effect);

            bool isCritical = RollCriticalHit(caster);
            if (isCritical)
            {
                baseDamage *= 1f + (caster.Monster.Stats.FinalStats.criticalDamage / 100f);
                result.SetCritical(true);
            }

            float elementMultiplier = CalculateElementMultiplier(caster, target);
            baseDamage *= elementMultiplier;

            float defense = target.Monster.Stats.FinalStats.defense;
            float damageReduction = defense / (defense + 1000f);
            float finalDamage = baseDamage * (1f - damageReduction);

            int damage = Mathf.Max(1, Mathf.RoundToInt(finalDamage));

            target.TakeDamage(damage);
            result.AddDamage(damage);

            CombatEvents.RaiseDamageDealt(caster, target, skill, damage, isCritical);
            return damage;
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
                return GameConstants.Elements.NeutralMultiplier;

            if (HasElementAdvantage(casterElement, targetElement))
                return GameConstants.Elements.AdvantageMultiplier;

            if (HasElementAdvantage(targetElement, casterElement))
                return GameConstants.Elements.DisadvantageMultiplier;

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

        private RangedSkillContext FindContextForImpact(CombatantController attacker, SkillData skill)
        {
            foreach (var kvp in pendingRangedSkills)
            {
                if (kvp.Value.caster == attacker && kvp.Value.skill == skill)
                    return kvp.Value;
            }
            return null;
        }

        private void CheckAndRemoveContext(RangedSkillContext context)
        {
            if (context.hitsRemaining > 0)
                return;

            List<string> keysToRemove = new List<string>();
            foreach (var kvp in pendingRangedSkills)
            {
                if (kvp.Value == context)
                    keysToRemove.Add(kvp.Key);
            }

            foreach (var key in keysToRemove)
            {
                pendingRangedSkills.Remove(key);
                Debug.Log($"[RangedDamageApplicator] Removed completed ranged skill context");
            }
        }

        private string BuildContextKey(CombatantController caster, SkillData skill)
        {
            return $"{caster.Name}_{skill.SkillId}_{Time.frameCount}";
        }
    }
}
