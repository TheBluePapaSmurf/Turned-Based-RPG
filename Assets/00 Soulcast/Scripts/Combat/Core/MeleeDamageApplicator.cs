using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Parry;
using System.Collections.Generic;

using Soulcast.Combat.Systems;

namespace Soulcast.Combat.Core
{
    public class MeleeDamageApplicator : MonoBehaviour
    {
        private Dictionary<string, MeleeSkillContext> pendingMeleeSkills = new Dictionary<string, MeleeSkillContext>();

        private class MeleeSkillContext
        {
            public CombatantController caster;
            public List<CombatantController> targets;
            public SkillData skill;
            public SkillExecutionResult result;
            public int hitsRemaining;
            public bool useQTE;
            public QTE.QTEOutcome qteOutcome;
        }

        private void OnEnable()
        {
            CombatEvents.OnMeleeImpact += HandleMeleeImpact;
        }

        private void OnDisable()
        {
            CombatEvents.OnMeleeImpact -= HandleMeleeImpact;
        }

        public void RegisterMeleeSkill(
            CombatantController caster,
            List<CombatantController> targets,
            SkillData skill,
            SkillExecutionResult result,
            bool useQTE = false,
            QTE.QTEOutcome qteOutcome = null)
        {
            if (skill.RangeType != SkillRangeType.Melee)
            {
                Debug.LogWarning($"[MeleeDamageApplicator] Skill {skill.SkillName} is not a melee skill!");
                return;
            }

            string contextKey = $"{caster.Name}_{skill.SkillId}_{Time.frameCount}";
            
            int totalHits = UnityEngine.Mathf.Max(1, skill.NumberOfHits);
            
            pendingMeleeSkills[contextKey] = new MeleeSkillContext
            {
                caster = caster,
                targets = targets,
                skill = skill,
                result = result,
                hitsRemaining = totalHits,
                useQTE = useQTE,
                qteOutcome = qteOutcome
            };

            Debug.Log($"[MeleeDamageApplicator] Registered melee skill {skill.SkillName} with {totalHits} hits");
        }

        private void HandleMeleeImpact(CombatantController attacker, CombatantController target, SkillData skill)
        {
            MeleeSkillContext context = FindContextForImpact(attacker, skill);
            
            if (context == null)
            {
                Debug.LogWarning($"[MeleeDamageApplicator] No pending context found for {skill.SkillName}");
                return;
            }

            // If it's an AOE skill (hits all enemies/everyone), apply to all targets in context
            if (skill.TargetType == TargetType.AllEnemies || skill.TargetType == TargetType.Everyone || skill.TargetType == TargetType.AllAllies)
            {
                Debug.Log($"[MeleeDamageApplicator] AOE Melee Impact for {skill.SkillName}. Applying to all {context.targets.Count} targets.");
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

            if (context.hitsRemaining <= 0)
            {
                RemoveContext(context);
            }
        }

        private void ProcessImpact(MeleeSkillContext context, CombatantController target)
        {
            if (!target.IsAlive)
            {
                Debug.Log($"[MeleeDamageApplicator] Target {target.Name} is already dead, skipping damage");
                return;
            }

            // The parry window and slow motion are now triggered EXCLUSIVELY via animation events
            // (StartParryWindow). Damage is stashed and applied once the parry resolves.
            if (context.caster.Team == CombatTeam.Enemy && target.Team == CombatTeam.Player)
            {
                pendingParryContext = context;
                pendingParryTarget = target;
                CombatEvents.OnParryResolved += ApplyDamageAfterParry;
                
                Debug.Log($"[MeleeDamageApplicator] Impact reached for {context.skill.SkillName} on {target.Name}. Waiting for parry resolution...");
            }
            else
            {
                // Non-parryable path (player attacking enemies).
                ApplyDamageForContext(context, target);
                // Apply non-damage effects here too for consistency, parryMultiplier is 1.0 (Miss)
                ApplyNonDamageEffects(context, target, 1f);
            }
        }

        // ── Parry integration ─────────────────────────────────────────────────

        private MeleeSkillContext pendingParryContext;
        private CombatantController pendingParryTarget;

        private void ApplyDamageAfterParry(CombatantController target, SkillData skill, ParryResult result)
        {
            CombatEvents.OnParryResolved -= ApplyDamageAfterParry;

            if (pendingParryContext == null || pendingParryTarget == null) return;

            float parryMultiplier = result.GetDamageMultiplier();
            ApplyDamageForContext(pendingParryContext, pendingParryTarget, parryMultiplier);

            pendingParryContext = null;
            pendingParryTarget  = null;
        }

        private void ApplyDamageForContext(MeleeSkillContext context, CombatantController target, float parryMultiplier = 1f)
        {
            if (context.useQTE && context.qteOutcome != null)
                ApplyMeleeDamageWithQTE(context, target, parryMultiplier);
            else
                ApplyMeleeDamage(context, target, parryMultiplier);

            // Apply non-damage effects (debuffs are blocked if parry was successful)
            ApplyNonDamageEffects(context, target, parryMultiplier);
        }

        private void ApplyNonDamageEffects(MeleeSkillContext context, CombatantController target, float parryMultiplier)
        {
            foreach (var effect in context.skill.Effects)
            {
                if (effect.effectType == EffectType.Damage) continue;

                // Skip debuffs if parry was successful (parryMultiplier < 1.0 means Good or Perfect)
                if (parryMultiplier < 1f && (effect.effectType == EffectType.Debuff || (effect.effectType == EffectType.StatusEffect && effect.statusEffect.IsDebuff())))
                {
                    Debug.Log($"[MeleeDamageApplicator] Blocked debuff {effect.statusEffect} due to successful parry!");
                    continue;
                }

                // Apply the effect via SkillExecutor
                SkillExecutor.ApplyEffect(context.caster, target, effect, context.skill, context.result);
            }
        }

        private void ApplyMeleeDamage(MeleeSkillContext context, CombatantController target, float parryMultiplier = 1f)
        {
            int totalDamageDealt = 0;
            foreach (var effect in context.skill.Effects)
            {
                if (effect.effectType == EffectType.Damage)
                {
                    totalDamageDealt += ApplyDamageEffect(context.caster, target, effect, context.skill, context.result, parryMultiplier);
                }
            }

            if (totalDamageDealt > 0)
            {
                ApplyLifestealEffects(context.caster, context.skill, totalDamageDealt);
            }
        }

        private void ApplyMeleeDamageWithQTE(MeleeSkillContext context, CombatantController target, float parryMultiplier = 1f)
        {
            int totalDamageDealt = 0;
            foreach (var effect in context.skill.Effects)
            {
                if (effect.effectType == EffectType.Damage)
                {
                    totalDamageDealt += ApplyDamageEffectWithQTE(context.caster, target, effect, context.skill, context.qteOutcome, context.result, parryMultiplier);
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
                Debug.Log($"[MeleeDamageApplicator] Lifesteal: {caster.Name} healed {healAmount} HP ({effect.scalingMultiplier * 100f:F0}% of {damageDealt})");
            }
        }

        private int ApplyDamageEffect(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillData skill,
            SkillExecutionResult result,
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
                    Debug.Log($"[MeleeDamageApplicator] Momentum Bonus Active: +{bonusPercent * 100f:F0}% Elemental Damage (+{bonusDamage:F1})");
                }
            }

            baseDamage *= parryMultiplier;

            float defense = target.Monster.Stats.FinalStats.defense;
            float damageReduction = defense / (defense + 1000f);
            float finalDamage = baseDamage * (1f - damageReduction);

            float passiveMultiplier = CalculatePassiveDamageMultiplier(caster, target);
            finalDamage *= passiveMultiplier;

            int damage = UnityEngine.Mathf.Max(parryMultiplier > 0f ? 1 : 0, UnityEngine.Mathf.RoundToInt(finalDamage));
            int passiveBonus = CalculatePassiveDamageBonus(caster, target);
            int totalDamage = damage + passiveBonus;
            
            target.TakeDamage(totalDamage);
            result.AddDamage(totalDamage);
            
            CombatEvents.RaiseDamageDealt(caster, target, skill, totalDamage, isCritical);
            return totalDamage;
        }

