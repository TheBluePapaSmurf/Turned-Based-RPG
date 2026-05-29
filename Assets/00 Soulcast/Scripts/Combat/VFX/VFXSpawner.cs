using System;
using System.Collections;
using UnityEngine;
using Soulcast.Combat.Core;

namespace Soulcast.Combat.VFX
{
    public class VFXSpawner : MonoBehaviour
    {
        private CombatantController caster;
        private CombatantController currentTarget;
        private Action<CombatantController> onDamageCallback;

        public void Initialize(CombatantController caster, Action<CombatantController> onDamageCallback)
        {
            this.caster = caster;
            this.onDamageCallback = onDamageCallback;
        }

        public void SetCurrentTarget(CombatantController target)
        {
            this.currentTarget = target;
        }

        public void SpawnVFX(VFXConfiguration config, bool playImpactSound = true)
        {
            if (config == null || config.vfxPrefab == null)
            {
                Debug.LogWarning("[VFXSpawner] VFX configuration or prefab is null");
                return;
            }

            Transform spawnPoint = GetSpawnPoint(config);
            if (spawnPoint == null)
            {
                Debug.LogWarning("[VFXSpawner] No valid spawn point found");
                return;
            }

            Vector3 spawnPosition = spawnPoint.position + spawnPoint.TransformDirection(config.spawnOffset);
            Quaternion spawnRotation = spawnPoint.rotation * Quaternion.Euler(config.rotationOffset);

            GameObject vfxInstance = Instantiate(config.vfxPrefab, spawnPosition, spawnRotation);
            vfxInstance.transform.localScale *= config.scaleMultiplier;

            if (config.spawnSound != null)
            {
                AudioSource.PlayClipAtPoint(config.spawnSound, spawnPosition, config.audioVolume);
            }

            switch (config.vfxType)
            {
                case VFXType.Projectile:
                    SetupProjectile(vfxInstance, config);
                    break;

                case VFXType.Drain:
                    SetupDrainProjectile(vfxInstance, config);
                    break;

                case VFXType.Beam:
                    SetupBeam(vfxInstance, config, spawnPoint);
                    break;

                case VFXType.Buff:
                    SetupBuff(vfxInstance, config, spawnPoint, playImpactSound);
                    break;

                case VFXType.Hit:
                case VFXType.Blast:
                    SetupStandardVFX(vfxInstance, config);
                    break;
            }
        }

        private void SetupProjectile(GameObject vfxInstance, VFXConfiguration config)
        {
            if (currentTarget == null || !currentTarget.IsAlive)
            {
                Debug.LogWarning("[VFXSpawner] No valid target for projectile");
                Destroy(vfxInstance);
                return;
            }

            Transform targetTransform = currentTarget.VisualRepresentation != null 
                ? currentTarget.VisualRepresentation.transform 
                : null;

            if (targetTransform == null)
            {
                Debug.LogWarning("[VFXSpawner] Target has no visual representation");
                Destroy(vfxInstance);
                return;
            }

            VFXProjectile projectile = vfxInstance.GetComponent<VFXProjectile>();
            if (projectile == null)
            {
                projectile = vfxInstance.AddComponent<VFXProjectile>();
            }

            // Voeg een Kinematic Rigidbody toe zodat OnTriggerEnter werkt zonder physics simulatie.
            // Vereist voor trigger collider detectie met monster colliders.
            Rigidbody rb = vfxInstance.GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = vfxInstance.AddComponent<Rigidbody>();
            }
            rb.isKinematic = true;
            rb.useGravity = false;

            Action<CombatantController> hitCallback = null;
            if (config.applyDamageOnHit)
            {
                hitCallback = (target) =>
                {
                    if (config.damageDelay > 0f)
                    {
                        StartCoroutine(DelayedDamageApplication(target, config.damageDelay));
                    }
                    else
                    {
                        onDamageCallback?.Invoke(target);
                    }
                };
            }

