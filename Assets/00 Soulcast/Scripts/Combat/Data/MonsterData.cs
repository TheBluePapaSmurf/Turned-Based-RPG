using System;
using System.Collections.Generic;
using UnityEngine;
using Soulcast.Combat;

namespace Soulcast.Combat.Data
{
    [Serializable]
    public class SkillUnlockRequirement
    {
        [Tooltip("Which skill slot this requirement applies to")]
        [SerializeField] private SkillType skillType;

        [Tooltip("The minimum evolution level required to unlock this skill (0 = always unlocked)")]
        [Range(MonsterEvolutionConfig.MinEvolutionLevel, MonsterEvolutionConfig.MaxEvolutionLevel)]
        [SerializeField] private int requiredEvolutionStage;

        public SkillType SkillType => skillType;
        public int RequiredEvolutionStage => requiredEvolutionStage;
        public bool IsLockedByDefault => requiredEvolutionStage > 0;
    }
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
        [Tooltip("Default rarity (1-5). Evolution rules determine the displayed star count up to 6 stars.")]
        [Range(MonsterEvolutionConfig.MinDefaultRarity, MonsterEvolutionConfig.MaxDefaultRarity)]
        [SerializeField] private int baseStars = 1;

        [Header("Base Stats (Level 1, 1-Star)")]
        [SerializeField] private BaseStats baseStats;

        [Header("Scaling Factors")]
        [Tooltip("Stats multiplier per level (e.g., 1.05 = 5% increase per level)")]
        [Range(GameConstants.Scaling.MinLevelScaling, GameConstants.Scaling.MaxLevelScaling)]
        [SerializeField] private float levelScalingFactor = GameConstants.Scaling.DefaultLevelScalingFactor;

        [Tooltip("Legacy star scaling factor. Evolution stats now use MonsterEvolutionConfig default rarity multipliers.")]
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

        [Tooltip("Defines which evolution stage is required to unlock each skill. Skills without an entry are always unlocked.")]
        [SerializeField] private List<SkillUnlockRequirement> skillUnlockRequirements = new List<SkillUnlockRequirement>();

        [Header("Evolution")]
        [Tooltip("Optional per-monster override. If empty, the default MonsterEvolutionConfig from Resources or runtime defaults is used.")]
        [SerializeField] private MonsterEvolutionConfig evolutionConfig;

        [Tooltip("Legacy field. All monsters now use evolution levels 0-5.")]
        [SerializeField] private bool canEvolve;

        [Tooltip("Legacy serialized field. The new evolution system always uses 5 evolution levels for evolvable monsters.")]
        [Range(MonsterEvolutionConfig.MaxEvolutionLevel, MonsterEvolutionConfig.MaxEvolutionLevel)]
        [SerializeField] private int maxEvolutionStages = MonsterEvolutionConfig.MaxEvolutionLevel;

        [Tooltip("Optional visual/name overrides for each evolution level. Stat boosts are calculated from MonsterEvolutionConfig.")]
        [SerializeField] private EvolutionFormData[] evolutionForms = new EvolutionFormData[0];

        [Header("Visuals")]
        [SerializeField] private Sprite portrait;
        [Tooltip("Combat portrait used exclusively in the PlayerCombatInfo card. Falls back to the default portrait if left empty.")]
        [SerializeField] private Sprite combatPortrait;
        [SerializeField] private GameObject modelPrefab;
        [SerializeField] private RuntimeAnimatorController animatorController;