        private int ApplyDamageEffectWithQTE(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillData skill,
            QTE.QTEOutcome qteOutcome,
            SkillExecutionResult result,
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
            baseDamage *= qteOutcome.DamageMultiplier;
            baseDamage *= parryMultiplier;

            float defense = target.Monster.Stats.FinalStats.defense;
            float damageReduction = defense / (defense + 1000f);
            float finalDamage = baseDamage * (1f - damageReduction);

            float passiveMultiplier = CalculatePassiveDamageMultiplier(caster, target);
            finalDamage *= passiveMultiplier;

            int damage = UnityEngine.Mathf.Max(parryMultiplier > 0f ? 1 : 0, UnityEngine.Mathf.RoundToInt(finalDamage));
            int passiveBonus = CalculatePassiveDamageBonus(caster, target);
            int totalDamage = damage + passiveBonus;
            
            target.TakeDamage(totalDamage);
            result.AddDamage(totalDamage);
            
            CombatEvents.RaiseDamageDealt(caster, target, skill, totalDamage, isCritical);
            return totalDamage;
        }

        private int ApplyDamageEffectWithTiming(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillData skill,
            SkillExecutionResult result)
        {
            return ApplyDamageEffect(caster, target, effect, skill, result, 1f);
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
                Debug.Log($"[MeleeDamageApplicator] Passive multiplier active on {attacker.Name}: x{multiplier}");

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

            return UnityEngine.Mathf.RoundToInt(bonusDamage);
        }

        private MeleeSkillContext FindContextForImpact(CombatantController attacker, SkillData skill)
        {
            foreach (var kvp in pendingMeleeSkills)
            {
                if (kvp.Value.caster == attacker && kvp.Value.skill == skill)
                {
                    return kvp.Value;
                }
            }
            return null;
        }

        private void RemoveContext(MeleeSkillContext context)
        {
            List<string> keysToRemove = new List<string>();
            foreach (var kvp in pendingMeleeSkills)
            {
                if (kvp.Value == context)
                {
                    keysToRemove.Add(kvp.Key);
                }
            }

            foreach (var key in keysToRemove)
            {
                pendingMeleeSkills.Remove(key);
                Debug.Log($"[MeleeDamageApplicator] ✓ Removed completed melee skill context");
            }
        }
    }
}
