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

        private Action<CombatantController> onHitCallback;
        private AudioClip impactSound;
        private float audioVolume = 1f;

        public void Initialize(
            Transform targetTransform,
            CombatantController targetCombatant,
            float projectileSpeed,
            bool enableHoming,
            float homingStrength,
            float projectileLifetime,
            AudioClip impactSound,
            float audioVolume,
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
            this.onHitCallback = onHitCallback;
            this.spawnTime = Time.time;

            if (target != null)
            {
                Vector3 direction = (target.position - transform.position).normalized;
                if (direction != Vector3.zero)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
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
            Vector3 directionToTarget = (targetPosition - transform.position).normalized;

            if (useHoming && directionToTarget != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    homingStrength * Time.deltaTime
                );
            }

            transform.position += transform.forward * speed * Time.deltaTime;
        }

        private void CheckCollision()
        {
            float distanceToTarget = Vector3.Distance(transform.position, target.position);
            
            if (distanceToTarget < 0.5f)
            {
                OnHit();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasHit)
                return;

            CombatantController combatant = other.GetComponentInParent<CombatantController>();
            if (combatant != null && combatant == targetCombatant)
            {
                OnHit();
            }
        }

        private void OnHit()
        {
            if (hasHit)
                return;

            hasHit = true;

            if (impactSound != null && AudioSource.FindObjectOfType<AudioSource>() != null)
            {
                AudioSource.PlayClipAtPoint(impactSound, transform.position, audioVolume);
            }

            onHitCallback?.Invoke(targetCombatant);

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
