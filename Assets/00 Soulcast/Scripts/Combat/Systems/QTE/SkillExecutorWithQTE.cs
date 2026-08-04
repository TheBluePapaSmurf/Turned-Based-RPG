using System;
using System.Collections;
using System.Collections.Generic;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.VFX;
using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public static class SkillExecutorWithQTE
    {
        private static MeleeDamageApplicator meleeDamageApplicator;
        private static RangedDamageApplicator rangedDamageApplicator;

        public static void RegisterMeleeDamageApplicator(MeleeDamageApplicator applicator)
        {
            meleeDamageApplicator = applicator;
        }

        public static void RegisterRangedDamageApplicator(RangedDamageApplicator applicator)
        {
            rangedDamageApplicator = applicator;
        }

        public static void UnregisterMeleeDamageApplicator(MeleeDamageApplicator applicator)
        {
            if (meleeDamageApplicator == applicator)
            {
                meleeDamageApplicator = null;
            }
        }

        public static void UnregisterRangedDamageApplicator(RangedDamageApplicator applicator)
        {
            if (rangedDamageApplicator == applicator)
            {
                rangedDamageApplicator = null;
            }
        }

        private static MeleeDamageApplicator GetMeleeDamageApplicator()
        {
            return meleeDamageApplicator;
        }

        /// <summary>
        /// Returns the registered ranged applicator for deferred hit registration.
        /// </summary>
        private static RangedDamageApplicator GetRangedDamageApplicator()
        {
            return rangedDamageApplicator;
        }

        public static IEnumerator ExecuteSkillWithQTE(
            CombatantController caster,
            SkillData skill,
            List<CombatantController> targets,
            Action<SkillExecutionResult> onComplete)
        {
            Debug.Log($"[SkillExecutorWithQTE] ENTERED - Skill: {skill.SkillName}, RequiresQTE: {skill.RequiresQTE}, Caster Team: {caster.Team}");

            var result = new SkillExecutionResult(skill, caster, targets);

            // Validate before the animation starts
            if (!ValidateSkillExecution(caster, skill, targets, result))
            {
                onComplete?.Invoke(result);
                yield break;
            }

            // Trigger the cooldown immediately so the skill is unavailable on subsequent turns
            caster.TriggerCooldown(skill);

            // Tell the VFX receiver which targets to use for SKILL_HIT events
            SetupVFXTargets(caster, targets);

            // Apply non-damage effects (heals, buffs, debuffs, cleanse) immediately
            // Note: For enemies, we skip this here and apply it in the DamageApplicators at SKILL_HIT 
            // to allow for parry blocking and correct visual timing.
            QTEOutcome defaultOutcome = new QTEOutcome(QTEResult.Success, 1f, 1f, 1f, 1f, 0, 1f);
            if (caster.Team != CombatTeam.Enemy)
            {
                ApplyNonDamageEffectsForAllTargets(caster, skill, targets, defaultOutcome, result);
            }

            bool shouldExecuteQTE = skill.RequiresQTE
                && caster.Team == CombatTeam.Player
                && QTEManager.Instance != null
                && caster.AnimationController != null;

            QTEOutcome qteOutcome;

            if (!shouldExecuteQTE)
            {
                // Register damage with the applicator BEFORE animation so SKILL_HIT can apply it
                bool applicatorRegistered = RegisterDamageApplicators(caster, skill, targets, result, defaultOutcome);

                if (!applicatorRegistered)
                {
                    Debug.Log($"[SkillExecutorWithQTE] No QTE required - playing animation normally");
                }

                CombatEvents.RaiseAttackAnimationStart(caster, skill);

                if (caster.AnimationController != null)
                {
                    Debug.Log($"[SkillExecutorWithQTE] Calling ExecuteAttackAnimationCoroutine...");
                    yield return caster.AnimationController.ExecuteAttackAnimationCoroutine(skill);
                    Debug.Log($"[SkillExecutorWithQTE] ExecuteAttackAnimationCoroutine complete!");
                }
                else
                {
                    Debug.LogWarning($"[SkillExecutorWithQTE] AnimationController is null!");
                }

                qteOutcome = defaultOutcome;

                // Fallback: no applicator found, apply damage directly after animation
                if (!applicatorRegistered)
                {
                    Debug.LogWarning($"[SkillExecutorWithQTE] No damage applicator registered — applying damage directly as fallback");
                    ApplyDamageForAllTargets(caster, skill, targets, qteOutcome, result);
                }
            }
            else
            {
                // QTE path: start animation, wait for QTE window to close, then register
                // the damage applicator with the correct QTE multiplier before VFX projectiles spawn.
                Debug.Log($"[SkillExecutorWithQTE] Starting animation with QTE for skill: {skill.SkillName}");

                CombatEvents.RaiseAttackAnimationStart(caster, skill);

                bool animationCompleted = false;
                Action onAnimComplete = () =>
                {
                    animationCompleted = true;
                    Debug.Log($"[SkillExecutorWithQTE] Animation completed callback");
                };

                caster.AnimationController.SetAnimationCompleteCallback(onAnimComplete);
                caster.AnimationController.StartAttackAnimationWithCallback(skill);

                // Wait until the QTE session is closed (QTE_END fired and score stored),
                // but before the VFX projectiles are spawned by animation events.
                Debug.Log($"[SkillExecutorWithQTE] Waiting for QTE window to close...");
                yield return new WaitUntil(() => !QTEManager.Instance.IsQTEActive);
                Debug.Log($"[SkillExecutorWithQTE] QTE window closed, calculating outcome...");

                qteOutcome = CalculateQTEOutcome(skill);

                // Register the applicator now — before projectiles hit — so each
                // RangedImpact event applies damage individually with the QTE multiplier.
                bool applicatorRegistered = RegisterDamageApplicators(caster, skill, targets, result, qteOutcome);

                Debug.Log($"[SkillExecutorWithQTE] Waiting for animation to complete...");
                yield return new WaitUntil(() => animationCompleted);
                Debug.Log($"[SkillExecutorWithQTE] Animation completed!");

                // Fallback: no applicator found, apply bulk damage directly.
                if (!applicatorRegistered)
                {
                    Debug.LogWarning($"[SkillExecutorWithQTE] No damage applicator registered — applying damage directly as fallback");
                    ApplyDamageForAllTargets(caster, skill, targets, qteOutcome, result);
                }
            }

            CombatEvents.RaiseSkillExecuted(caster, result);
            onComplete?.Invoke(result);
            Debug.Log($"[SkillExecutorWithQTE] DONE");
        }

        /// <summary>
        /// Registers the skill's damage with the appropriate applicator before the animation runs.
        /// Returns true if an applicator was found and the skill was registered.
        /// Returns false if no applicator was found; the caller should apply damage directly.
        /// </summary>
        private static bool RegisterDamageApplicators(
            CombatantController caster,
            SkillData skill,
            List<CombatantController> targets,
            SkillExecutionResult result,
            QTEOutcome qteOutcome)
        {
            bool hasDamageEffect = false;
            foreach (var effect in skill.Effects)
            {
                if (effect.effectType == EffectType.Damage)
                {
                    hasDamageEffect = true;
                    break;
                }
            }

            if (!hasDamageEffect)
                return true;

            if (skill.RangeType == SkillRangeType.Melee)
            {
                MeleeDamageApplicator applicator = GetMeleeDamageApplicator();
                if (applicator != null)
                {
                    applicator.RegisterMeleeSkill(caster, targets, skill, result);
                    return true;
                }
                return false;
            }
            else
            {
                RangedDamageApplicator applicator = GetRangedDamageApplicator();
                if (applicator != null)
                {
                    applicator.RegisterRangedSkill(caster, targets, skill, result, qteOutcome);
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Applies all non-damage effects (heals, buffs, debuffs, status, cleanse) to all targets.
        /// </summary>
        private static void ApplyNonDamageEffectsForAllTargets(
            CombatantController caster,
            SkillData skill,
            List<CombatantController> targets,
            QTEOutcome qteOutcome,
            SkillExecutionResult result)
        {
            foreach (var target in targets)
            {
                if (target == null || !target.IsAlive)
                    continue;

                foreach (var effect in skill.Effects)
                {
                    if (effect.effectType == EffectType.Damage)
                        continue;

                    ApplyEffect(caster, target, effect, skill, qteOutcome, result);
                }
            }
        }

        /// <summary>
        /// Applies damage effects directly to all targets. Used as fallback (no applicator) or for QTE skills.
        /// </summary>
        private static void ApplyDamageForAllTargets(
            CombatantController caster,
            SkillData skill,
            List<CombatantController> targets,
            QTEOutcome qteOutcome,
            SkillExecutionResult result)
        {
            foreach (var target in targets)
            {
                if (target == null || !target.IsAlive)
                    continue;

                int hits = Mathf.Max(1, skill.NumberOfHits);
                for (int i = 0; i < hits; i++)
                {
                    foreach (var effect in skill.Effects)
                    {
                        if (effect.effectType == EffectType.Damage)
                            ApplyDamage(caster, target, effect, skill, qteOutcome, result);
                    }
                }
            }
        }

        /// <summary>
        /// Reads the current QTE session score and converts it to a QTEOutcome with damage/heal multipliers.
        /// </summary>
        private static QTEOutcome CalculateQTEOutcome(SkillData skill)
        {
            QTESession session = QTEManager.Instance.CurrentSession;
            if (session != null && session.CurrentScore >= 0)
            {
                float performanceScore = session.CurrentScore;
                QTEResult qteResult = performanceScore >= 0.5f ? QTEResult.Success : QTEResult.Fail;

                QTEConfigData[] configs = Resources.FindObjectsOfTypeAll<QTEConfigData>();
                if (configs.Length > 0)
                {
                    QTEOutcome outcome = configs[0].CalculateOutcome(qteResult, performanceScore, 0);
                    Debug.Log($"[SkillExecutorWithQTE] QTE outcome calculated - Score: {performanceScore:F2}, Multiplier: {outcome.DamageMultiplier:F2}");
                    return outcome;
                }
                else
                {
                    Debug.LogWarning($"[SkillExecutorWithQTE] No QTEConfigData found!");
                }
            }
            else
            {
                Debug.LogWarning($"[SkillExecutorWithQTE] QTE session was null or invalid, using default outcome");
            }

            return new QTEOutcome(QTEResult.Success, 1f, 1f, 1f, 1f, 0, 1f);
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
            QTEOutcome qteOutcome,
            SkillExecutionResult result)
        {
            foreach (var effect in skill.Effects)
            {
                ApplyEffect(caster, target, effect, skill, qteOutcome, result);
            }
        }

        private static void ApplyEffect(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            SkillData skill,
            QTEOutcome qteOutcome,
            SkillExecutionResult result)
        {
            switch (effect.effectType)
            {
                case EffectType.Damage:
                    ApplyDamage(caster, target, effect, skill, qteOutcome, result);
                    break;

                case EffectType.Heal:
                    ApplyHealing(caster, target, effect, qteOutcome, result);
                    break;

                case EffectType.Buff:
                    ApplyBuff(caster, target, effect, qteOutcome, result);
                    break;

                case EffectType.Debuff:
                    ApplyDebuff(caster, target, effect, qteOutcome, result);
                    break;

                case EffectType.StatusEffect:
                    ApplyStatusEffect(caster, target, effect, qteOutcome, result);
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
            QTEOutcome qteOutcome,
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

            baseDamage *= qteOutcome.DamageMultiplier;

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
            QTEOutcome qteOutcome,
            SkillExecutionResult result)
        {
            if (!target.Monster.CanReceiveHealing())
            {
                return;
            }

            float baseHealing = CalculateBaseHealing(caster, effect);
            baseHealing *= qteOutcome.HealMultiplier;
            
            int healing = Mathf.Max(1, Mathf.RoundToInt(baseHealing));
            
            target.Heal(healing);
            result.AddHealing(healing);
        }

        private static void ApplyBuff(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            QTEOutcome qteOutcome,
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

            float chanceMultiplier = qteOutcome.BuffChanceMultiplier;
            float modifiedChance = effect.baseChance * chanceMultiplier;

            if (UnityEngine.Random.value * 100f < modifiedChance)
            {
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
        }

        private static void ApplyDebuff(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            QTEOutcome qteOutcome,
            SkillExecutionResult result)
        {
            if (effect.statusEffect == StatusEffectType.None)
            {
                return;
            }

            CombatantController debuffTarget = DetermineDebuffTarget(caster, target);

            float chanceMultiplier = qteOutcome.DebuffChanceMultiplier;
            
            if (RollAccuracyCheck(caster, debuffTarget, effect, chanceMultiplier))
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
            QTEOutcome qteOutcome,
            SkillExecutionResult result)
        {
            if (effect.statusEffect == StatusEffectType.None)
            {
                return;
            }

            bool requiresAccuracyCheck = effect.statusEffect.IsDebuff();
            float chanceMultiplier = effect.statusEffect.IsDebuff() 
                ? qteOutcome.DebuffChanceMultiplier 
                : qteOutcome.BuffChanceMultiplier;
            
            if (requiresAccuracyCheck && !RollAccuracyCheck(caster, target, effect, chanceMultiplier))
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
            return UnityEngine.Random.value * 100f < critRate;
        }

        private static bool RollAccuracyCheck(
            CombatantController caster,
            CombatantController target,
            SkillEffect effect,
            float chanceMultiplier)
        {
            float accuracy = caster.Monster.Stats.FinalStats.accuracy;
            float resistance = target.Monster.Stats.FinalStats.resistance;
            
            float modifiedBaseChance = effect.baseChance * chanceMultiplier;
            float hitChance = Mathf.Clamp(modifiedBaseChance + accuracy - resistance, 0f, 100f);
            
            return UnityEngine.Random.value * 100f < hitChance;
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

        private static void SetupVFXTargets(CombatantController caster, List<CombatantController> targets)
        {
            if (caster.AnimationController == null)
                return;

            VFXAnimationEventReceiver vfxReceiver = caster.AnimationController.GetComponent<VFXAnimationEventReceiver>();
            if (vfxReceiver == null)
                return;

            if (targets != null && targets.Count > 0)
            {
                vfxReceiver.SetCurrentTargets(targets);
            }
        }
    }
}