            projectile.Initialize(
                targetTransform,
                currentTarget,
                config.projectileSpeed,
                config.useHoming,
                config.homingStrength,
                config.projectileLifetime,
                config.impactSound,
                config.audioVolume,
                config.impactVfxPrefab,
                hitCallback,
                Quaternion.Euler(config.rotationOffset)
            );
        }

        private void SetupDrainProjectile(GameObject vfxInstance, VFXConfiguration config)
        {
            if (currentTarget == null || !currentTarget.IsAlive)
            {
                Debug.LogWarning("[VFXSpawner] No valid target for drain projectile");
                Destroy(vfxInstance);
                return;
            }

            Transform targetTransform = currentTarget.VisualRepresentation != null
                ? currentTarget.VisualRepresentation.transform
                : null;

            if (targetTransform == null)
            {
                Debug.LogWarning("[VFXSpawner] Drain target has no visual representation");
                Destroy(vfxInstance);
                return;
            }

            Transform casterTransform = caster?.VisualRepresentation != null
                ? caster.VisualRepresentation.transform
                : null;

            if (casterTransform == null)
            {
                Debug.LogWarning("[VFXSpawner] Drain caster has no visual representation — falling back to Projectile behaviour");
                SetupProjectile(vfxInstance, config);
                return;
            }

            VFXDrainProjectile drainProjectile = vfxInstance.GetComponent<VFXDrainProjectile>();
            if (drainProjectile == null)
            {
                drainProjectile = vfxInstance.AddComponent<VFXDrainProjectile>();
            }

            Rigidbody rb = vfxInstance.GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = vfxInstance.AddComponent<Rigidbody>();
            }
            rb.isKinematic = true;
            rb.useGravity = false;

            Action<CombatantController> hitCallback = null;
            if (config.applyDamageOnHit)
            {
                hitCallback = (target) =>
                {
                    if (config.damageDelay > 0f)
                    {
                        StartCoroutine(DelayedDamageApplication(target, config.damageDelay));
                    }
                    else
                    {
                        onDamageCallback?.Invoke(target);
                    }
                };
            }

