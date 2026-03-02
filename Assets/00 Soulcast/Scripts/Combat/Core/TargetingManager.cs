using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Data;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    public static class TargetingManager
    {
        public static List<CombatantController> GetValidTargets(
            CombatantController caster,
            SkillData skill,
            List<CombatantController> allyCombatants,
            List<CombatantController> enemyCombatants)
        {
            var potentialTargets = GetPotentialTargets(
                caster,
                skill.TargetType,
                allyCombatants,
                enemyCombatants
            );

            var validTargets = FilterValidTargets(potentialTargets);

            if (skill.NumberOfTargets > 0 && validTargets.Count > skill.NumberOfTargets)
            {
                validTargets = SelectRandomTargets(validTargets, skill.NumberOfTargets);
            }

            return validTargets;
        }

        private static List<CombatantController> GetPotentialTargets(
            CombatantController caster,
            TargetType targetType,
            List<CombatantController> allies,
            List<CombatantController> enemies)
        {
            return targetType switch
            {
                TargetType.Self => new List<CombatantController> { caster },
                TargetType.Enemy => enemies,
                TargetType.Random => enemies,
                TargetType.Team => allies,
                TargetType.AllEnemies => enemies,
                TargetType.AllAllies => allies,
                TargetType.Everyone => allies.Concat(enemies).ToList(),
                TargetType.LowestHPAlly => GetLowestHPAlly(allies),
                TargetType.HighestHPAlly => GetHighestHPAlly(allies),
                _ => new List<CombatantController>()
            };
        }

        private static List<CombatantController> GetLowestHPAlly(List<CombatantController> allies)
        {
            if (allies == null || allies.Count == 0)
                return new List<CombatantController>();
            
            var validAllies = allies.Where(a => a != null && a.IsAlive).ToList();
            if (validAllies.Count == 0)
                return new List<CombatantController>();
            
            var lowestHPAlly = validAllies.OrderBy(a => a.Monster.Stats.CurrentHP).First();
            return new List<CombatantController> { lowestHPAlly };
        }

        private static List<CombatantController> GetHighestHPAlly(List<CombatantController> allies)
        {
            if (allies == null || allies.Count == 0)
                return new List<CombatantController>();
            
            var validAllies = allies.Where(a => a != null && a.IsAlive).ToList();
            if (validAllies.Count == 0)
                return new List<CombatantController>();
            
            var highestHPAlly = validAllies.OrderByDescending(a => a.Monster.Stats.CurrentHP).First();
            return new List<CombatantController> { highestHPAlly };
        }

        private static List<CombatantController> FilterValidTargets(
            List<CombatantController> targets)
        {
            return targets
                .Where(t => t != null && t.IsAlive)
                .ToList();
        }

        public static List<CombatantController> SelectRandomTargets(
            List<CombatantController> targets,
            int count)
        {
            if (targets.Count <= count)
                return targets;

            var shuffled = targets.OrderBy(x => Random.value).ToList();
            return shuffled.Take(count).ToList();
        }

        public static CombatantController SelectSingleTarget(
            List<CombatantController> targets,
            TargetSelectionStrategy strategy = TargetSelectionStrategy.Random)
        {
            if (targets == null || targets.Count == 0)
                return null;

            return strategy switch
            {
                TargetSelectionStrategy.Random => SelectRandomTarget(targets),
                TargetSelectionStrategy.LowestHP => SelectLowestHP(targets),
                TargetSelectionStrategy.HighestHP => SelectHighestHP(targets),
                TargetSelectionStrategy.LowestHPPercent => SelectLowestHPPercent(targets),
                TargetSelectionStrategy.HighestHPPercent => SelectHighestHPPercent(targets),
                TargetSelectionStrategy.HighestAttack => SelectHighestAttack(targets),
                TargetSelectionStrategy.HighestSpeed => SelectHighestSpeed(targets),
                _ => SelectRandomTarget(targets)
            };
        }

        private static CombatantController SelectRandomTarget(
            List<CombatantController> targets)
        {
            return targets[Random.Range(0, targets.Count)];
        }

        private static CombatantController SelectLowestHP(
            List<CombatantController> targets)
        {
            return targets.OrderBy(t => t.Monster.Stats.CurrentHP).First();
        }

        private static CombatantController SelectHighestHP(
            List<CombatantController> targets)
        {
            return targets.OrderByDescending(t => t.Monster.Stats.CurrentHP).First();
        }

        private static CombatantController SelectLowestHPPercent(
            List<CombatantController> targets)
        {
            return targets.OrderBy(t => t.Monster.Stats.HPPercent).First();
        }

        private static CombatantController SelectHighestHPPercent(
            List<CombatantController> targets)
        {
            return targets.OrderByDescending(t => t.Monster.Stats.HPPercent).First();
        }

        private static CombatantController SelectHighestAttack(
            List<CombatantController> targets)
        {
            return targets.OrderByDescending(t => t.Monster.Stats.FinalStats.attack).First();
        }

        private static CombatantController SelectHighestSpeed(
            List<CombatantController> targets)
        {
            return targets.OrderByDescending(t => t.Monster.Stats.FinalStats.speed).First();
        }

        public static bool ValidateTarget(
            CombatantController target,
            CombatantController caster,
            TargetType targetType,
            bool isAlly)
        {
            if (target == null || !target.IsAlive)
                return false;

            return targetType switch
            {
                TargetType.Self => target == caster,
                TargetType.Enemy => !isAlly,
                TargetType.Random => !isAlly,
                TargetType.Team => isAlly,
                TargetType.AllEnemies => !isAlly,
                TargetType.AllAllies => isAlly,
                TargetType.Everyone => true,
                TargetType.LowestHPAlly => isAlly,
                TargetType.HighestHPAlly => isAlly,
                _ => false
            };
        }
    }

    public enum TargetSelectionStrategy
    {
        Random,
        LowestHP,
        HighestHP,
        LowestHPPercent,
        HighestHPPercent,
        HighestAttack,
        HighestSpeed
    }
}
