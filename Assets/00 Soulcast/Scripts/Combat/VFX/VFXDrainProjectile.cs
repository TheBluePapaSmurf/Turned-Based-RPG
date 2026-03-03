using System;
using UnityEngine;
using Soulcast.Combat.Core;
using Soulcast.Combat.Animation;

namespace Soulcast.Combat.VFX
{
    /// <summary>
    /// Bestuurt een drain-projectile dat in twee fasen beweegt:
    /// 1. Outgoing: van de caster naar het target (schade wordt bij hit toegepast)
    /// 2. Returning: van het target terug naar de caster (puur visueel)
    /// </summary>
    public class VFXDrainProjectile : MonoBehaviour
    {
        private enum DrainPhase { Outgoing, Returning }

        private Transform targetTransform;
        private CombatantController targetCombatant;
        private Transform casterTransform;

        private float speed = 10f;
        private bool useHoming = true;
        private float homingStrength = 5f;
        private float lifetime = 5f;
        private float spawnTime;

        private DrainPhase currentPhase = DrainPhase.Outgoing;
        private Quaternion initialLocalRotation;

        private Action<CombatantController> onHitCallback;
        private AudioClip impactSound;
        private AudioClip returnSound;
        private float audioVolume = 1f;
        private GameObject impactVfxPrefab;

        /// <summary>
        /// Initialiseert het drain projectile met zowel target- als caster-informatie.
        /// </summary>
        public void Initialize(
            Transform targetTransform,
            CombatantController targetCombatant,
            Transform casterTransform,
            float projectileSpeed,
            bool enableHoming,
            float homingStrength,
            float projectileLifetime,
            AudioClip impactSound,
            AudioClip returnSound,
            float audioVolume,
            GameObject impactVfxPrefab,
            Action<CombatantController> onHitCallback,
            Quaternion visualRotationOffset = default)
        {
            this.targetTransform = targetTransform;
            this.targetCombatant = targetCombatant;
            this.casterTransform = casterTransform;
            this.speed = projectileSpeed;
            this.useHoming = enableHoming;
            this.homingStrength = homingStrength;
            this.lifetime = projectileLifetime;
            this.impactSound = impactSound;
            this.returnSound = returnSound;
            this.audioVolume = audioVolume;
            this.impactVfxPrefab = impactVfxPrefab;
            this.onHitCallback = onHitCallback;
            this.spawnTime = Time.time;

            initialLocalRotation = (visualRotationOffset == default)
                ? Quaternion.identity
                : visualRotationOffset;

            FaceTowards(targetTransform);
        }

        private void Update()
        {
            if (Time.time - spawnTime > lifetime)
            {
                DestroyProjectile();
                return;
            }

            if (currentPhase == DrainPhase.Outgoing)
            {
                UpdateOutgoingPhase();
            }
            else
            {
                UpdateReturnPhase();
            }
        }

        /// <summary>
        /// Beweegt het projectile richting het target en detecteert een treffer.
        /// </summary>
        private void UpdateOutgoingPhase()
        {
            if (targetTransform == null || targetCombatant == null || !targetCombatant.IsAlive)
            {
                DestroyProjectile();
                return;
            }

            MoveTowards(targetTransform);

            Vector3 flatTargetPosition = targetTransform.position;
            flatTargetPosition.y = transform.position.y;
            float distanceToTarget = Vector3.Distance(transform.position, flatTargetPosition);

            if (distanceToTarget < 1.0f)
            {
                OnTargetReached();
            }
        }

        /// <summary>
        /// Beweegt het projectile terug richting de caster en vernietigt het bij aankomst.
        /// </summary>
        private void UpdateReturnPhase()
        {
            if (casterTransform == null)
            {
                DestroyProjectile();
                return;
            }

            MoveTowards(casterTransform);

            float distanceToCaster = Vector3.Distance(transform.position, casterTransform.position);
            if (distanceToCaster < 1.0f)
            {
                DestroyProjectile();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (currentPhase != DrainPhase.Outgoing)
                return;

            CombatAnimationController animController = other.GetComponentInParent<CombatAnimationController>();
            if (animController == null)
                return;

            CombatantController combatant = animController.Combatant;
            if (combatant == null || combatant != targetCombatant)
                return;

            OnTargetReached();
        }

        /// <summary>
        /// Verwerkt de hit op het target: speelt impact VFX en geluid af, roept de damage callback aan
        /// en start de terug-fase.
        /// </summary>
        private void OnTargetReached()
        {
            if (currentPhase != DrainPhase.Outgoing)
                return;

            currentPhase = DrainPhase.Returning;

            if (impactVfxPrefab != null)
            {
                GameObject impactVfx = Instantiate(impactVfxPrefab, transform.position, Quaternion.identity);
                Destroy(impactVfx, 5f);
            }

            if (impactSound != null)
            {
                AudioSource.PlayClipAtPoint(impactSound, transform.position, audioVolume);
            }

            onHitCallback?.Invoke(targetCombatant);

            if (returnSound != null && casterTransform != null)
            {
                AudioSource.PlayClipAtPoint(returnSound, transform.position, audioVolume);
            }

            FaceTowards(casterTransform);
        }

        /// <summary>
        /// Beweegt het projectile naar een doelTransform, met optionele homing.
        /// Bewegingsrichting is altijd direct naar de destination — los van de visuele rotatie-offset.
        /// </summary>
        private void MoveTowards(Transform destination)
        {
            if (destination == null)
                return;

            Vector3 directionToDestination = (destination.position - transform.position).normalized;

            if (useHoming && directionToDestination != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToDestination);
                Quaternion targetWithOffset = targetRotation * initialLocalRotation;

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetWithOffset,
                    homingStrength * Time.deltaTime
                );
            }

            // Beweeg altijd in de richting naar de destination, NIET transform.forward.
            // transform.forward bevat de visuele rotatie-offset en zou het projectile
            // schuin of zijwaarts laten bewegen, wat het orbiterende effect veroorzaakt.
            transform.position += directionToDestination * speed * Time.deltaTime;
        }

        /// <summary>
        /// Draait het projectile onmiddellijk richting de opgegeven Transform.
        /// </summary>
        private void FaceTowards(Transform destination)
        {
            if (destination == null)
                return;

            Vector3 flatDirection = (destination.position - transform.position).normalized;
            flatDirection.y = 0f;

            if (flatDirection != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(flatDirection);
                transform.rotation = lookRotation * initialLocalRotation;
            }
        }

        private void DestroyProjectile()
        {
            ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
            foreach (ParticleSystem ps in particles)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            Destroy(gameObject, 2f);
        }
    }
}
