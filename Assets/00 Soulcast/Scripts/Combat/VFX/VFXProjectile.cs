using System;
using UnityEngine;
using Soulcast.Combat.Core;
using Soulcast.Combat.Animation;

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
            Action<CombatantController> onHitCallback,
            Quaternion visualRotationOffset = default)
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

            // Sla alleen de VFX-visuele rotatie-offset op — NIET de spawn-wereld-rotatie.
            // De spawn-wereld-rotatie zit al verwerkt in de Instantiate-aanroep en mag hier
            // NIET opnieuw worden toegepast: dat zou de richting verdubbelen en het projectile
            // de verkeerde kant op sturen.
            initialLocalRotation = (visualRotationOffset == default)
                ? Quaternion.identity
                : visualRotationOffset;

            if (target != null)
            {
                Vector3 targetPosition = target.position;
                targetPosition.y = transform.position.y;

                Vector3 direction = (targetPosition - transform.position).normalized;
                if (direction != Vector3.zero)
                {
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
                Debug.LogWarning($"[VFXProjectile] Lifetime expired ({lifetime}s) without hit. Target: {targetCombatant?.Name}");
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
                Quaternion targetWithOffset = targetRotation * initialLocalRotation;
                
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetWithOffset,
                    homingStrength * Time.deltaTime
                );
            }

            // Beweeg altijd in de richting naar het target, NIET transform.forward.
            // transform.forward bevat de visuele rotatie-offset en zou het projectile
            // schuin of zijwaarts laten bewegen, wat het orbiterende effect veroorzaakt.
            transform.position += directionToTarget * speed * Time.deltaTime;
        }

        private void CheckCollision()
        {
            Vector3 targetPosition = target.position;
            targetPosition.y = transform.position.y;

            float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
            if (distanceToTarget < 1.0f)
            {
                OnHit();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasHit)
                return;

            // CombatantController is een plain C# class — gebruik CombatAnimationController om de referentie op te halen.
            CombatAnimationController animController = other.GetComponentInParent<CombatAnimationController>();
            if (animController == null)
                return;

            CombatantController combatant = animController.Combatant;
            if (combatant == null || combatant != targetCombatant)
                return;

            Debug.Log($"[VFXProjectile] Trigger hit on {combatant.Name}");
            OnHit();
        }

        private void OnHit()
        {
            if (hasHit)
                return;

            hasHit = true;

            if (impactVfxPrefab != null)
            {
                GameObject impactVfx = Instantiate(impactVfxPrefab, transform.position, Quaternion.identity);
                Destroy(impactVfx, 5f);
            }

            if (impactSound != null && AudioSource.FindObjectOfType<AudioSource>() != null)
            {
                AudioSource.PlayClipAtPoint(impactSound, transform.position, audioVolume);
            }

            Debug.Log($"[VFXProjectile] Invoking damage callback");
            onHitCallback?.Invoke(targetCombatant);

            DestroyProjectile(immediate: true);
        }

        private void DestroyProjectile(bool immediate = false)
        {
            ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
            foreach (var ps in particles)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            if (immediate)
            {
                Destroy(gameObject);
            }
            else
            {
                Destroy(gameObject, 2f);
            }
        }
    }
}
