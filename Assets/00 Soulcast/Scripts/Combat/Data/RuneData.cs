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
        [SerializeField] private RuneSubStat[] subStats = new RuneSubStat[4];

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

        public void UpgradeLevel()
        {
            if (CanUpgrade())
            {
                level++;
            }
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