        public string MonsterId => monsterId;
        public string MonsterName => monsterName;
        public ElementData Element => element;
        public MonsterRole Role => role;
        public string Description => description;
        public int BaseStars => ClampDefaultRarity(baseStars);
        public int DefaultRarity => BaseStars;
        public BaseStats BaseStats => baseStats;
        public float LevelScalingFactor => levelScalingFactor;
        public float StarScalingFactor => starScalingFactor;
        public int MaxEnergy => maxEnergy;
        public int EnergyRegenPerTurn => energyRegenPerTurn;
        public SkillData PassiveSkill => passiveSkill;
        public SkillData BasicSkill => basicSkill;
        public SkillData NormalSkill => normalSkill;
        public SkillData SpecialSkill => specialSkill;
        public IReadOnlyList<SkillUnlockRequirement> SkillUnlockRequirements => skillUnlockRequirements;
        public MonsterEvolutionConfig EvolutionConfig => evolutionConfig != null ? evolutionConfig : MonsterEvolutionConfig.Default;
        public bool CanEvolve => true;
        public int MaxEvolutionStages => MonsterEvolutionConfig.MaxEvolutionLevel;
        public EvolutionFormData[] EvolutionForms => evolutionForms;
        public Sprite Portrait => portrait;
        public Sprite CombatPortrait => combatPortrait;
        public GameObject ModelPrefab => modelPrefab;
        public RuntimeAnimatorController AnimatorController => animatorController;
        public List<SkillData> Skills => GetAllSkills();

        public int ClampDefaultRarity(int defaultRarity)
        {
            return EvolutionConfig.ClampDefaultRarity(defaultRarity);
        }

        public int ClampEvolutionLevel(int evolutionLevel)
        {
            return EvolutionConfig.ClampEvolutionLevel(evolutionLevel);
        }

        public float GetDefaultRarityMultiplier()
        {
            return GetDefaultRarityMultiplier(BaseStars);
        }

        public float GetDefaultRarityMultiplier(int defaultRarity)
        {
            return EvolutionConfig.GetDefaultRarityMultiplier(defaultRarity);
        }

        public float GetEvolutionStatMultiplier(int evolutionLevel = MonsterEvolutionConfig.MinEvolutionLevel)
        {
            return EvolutionConfig.GetEvolutionStatMultiplier(evolutionLevel);
        }

        public string GetCurrentStarDisplay(int evolutionLevel = MonsterEvolutionConfig.MinEvolutionLevel)
        {
            return EvolutionConfig.GetCurrentStarDisplay(BaseStars, evolutionLevel);
        }

        public int GetCurrentStarCount(int evolutionLevel = MonsterEvolutionConfig.MinEvolutionLevel)
        {
            return EvolutionConfig.GetCurrentStarCount(BaseStars, evolutionLevel);
        }

        public EvolutionCost GetEvolutionCost(int currentEvolutionLevel)
        {
            return GetEvolutionCost(currentEvolutionLevel, BaseStars);
        }

        public EvolutionCost GetEvolutionCost(int currentEvolutionLevel, int defaultRarity)
        {
            return EvolutionConfig.GetEvolutionCost(currentEvolutionLevel, defaultRarity);
        }

        public EvolutionCost GetEvolutionCostToLevel(int currentEvolutionLevel, int targetEvolutionLevel)
        {
            return GetEvolutionCostToLevel(currentEvolutionLevel, targetEvolutionLevel, BaseStars);
        }

        public EvolutionCost GetEvolutionCostToLevel(int currentEvolutionLevel, int targetEvolutionLevel, int defaultRarity)
        {
            return EvolutionConfig.GetEvolutionCostToLevel(currentEvolutionLevel, targetEvolutionLevel, defaultRarity);
        }

        public bool CanEvolveFromLevel(int currentEvolutionLevel)
        {
            return EvolutionConfig.CanEvolve(currentEvolutionLevel);
        }

        public BaseStats GetFinalStats(int evolutionLevel = MonsterEvolutionConfig.MinEvolutionLevel)
        {
            evolutionLevel = ClampEvolutionLevel(evolutionLevel);
            float totalMultiplier = GetDefaultRarityMultiplier() * GetEvolutionStatMultiplier(evolutionLevel);

            return new BaseStats(
                Mathf.RoundToInt(baseStats.healthPoints * totalMultiplier),
                Mathf.RoundToInt(baseStats.attack * totalMultiplier),
                Mathf.RoundToInt(baseStats.defense * totalMultiplier),
                Mathf.RoundToInt(baseStats.speed * totalMultiplier),
                baseStats.criticalRate,
                baseStats.criticalDamage,
                baseStats.accuracy,
                baseStats.resistance
            );
        }

        public int GetFinalHealth(int evolutionLevel = MonsterEvolutionConfig.MinEvolutionLevel)
        {
            return GetFinalStats(evolutionLevel).healthPoints;
        }

