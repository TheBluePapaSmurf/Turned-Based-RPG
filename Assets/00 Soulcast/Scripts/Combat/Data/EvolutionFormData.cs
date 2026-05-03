using System;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    [Serializable]
    public class EvolutionFormData
    {
        [Tooltip("Display name for this evolution form")]
        [SerializeField] private string evolutionName;

        [HideInInspector]
        [Tooltip("Legacy stat boosts. Primary evolution stats are now calculated from MonsterEvolutionConfig.")]
        [SerializeField] private BaseStats statBoosts;

        [Header("Visuals")]
        [Tooltip("Model prefab override for this evolution form")]
        [SerializeField] private GameObject modelPrefab;

        [Tooltip("Animator controller override for this evolution form")]
        [SerializeField] private RuntimeAnimatorController animatorController;

        [Tooltip("Portrait override for this evolution form")]
        [SerializeField] private Sprite portrait;

        [Tooltip("Combat portrait override for this evolution form — used in the PlayerCombatInfo card")]
        [SerializeField] private Sprite combatPortrait;

        [Tooltip("Scale override for the model prefab of this evolution form. Leave at (1,1,1) to use the MonsterInstance modelScale as-is.")]
        [SerializeField] private Vector3 modelScale = Vector3.one;

        public string EvolutionName => evolutionName;
        public BaseStats StatBoosts => statBoosts;
        public GameObject ModelPrefab => modelPrefab;
        public RuntimeAnimatorController AnimatorController => animatorController;
        public Sprite Portrait => portrait;
        public Sprite CombatPortrait => combatPortrait;
        public Vector3 ModelScale => modelScale;

        /// <summary>Returns true if this evolution form has a valid model prefab assigned.</summary>
        public bool HasModelOverride => modelPrefab != null;

        /// <summary>Returns true if this evolution form has a valid animator controller assigned.</summary>
        public bool HasAnimatorOverride => animatorController != null;

        /// <summary>Returns true if this evolution form has a valid portrait assigned.</summary>
        public bool HasPortraitOverride => portrait != null;

        /// <summary>Returns true if this evolution form has a dedicated combat portrait assigned.</summary>
        public bool HasCombatPortraitOverride => combatPortrait != null;
    }
}
