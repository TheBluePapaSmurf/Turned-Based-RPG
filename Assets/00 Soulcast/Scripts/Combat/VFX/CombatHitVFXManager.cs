using UnityEngine;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.VFX
{
    public class CombatHitVFXManager : MonoBehaviour
    {
        private static CombatHitVFXManager instance;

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

            if (skill == null || skill.VFXConfiguration == null)
                return;

            VFXConfiguration vfxConfig = skill.VFXConfiguration.Configuration;
            if (vfxConfig.vfxType != VFXType.Hit || vfxConfig.vfxPrefab == null)
                return;

            SpawnHitVFX(target, vfxConfig);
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
