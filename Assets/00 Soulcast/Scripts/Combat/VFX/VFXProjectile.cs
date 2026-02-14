using System;
using UnityEngine;
using Soulcast.Combat.Core;

namespace Soulcast.Combat.VFX
{
    public class VFXProjectile : MonoBehaviour
    {
        private Transform target;
        private CombatantController targetCombatant;
        private float speed = 10f;
        private bool useHoming = true;
        private float homingStrength = 5f;
        private float lifetime = 5f;
        private float spawnTime;
        private bool hasHit = false;
        private Quaternion initialLocalRotation; // Store the initial local rotation offset

        private Action<CombatantController> onHitCallback;
        private AudioClip impactSound;
        private float audioVolume = 1f;
        private GameObject impactVfxPrefab;

        public void Initialize(
            Transform targetTransform,
            CombatantController targetCombatant,
            float projectileSpeed,
            bool enableHoming,
            float homingStrength,
            float projectileLifetime,
            AudioClip impactSound,
            float audioVolume,
            GameObject impactVfxPrefab,
            Action<CombatantController> onHitCallback)
        {
            this.target = targetTransform;
            this.targetCombatant = targetCombatant;
            this.speed = projectileSpeed;
            this.useHoming = enableHoming;
            this.homingStrength = homingStrength;
            this.lifetime = projectileLifetime;
            this.impactSound = impactSound;
            this.audioVolume = audioVolume;
            this.impactVfxPrefab = impactVfxPrefab;
            this.onHitCallback = onHitCallback;
            this.spawnTime = Time.time;

            // Store the initial local rotation (includes rotationOffset from VFXConfiguration)
            initialLocalRotation = transform.localRotation;

            if (target != null)
            {
                Vector3 targetPosition = target.position;
                targetPosition.y = transform.position.y;
                
                Vector3 direction = (targetPosition - transform.position).normalized;
                if (direction != Vector3.zero)
                {
                    // Apply LookRotation, then add the initial rotation offset
                    Quaternion lookRotation = Quaternion.LookRotation(direction);
                    transform.rotation = lookRotation * initialLocalRotation;
                }
            }
        }

        private void Update()
        {
            if (hasHit)
                return;

            if (Time.time - spawnTime > lifetime)
            {
                DestroyProjectile();
                return;
            }

            if (target == null || targetCombatant == null || !targetCombatant.IsAlive)
            {
                DestroyProjectile();
                return;
            }

            MoveTowardsTarget();
            CheckCollision();
        }

        private void MoveTowardsTarget()
        {
            Vector3 targetPosition = target.position;
            targetPosition.y = transform.position.y;
            
            Vector3 directionToTarget = (targetPosition - transform.position).normalized;

            if (useHoming && directionToTarget != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
                // Apply the initial rotation offset to the homing rotation
                Quaternion targetWithOffset = targetRotation * initialLocalRotation;
                
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetWithOffset,
                    homingStrength * Time.deltaTime
                );
            }

            transform.position += transform.forward * speed * Time.deltaTime;
        }

        private void CheckCollision()
        {
            Vector3 targetPosition = target.position;
            targetPosition.y = transform.position.y;
            
            float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
            
            if (distanceToTarget < 0.5f)
            {
                Debug.Log($"[VFXProjectile] Hit detected! Distance: {distanceToTarget}");
                OnHit();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasHit)
                return;

            Debug.Log($"[VFXProjectile] OnTriggerEnter: {other.gameObject.name}");

            CombatantController combatant = other.GetComponentInParent<CombatantController>();
            if (combatant != null && combatant == targetCombatant)
            {
                Debug.Log($"[VFXProjectile] Trigger hit on target combatant!");
                OnHit();
            }
        }

        private void OnHit()
        {
            if (hasHit)
                return;

            hasHit = true;

            Debug.Log($"[VFXProjectile] OnHit called! Spawning impact VFX: {impactVfxPrefab != null}");

            if (impactVfxPrefab != null)
            {
                GameObject impactVfx = Instantiate(impactVfxPrefab, transform.position, Quaternion.identity);
                Debug.Log($"[VFXProjectile] Impact VFX spawned: {impactVfx.name} at {transform.position}");
                Destroy(impactVfx, 5f);
            }

            if (impactSound != null && AudioSource.FindObjectOfType<AudioSource>() != null)
            {
                AudioSource.PlayClipAtPoint(impactSound, transform.position, audioVolume);
            }

            Debug.Log($"[VFXProjectile] Invoking damage callback");
            onHitCallback?.Invoke(targetCombatant);

            Debug.Log($"[VFXProjectile] Destroying projectile");
            DestroyProjectile();
        }

        private void DestroyProjectile()
        {
            ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
            foreach (var ps in particles)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            Destroy(gameObject, 2f);
        }
    }
}