        public int GetFinalAttack(int evolutionLevel = MonsterEvolutionConfig.MinEvolutionLevel)
        {
            return GetFinalStats(evolutionLevel).attack;
        }

        public int GetFinalDefense(int evolutionLevel = MonsterEvolutionConfig.MinEvolutionLevel)
        {
            return GetFinalStats(evolutionLevel).defense;
        }

        public int GetFinalSpeed(int evolutionLevel = MonsterEvolutionConfig.MinEvolutionLevel)
        {
            return GetFinalStats(evolutionLevel).speed;
        }

        public List<SkillData> GetAllSkills()
        {
            var skills = new List<SkillData>();
            if (passiveSkill != null) skills.Add(passiveSkill);
            if (basicSkill != null) skills.Add(basicSkill);
            if (normalSkill != null) skills.Add(normalSkill);
            if (specialSkill != null) skills.Add(specialSkill);
            return skills;
        }

        /// <summary>Returns the required evolution stage for the given skill type. Returns 0 if no requirement is set (always unlocked).</summary>
        public int GetRequiredEvolutionStageForSkill(SkillType skillType)
        {
            if (skillUnlockRequirements == null)
                return 0;

            foreach (var requirement in skillUnlockRequirements)
            {
                if (requirement.SkillType == skillType)
                    return ClampEvolutionLevel(requirement.RequiredEvolutionStage);
            }

            return 0;
        }

        /// <summary>Returns true if the skill of the given type is unlocked at the provided evolution stage.</summary>
        public bool IsSkillUnlockedAtStage(SkillType skillType, int currentEvolutionStage)
        {
            int requiredStage = GetRequiredEvolutionStageForSkill(skillType);
            return currentEvolutionStage >= requiredStage;
        }

        /// <summary>Returns all skills that are unlocked at the given evolution stage.</summary>
        public List<SkillData> GetUnlockedSkillsAtStage(int currentEvolutionStage)
        {
            var unlockedSkills = new List<SkillData>();

            if (passiveSkill != null && IsSkillUnlockedAtStage(SkillType.Passive, currentEvolutionStage))
                unlockedSkills.Add(passiveSkill);
            if (basicSkill != null && IsSkillUnlockedAtStage(SkillType.Basic, currentEvolutionStage))
                unlockedSkills.Add(basicSkill);
            if (normalSkill != null && IsSkillUnlockedAtStage(SkillType.Normal, currentEvolutionStage))
                unlockedSkills.Add(normalSkill);
            if (specialSkill != null && IsSkillUnlockedAtStage(SkillType.Special, currentEvolutionStage))
                unlockedSkills.Add(specialSkill);

            return unlockedSkills;
        }

        /// <summary>Returns the evolution form data for the given stage (1-based), or null if invalid.</summary>
        public EvolutionFormData GetEvolutionForm(int evolutionStage)
        {
            if (evolutionStage < 1 || evolutionStage > MaxEvolutionStages)
                return null;

            int formIndex = evolutionStage - 1;
            if (evolutionForms == null || formIndex >= evolutionForms.Length)
                return null;

            return evolutionForms[formIndex];
        }

        /// <summary>Returns the model scale for the given evolution stage. Falls back to Vector3.one if no override or base stage.</summary>
        public Vector3 GetModelScaleForStage(int evolutionStage)
        {
            var form = GetEvolutionForm(evolutionStage);
            if (form != null)
                return form.ModelScale;

            return Vector3.one;
        }

        /// <summary>Returns the model prefab for the given evolution stage. Falls back to base model if no override.</summary>
        public GameObject GetModelPrefabForStage(int evolutionStage)
        {
            var form = GetEvolutionForm(evolutionStage);
            if (form != null && form.HasModelOverride)
                return form.ModelPrefab;

            return modelPrefab;
        }

        /// <summary>Returns the animator controller for the given evolution stage. Falls back to base if no override.</summary>
        public RuntimeAnimatorController GetAnimatorControllerForStage(int evolutionStage)
        {
            var form = GetEvolutionForm(evolutionStage);
            if (form != null && form.HasAnimatorOverride)
                return form.AnimatorController;

            return animatorController;
        }

