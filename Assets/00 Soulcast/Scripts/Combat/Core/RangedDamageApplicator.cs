using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.QTE;
using Soulcast.Combat.Parry;
using Soulcast.Combat.Systems;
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
            public QTEOutcome qteOutcome;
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
            SkillExecutionResult result,
            QTEOutcome qteOutcome = null)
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
                qteOutcome = qteOutcome,
                hitsRemaining = totalHits
            };

            Debug.Log($"[RangedDamageApplicator] Registered '{skill.SkillName}' with {totalHits} hits for {caster.Name}, QTE multiplier: {qteOutcome?.DamageMultiplier:F2}");
        }

        private void HandleRangedImpact(CombatantController attacker, CombatantController target, SkillData skill)
        {
            RangedSkillContext context = FindContextForImpact(attacker, skill);

            if (context == null)
            {
                Debug.LogWarning($"[RangedDamageApplicator] No pending context found for '{skill.SkillName}' from {attacker.Name}");
                return;
            }

            // If it's an AOE skill (hits all enemies/everyone), apply to all targets in context
            if (skill.TargetType == TargetType.AllEnemies || skill.TargetType == TargetType.Everyone || skill.TargetType == TargetType.AllAllies)
            {
                Debug.Log($"[RangedDamageApplicator] AOE Ranged Impact for {skill.SkillName}. Applying to all {context.targets.Count} targets.");
                foreach (var aoeTarget in context.targets)
                {
                    if (aoeTarget != null && aoeTarget.IsAlive)
                    {
                        ProcessImpact(context, aoeTarget);
                    }
                }
            }
            else
            {
                ProcessImpact(context, target);
            }

            context.hitsRemaining--;
            CheckAndRemoveContext(context);
        }

        private void ProcessImpact(RangedSkillContext context, CombatantController target)
        {
            if (!target.IsAlive)
            {
                Debug.Log($"[RangedDamageApplicator] Target {target.Name} is already dead, skipping hit");
                return;
            }

            Debug.Log($"[RangedDamageApplicator] Applying ranged hit from {context.caster.Name} to {target.Name}");

            // Enemy attacking player — open parry window, apply damage after window closes.
            if (context.caster.Team == CombatTeam.Enemy && target.Team == CombatTeam.Player
                && ParryManager.Instance != null)
            {
                pendingParryContext = context;
                pendingParryTarget = target;
                CombatEvents.OnParryResolved += ApplyDamageAfterParry;
                ParryManager.Instance.OpenParryWindow(context.caster, target, context.skill);
            }
            else
            {
                ApplyRangedDamage(context, target);
                // Apply non-damage effects here too for consistency, parryMultiplier is 1.0 (Miss)
                ApplyNonDamageEffects(context, target, 1f);
            }
        }

        // ── Parry integration ─────────────────────────────────────────────────

        private RangedSkillContext pendingParryContext;
        private CombatantController pendingParryTarget;

        private void ApplyDamageAfterParry(CombatantController target, SkillData skill, ParryResult result)
        {
            CombatEvents.OnParryResolved -= ApplyDamageAfterParry;

            if (pendingParryContext == null || pendingParryTarget == null) return;

            float parryMultiplier = result.GetDamageMultiplier();
            ApplyRangedDamage(pendingParryContext, pendingParryTarget, parryMultiplier);

            pendingParryContext.hitsRemaining--;
            CheckAndRemoveContext(pendingParryContext);

            pendingParryContext = null;
            pendingParryTarget  = null;
        }

        /// <summary>
        /// Applies all damage effects from the skill to the target for a single hit,
        /// then applies any lifesteal effects based on the total damage dealt.
        /// </summary>
        private void ApplyRangedDamage(RangedSkillContext context, CombatantController target, float parryMultiplier = 1f)
        {
            int totalDamageDealt = 0;
            foreach (var effect in context.skill.Effects)
            {
                if (effect.effectType == EffectType.Damage)
                {
                    totalDamageDealt += ApplyDamageEffect(context.caster, target, effect, context.skill, context.result, context.qteOutcome, parryMultiplier);
                }
            }

            // Apply non-damage effects (debuffs are blocked if parry was successful)
            ApplyNonDamageEffects(context, target, parryMultiplier);

            if (totalDamageDealt > 0)
            {
                ApplyLifestealEffects(context.caster, context.skill, totalDamageDealt);
            }
        }

        private void ApplyNonDamageEffects(RangedSkillContext context, CombatantController target, float parryMultiplier)
        {
            foreach (var effect in context.skill.Effects)
            {
                if (effect.effectType == EffectType.Damage) continue;

                // Skip debuffs if parry was successful (parryMultiplier < 1.0 means Good or Perfect)
                if (parryMultiplier < 1f && (effect.effectType == EffectType.Debuff || (effect.effectType == EffectType.StatusEffect && effect.statusEffect.IsDebuff())))
                {
                    Debug.Log($"[RangedDamageApplicator] Blocked debuff {effect.statusEffect} due to successful parry!");
                    continue;
                }

                // Apply the effect via SkillExecutor
                SkillExecutor.ApplyEffect(context.caster, target, effect, context.skill, context.result);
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
            SkillExecutionResult result,
            QTEOutcome qteOutcome,
            float parryMultiplier = 1f)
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

            // Momentum Bonus: Elemental Damage Bonus at Threshold 2
            if (caster.Team == CombatTeam.Player && MomentumManager.Instance != null)
            {
                float bonusPercent = MomentumManager.Instance.GetElementalDamageBonusMultiplier();
                if (bonusPercent > 0f)
                {
                    float bonusDamage = baseDamage * bonusPercent;
                    baseDamage += bonusDamage;
                    Debug.Log($"[RangedDamageApplicator] Momentum Bonus Active: +{bonusPercent * 100f:F0}% Elemental Damage (+{bonusDamage:F1})");
                }
            }

            float qteMultiplier = qteOutcome?.DamageMultiplier ?? 1f;
            baseDamage *= qteMultiplier;
            baseDamage *= parryMultiplier;

            float defense = target.Monster.Stats.FinalStats.defense;
            float damageReduction = defense / (defense + 1000f);
            float finalDamage = baseDamage * (1f - damageReduction);

            int damage = Mathf.Max(parryMultiplier > 0f ? 1 : 0, Mathf.RoundToInt(finalDamage));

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
