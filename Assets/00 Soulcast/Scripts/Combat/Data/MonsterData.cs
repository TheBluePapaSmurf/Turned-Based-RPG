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

        [Tooltip("The minimum evolution stage required to unlock this skill (0 = always unlocked)")]
        [Range(0, 2)]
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

        [Tooltip("Defines which evolution stage is required to unlock each skill. Skills without an entry are always unlocked.")]
        [SerializeField] private List<SkillUnlockRequirement> skillUnlockRequirements = new List<SkillUnlockRequirement>();

        [Header("Evolution")]
        [Tooltip("Whether this monster can evolve into a stronger form")]
        [SerializeField] private bool canEvolve;

        [Tooltip("How many times this monster can evolve (1 or 2)")]
        [Range(1, 2)]
        [SerializeField] private int maxEvolutionStages = 1;

        [Tooltip("Data for each evolution form in order (first evolution, second evolution)")]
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
        public IReadOnlyList<SkillUnlockRequirement> SkillUnlockRequirements => skillUnlockRequirements;
        public bool CanEvolve => canEvolve;
        public int MaxEvolutionStages => canEvolve ? maxEvolutionStages : 0;
        public EvolutionFormData[] EvolutionForms => evolutionForms;
        public Sprite Portrait => portrait;
        public Sprite CombatPortrait => combatPortrait;
        public GameObject ModelPrefab => modelPrefab;
        public RuntimeAnimatorController AnimatorController => animatorController;
        public List<SkillData> Skills => GetAllSkills();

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
                    return requirement.RequiredEvolutionStage;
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
            if (!canEvolve || evolutionStage < 1 || evolutionStage > maxEvolutionStages)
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

        /// <summary>Returns cumulative stat boosts for the given evolution stage (all previous stages included).</summary>
        public BaseStats GetCumulativeEvolutionBoosts(int evolutionStage)
        {
            var totalBoosts = new BaseStats();

            if (!canEvolve || evolutionForms == null)
                return totalBoosts;

            int stagesApplied = Mathf.Min(evolutionStage, maxEvolutionStages);
            for (int i = 0; i < stagesApplied && i < evolutionForms.Length; i++)
            {
                if (evolutionForms[i] != null)
                    totalBoosts = totalBoosts + evolutionForms[i].StatBoosts;
            }

            return totalBoosts;
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(monsterId))
            {
                GenerateUniqueId();
            }

            baseStars = Mathf.Clamp(baseStars, GameConstants.Stars.MinStars, GameConstants.Stars.MaxStars);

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
        private int previousBaseStars = -1;
        private MonsterRole previousRole;

        private void UpdateBaseStats()
        {
            if (previousBaseStars != baseStars || previousRole != role)
            {
                baseStats = MonsterStatGenerator.GenerateStatsForRole(role, baseStars);
                previousBaseStars = baseStars;
                previousRole = role;
                UnityEditor.EditorUtility.SetDirty(this);
            }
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
