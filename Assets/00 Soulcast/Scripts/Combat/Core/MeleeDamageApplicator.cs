using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using System.Collections.Generic;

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

            Debug.Log($"[MeleeDamageApplicator] ✓ Registered melee skill {skill.SkillName} with {totalHits} hits");
        }

        private void HandleMeleeImpact(CombatantController attacker, CombatantController target, SkillData skill)
        {
            MeleeSkillContext context = FindContextForImpact(attacker, skill);
            
            if (context == null)
            {
                Debug.LogWarning($"[MeleeDamageApplicator] No pending context found for {skill.SkillName}");
                return;
            }

            if (!target.IsAlive)
            {
                Debug.Log($"[MeleeDamageApplicator] Target {target.Name} is already dead, skipping damage");
                context.hitsRemaining--;
                return;
            }

            Debug.Log($"[MeleeDamageApplicator] ⚔️ Applying melee damage from {attacker.Name} to {target.Name}");

            if (context.useQTE && context.qteOutcome != null)
            {
                ApplyMeleeDamageWithQTE(context, target);
            }
            else
            {
                ApplyMeleeDamage(context, target);
            }

            context.hitsRemaining--;

            if (context.hitsRemaining <= 0)
            {
                RemoveContext(context);
            }
        }

        private void ApplyMeleeDamage(MeleeSkillContext context, CombatantController target)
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

        private void ApplyMeleeDamageWithQTE(MeleeSkillContext context, CombatantController target)
        {
            int totalDamageDealt = 0;
            foreach (var effect in context.skill.Effects)
            {
                if (effect.effectType == EffectType.Damage)
                {
                    totalDamageDealt += ApplyDamageEffectWithQTE(context.caster, target, effect, context.skill, context.qteOutcome, context.result);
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

            int damage = UnityEngine.Mathf.Max(1, UnityEngine.Mathf.RoundToInt(finalDamage));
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

            int damage = UnityEngine.Mathf.Max(1, UnityEngine.Mathf.RoundToInt(finalDamage));
            int passiveBonus = CalculatePassiveDamageBonus(caster, target);
            int totalDamage = damage + passiveBonus;
            
            target.TakeDamage(totalDamage);
            result.AddDamage(totalDamage);
            
            CombatEvents.RaiseDamageDealt(caster, target, skill, totalDamage, isCritical);
            return totalDamage;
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
        /// Calculates bonus true damage from the WhenHPHigherThanEnemy passive trigger,
        /// scaled off the attacker's max HP. Returns 0 if conditions are not met.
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

            float bonusDamage = 0f;
            foreach (SkillEffect passiveEffect in passiveSkill.Effects)
            {
                if (passiveEffect.effectType != EffectType.Damage)
                    continue;

                float maxHp = attacker.Monster.Stats.MaxHealth;
                bonusDamage += maxHp * passiveEffect.scalingMultiplier;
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
