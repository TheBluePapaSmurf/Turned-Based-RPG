using System;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    public enum RuneSlot
    {
        Slot1 = 1,
        Slot2 = 2,
        Slot3 = 3,
        Slot4 = 4,
        Slot5 = 5,
        Slot6 = 6
    }

    public enum RuneSetType
    {
        None,
        Energy,
        Guard,
        Swift,
        Blade,
        Rage,
        Focus,
        Endure,
        Fatal,
        Vampire,
        Violent,
        Nemesis,
        Will,
        Shield,
        Revenge,
        Despair,
        Destroy,
        Fight,
        Determination,
        Enhance,
        Accuracy,
        Tolerance
    }

    public enum RuneRarity
    {
        Common,
        Rare,
        Heroic,
        Legendary,
        Ancient
    }

    public enum RuneStat
    {
        HealthPointsFlat,
        HealthPointsPercent,
        AttackFlat,
        AttackPercent,
        DefenseFlat,
        DefensePercent,
        SpeedFlat,
        CriticalRate,
        CriticalDamage,
        Accuracy,
        Resistance
    }

    [Serializable]
    public class RuneSubStat
    {
        public RuneStat stat;
        public int value;

        public RuneSubStat(RuneStat stat, int value)
        {
            this.stat = stat;
            this.value = value;
        }
    }

    [CreateAssetMenu(fileName = "New Rune", menuName = "Soul Casters/Data/Rune Data")]
    public class RuneData : ScriptableObject
    {
        [Header("Identity")]
        [ReadOnly]
        [SerializeField] private string runeId;
        [SerializeField] private string runeName;
        [SerializeField] private RuneSlot slot;
        [SerializeField] private RuneSetType setType;
        [SerializeField] private RuneRarity rarity;

        [Header("Level")]
        [SerializeField] private int level = 0;
        [SerializeField] private int maxLevel = GameConstants.Runes.MaxRuneLevel;

        [Header("Main Stat")]
        [SerializeField] private RuneStat mainStat;
        [SerializeField] private int mainStatValue;

        [Header("Sub Stats")]
        [SerializeField] private RuneSubStat[] subStats = new RuneSubStat[0];

        [Header("Visuals")]
        [SerializeField] private Sprite icon;

        public string RuneId => runeId;
        public string RuneName => runeName;
        public RuneSlot Slot => slot;
        public RuneSetType SetType => setType;
        public RuneRarity Rarity => rarity;
        public int Level => level;
        public int MaxLevel => maxLevel;
        public RuneStat MainStat => mainStat;
        public int MainStatValue => mainStatValue;
        public RuneSubStat[] SubStats => subStats;
        public Sprite Icon => icon;

        public bool CanUpgrade()
        {
            return level < maxLevel;
        }

        public float GetUpgradeSuccessChance()
        {
            float baseChance = level switch
            {
                0 => 1.0f,
                1 => 1.0f,
                2 => 1.0f,
                3 => 0.95f,
                4 => 0.90f,
                5 => 0.85f,
                6 => 0.80f,
                7 => 0.75f,
                8 => 0.70f,
                9 => 0.65f,
                10 => 0.60f,
                11 => 0.55f,
                12 => 0.50f,
                13 => 0.45f,
                14 => 0.40f,
                _ => 0.40f
            };

            float rarityModifier = rarity switch
            {
                RuneRarity.Common => 0f,
                RuneRarity.Rare => -0.05f,
                RuneRarity.Heroic => -0.10f,
                RuneRarity.Legendary => -0.15f,
                RuneRarity.Ancient => -0.20f,
                _ => 0f
            };

            return Mathf.Clamp(baseChance + rarityModifier, 0.05f, 1.0f);
        }

        public bool TryUpgradeLevel()
        {
            if (!CanUpgrade())
            {
                return false;
            }

            float successChance = GetUpgradeSuccessChance();
            float roll = UnityEngine.Random.Range(0f, 1f);

            #if UNITY_EDITOR
            UnityEngine.Debug.Log($"[RuneData] Upgrade attempt for {runeName} (Level {level}): {(roll <= successChance ? "SUCCESS" : "FAILED")} (Chance: {successChance:P0}, Roll: {roll:F2})");
            #endif

            if (roll <= successChance)
            {
                int oldValue = mainStatValue;
                level++;
                UpdateMainStatValue();
                
                if (level % GameConstants.Runes.SubStatUpgradeInterval == 0)
                {
                    ProcessSubStatMilestone();
                }
                
                #if UNITY_EDITOR
                UnityEngine.Debug.Log($"[RuneData] Upgraded {runeName} to level {level}. Main stat: {oldValue} → {mainStatValue}");
                #endif

                return true;
            }

            return false;
        }

        public void UpgradeLevel()
        {
            if (CanUpgrade())
            {
                int oldValue = mainStatValue;
                level++;
                UpdateMainStatValue();
                
                if (level % GameConstants.Runes.SubStatUpgradeInterval == 0)
                {
                    ProcessSubStatMilestone();
                }
                
                #if UNITY_EDITOR
                UnityEngine.Debug.Log($"[RuneData] Upgraded {runeName} to level {level}. Main stat: {oldValue} → {mainStatValue}");
                #endif
            }
        }

        private void UpdateMainStatValue()
        {
            float growthRate = GameConstants.Runes.MainStatGrowthRatePerLevel;
            mainStatValue = Mathf.RoundToInt(mainStatValue * growthRate);
        }

        private void ProcessSubStatMilestone()
        {
            int currentSubStatCount = GetCurrentSubStatCount();
            
            if (currentSubStatCount < GameConstants.Runes.MaxSubStats)
            {
                AddNewSubStat();
            }
            else
            {
                UpgradeRandomSubStat();
            }
        }

        private int GetCurrentSubStatCount()
        {
            if (subStats == null) return 0;
            
            int count = 0;
            foreach (var subStat in subStats)
            {
                if (subStat != null && subStat.value > 0)
                {
                    count++;
                }
            }
            return count;
        }

        private void AddNewSubStat()
        {
            var usedStats = new System.Collections.Generic.List<RuneStat>();
            usedStats.Add(mainStat);
            
            foreach (var subStat in subStats)
            {
                if (subStat != null && subStat.value > 0)
                {
                    usedStats.Add(subStat.stat);
                }
            }
            
            var availableStats = new System.Collections.Generic.List<RuneStat>();
            foreach (RuneStat stat in System.Enum.GetValues(typeof(RuneStat)))
            {
                if (!usedStats.Contains(stat))
                {
                    availableStats.Add(stat);
                }
            }
            
            if (availableStats.Count == 0)
            {
                #if UNITY_EDITOR
                UnityEngine.Debug.LogWarning($"[RuneData] {runeName} has no available stats to add!");
                #endif
                return;
            }
            
            int randomIndex = UnityEngine.Random.Range(0, availableStats.Count);
            RuneStat newStat = availableStats[randomIndex];
            int newValue = GetSubStatValueForRarity(newStat);
            
            var newSubStatsList = new System.Collections.Generic.List<RuneSubStat>();
            if (subStats != null)
            {
                foreach (var subStat in subStats)
                {
                    if (subStat != null && subStat.value > 0)
                    {
                        newSubStatsList.Add(subStat);
                    }
                }
            }
            
            newSubStatsList.Add(new RuneSubStat(newStat, newValue));
            subStats = newSubStatsList.ToArray();
            
            #if UNITY_EDITOR
            UnityEngine.Debug.Log($"[RuneData] ✨ Level {level} milestone! Added new substat '{newStat}': {newValue} (Total substats: {newSubStatsList.Count}/4)");
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }

        private int GetSubStatValueForRarity(RuneStat stat)
        {
            bool isPercentage = stat == RuneStat.AttackPercent || stat == RuneStat.DefensePercent || 
                                stat == RuneStat.HealthPointsPercent;
            bool isCritRate = stat == RuneStat.CriticalRate;
            bool isCritDmg = stat == RuneStat.CriticalDamage;
            bool isAccRes = stat == RuneStat.Accuracy || stat == RuneStat.Resistance;
            bool isSpeed = stat == RuneStat.SpeedFlat;
            bool isHPFlat = stat == RuneStat.HealthPointsFlat;
            bool isATKFlat = stat == RuneStat.AttackFlat;
            bool isDEFFlat = stat == RuneStat.DefenseFlat;

            int baseValue = 0;
            int rarityBonus = (int)rarity;

            if (isPercentage)
            {
                baseValue = UnityEngine.Random.Range(4, 9);
                return baseValue + (rarityBonus * 1);
            }
            else if (isCritRate)
            {
                baseValue = UnityEngine.Random.Range(3, 7);
                return baseValue + (rarityBonus * 1);
            }
            else if (isCritDmg)
            {
                baseValue = UnityEngine.Random.Range(4, 8);
                return baseValue + (rarityBonus * 1);
            }
            else if (isAccRes)
            {
                baseValue = UnityEngine.Random.Range(4, 8);
                return baseValue + (rarityBonus * 1);
            }
            else if (isSpeed)
            {
                baseValue = UnityEngine.Random.Range(3, 7);
                return baseValue + rarityBonus;
            }
            else if (isHPFlat)
            {
                baseValue = UnityEngine.Random.Range(135, 376);
                return baseValue + (rarityBonus * 50);
            }
            else if (isATKFlat || isDEFFlat)
            {
                baseValue = UnityEngine.Random.Range(14, 38);
                return baseValue + (rarityBonus * 5);
            }

            return baseValue;
        }

        private void UpgradeRandomSubStat()
        {
            if (subStats == null || subStats.Length == 0)
            {
                #if UNITY_EDITOR
                UnityEngine.Debug.LogWarning($"[RuneData] {runeName} has no substats to upgrade!");
                #endif
                return;
            }

            var availableSubStats = new System.Collections.Generic.List<RuneSubStat>();
            for (int i = 0; i < subStats.Length; i++)
            {
                if (subStats[i] != null && subStats[i].value > 0)
                {
                    availableSubStats.Add(subStats[i]);
                }
            }

            if (availableSubStats.Count == 0)
            {
                #if UNITY_EDITOR
                UnityEngine.Debug.LogWarning($"[RuneData] {runeName} has no valid substats to upgrade!");
                #endif
                return;
            }

            int randomIndex = UnityEngine.Random.Range(0, availableSubStats.Count);
            RuneSubStat selectedSubStat = availableSubStats[randomIndex];
            
            int oldSubStatValue = selectedSubStat.value;
            selectedSubStat.value = Mathf.RoundToInt(selectedSubStat.value * GameConstants.Runes.SubStatGrowthRate);
            
            #if UNITY_EDITOR
            UnityEngine.Debug.Log($"[RuneData] 🌟 Level {level} milestone! Upgraded substat '{selectedSubStat.stat}': {oldSubStatValue} → {selectedSubStat.value}");
            #endif
        }

        public int GetSetBonusRequirement()
        {
            return setType switch
            {
                RuneSetType.Energy or RuneSetType.Guard or RuneSetType.Swift or
                RuneSetType.Blade or RuneSetType.Rage or RuneSetType.Focus or
                RuneSetType.Endure or RuneSetType.Fatal or RuneSetType.Vampire or
                RuneSetType.Violent or RuneSetType.Nemesis or RuneSetType.Will or
                RuneSetType.Shield or RuneSetType.Revenge or RuneSetType.Despair or
                RuneSetType.Destroy => GameConstants.Runes.Set4PieceRequirement,

                RuneSetType.Fight or RuneSetType.Determination or
                RuneSetType.Enhance or RuneSetType.Accuracy or RuneSetType.Tolerance => GameConstants.Runes.Set2PieceRequirement,

                _ => 0
            };
        }

        public int GetMaxSubStatsForRarity()
        {
            return rarity switch
            {
                RuneRarity.Common => 0,
                RuneRarity.Rare => 1,
                RuneRarity.Heroic => 2,
                RuneRarity.Legendary => 3,
                RuneRarity.Ancient => 4,
                _ => 0
            };
        }

#if UNITY_EDITOR
        public void SetRuneProperties(string name, RuneSlot runeSlot, RuneSetType runeSetType, RuneRarity runeRarity,
            RuneStat runeMainStat, int runeMainStatValue, RuneSubStat[] runeSubStats, Sprite runeIcon)
        {
            runeName = name;
            slot = runeSlot;
            setType = runeSetType;
            rarity = runeRarity;
            mainStat = runeMainStat;
            mainStatValue = runeMainStatValue;
            subStats = runeSubStats;
            icon = runeIcon;
            level = 0;
        }
#endif

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(runeId))
            {
                GenerateUniqueId();
            }

            if (string.IsNullOrEmpty(runeName))
            {
                runeName = $"{setType} Rune - Slot {(int)slot}";
            }

            level = Mathf.Clamp(level, 0, maxLevel);
        }

        private void Reset()
        {
            GenerateUniqueId();
        }

        private void GenerateUniqueId()
        {
            runeId = $"RUNE_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}
