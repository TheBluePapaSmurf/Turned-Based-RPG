using UnityEngine;
using DamageNumbersPro;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.VFX
{
    /// <summary>
    /// Spawns DamageNumbersPro popups for damage hits and healing received via CombatEvents.
    /// Assign prefabs from DamageNumbersPro/Demo/Prefabs/3D in the Inspector.
    /// </summary>
    public class CombatDamageNumbers : MonoBehaviour
    {
        [Header("Damage Prefabs")]
        [Tooltip("Standaard damage number prefab (3D DamageNumberMesh)")]
        [SerializeField] private DamageNumber damageNumberPrefab;

        [Tooltip("Prefab voor critical hits — als leeg gelaten wordt het standaard prefab gebruikt met crit styling")]
        [SerializeField] private DamageNumber criticalNumberPrefab;

        [Header("Heal Prefabs")]
        [Tooltip("Prefab voor healing numbers — gebruik bijv. Pixel Heal.prefab uit DamageNumbersPro/Demo/Prefabs/3D")]
        [SerializeField] private DamageNumber healNumberPrefab;

        [Header("Spawn Settings")]
        [Tooltip("Hoogte offset boven het target waarop het getal verschijnt")]
        [SerializeField] private float spawnHeightOffset = 1.8f;

        [Tooltip("Willekeurige horizontale spread zodat meerdere hits elkaar niet overlappen")]
        [SerializeField] private float horizontalSpread = 0.3f;

        [Header("Lifetime Override")]
        [Tooltip("Overschrijf de lifetime uit het DNP prefab")]
        [SerializeField] private bool overrideLifetime = false;

        [Tooltip("Hoe lang het damage number zichtbaar blijft in seconden")]
        [SerializeField] [Range(0.1f, 5f)] private float lifetime = 1.0f;

        [Header("Fade Override")]
        [Tooltip("Overschrijf de fade-in/out duraties uit het DNP prefab")]
        [SerializeField] private bool overrideFade = false;

        [Tooltip("Fade-in duur in seconden")]
        [SerializeField] [Range(0f, 1f)] private float fadeInDuration = 0.1f;

        [Tooltip("Fade-out duur in seconden")]
        [SerializeField] [Range(0f, 1f)] private float fadeOutDuration = 0.2f;

        [Header("Damage Styling")]
        [Tooltip("Schaalfactor voor critical hit damage numbers (alleen gebruikt als criticalNumberPrefab leeg is)")]
        [SerializeField] [Range(1f, 3f)] private float criticalScaleMultiplier = 1.5f;

        [Tooltip("Kleur voor critical hit damage numbers (alleen gebruikt als criticalNumberPrefab leeg is)")]
        [SerializeField] private Color criticalColor = new Color(1f, 0.3f, 0.1f, 1f);

        [Tooltip("Kleur voor normale damage numbers (alleen gebruikt als criticalNumberPrefab leeg is)")]
        [SerializeField] private Color normalColor = new Color(1f, 0.85f, 0.4f, 1f);

        [Header("Heal Styling")]
        [Tooltip("Kleur voor healing numbers (alleen gebruikt als healNumberPrefab leeg is)")]
        [SerializeField] private Color healColor = new Color(0.3f, 1f, 0.4f, 1f);

        [Tooltip("Schaalfactor voor healing numbers")]
        [SerializeField] [Range(0.5f, 2f)] private float healScaleMultiplier = 1.0f;

        private void OnEnable()
        {
            CombatEvents.OnDamageDealt += HandleDamageDealt;
            CombatEvents.OnHealingReceived += HandleHealingReceived;
        }

        private void OnDisable()
        {
            CombatEvents.OnDamageDealt -= HandleDamageDealt;
            CombatEvents.OnHealingReceived -= HandleHealingReceived;
        }

        /// <summary>
        /// Spawns a damage number popup at the target's world position when a hit lands.
        /// </summary>
        private void HandleDamageDealt(
            CombatantController attacker,
            CombatantController target,
            SkillData skill,
            int damage,
            bool isCritical)
        {
            if (damageNumberPrefab == null)
            {
                Debug.LogWarning("[CombatDamageNumbers] Geen damage number prefab ingesteld!");
                return;
            }

            if (target == null || target.VisualRepresentation == null)
                return;

            Vector3 spawnPosition = CalculateSpawnPosition(target);
            DamageNumber popup = SpawnDamagePopup(damage, isCritical, spawnPosition);

            if (popup == null)
                return;

            ApplyOverrides(popup);
            ApplyFollowTarget(popup, target);
        }

        /// <summary>
        /// Spawns a heal number popup at the target's world position when healing is received.
        /// </summary>
        private void HandleHealingReceived(CombatantController target, int healing)
        {
            if (target == null || target.VisualRepresentation == null)
                return;

            Vector3 spawnPosition = CalculateSpawnPosition(target);
            DamageNumber popup = SpawnHealPopup(healing, spawnPosition);

            if (popup == null)
                return;

            ApplyOverrides(popup);
            ApplyFollowTarget(popup, target);
        }

        /// <summary>
        /// Calculates the world position above the target with a small random horizontal offset.
        /// </summary>
        private Vector3 CalculateSpawnPosition(CombatantController target)
        {
            Vector3 basePosition = target.VisualRepresentation.transform.position;
            float randomX = Random.Range(-horizontalSpread, horizontalSpread);
            float randomZ = Random.Range(-horizontalSpread * 0.5f, horizontalSpread * 0.5f);

            return basePosition + new Vector3(randomX, spawnHeightOffset, randomZ);
        }

        /// <summary>
        /// Spawns the correct damage prefab and applies crit styling when no dedicated crit prefab is assigned.
        /// Always disables DNP combination to prevent consecutive hits from being summed.
        /// </summary>
        private DamageNumber SpawnDamagePopup(int damage, bool isCritical, Vector3 position)
        {
            DamageNumber popup;

            if (isCritical && criticalNumberPrefab != null)
            {
                popup = criticalNumberPrefab.Spawn(position, damage);
            }
            else
            {
                popup = damageNumberPrefab.Spawn(position, damage);

                if (popup == null)
                    return null;

                if (isCritical)
                {
                    popup.SetScale(criticalScaleMultiplier);
                    popup.SetColor(criticalColor);
                }
                else
                {
                    popup.SetColor(normalColor);
                }
            }

            if (popup != null)
            {
                popup.enableCombination = false;
            }

            return popup;
        }

        /// <summary>
        /// Spawns a healing number popup using the dedicated heal prefab or the damage prefab with heal styling.
        /// </summary>
        private DamageNumber SpawnHealPopup(int healing, Vector3 position)
        {
            DamageNumber sourcePrefab = healNumberPrefab != null ? healNumberPrefab : damageNumberPrefab;

            if (sourcePrefab == null)
            {
                Debug.LogWarning("[CombatDamageNumbers] Geen heal number prefab ingesteld!");
                return null;
            }

            DamageNumber popup = sourcePrefab.Spawn(position, healing);

            if (popup == null)
                return null;

            if (healNumberPrefab == null)
            {
                popup.SetColor(healColor);
                popup.SetScale(healScaleMultiplier);
            }

            popup.enableCombination = false;

            return popup;
        }

        /// <summary>
        /// Applies optional lifetime and fade overrides to the popup if enabled in the Inspector.
        /// </summary>
        private void ApplyOverrides(DamageNumber popup)
        {
            if (overrideLifetime)
            {
                popup.lifetime = lifetime;
            }

            if (overrideFade)
            {
                popup.durationFadeIn = fadeInDuration;
                popup.durationFadeOut = fadeOutDuration;
            }
        }

        /// <summary>
        /// Makes the popup follow the target's visual representation while it plays.
        /// </summary>
        private void ApplyFollowTarget(DamageNumber popup, CombatantController target)
        {
            if (target.VisualRepresentation != null)
            {
                popup.SetFollowedTarget(target.VisualRepresentation.transform);
            }
        }
    }
}
