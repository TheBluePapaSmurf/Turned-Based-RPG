using Soulcast.Combat;
using Soulcast.Combat.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Soulcast.Combat.Systems
{
    public static class StatsCalculator
    {
        private static LevelScalingProfile defaultLevelScaling;
        private static EnemyPacingProfile defaultEnemyPacing;

        public static LevelScalingProfile DefaultLevelScaling
        {
            get
            {
                if (defaultLevelScaling == null)
                {
                    defaultLevelScaling = Resources.Load<LevelScalingProfile>("DefaultLevelScaling");
                    if (defaultLevelScaling == null)
                    {
                        Debug.LogWarning("DefaultLevelScaling not found in Resources. Creating runtime instance with default values.");
                        defaultLevelScaling = ScriptableObject.CreateInstance<LevelScalingProfile>();
                    }
                }
                return defaultLevelScaling;
            }
            set => defaultLevelScaling = value;
        }

        public static EnemyPacingProfile DefaultEnemyPacing
        {
            get
            {
                if (defaultEnemyPacing == null)
                {
                    defaultEnemyPacing = Resources.Load<EnemyPacingProfile>("DefaultEnemyPacing");
                    if (defaultEnemyPacing == null)
                    {
                        Debug.LogWarning("DefaultEnemyPacing not found in Resources. Enemy pacing will be disabled.");
                    }
                }
                return defaultEnemyPacing;
            }
            set => defaultEnemyPacing = value;
        }

        public static BaseStats CalculateFinalStats(
            MonsterData monsterData,
            int currentLevel,
            int currentStars,
            RuneData[] equippedRunes = null,
            bool isEnemy = false,
            int chapterId = 0,
            LevelScalingProfile levelScalingOverride = null,
            EnemyPacingProfile enemyPacingOverride = null,
            int evolutionStage = 0)
        {
            BaseStats stats = monsterData.BaseStats;

            if (evolutionStage > 0)
            {
                BaseStats evolutionBoosts = monsterData.GetCumulativeEvolutionBoosts(evolutionStage);
                stats = stats + evolutionBoosts;
            }

            stats = ApplyStarScaling(stats, currentStars, monsterData.StarScalingFactor);

            stats = ApplyRoleModifiers(stats, monsterData.Role);

            LevelScalingProfile levelProfile = levelScalingOverride ?? DefaultLevelScaling;
            stats = ApplyLevelScaling(stats, currentLevel, levelProfile);

            if (isEnemy && chapterId > 0)
            {
                EnemyPacingProfile pacingProfile = enemyPacingOverride ?? DefaultEnemyPacing;
                if (pacingProfile != null)
                {
                    pacingProfile.ApplyPacing(ref stats, chapterId);
                }
            }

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

        private static BaseStats ApplyLevelScaling(BaseStats baseStats, int level, LevelScalingProfile profile)
        {
            if (level <= GameConstants.Leveling.MinLevel || profile == null)
                return baseStats;

            float hpMult = profile.GetHealthMultiplier(level);
            float atkMult = profile.GetAttackMultiplier(level);
            float defMult = profile.GetDefenseMultiplier(level);
            float spdMult = profile.GetSpeedMultiplier(level);

            return new BaseStats(
                Mathf.RoundToInt(baseStats.healthPoints * hpMult),
                Mathf.RoundToInt(baseStats.attack * atkMult),
                Mathf.RoundToInt(baseStats.defense * defMult),
                Mathf.RoundToInt(baseStats.speed * spdMult),
                baseStats.criticalRate,
                baseStats.criticalDamage,
                baseStats.accuracy,
                baseStats.resistance
            );
        }

        private static BaseStats ApplyStarScaling(BaseStats baseStats, int stars, float scalingFactor)
        {
            if (stars <= GameConstants.Stars.MinStars)
                return baseStats;

            float multiplier = Mathf.Pow(scalingFactor, stars - 1);
            
            return new BaseStats(
                Mathf.RoundToInt(baseStats.healthPoints * multiplier),
                Mathf.RoundToInt(baseStats.attack * multiplier),
                Mathf.RoundToInt(baseStats.defense * multiplier),
                Mathf.RoundToInt(baseStats.speed * multiplier),
                baseStats.criticalRate,
                baseStats.criticalDamage,
                baseStats.accuracy,
                baseStats.resistance
            );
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

        public static void DebugPrintStats(
            MonsterData monsterData,
            int level,
            int stars,
            bool isEnemy,
            int chapterId = 0,
            LevelScalingProfile levelScalingOverride = null,
            EnemyPacingProfile enemyPacingOverride = null)
        {
            BaseStats finalStats = CalculateFinalStats(
                monsterData, 
                level, 
                stars, 
                null, 
                isEnemy, 
                chapterId, 
                levelScalingOverride, 
                enemyPacingOverride
            );

            string enemyLabel = isEnemy ? $" [ENEMY - Chapter {chapterId}]" : " [PLAYER]";
            Debug.Log($"===== {monsterData.MonsterName} (Lvl {level}, {stars}★, {monsterData.Role}){enemyLabel} =====\n" +
                      $"PRIMARY STATS:\n" +
                      $"  HP:  {finalStats.healthPoints}\n" +
                      $"  ATK: {finalStats.attack}\n" +
                      $"  DEF: {finalStats.defense}\n" +
                      $"  SPD: {finalStats.speed}\n" +
                      $"SECONDARY STATS:\n" +
                      $"  Crit Rate:   {finalStats.criticalRate}%\n" +
                      $"  Crit Damage: {finalStats.criticalDamage}%\n" +
                      $"  Accuracy:    {finalStats.accuracy}%\n" +
                      $"  Resistance:  {finalStats.resistance}%");
        }

        public static string GetStatsComparison(
            MonsterData monsterData,
            int earlyLevel,
            int lateLevel,
            int stars,
            bool isEnemy,
            int earlyChapter = 1,
            int lateChapter = 3)
        {
            BaseStats earlyStats = CalculateFinalStats(monsterData, earlyLevel, stars, null, isEnemy, earlyChapter);
            BaseStats lateStats = CalculateFinalStats(monsterData, lateLevel, stars, null, isEnemy, lateChapter);

            float hpGrowth = ((float)lateStats.healthPoints / earlyStats.healthPoints - 1f) * 100f;
            float atkGrowth = ((float)lateStats.attack / earlyStats.attack - 1f) * 100f;
            float defGrowth = ((float)lateStats.defense / earlyStats.defense - 1f) * 100f;

            return $"{monsterData.MonsterName} ({stars}★ {monsterData.Role})\n" +
                   $"Early (Lvl {earlyLevel}, Ch{earlyChapter}): HP={earlyStats.healthPoints} ATK={earlyStats.attack} DEF={earlyStats.defense}\n" +
                   $"Late  (Lvl {lateLevel}, Ch{lateChapter}): HP={lateStats.healthPoints} ATK={lateStats.attack} DEF={lateStats.defense}\n" +
                   $"Growth: HP +{hpGrowth:F1}%, ATK +{atkGrowth:F1}%, DEF +{defGrowth:F1}%";
        }
    }
}
