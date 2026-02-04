using UnityEngine;

namespace Soulcast.Combat.Data
{
    [CreateAssetMenu(fileName = "LevelScalingProfile", menuName = "Soul Casters/Combat/Level Scaling Profile")]
    public class LevelScalingProfile : ScriptableObject
    {
        [Header("Piecewise Curve Settings")]
        [Tooltip("Level where early-game curve ends and late-game begins (default: 20)")]
        [Range(1, 100)]
        [SerializeField] private int earlyEndLevel = 20;

        [Header("Attack Scaling")]
        [Tooltip("ATK growth per level during early game (levels 1-earlyEndLevel)")]
        [Range(0f, 0.20f)]
        [SerializeField] private float atkEarlyPerLevel = 0.06f;

        [Tooltip("ATK growth per level during late game (levels earlyEndLevel+)")]
        [Range(0f, 0.20f)]
        [SerializeField] private float atkLatePerLevel = 0.02f;

        [Header("Health Scaling")]
        [Tooltip("HP growth per level during early game")]
        [Range(0f, 0.20f)]
        [SerializeField] private float hpEarlyPerLevel = 0.04f;

        [Tooltip("HP growth per level during late game")]
        [Range(0f, 0.20f)]
        [SerializeField] private float hpLatePerLevel = 0.02f;

        [Header("Defense Scaling")]
        [Tooltip("DEF growth per level during early game")]
        [Range(0f, 0.20f)]
        [SerializeField] private float defEarlyPerLevel = 0.03f;

        [Tooltip("DEF growth per level during late game")]
        [Range(0f, 0.20f)]
        [SerializeField] private float defLatePerLevel = 0.02f;

        [Header("Speed Scaling")]
        [Tooltip("How speed scales with level")]
        [SerializeField] private SpeedScalingMode spdMode = SpeedScalingMode.Mild;

        [Tooltip("SPD growth per level during early game (if Mild mode)")]
        [Range(0f, 0.10f)]
        [SerializeField] private float spdEarlyPerLevel = 0.01f;

        [Tooltip("SPD growth per level during late game (if Mild mode)")]
        [Range(0f, 0.10f)]
        [SerializeField] private float spdLatePerLevel = 0.01f;

        public int EarlyEndLevel => earlyEndLevel;
        public float AtkEarlyPerLevel => atkEarlyPerLevel;
        public float AtkLatePerLevel => atkLatePerLevel;
        public float HpEarlyPerLevel => hpEarlyPerLevel;
        public float HpLatePerLevel => hpLatePerLevel;
        public float DefEarlyPerLevel => defEarlyPerLevel;
        public float DefLatePerLevel => defLatePerLevel;
        public SpeedScalingMode SpdMode => spdMode;
        public float SpdEarlyPerLevel => spdEarlyPerLevel;
        public float SpdLatePerLevel => spdLatePerLevel;

        public float CalculateStatMultiplier(int level, float earlyRate, float lateRate)
        {
            if (level <= 1)
                return 1f;

            if (level <= earlyEndLevel)
            {
                return 1f + earlyRate * (level - 1);
            }
            else
            {
                float earlyAccumulation = earlyRate * (earlyEndLevel - 1);
                float lateAccumulation = lateRate * (level - earlyEndLevel);
                return 1f + earlyAccumulation + lateAccumulation;
            }
        }

        public float GetHealthMultiplier(int level)
        {
            return CalculateStatMultiplier(level, hpEarlyPerLevel, hpLatePerLevel);
        }

        public float GetAttackMultiplier(int level)
        {
            return CalculateStatMultiplier(level, atkEarlyPerLevel, atkLatePerLevel);
        }

        public float GetDefenseMultiplier(int level)
        {
            return CalculateStatMultiplier(level, defEarlyPerLevel, defLatePerLevel);
        }

        public float GetSpeedMultiplier(int level)
        {
            if (spdMode == SpeedScalingMode.None)
                return 1f;

            return CalculateStatMultiplier(level, spdEarlyPerLevel, spdLatePerLevel);
        }

        private void OnValidate()
        {
            earlyEndLevel = Mathf.Max(1, earlyEndLevel);
        }
    }

    public enum SpeedScalingMode
    {
        None,
        Mild
    }
}