            drainProjectile.Initialize(
                targetTransform,
                currentTarget,
                casterTransform,
                config.projectileSpeed,
                config.useHoming,
                config.homingStrength,
                config.projectileLifetime,
                config.impactSound,
                config.drainReturnSound,
                config.audioVolume,
                config.impactVfxPrefab,
                hitCallback,
                Quaternion.Euler(config.rotationOffset)
            );
        }

        private void SetupBeam(GameObject vfxInstance, VFXConfiguration config, Transform originPoint)
        {
            if (currentTarget == null || !currentTarget.IsAlive)
            {
                Debug.LogWarning("[VFXSpawner] No valid target for beam");
                Destroy(vfxInstance);
                return;
            }

            Transform targetTransform = currentTarget.VisualRepresentation != null 
                ? currentTarget.VisualRepresentation.transform 
                : null;

            if (targetTransform == null)
            {
                Debug.LogWarning("[VFXSpawner] Target has no visual representation");
                Destroy(vfxInstance);
                return;
            }

            PilotoStudio.BeamEmitter beamEmitter = vfxInstance.GetComponentInChildren<PilotoStudio.BeamEmitter>();
            if (beamEmitter != null)
            {
                SetupBeamEmitter(vfxInstance, config, beamEmitter, targetTransform);
                return;
            }

            VFXBeam beam = vfxInstance.GetComponent<VFXBeam>();
            if (beam == null)
            {
                beam = vfxInstance.AddComponent<VFXBeam>();
            }

            Action<CombatantController> hitCallback = null;
            if (config.applyDamageOnHit)
            {
                hitCallback = (target) =>
                {
                    if (config.damageDelay > 0f)
                    {
                        StartCoroutine(DelayedDamageApplication(target, config.damageDelay));
                    }
                    else
                    {
                        onDamageCallback?.Invoke(target);
                    }
                };
            }

            beam.Initialize(
                originPoint,
                targetTransform,
                currentTarget,
                config.maxBeamLength,
                config.beamUpdateRate,
                config.beamCollisionMask,
                config.impactSound,
                config.audioVolume,
                hitCallback
            );

            if (config.autoDestroyAfter > 0f)
            {
                StartCoroutine(DestroyBeamAfterDelay(beam, config.autoDestroyAfter));
            }
        }

        private void SetupBeamEmitter(
            GameObject vfxInstance,
            VFXConfiguration config,
            PilotoStudio.BeamEmitter beamEmitter,
            Transform targetTransform)
        {
            beamEmitter.SetBeamTarget(targetTransform);

            if (config.impactSound != null)
            {
                AudioSource.PlayClipAtPoint(config.impactSound, targetTransform.position, config.audioVolume);
            }

            if (config.applyDamageOnHit)
            {
                if (config.damageDelay > 0f)
                {
                    StartCoroutine(DelayedDamageApplication(currentTarget, config.damageDelay));
                }
                else
                {
                    onDamageCallback?.Invoke(currentTarget);
                }
            }

            float destroyTime = config.autoDestroyAfter > 0f ? config.autoDestroyAfter : 1f;
            Destroy(vfxInstance, destroyTime);
        }

        private void SetupStandardVFX(GameObject vfxInstance, VFXConfiguration config)
        {
            Transform targetPoint = null;
            
            if (currentTarget != null && currentTarget.VisualRepresentation != null)
            {
                targetPoint = currentTarget.VisualRepresentation.transform;
            }

            // Handle Hit VFX (single target)
            if (config.vfxType == VFXType.Hit && targetPoint != null)
            {
                vfxInstance.transform.position = targetPoint.position;
                vfxInstance.transform.SetParent(targetPoint, true);

                if (config.applyDamageOnHit)
                {
                    if (config.damageDelay > 0f)
                    {
                        StartCoroutine(DelayedDamageApplication(currentTarget, config.damageDelay));
                    }
                    else
                    {
                        onDamageCallback?.Invoke(currentTarget);
                    }

                    if (config.impactSound != null)
                    {
                        AudioSource.PlayClipAtPoint(config.impactSound, targetPoint.position, config.audioVolume);
                    }
                }
            }
            else if (config.vfxType == VFXType.Blast)
            {
                if (targetPoint != null)
                {
                    vfxInstance.transform.position = targetPoint.position;
                }

                if (config.applyDamageOnHit)
                {
                    if (config.damageDelay > 0f)
                    {
                        StartCoroutine(DelayedDamageApplication(currentTarget, config.damageDelay));
                    }
                    else
                    {
                        onDamageCallback?.Invoke(currentTarget);
                    }

                    if (config.impactSound != null)
                    {
                        Vector3 soundPosition = targetPoint != null ? targetPoint.position : vfxInstance.transform.position;
                        AudioSource.PlayClipAtPoint(config.impactSound, soundPosition, config.audioVolume);
                    }
                }
            }

            float destroyTime = config.autoDestroyAfter;
            if (destroyTime <= 0f)
            {
                ParticleSystem ps = vfxInstance.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    destroyTime = ps.main.duration + ps.main.startLifetime.constantMax;
                }
                else
                {
                    destroyTime = 3f;
                }
            }

            Destroy(vfxInstance, destroyTime);
        }

        private void SetupBuff(GameObject vfxInstance, VFXConfiguration config, Transform originPoint, bool playImpactSound)
        {
            if (originPoint == null)
            {
                Debug.LogWarning("[VFXSpawner] No valid origin point for buff VFX");
                Destroy(vfxInstance);
                return;
            }

            vfxInstance.transform.SetParent(originPoint, false);
            vfxInstance.transform.localPosition = config.spawnOffset;
            vfxInstance.transform.localRotation = Quaternion.Euler(config.rotationOffset);

            SpawnBuffImpactVFX(config, originPoint);
            PlayBuffImpactSound(config, originPoint, playImpactSound);

            PixPlays.ElementalVFX.BaseVfx baseVfx = vfxInstance.GetComponent<PixPlays.ElementalVFX.BaseVfx>();
            if (baseVfx != null)
            {
                PixPlays.ElementalVFX.VfxData vfxData = new PixPlays.ElementalVFX.VfxData(
                    originPoint,
                    originPoint.position,
                    config.buffDuration,
                    config.buffRadius
                );
                baseVfx.Play(vfxData);
                
                Debug.Log($"[VFXSpawner] ✓ Started BaseVfx buff: {vfxInstance.name} (Duration: {config.buffDuration}s, Radius: {config.buffRadius})");
            }
            else
            {
                ParticleSystem[] particleSystems = vfxInstance.GetComponentsInChildren<ParticleSystem>();
                foreach (ParticleSystem ps in particleSystems)
                {
                    ps.Play();
                }

                Animator animator = vfxInstance.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.enabled = true;
                }

                Debug.Log($"[VFXSpawner] ✓ Started standard buff VFX: {vfxInstance.name}");
            }

            Destroy(vfxInstance, GetBuffDestroyTime(vfxInstance, config));
        }

        private void SpawnBuffImpactVFX(VFXConfiguration config, Transform targetPoint)
        {
            if (config.impactVfxPrefab == null || targetPoint == null)
                return;

            Vector3 impactPosition = targetPoint.position + targetPoint.TransformDirection(config.spawnOffset);
            Quaternion impactRotation = targetPoint.rotation * Quaternion.Euler(config.rotationOffset);
            GameObject impactInstance = Instantiate(config.impactVfxPrefab, impactPosition, impactRotation);
            impactInstance.transform.localScale *= config.scaleMultiplier;

            Destroy(impactInstance, GetBuffDestroyTime(impactInstance, config));
        }

        private void PlayBuffImpactSound(VFXConfiguration config, Transform targetPoint, bool playImpactSound)
        {
            if (!playImpactSound || config.impactSound == null || targetPoint == null)
                return;

            AudioSource.PlayClipAtPoint(config.impactSound, targetPoint.position, config.audioVolume);
        }

        private float GetBuffDestroyTime(GameObject vfxInstance, VFXConfiguration config)
        {
            if (config.autoDestroyAfter > 0f)
                return config.autoDestroyAfter;

            if (config.buffDuration > 0f)
                return config.buffDuration;

            return GetParticleDestroyTime(vfxInstance, 3f);
        }

        private float GetParticleDestroyTime(GameObject vfxInstance, float fallback)
        {
            float destroyTime = 0f;
            ParticleSystem[] particleSystems = vfxInstance.GetComponentsInChildren<ParticleSystem>();
            foreach (ParticleSystem ps in particleSystems)
            {
                ParticleSystem.MainModule main = ps.main;
                float particleTime = main.duration + main.startLifetime.constantMax;
                if (particleTime > destroyTime)
                    destroyTime = particleTime;
            }

            return destroyTime > 0f ? destroyTime : fallback;
        }

        /// <summary>
        /// Spawnt een VFX vanuit een expliciet opgegeven spawn point Transform.
        /// Wordt aangeroepen via het SKILL_SPAWN_VFX_FROM animatie event voor projectiles
        /// die elk vanuit een ander spawn point moeten worden afgevuurd.
        /// </summary>
        public void SpawnVFXFromPoint(VFXConfiguration config, Transform overrideSpawnPoint, bool playImpactSound = true)
        {
            if (config == null || config.vfxPrefab == null)
            {
                Debug.LogWarning("[VFXSpawner] SpawnVFXFromPoint: config of prefab is null");
                return;
            }

            if (overrideSpawnPoint == null)
            {
                Debug.LogWarning("[VFXSpawner] SpawnVFXFromPoint: overrideSpawnPoint is null, val terug op SpawnVFX()");
                SpawnVFX(config, playImpactSound);
                return;
            }

            Vector3 spawnPosition = overrideSpawnPoint.position + overrideSpawnPoint.TransformDirection(config.spawnOffset);
            Quaternion spawnRotation = overrideSpawnPoint.rotation * Quaternion.Euler(config.rotationOffset);

            GameObject vfxInstance = Instantiate(config.vfxPrefab, spawnPosition, spawnRotation);
            vfxInstance.transform.localScale *= config.scaleMultiplier;

            if (config.spawnSound != null)
            {
                AudioSource.PlayClipAtPoint(config.spawnSound, spawnPosition, config.audioVolume);
            }

            switch (config.vfxType)
            {
                case VFXType.Projectile:
                    SetupProjectile(vfxInstance, config);
                    break;

                case VFXType.Drain:
                    SetupDrainProjectile(vfxInstance, config);
                    break;

                case VFXType.Beam:
                    SetupBeam(vfxInstance, config, overrideSpawnPoint);
                    break;

                case VFXType.Buff:
                    SetupBuff(vfxInstance, config, overrideSpawnPoint, playImpactSound);
                    break;

                case VFXType.Hit:
                case VFXType.Blast:
                    SetupStandardVFX(vfxInstance, config);
                    break;

                default:
                    Debug.LogWarning($"[VFXSpawner] SpawnVFXFromPoint: VFXType '{config.vfxType}' wordt niet ondersteund met een custom spawn point. Gebruik SpawnVFX().");
                    Destroy(vfxInstance);
                    break;
            }
        }

        private Transform GetSpawnPoint(VFXConfiguration config)
        {
            if (caster == null || caster.VisualRepresentation == null)
                return transform;

            Transform spawnPoint = null;

            switch (config.vfxType)
            {
                case VFXType.Projectile:
                case VFXType.Drain:
                case VFXType.Beam:
                    if (!string.IsNullOrEmpty(config.targetBoneName))
                    {
                        spawnPoint = FindBoneTransform(config.targetBoneName);
                    }

                    spawnPoint = spawnPoint ?? FindBoneTransform("Hand_R") ?? FindBoneTransform("Hand_L");
                    break;

                case VFXType.Blast:
                    if (ShouldSpawnBlastOnTarget())
                    {
                        if (currentTarget != null && currentTarget.VisualRepresentation != null)
                        {
                            spawnPoint = currentTarget.VisualRepresentation.transform;
                        }
                    }
                    else
                    {
                        spawnPoint = FindBoneTransform("Spine02");
                        if (spawnPoint == null && caster.VisualRepresentation != null)
                        {
                            spawnPoint = caster.VisualRepresentation.transform;
                        }
                    }
                    break;

                case VFXType.Buff:
                    if (currentTarget != null && currentTarget.VisualRepresentation != null)
                    {
                        spawnPoint = currentTarget.VisualRepresentation.transform;
                    }
                    else if (caster.VisualRepresentation != null)
                    {
                        spawnPoint = caster.VisualRepresentation.transform;
                    }
                    break;

                case VFXType.Hit:
                    if (currentTarget != null && currentTarget.VisualRepresentation != null)
                    {
                        spawnPoint = currentTarget.VisualRepresentation.transform;
                    }
                    else if (caster.VisualRepresentation != null)
                    {
                        spawnPoint = caster.VisualRepresentation.transform;
                    }
                    break;
            }

            return spawnPoint ?? (caster.VisualRepresentation != null ? caster.VisualRepresentation.transform : transform);
        }
        
        private bool ShouldSpawnBlastOnTarget()
        {
            if (currentTarget == null || currentTarget == caster)
                return false;
            
            return true;
        }

        private Transform FindBoneTransform(string boneName)
        {
            if (caster == null || caster.VisualRepresentation == null)
                return null;

            Transform[] children = caster.VisualRepresentation.GetComponentsInChildren<Transform>();
            foreach (Transform child in children)
            {
                if (child.name.Contains(boneName))
                {
                    return child;
                }
            }

            return null;
        }

        private IEnumerator DelayedDamageApplication(CombatantController target, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (target != null && target.IsAlive)
            {
                onDamageCallback?.Invoke(target);
            }
        }

        private IEnumerator DestroyBeamAfterDelay(VFXBeam beam, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (beam != null)
            {
                beam.StopBeam();
            }
        }
    }
}
