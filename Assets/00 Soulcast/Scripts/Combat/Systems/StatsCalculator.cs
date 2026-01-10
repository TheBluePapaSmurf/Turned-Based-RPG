using Soulcast.Combat.Data;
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
            return setType switch
            {
                RuneSetType.Energy => new BaseStats(0, 0, 0, 0),
                RuneSetType.Guard => new BaseStats(0, 0, 45, 0),
                RuneSetType.Swift => new BaseStats(0, 0, 0, 25),
                RuneSetType.Blade => new BaseStats(0, 0, 0, 0, 12, 0, 0, 0),
                RuneSetType.Rage => new BaseStats(0, 0, 0, 0, 0, 40, 0, 0),
                RuneSetType.Focus => new BaseStats(0, 0, 0, 0, 0, 0, 20, 0),
                RuneSetType.Endure => new BaseStats(0, 0, 0, 0, 0, 0, 0, 20),
                RuneSetType.Fatal => new BaseStats(0, 35, 0, 0),
                RuneSetType.Fight => new BaseStats(0, 8, 0, 0),
                RuneSetType.Determination => new BaseStats(0, 0, 8, 0),
                RuneSetType.Enhance => new BaseStats(0, 0, 0, 0, 0, 0, 10, 0),
                RuneSetType.Accuracy => new BaseStats(0, 0, 0, 0, 0, 0, 10, 0),
                RuneSetType.Tolerance => new BaseStats(0, 0, 0, 0, 0, 0, 0, 10),
                _ => new BaseStats(0, 0, 0, 0)
            };
        }
    }
}
