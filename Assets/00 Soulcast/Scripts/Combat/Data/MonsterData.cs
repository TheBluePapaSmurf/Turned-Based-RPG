using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    [CreateAssetMenu(fileName = "New Monster", menuName = "Soul Casters/Data/Monster Data")]
    public class MonsterData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string monsterId;
        [SerializeField] private string monsterName;
        [SerializeField] private ElementData element;
        [SerializeField] private MonsterRole role;
        [SerializeField] [TextArea(3, 5)] private string description;

        [Header("Rarity")]
        [Tooltip("Base star rating (1-6) - determines natural rarity")]
        [Range(1, 6)]
        [SerializeField] private int baseStars = 1;

        [Header("Base Stats (Level 1, 1-Star)")]
        [SerializeField] private BaseStats baseStats;

        [Header("Scaling Factors")]
        [Tooltip("Stats multiplier per level (e.g., 1.05 = 5% increase per level)")]
        [Range(GameConstants.Scaling.MinLevelScaling, GameConstants.Scaling.MaxLevelScaling)]
        [SerializeField] private float levelScalingFactor = GameConstants.Scaling.DefaultLevelScalingFactor;

        [Tooltip("Stats multiplier per star (e.g., 1.15 = 15% increase per star)")]
        [Range(GameConstants.Scaling.MinStarScaling, GameConstants.Scaling.MaxStarScaling)]
        [SerializeField] private float starScalingFactor = GameConstants.Scaling.DefaultStarScalingFactor;

        [Header("Energy System")]
        [SerializeField] private int maxEnergy = GameConstants.Energy.DefaultMaxEnergy;
        [SerializeField] private int energyRegenPerTurn = GameConstants.Energy.DefaultRegenPerTurn;

        [Header("Skills")]
        [SerializeField] private SkillData passiveSkill;
        [SerializeField] private SkillData basicSkill;
        [SerializeField] private SkillData normalSkill;
        [SerializeField] private SkillData specialSkill;

        [Header("Visuals")]
        [SerializeField] private Sprite portrait;
        [SerializeField] private GameObject modelPrefab;
        [SerializeField] private RuntimeAnimatorController animatorController;

        public string MonsterId => monsterId;
        public string MonsterName => monsterName;
        public ElementData Element => element;
        public MonsterRole Role => role;
        public string Description => description;
        public int BaseStars => baseStars;
        public BaseStats BaseStats => baseStats;
        public float LevelScalingFactor => levelScalingFactor;
        public float StarScalingFactor => starScalingFactor;
        public int MaxEnergy => maxEnergy;
        public int EnergyRegenPerTurn => energyRegenPerTurn;
        public SkillData PassiveSkill => passiveSkill;
        public SkillData BasicSkill => basicSkill;
        public SkillData NormalSkill => normalSkill;
        public SkillData SpecialSkill => specialSkill;
        public Sprite Portrait => portrait;
        public GameObject ModelPrefab => modelPrefab;
        public RuntimeAnimatorController AnimatorController => animatorController;

        public List<SkillData> GetAllSkills()
        {
            var skills = new List<SkillData>();
            if (passiveSkill != null) skills.Add(passiveSkill);
            if (basicSkill != null) skills.Add(basicSkill);
            if (normalSkill != null) skills.Add(normalSkill);
            if (specialSkill != null) skills.Add(specialSkill);
            return skills;
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(monsterId))
            {
                monsterId = System.Guid.NewGuid().ToString();
            }

            baseStars = Mathf.Clamp(baseStars, GameConstants.Stars.MinStars, GameConstants.Stars.MaxStars);
        }
    }
}
