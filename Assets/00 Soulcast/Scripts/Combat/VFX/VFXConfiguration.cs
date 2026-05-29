using System;
using UnityEngine;

namespace Soulcast.Combat.VFX
{
    [Serializable]
    public class VFXConfiguration
    {
        [Header("Identification")]
        [Tooltip("Unique ID voor deze VFX (gebruik in animation events)")]
        public string vfxId;

        [Header("VFX Type")]
        public VFXType vfxType;
        [Tooltip("Wanneer de VFX triggert. OneByOne speelt AOE impact VFX target voor target af.")]
        public VFXTriggerTiming triggerTiming = VFXTriggerTiming.OnCast;

        [Header("Prefabs")]
        [Tooltip("VFX prefab die wordt gespawnd")]
        public GameObject vfxPrefab;
        [Tooltip("Impact VFX die spawnt bij hit. Voor Buff type wordt deze op elk ally target gespawnd.")]
        public GameObject impactVfxPrefab;

        [Header("Spawn Settings")]
        [Tooltip("Offset positie vanaf spawn point")]
        public Vector3 spawnOffset = Vector3.zero;
        [Tooltip("Rotatie offset")]
        public Vector3 rotationOffset = Vector3.zero;
        [Tooltip("Scale multiplier")]
        public float scaleMultiplier = 1f;
        [Tooltip("Bone naam voor spawn point (optioneel, bijv. 'Head' of 'Chest')")]
        public string targetBoneName = "";

        [Header("Projectile Settings")]
        [Tooltip("Snelheid van projectile (alleen voor Projectile type)")]
        public float projectileSpeed = 10f;
        [Tooltip("Gebruikt homing/tracking naar target")]
        public bool useHoming = true;
        [Tooltip("Homing strength (hoger = scherper draaien)")]
        [Range(0f, 10f)]
        public float homingStrength = 5f;
        [Tooltip("Tijd voordat projectile automatisch destroyed")]
        public float projectileLifetime = 5f;

        [Header("Beam Settings")]
        [Tooltip("Maximale lengte van de beam")]
        public float maxBeamLength = 50f;
        [Tooltip("Update rate voor beam scaling (updates per seconde)")]
        public float beamUpdateRate = 30f;
        [Tooltip("Layer mask voor raycast collision")]
        public LayerMask beamCollisionMask = -1;

        [Header("Buff/Shield Settings")]
        [Tooltip("Duration voor buff/shield effecten (gebruikt door BaseVfx)")]
        public float buffDuration = 5f;
        [Tooltip("Radius voor buff/shield effecten (gebruikt voor scaling)")]
        public float buffRadius = 1f;

        [Header("AOE Impact Timing")]
        [Tooltip("Tijd tussen impact VFX per target wanneer Trigger Timing op OneByOne staat.")]
        public float oneByOneInterval = 0.15f;

        [Header("Audio")]
        [Tooltip("Sound effect bij spawn")]
        public AudioClip spawnSound;
        [Tooltip("Sound effect bij impact/hit")]
        public AudioClip impactSound;
        [Tooltip("Sound effect wanneer het drain projectile terugkeert naar de caster (alleen Drain type)")]
        public AudioClip drainReturnSound;
        [Range(0f, 1f)]
        public float audioVolume = 1f;

        [Header("Damage Application")]
        [Tooltip("Past damage toe wanneer VFX target raakt")]
        public bool applyDamageOnHit = true;
        [Tooltip("Delay voordat damage wordt toegepast (in seconden)")]
        public float damageDelay = 0f;

        [Header("Lifetime")]
        [Tooltip("Automatisch destroy na X seconden. Voor Buff type: 0 = gebruik buffDuration, daarna particle duration.")]
        public float autoDestroyAfter = 0f;
    }
}
