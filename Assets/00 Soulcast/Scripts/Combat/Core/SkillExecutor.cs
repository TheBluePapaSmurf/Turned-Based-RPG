using System.Collections.Generic;
using Soulcast.Combat.Data;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    public static class SkillExecutor
    {
        private static MeleeDamageApplicator meleeDamageApplicator;
        private static RangedDamageApplicator rangedDamageApplicator;

        private static MeleeDamageApplicator GetMeleeDamageApplicator()
        {
            if (meleeDamageApplicator == null)
            {
                meleeDamageApplicator = Object.FindFirstObjectByType<MeleeDamageApplicator>();
            }
            return meleeDamageApplicator;
        }

        /// <summary>
        /// Finds the RangedDamageApplicator in the scene for deferred hit application.
        /// </summary>
        private static RangedDamageApplicator GetRangedDamageApplicator()
        {
            if (rangedDamageApplicator == null)
            {
                rangedDamageApplicator = Object.FindFirstObjectByType<RangedDamageApplicator>();
            }
            return rangedDamageApplicator;
        }

        public static SkillExecutionResult ExecuteSkill(
            CombatantController caster,
            SkillData skill,
            List<CombatantController> targets)
        {
            var result = new SkillExecutionResult(skill, caster, targets);

            if (!ValidateSkillExecution(caster, skill, targets, result))
            {
                return result;
            }

            caster.TriggerCooldown(skill);

            if (skill.RangeType == SkillRangeType.Melee)
            {
                MeleeDamageApplicator applicator = GetMeleeDamageApplicator();
                if (applicator != null)
                {
                    applicator.RegisterMeleeSkill(caster, targets, skill, result);
                    
                    // We only apply non-damage effects immediately if the caster is NOT an enemy.
                    // For enemies attacking players, these effects are now handled in the MeleeDamageApplicator
                    // EXCLUSIVELY during HandleMeleeImpact (SKILL_HIT) to respect parry timing.
                    if (caster.Team != CombatTeam.Enemy)
                    {
                        foreach (var target in targets)
                        {
                            if (target == null || !target.IsAlive)
                                continue;

                            ApplyNonDamageEffects(caster, target, skill, result);
                        }
                    }
                }
                else
                {
                    Debug.LogWarning("[SkillExecutor] MeleeDamageApplicator not found! Applying damage immediately.");
                    foreach (var target in targets)
                    {
                        if (target == null || !target.IsAlive)
                            continue;

                        int hits = Mathf.Max(1, skill.NumberOfHits);
                        for (int i = 0; i < hits; i++)
                        {
                            ApplySkillEffects(caster, target, skill, result);
                        }
                    }
                }
            }
            else
            {
                RangedDamageApplicator rangedApplicator = GetRangedDamageApplicator();
                if (rangedApplicator != null)
                {
                    rangedApplicator.RegisterRangedSkill(caster, targets, skill, result);

                    // We only apply non-damage effects immediately if the caster is NOT an enemy.
                    // For enemies attacking players, these effects are handled in RangedDamageApplicator
                    // EXCLUSIVELY during HandleRangedImpact (SKILL_HIT) to respect parry timing.
                    if (caster.Team != CombatTeam.Enemy)
                    {
                        foreach (var target in targets)
                        {
                            if (target == null || !target.IsAlive)
                                continue;

                            ApplyNonDamageEffects(caster, target, skill, result);
                        }
                    }
                }
                else
                {
                    Debug.LogWarning("[SkillExecutor] RangedDamageApplicator not found! Applying ranged damage immediately.");
                    foreach (var target in targets)
                    {
                        if (target == null || !target.IsAlive)
                            continue;

                        int hits = Mathf.Max(1, skill.NumberOfHits);
                        for (int i = 0; i < hits; i++)
                        {
                            ApplySkillEffects(caster, target, skill, result);
                        }
                    }
                }
            }

            CombatEvents.RaiseSkillExecuted(caster, result);
            
            return result;
        }

        private static bool ValidateSkillExecution(
            CombatantController caster,
            SkillData skill,
            List<CombatantController> targets,
            SkillExecutionResult result)
        {
            if (!caster.IsAlive)
            {
                result.SetFailed("Caster is niet meer in leven");
                return false;
            }

            if (!caster.Monster.CanAct())
            {
                result.SetFailed("Caster kan niet handelen");
                return false;
            }

            if (!caster.CanUseSkill(skill))
            {
                result.SetFailed("Kan skill niet gebruiken");
                return false;
            }

            if (targets == null || targets.Count == 0)
            {
                result.SetFailed("Geen geldig doelwit");
                return false;
            }

            return true;
        }

        private static void ApplySkillEffects(
            CombatantController caster,
            CombatantController target,
            SkillData skill,
            SkillExecutionResult result)
        {
            foreach (var effect in skill.Effects)
            {
                ApplyEffect(caster, target, effect, skill, result);
            }
        }

        private static void ApplyNonDamageEffects(
            CombatantController caster,
            CombatantController target,
            SkillData skill,
            SkillExecutionResult result)
        {
            foreach (var effect in skill.Effects)
            {
                if (effect.effectType != EffectType.Damage)
                {
                    ApplyEffect(caster, target, effect, skill, result);
                }
            }
        }

        public static void ApplyEffect(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillData skill,
            SkillExecutionResult result)
        {
            switch (effect.effectType)
            {
                case EffectType.Damage:
                    ApplyDamage(caster, target, effect, skill, result);
                    break;

                case EffectType.Heal:
                    ApplyHealing(caster, target, effect, result);
                    break;

                case EffectType.Buff:
                    ApplyBuff(caster, target, effect, result);
                    break;

                case EffectType.Debuff:
                    ApplyDebuff(caster, target, effect, result);
                    break;

                case EffectType.StatusEffect:
                    ApplyStatusEffect(caster, target, effect, result);
                    break;

                case EffectType.Cleanse:
                    ApplyCleanse(caster, target, effect, result);
                    break;
            }
        }

        private static void ApplyDamage(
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
        }

        private static void ApplyHealing(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillExecutionResult result)
        {
            if (!target.Monster.CanReceiveHealing())
            {
                return;
            }

            float baseHealing = CalculateBaseHealing(caster, effect);
            int healing = Mathf.Max(1, Mathf.RoundToInt(baseHealing));
            
            target.Heal(healing);
            result.AddHealing(healing);
        }

        private static void ApplyBuff(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillExecutionResult result)
        {
            if (effect.statusEffect == StatusEffectType.None)
            {
                return;
            }

            CombatantController buffTarget = DetermineBuffTarget(caster, target);
            
            if (!buffTarget.Monster.CanReceiveBuffs())
            {
                return;
            }

            float effectValue = CalculateBuffValue(caster, effect);

            bool applied = buffTarget.Monster.ApplyStatusEffect(
                effect.statusEffect,
                effect.turnDuration,
                effectValue,
                caster.Monster
            );

            if (applied)
            {
                CombatEvents.RaiseEffectApplied(buffTarget, effect.statusEffect, EffectType.Buff);
            }
        }

        private static void ApplyDebuff(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillExecutionResult result)
        {
            if (effect.statusEffect == StatusEffectType.None)
            {
                return;
            }

            CombatantController debuffTarget = DetermineDebuffTarget(caster, target);

            if (RollAccuracyCheck(caster, debuffTarget, effect))
            {
                bool applied = debuffTarget.Monster.ApplyStatusEffect(
                    effect.statusEffect,
                    effect.turnDuration,
                    effect.scalingMultiplier,
                    caster.Monster
                );

                if (applied)
                {
                    CombatEvents.RaiseEffectApplied(debuffTarget, effect.statusEffect, EffectType.Debuff);
                }
            }
        }

        private static void ApplyStatusEffect(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillExecutionResult result)
        {
            if (effect.statusEffect == StatusEffectType.None)
            {
                return;
            }

            bool requiresAccuracyCheck = effect.statusEffect.IsDebuff();
            
            if (requiresAccuracyCheck && !RollAccuracyCheck(caster, target, effect))
            {
                return;
            }

            target.Monster.ApplyStatusEffect(
                effect.statusEffect,
                effect.turnDuration,
                effect.scalingMultiplier,
                caster.Monster
            );
        }

        private static float CalculateBaseDamage(CombatantController caster, SkillEffect effect)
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

        private static float CalculateBaseHealing(CombatantController caster, SkillEffect effect)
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

        private static bool RollCriticalHit(CombatantController caster)
        {
            float critRate = caster.Monster.Stats.FinalStats.criticalRate;
            return Random.value * 100f < critRate;
        }

        private static bool RollAccuracyCheck(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect)
        {
            float accuracy = caster.Monster.Stats.FinalStats.accuracy;
            float resistance = target.Monster.Stats.FinalStats.resistance;
            
            float hitChance = Mathf.Clamp(effect.baseChance + accuracy - resistance, 0f, 100f);
            
            return Random.value * 100f < hitChance;
        }

        private static float CalculateElementMultiplier(
            CombatantController caster,
            CombatantController target)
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

        private static bool HasElementAdvantage(ElementType attacker, ElementType defender)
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

        private static void ApplyCleanse(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillExecutionResult result)
        {
            int debuffsToRemove = Mathf.Max(1, Mathf.RoundToInt(effect.scalingMultiplier));
            target.Monster.RemoveRandomDebuffs(debuffsToRemove);
        }

        private static CombatantController DetermineBuffTarget(
            CombatantController caster,
            CombatantController target)
        {
            bool casterIsPlayer = caster.Team == CombatTeam.Player;
            bool targetIsEnemy = target.Team == CombatTeam.Enemy;

            if (casterIsPlayer && targetIsEnemy)
            {
                return caster;
            }

            return target;
        }

        private static CombatantController DetermineDebuffTarget(
            CombatantController caster,
            CombatantController target)
        {
            return target;
        }

        private static float CalculateBuffValue(CombatantController caster, SkillEffect effect)
        {
            if (effect.statusEffect == StatusEffectType.Regeneration)
            {
                float scalingStat = GetScalingStat(caster, effect.scalingStat);
                float healingValue = scalingStat * effect.scalingMultiplier;
                return healingValue;
            }

            return effect.scalingMultiplier;
        }

        private static float GetScalingStat(CombatantController caster, StatScalingType scalingStat)
        {
            return scalingStat switch
            {
                StatScalingType.Attack => caster.Monster.Stats.FinalStats.attack,
                StatScalingType.Defense => caster.Monster.Stats.FinalStats.defense,
                StatScalingType.Health => caster.Monster.Stats.FinalStats.healthPoints,
                StatScalingType.Speed => caster.Monster.Stats.FinalStats.speed,
                StatScalingType.CriticalRate => caster.Monster.Stats.FinalStats.criticalRate,
                StatScalingType.CriticalDamage => caster.Monster.Stats.FinalStats.criticalDamage,
                StatScalingType.Accuracy => caster.Monster.Stats.FinalStats.accuracy,
                StatScalingType.Resistance => caster.Monster.Stats.FinalStats.resistance,
                _ => 0
            };
        }
    }
}
