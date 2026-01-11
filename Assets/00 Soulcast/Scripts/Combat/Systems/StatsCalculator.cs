using Soulcast.Combat;
using Soulcast.Combat.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Soulcast.Combat.Systems
{
    public static class StatsCalculator
    {
        public static BaseStats CalculateFinalStats(
            MonsterData monsterData,
            int currentLevel,
            int currentStars,
            RuneData[] equippedRunes = null)
        {
            BaseStats stats = monsterData.BaseStats;

            stats = ApplyRoleModifiers(stats, monsterData.Role);

            stats = ApplyLevelScaling(stats, currentLevel, monsterData.LevelScalingFactor);

            stats = ApplyStarScaling(stats, currentStars, monsterData.StarScalingFactor);

            if (equippedRunes != null)
            {
                stats = ApplyRuneModifiers(stats, equippedRunes);
                stats = ApplyRuneSetBonuses(stats, equippedRunes);
            }

            return stats;
        }

        private static BaseStats ApplyRoleModifiers(BaseStats baseStats, MonsterRole role)
        {
            var modifiers = RoleStatModifiers.GetModifiersForRole(role);
            return modifiers.ApplyToStats(baseStats);
        }

        private static BaseStats ApplyLevelScaling(BaseStats baseStats, int level, float scalingFactor)
        {
            if (level <= GameConstants.Leveling.MinLevel)
                return baseStats;

            float multiplier = Mathf.Pow(scalingFactor, level - 1);
            return baseStats * multiplier;
        }

        private static BaseStats ApplyStarScaling(BaseStats baseStats, int stars, float scalingFactor)
        {
            if (stars <= GameConstants.Stars.MinStars)
                return baseStats;

            float multiplier = Mathf.Pow(scalingFactor, stars - 1);
            return baseStats * multiplier;
        }

        private static BaseStats ApplyRuneModifiers(BaseStats baseStats, RuneData[] runes)
        {
            int hpFlat = 0, atkFlat = 0, defFlat = 0, spdFlat = 0;
            float hpPercent = 0f, atkPercent = 0f, defPercent = 0f;
            int critRate = 0, critDmg = 0, accuracy = 0, resistance = 0;

            foreach (var rune in runes)
            {
                if (rune == null) continue;

                ApplyRuneStat(rune.MainStat, rune.MainStatValue,
                    ref hpFlat, ref atkFlat, ref defFlat, ref spdFlat,
                    ref hpPercent, ref atkPercent, ref defPercent,
                    ref critRate, ref critDmg, ref accuracy, ref resistance);

                if (rune.SubStats != null)
                {
                    foreach (var subStat in rune.SubStats)
                    {
                        if (subStat != null)
                        {
                            ApplyRuneStat(subStat.stat, subStat.value,
                                ref hpFlat, ref atkFlat, ref defFlat, ref spdFlat,
                                ref hpPercent, ref atkPercent, ref defPercent,
                                ref critRate, ref critDmg, ref accuracy, ref resistance);
                        }
                    }
                }
            }

            return new BaseStats(
                baseStats.healthPoints + hpFlat + Mathf.RoundToInt(baseStats.healthPoints * hpPercent / 100f),
                baseStats.attack + atkFlat + Mathf.RoundToInt(baseStats.attack * atkPercent / 100f),
                baseStats.defense + defFlat + Mathf.RoundToInt(baseStats.defense * defPercent / 100f),
                baseStats.speed + spdFlat,
                Mathf.Clamp(baseStats.criticalRate + critRate, 
                    GameConstants.Stats.MinCriticalRate, 
                    GameConstants.Stats.MaxCriticalRate),
                Mathf.Clamp(baseStats.criticalDamage + critDmg, 
                    GameConstants.Stats.MinCriticalDamage, 
                    GameConstants.Stats.MaxCriticalDamage),
                Mathf.Clamp(baseStats.accuracy + accuracy, 
                    GameConstants.Stats.MinAccuracy, 
                    GameConstants.Stats.MaxAccuracy),
                Mathf.Clamp(baseStats.resistance + resistance, 
                    GameConstants.Stats.MinResistance, 
                    GameConstants.Stats.MaxResistance)
            );
        }

        private static BaseStats ApplyRuneSetBonuses(BaseStats baseStats, RuneData[] runes)
        {
            var activeSets = GetActiveRuneSets(runes);
            
            int hpBonus = 0, atkBonus = 0, defBonus = 0, spdBonus = 0;
            int critRate = 0, critDmg = 0, accuracy = 0, resistance = 0;

            foreach (var setType in activeSets)
            {
                var bonus = RuneSetBonus.GetSetBonus(setType);
                
                if (RuneSetBonus.IsPercentageBonus(setType))
                {
                    switch (setType)
                    {
                        case RuneSetType.Energy:
                        case RuneSetType.Enhance:
                            hpBonus += Mathf.RoundToInt(baseStats.healthPoints * bonus.effectValue / 100f);
                            break;
                        case RuneSetType.Fatal:
                        case RuneSetType.Fight:
                            atkBonus += Mathf.RoundToInt(baseStats.attack * bonus.effectValue / 100f);
                            break;
                        case RuneSetType.Guard:
                        case RuneSetType.Determination:
                            defBonus += Mathf.RoundToInt(baseStats.defense * bonus.effectValue / 100f);
                            break;
                        case RuneSetType.Swift:
                            spdBonus += Mathf.RoundToInt(baseStats.speed * bonus.effectValue / 100f);
                            break;
                    }
                }
                
                critRate += bonus.statBonus.criticalRate;
                critDmg += bonus.statBonus.criticalDamage;
                accuracy += bonus.statBonus.accuracy;
                resistance += bonus.statBonus.resistance;
            }

            return new BaseStats(
                baseStats.healthPoints + hpBonus,
                baseStats.attack + atkBonus,
                baseStats.defense + defBonus,
                baseStats.speed + spdBonus,
                Mathf.Clamp(baseStats.criticalRate + critRate, 
                    GameConstants.Stats.MinCriticalRate, 
                    GameConstants.Stats.MaxCriticalRate),
                Mathf.Clamp(baseStats.criticalDamage + critDmg, 
                    GameConstants.Stats.MinCriticalDamage, 
                    GameConstants.Stats.MaxCriticalDamage),
                Mathf.Clamp(baseStats.accuracy + accuracy, 
                    GameConstants.Stats.MinAccuracy, 
                    GameConstants.Stats.MaxAccuracy),
                Mathf.Clamp(baseStats.resistance + resistance, 
                    GameConstants.Stats.MinResistance, 
                    GameConstants.Stats.MaxResistance)
            );
        }

        public static List<RuneSetType> GetActiveRuneSets(RuneData[] runes)
        {
            var activeSets = new List<RuneSetType>();
            
            if (runes == null || runes.Length == 0)
                return activeSets;

            var setTypeCounts = new Dictionary<RuneSetType, int>();
            
            foreach (var rune in runes)
            {
                if (rune == null || rune.SetType == RuneSetType.None)
                    continue;

                if (!setTypeCounts.ContainsKey(rune.SetType))
                    setTypeCounts[rune.SetType] = 0;
                
                setTypeCounts[rune.SetType]++;
            }

            foreach (var kvp in setTypeCounts)
            {
                var setType = kvp.Key;
                var count = kvp.Value;
                
                if (runes[0] == null)
                    continue;

                var requirement = runes.First(r => r != null && r.SetType == setType)?.GetSetBonusRequirement() ?? 0;
                
                if (requirement == 0)
                    continue;

                int completedSets = count / requirement;
                
                for (int i = 0; i < completedSets; i++)
                {
                    activeSets.Add(setType);
                }
            }

            return activeSets;
        }

        public static Dictionary<RuneSetType, RuneSetEffectType> GetActiveRuneSetEffects(RuneData[] runes)
        {
            var effects = new Dictionary<RuneSetType, RuneSetEffectType>();
            var activeSets = GetActiveRuneSets(runes);

            foreach (var setType in activeSets)
            {
                var bonus = RuneSetBonus.GetSetBonus(setType);
                if (bonus.effectType != RuneSetEffectType.None)
                {
                    effects[setType] = bonus.effectType;
                }
            }

            return effects;
        }

        private static void ApplyRuneStat(
            RuneStat stat, int value,
            ref int hpFlat, ref int atkFlat, ref int defFlat, ref int spdFlat,
            ref float hpPercent, ref float atkPercent, ref float defPercent,
            ref int critRate, ref int critDmg, ref int accuracy, ref int resistance)
        {
            switch (stat)
            {
                case RuneStat.HealthPointsFlat: hpFlat += value; break;
                case RuneStat.AttackFlat: atkFlat += value; break;
                case RuneStat.DefenseFlat: defFlat += value; break;
                case RuneStat.SpeedFlat: spdFlat += value; break;
                case RuneStat.HealthPointsPercent: hpPercent += value; break;
                case RuneStat.AttackPercent: atkPercent += value; break;
                case RuneStat.DefensePercent: defPercent += value; break;
                case RuneStat.CriticalRate: critRate += value; break;
                case RuneStat.CriticalDamage: critDmg += value; break;
                case RuneStat.Accuracy: accuracy += value; break;
                case RuneStat.Resistance: resistance += value; break;
            }
        }

        public static BaseStats GetSetBonus(RuneSetType setType)
        {
            return RuneSetBonus.GetSetBonus(setType).statBonus;
        }
    }
}
