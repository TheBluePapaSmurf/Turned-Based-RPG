using UnityEngine;
using DamageNumbersPro;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.VFX
{
    /// <summary>
    /// Spawns DamageNumbersPro text popups when a buff or debuff is applied to a combatant.
    /// Subscribe to CombatEvents.OnEffectApplied and display the effect name above the target.
    /// </summary>
    public class CombatEffectTexts : MonoBehaviour
    {
        [Header("Text Prefabs")]
        [Tooltip("DNP tekst prefab voor buffs (bijv. DamageText.prefab). Wordt groen gekleurd als geen Buff Color is opgegeven.")]
        [SerializeField] private DamageNumber buffTextPrefab;

        [Tooltip("DNP tekst prefab voor debuffs. Als leeg gelaten wordt buffTextPrefab gebruikt met debuff-kleur.")]
        [SerializeField] private DamageNumber debuffTextPrefab;

        [Header("Spawn Settings")]
        [Tooltip("Hoogte offset boven het target")]
        [SerializeField] private float spawnHeightOffset = 2.4f;

        [Tooltip("Willekeurige horizontale spread")]
        [SerializeField] private float horizontalSpread = 0.25f;

        [Header("Buff Styling")]
        [Tooltip("Kleur voor buff teksten")]
        [SerializeField] private Color buffColor = new Color(0.4f, 1f, 0.5f, 1f);

        [Header("Debuff Styling")]
        [Tooltip("Kleur voor debuff teksten")]
        [SerializeField] private Color debuffColor = new Color(1f, 0.3f, 0.8f, 1f);

        [Header("Lifetime Override")]
        [Tooltip("Overschrijf de lifetime uit het DNP prefab")]
        [SerializeField] private bool overrideLifetime = false;

        [Tooltip("Hoe lang de tekst zichtbaar blijft in seconden")]
        [SerializeField] [Range(0.2f, 5f)] private float lifetime = 1.2f;

        private void OnEnable()
        {
            CombatEvents.OnEffectApplied += HandleEffectApplied;
        }

        private void OnDisable()
        {
            CombatEvents.OnEffectApplied -= HandleEffectApplied;
        }

        /// <summary>
        /// Spawns a text popup above the target when a buff or debuff is applied.
        /// </summary>
        private void HandleEffectApplied(
            CombatantController target,
            StatusEffectType effectType,
            EffectType category)
        {
            if (buffTextPrefab == null)
            {
                Debug.LogWarning("[CombatEffectTexts] Geen tekst prefab ingesteld!");
                return;
            }

            if (target == null || target.VisualRepresentation == null)
                return;

            string displayText = GetDisplayName(effectType);
            Vector3 spawnPosition = CalculateSpawnPosition(target);

            DamageNumber popup = SpawnTextPopup(displayText, category, spawnPosition);

            if (popup == null)
                return;

            if (overrideLifetime)
            {
                popup.lifetime = lifetime;
            }

            popup.enableCombination = false;
            popup.SetFollowedTarget(target.VisualRepresentation.transform);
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
        /// Spawns the text popup using the correct prefab and colors it based on buff/debuff category.
        /// </summary>
        private DamageNumber SpawnTextPopup(string text, EffectType category, Vector3 position)
        {
            bool isBuff = category == EffectType.Buff;

            DamageNumber sourcePrefab = isBuff
                ? buffTextPrefab
                : (debuffTextPrefab != null ? debuffTextPrefab : buffTextPrefab);

            DamageNumber popup = sourcePrefab.Spawn(position, text);

            if (popup == null)
                return null;

            if (isBuff)
            {
                popup.SetColor(buffColor);
            }
            else
            {
                if (debuffTextPrefab == null)
                {
                    popup.SetColor(debuffColor);
                }
            }

            return popup;
        }

        /// <summary>
        /// Returns a human-readable display name for the given status effect type.
        /// </summary>
        private static string GetDisplayName(StatusEffectType effectType)
        {
            return effectType switch
            {
                StatusEffectType.AttackBuff        => "Attack Up",
                StatusEffectType.DefenseBuff        => "Defense Up",
                StatusEffectType.SpeedBuff          => "Speed Up",
                StatusEffectType.CritRateBuff       => "Crit Rate Up",
                StatusEffectType.CritDamageBuff     => "Crit Damage Up",
                StatusEffectType.AccuracyBuff       => "Accuracy Up",
                StatusEffectType.Shield             => "Shield",
                StatusEffectType.Immunity           => "Immunity",
                StatusEffectType.Invincibility      => "Invincibility",
                StatusEffectType.Counterattack      => "Counterattack",
                StatusEffectType.Reflect            => "Reflect",
                StatusEffectType.Regeneration       => "Regeneration",
                StatusEffectType.Endure             => "Endure",
                StatusEffectType.Revive             => "Revive",
                StatusEffectType.IncreaseAttackBar  => "Turn Meter Up",

                StatusEffectType.Burn              => "Burn",
                StatusEffectType.Poison            => "Poison",
                StatusEffectType.Bleed             => "Bleed",
                StatusEffectType.Freeze            => "Freeze",
                StatusEffectType.Stun              => "Stun",
                StatusEffectType.Sleep             => "Sleep",
                StatusEffectType.Silence           => "Silence",
                StatusEffectType.Blind             => "Blind",
                StatusEffectType.Slow              => "Slow",
                StatusEffectType.Weaken            => "Attack Down",
                StatusEffectType.DefenseBreak      => "Defense Break",
                StatusEffectType.Provoke           => "Provoke",
                StatusEffectType.Oblivion          => "Oblivion",
                StatusEffectType.DecreaseAttackBar => "Turn Meter Down",
                StatusEffectType.ContinuousDamage  => "Continuous Damage",
                StatusEffectType.BrandOfDeath      => "Brand of Death",
                StatusEffectType.Vampire           => "Vampire",

                _ => effectType.ToString()
            };
        }
    }
}
