using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Soulcast.Audio;
using Soulcast.Combat;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.VFX
{
    public class CombatHitVFXManager : MonoBehaviour
    {
        private static CombatHitVFXManager instance;

        [Header("Default Impact Sounds")]
        [Tooltip("Standaard geluid dat afgespeeld wordt bij elke hit als de VFXConfiguration geen eigen geluid heeft.")]
        [SerializeField] private AudioClip defaultImpactSound;

        [Tooltip("Geluid dat altijd afgespeeld wordt wanneer een aanval een critical hit is. Overschrijft het standaard impact geluid.")]
        [SerializeField] private AudioClip defaultCriticalImpactSound;

        [Range(0f, 1f)]
        [Tooltip("Volume schaal voor de standaard impact geluiden.")]
        [SerializeField] private float defaultSoundVolumeScale = 1f;

        [Header("Default Impact VFX")]
        [Tooltip("VFX prefab dat gespawnt wordt op het target wanneer de VFXConfiguration geen impactVfxPrefab heeft ingesteld.")]
        [SerializeField] private GameObject defaultImpactVfxPrefab;

        private readonly Dictionary<string, int> oneByOneImpactCounters = new Dictionary<string, int>();
        private readonly HashSet<string> queuedOneByOneTargets = new HashSet<string>();
        private int oneByOneFrame = -1;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }

        private void OnEnable()
        {
            CombatEvents.OnDamageDealt += HandleDamageDealt;
        }

        private void OnDisable()
        {
            CombatEvents.OnDamageDealt -= HandleDamageDealt;
        }

        private void HandleDamageDealt(CombatantController attacker, CombatantController target, SkillData skill, int damage, bool isCritical)
        {
            if (target == null || target.VisualRepresentation == null)
                return;

            VFXConfiguration vfxConfig = GetVFXConfiguration(skill, attacker);

            if (ShouldQueueImpactOneByOne(skill, vfxConfig))
            {
                QueueImpactVFXOneByOne(attacker, target, skill, vfxConfig, isCritical);
                return;
            }

            PlayImpactSound(isCritical, skill);
            SpawnImpactVFX(target, vfxConfig);

            if (vfxConfig != null && vfxConfig.vfxType == VFXType.Hit && vfxConfig.vfxPrefab != null)
            {
                SpawnHitVFX(target, vfxConfig);
            }
        }

        /// <summary>
        /// Spawnt het impact VFX op het target. Gebruikt impactVfxPrefab uit de VFXConfiguration
        /// als dat ingesteld is, anders valt het terug op defaultImpactVfxPrefab.
        /// </summary>
        private void SpawnImpactVFX(CombatantController target, VFXConfiguration vfxConfig)
        {
            GameObject impactPrefab = vfxConfig?.impactVfxPrefab != null
                ? vfxConfig.impactVfxPrefab
                : defaultImpactVfxPrefab;

            if (impactPrefab == null)
                return;

            Vector3 spawnPosition = target.VisualRepresentation.transform.position;
            spawnPosition += vfxConfig != null ? vfxConfig.spawnOffset : Vector3.up;

            GameObject impactInstance = Instantiate(impactPrefab, spawnPosition, Quaternion.identity);
            if (impactInstance == null)
                return;

            ParticleSystem[] particleSystems = impactInstance.GetComponentsInChildren<ParticleSystem>();
            foreach (ParticleSystem ps in particleSystems)
                ps.Play();

            float duration = GetMaxParticleDuration(particleSystems);
            Destroy(impactInstance, duration);
        }

        private bool ShouldQueueImpactOneByOne(SkillData skill, VFXConfiguration vfxConfig)
        {
            if (skill == null || vfxConfig == null)
                return false;

            return vfxConfig.triggerTiming == VFXTriggerTiming.OneByOne &&
                   vfxConfig.vfxType == VFXType.Blast &&
                   IsAoeTargetType(skill.TargetType);
        }

        private VFXConfiguration GetVFXConfiguration(SkillData skill, CombatantController attacker)
        {
            if (skill == null)
                return null;

            ElementType attackerElement = attacker != null && attacker.Monster != null
                ? attacker.Monster.Element
                : ElementType.Neutral;

            VFXConfigurationData configData = skill.GetVFXConfiguration(attackerElement);
            return configData != null ? configData.Configuration : null;
        }

        private bool IsAoeTargetType(TargetType targetType)
        {
            return targetType == TargetType.AllEnemies ||
                   targetType == TargetType.AllAllies ||
                   targetType == TargetType.Everyone;
        }

        private void QueueImpactVFXOneByOne(
            CombatantController attacker,
            CombatantController target,
            SkillData skill,
            VFXConfiguration vfxConfig,
            bool isCritical)
        {
            ResetOneByOneFrameIfNeeded();

            string sequenceKey = BuildOneByOneSequenceKey(attacker, skill);
            string targetKey = $"{sequenceKey}_{RuntimeHelpers.GetHashCode(target)}";
            if (!queuedOneByOneTargets.Add(targetKey))
                return;

            if (!oneByOneImpactCounters.TryGetValue(sequenceKey, out int sequenceIndex))
            {
                sequenceIndex = 0;
            }

            oneByOneImpactCounters[sequenceKey] = sequenceIndex + 1;
            float interval = GetOneByOneInterval(vfxConfig);
            StartCoroutine(PlayImpactVFXAfterDelay(target, vfxConfig, skill, isCritical, sequenceIndex * interval));
        }

        private void ResetOneByOneFrameIfNeeded()
        {
            if (oneByOneFrame == Time.frameCount)
                return;

            oneByOneFrame = Time.frameCount;
            oneByOneImpactCounters.Clear();
            queuedOneByOneTargets.Clear();
        }

        private string BuildOneByOneSequenceKey(CombatantController attacker, SkillData skill)
        {
            int attackerId = attacker != null ? RuntimeHelpers.GetHashCode(attacker) : 0;
            int skillId = skill != null ? RuntimeHelpers.GetHashCode(skill) : 0;
            return $"{Time.frameCount}_{attackerId}_{skillId}";
        }

        private float GetOneByOneInterval(VFXConfiguration vfxConfig)
        {
            return vfxConfig.oneByOneInterval > 0f ? vfxConfig.oneByOneInterval : 0.15f;
        }

        private IEnumerator PlayImpactVFXAfterDelay(
            CombatantController target,
            VFXConfiguration vfxConfig,
            SkillData skill,
            bool isCritical,
            float delay)
        {
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            if (target == null || target.VisualRepresentation == null)
                yield break;

            PlayOneByOneImpactSound(isCritical, skill, vfxConfig, target.VisualRepresentation.transform.position);
            SpawnImpactVFX(target, vfxConfig);
        }

        /// <summary>
        /// Speelt het juiste impact geluid af op basis van de volgende prioriteit:
        /// 1. Critical hit  → defaultCriticalImpactSound (altijd, als ingesteld)
        /// 2. Geen critical → VFXConfiguration spawnSound (als ingesteld)
        /// 3. Geen VFX sound → defaultImpactSound (als ingesteld)
        /// </summary>
        private void PlayImpactSound(bool isCritical, SkillData skill)
        {
            if (isCritical && defaultCriticalImpactSound != null)
            {
                AudioManager.Instance?.PlaySFX(defaultCriticalImpactSound, defaultSoundVolumeScale);
                return;
            }

            AudioClip vfxSpawnSound = skill?.VFXConfiguration?.Configuration?.spawnSound;
            if (vfxSpawnSound != null)
            {
                // Geluid wordt in SpawnHitVFX afgespeeld via AudioSource.PlayClipAtPoint — geen dubbele play nodig
                return;
            }

            if (defaultImpactSound != null)
            {
                AudioManager.Instance?.PlaySFX(defaultImpactSound, defaultSoundVolumeScale);
            }
        }

        private void PlayOneByOneImpactSound(
            bool isCritical,
            SkillData skill,
            VFXConfiguration vfxConfig,
            Vector3 position)
        {
            if (isCritical && defaultCriticalImpactSound != null)
            {
                AudioSource.PlayClipAtPoint(defaultCriticalImpactSound, position, defaultSoundVolumeScale);
                return;
            }

            if (vfxConfig != null && vfxConfig.impactSound != null)
            {
                AudioSource.PlayClipAtPoint(vfxConfig.impactSound, position, vfxConfig.audioVolume);
                return;
            }

            if (skill?.VFXConfiguration?.Configuration?.spawnSound != null)
                return;

            if (defaultImpactSound != null)
            {
                AudioSource.PlayClipAtPoint(defaultImpactSound, position, defaultSoundVolumeScale);
            }
        }

        private void SpawnHitVFX(CombatantController target, VFXConfiguration config)
        {
            GameObject targetGameObject = target.VisualRepresentation;
            if (targetGameObject == null)
            {
                Debug.LogWarning($"[CombatHitVFXManager] Target {target.Name} heeft geen VisualRepresentation");
                return;
            }

            Transform hitPoint = GetHitPoint(targetGameObject.transform, config);
            Vector3 spawnPosition = hitPoint.position + config.spawnOffset;
            Quaternion spawnRotation = Quaternion.Euler(config.rotationOffset) * hitPoint.rotation;

            GameObject vfxInstance = Instantiate(config.vfxPrefab, spawnPosition, spawnRotation);
            if (vfxInstance == null)
            {
                Debug.LogWarning($"[CombatHitVFXManager] Failed to instantiate hit VFX prefab");
                return;
            }

            vfxInstance.transform.localScale = Vector3.one * config.scaleMultiplier;

            ParticleSystem[] particleSystems = vfxInstance.GetComponentsInChildren<ParticleSystem>();
            foreach (ParticleSystem ps in particleSystems)
            {
                ps.Play();
            }

            if (config.spawnSound != null)
            {
                AudioSource.PlayClipAtPoint(config.spawnSound, spawnPosition, config.audioVolume);
            }

            float destroyTime = config.autoDestroyAfter;
            if (destroyTime <= 0f)
            {
                destroyTime = GetMaxParticleDuration(particleSystems);
            }

            if (destroyTime > 0f)
            {
                Destroy(vfxInstance, destroyTime);
            }

            Debug.Log($"[CombatHitVFXManager] ✓ Spawned hit VFX on {target.Name} at {spawnPosition}");
        }

        private Transform GetHitPoint(Transform targetTransform, VFXConfiguration config)
        {
            if (!string.IsNullOrEmpty(config.targetBoneName))
            {
                Transform bone = FindBoneRecursive(targetTransform, config.targetBoneName);
                if (bone != null)
                    return bone;
            }

            return targetTransform;
        }

        private Transform FindBoneRecursive(Transform parent, string boneName)
        {
            if (parent.name.Equals(boneName, System.StringComparison.OrdinalIgnoreCase))
                return parent;

            foreach (Transform child in parent)
            {
                Transform result = FindBoneRecursive(child, boneName);
                if (result != null)
                    return result;
            }

            return null;
        }

        private float GetMaxParticleDuration(ParticleSystem[] systems)
        {
            float maxDuration = 0f;
            foreach (ParticleSystem ps in systems)
            {
                if (ps != null)
                {
                    float duration = ps.main.duration + ps.main.startLifetime.constantMax;
                    maxDuration = Mathf.Max(maxDuration, duration);
                }
            }
            return maxDuration > 0f ? maxDuration + 0.5f : 3f;
        }
    }
}
