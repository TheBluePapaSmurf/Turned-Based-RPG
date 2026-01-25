using System;
using System.Collections;
using UnityEngine;
using Soulcast.Combat.Core;

namespace Soulcast.Combat.VFX
{
    public class VFXBeam : MonoBehaviour
    {
        private Transform origin;
        private Transform target;
        private CombatantController targetCombatant;
        private float maxLength = 50f;
        private float updateRate = 30f;
        private LayerMask collisionMask;
        private bool isActive = true;

        private LineRenderer lineRenderer;
        private ParticleSystem[] particleSystems;
        private Action<CombatantController> onHitCallback;
        private AudioClip impactSound;
        private float audioVolume = 1f;
        private bool hasPlayedImpactSound = false;

        public void Initialize(
            Transform originTransform,
            Transform targetTransform,
            CombatantController targetCombatant,
            float maxBeamLength,
            float beamUpdateRate,
            LayerMask beamCollisionMask,
            AudioClip impactSound,
            float audioVolume,
            Action<CombatantController> onHitCallback)
        {
            this.origin = originTransform;
            this.target = targetTransform;
            this.targetCombatant = targetCombatant;
            this.maxLength = maxBeamLength;
            this.updateRate = beamUpdateRate;
            this.collisionMask = beamCollisionMask;
            this.impactSound = impactSound;
            this.audioVolume = audioVolume;
            this.onHitCallback = onHitCallback;

            SetupBeamComponents();
            StartCoroutine(UpdateBeamCoroutine());
        }

        private void SetupBeamComponents()
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
                lineRenderer.positionCount = 2;
                lineRenderer.startWidth = 0.2f;
                lineRenderer.endWidth = 0.2f;
            }

            particleSystems = GetComponentsInChildren<ParticleSystem>();
        }

        private IEnumerator UpdateBeamCoroutine()
        {
            float updateInterval = 1f / updateRate;

            while (isActive)
            {
                UpdateBeamPosition();
                yield return new WaitForSeconds(updateInterval);
            }
        }

        private void UpdateBeamPosition()
        {
            if (origin == null)
            {
                StopBeam();
                return;
            }

            Vector3 startPosition = origin.position;
            Vector3 endPosition;
            float beamLength;

            if (target != null && targetCombatant != null && targetCombatant.IsAlive)
            {
                endPosition = target.position;
                beamLength = Vector3.Distance(startPosition, endPosition);

                if (!hasPlayedImpactSound && impactSound != null)
                {
                    AudioSource.PlayClipAtPoint(impactSound, endPosition, audioVolume);
                    hasPlayedImpactSound = true;
                }

                onHitCallback?.Invoke(targetCombatant);
            }
            else
            {
                Vector3 direction = transform.forward;
                if (Physics.Raycast(startPosition, direction, out RaycastHit hit, maxLength, collisionMask))
                {
                    endPosition = hit.point;
                    beamLength = hit.distance;
                }
                else
                {
                    endPosition = startPosition + direction * maxLength;
                    beamLength = maxLength;
                }
            }

            if (lineRenderer != null)
            {
                lineRenderer.SetPosition(0, startPosition);
                lineRenderer.SetPosition(1, endPosition);
            }

            transform.LookAt(endPosition);
            ScaleBeamEffects(beamLength);
        }

        private void ScaleBeamEffects(float length)
        {
            float normalizedLength = length / maxLength;

            foreach (var ps in particleSystems)
            {
                if (ps != null)
                {
                    var shape = ps.shape;
                    if (shape.shapeType == ParticleSystemShapeType.Cone ||
                        shape.shapeType == ParticleSystemShapeType.Box)
                    {
                        shape.scale = new Vector3(
                            shape.scale.x,
                            shape.scale.y,
                            length
                        );
                    }

                    var main = ps.main;
                    main.startLifetime = length / (main.startSpeed.constant * 2f);
                }
            }
        }

        public void StopBeam()
        {
            isActive = false;

            foreach (var ps in particleSystems)
            {
                if (ps != null)
                {
                    ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }
            }

            if (lineRenderer != null)
            {
                lineRenderer.enabled = false;
            }

            Destroy(gameObject, 2f);
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }
    }
}