        /// <summary>Returns the portrait for the given evolution stage. Falls back to base if no override.</summary>
        public Sprite GetPortraitForStage(int evolutionStage)
        {
            var form = GetEvolutionForm(evolutionStage);
            if (form != null && form.HasPortraitOverride)
                return form.Portrait;

            return portrait;
        }

        /// <summary>
        /// Returns the combat portrait for the given evolution stage.
        /// Checks for a dedicated combat portrait override first, then the regular portrait override,
        /// then the base combat portrait, and finally falls back to the base portrait.
        /// </summary>
        public Sprite GetCombatPortraitForStage(int evolutionStage)
        {
            var form = GetEvolutionForm(evolutionStage);
            if (form != null && form.HasCombatPortraitOverride)
                return form.CombatPortrait;

            if (form != null && form.HasPortraitOverride)
                return form.Portrait;

            if (combatPortrait != null)
                return combatPortrait;

            return portrait;
        }

        /// <summary>Returns the calculated primary stat delta between Evo 0 and the given evolution level.</summary>
        public BaseStats GetCumulativeEvolutionBoosts(int evolutionStage)
        {
            BaseStats baseFinalStats = GetFinalStats(0);
            BaseStats evolvedStats = GetFinalStats(evolutionStage);

            return new BaseStats(
                evolvedStats.healthPoints - baseFinalStats.healthPoints,
                evolvedStats.attack - baseFinalStats.attack,
                evolvedStats.defense - baseFinalStats.defense,
                evolvedStats.speed - baseFinalStats.speed,
                0,
                0,
                0,
                0
            );
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(monsterId))
            {
                GenerateUniqueId();
            }

            baseStars = ClampDefaultRarity(baseStars);
            canEvolve = true;
            maxEvolutionStages = MonsterEvolutionConfig.MaxEvolutionLevel;

#if UNITY_EDITOR
            UpdateBaseStats();
            AssignOwnerToSkills();
#endif
        }

        private void Reset()
        {
            GenerateUniqueId();
#if UNITY_EDITOR
            UpdateBaseStats();
            AssignOwnerToSkills();
#endif
        }

#if UNITY_EDITOR
        private void UpdateBaseStats()
        {
            if (IsPrimaryBaseStatsEmpty())
            {
                baseStats = MonsterStatGenerator.GenerateBaseStatsForRole(role);
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }

        private bool IsPrimaryBaseStatsEmpty()
        {
            return baseStats.healthPoints <= 0 &&
                   baseStats.attack <= 0 &&
                   baseStats.defense <= 0 &&
                   baseStats.speed <= 0;
        }

        private void AssignOwnerToSkills()
        {
            if (string.IsNullOrEmpty(monsterId))
                return;

            bool needsSave = false;

            if (passiveSkill != null && passiveSkill.OwnerMonsterId != monsterId)
            {
                UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(passiveSkill);
                UnityEditor.SerializedProperty prop = so.FindProperty("ownerMonsterId");
                prop.stringValue = monsterId;
                so.ApplyModifiedProperties();
                needsSave = true;
            }

            if (basicSkill != null && basicSkill.OwnerMonsterId != monsterId)
            {
                UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(basicSkill);
                UnityEditor.SerializedProperty prop = so.FindProperty("ownerMonsterId");
                prop.stringValue = monsterId;
                so.ApplyModifiedProperties();
                needsSave = true;
            }

            if (normalSkill != null && normalSkill.OwnerMonsterId != monsterId)
            {
                UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(normalSkill);
                UnityEditor.SerializedProperty prop = so.FindProperty("ownerMonsterId");
                prop.stringValue = monsterId;
                so.ApplyModifiedProperties();
                needsSave = true;
            }

            if (specialSkill != null && specialSkill.OwnerMonsterId != monsterId)
            {
                UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(specialSkill);
                UnityEditor.SerializedProperty prop = so.FindProperty("ownerMonsterId");
                prop.stringValue = monsterId;
                so.ApplyModifiedProperties();
                needsSave = true;
            }

            if (needsSave)
            {
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
#endif

        private void GenerateUniqueId()
        {
            monsterId = $"MONSTER_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}
