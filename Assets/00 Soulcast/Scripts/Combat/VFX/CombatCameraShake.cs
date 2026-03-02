using UnityEngine;
using Unity.Cinemachine;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.VFX
{
    /// <summary>
    /// Fires a CinemachineImpulseSource when a critical hit lands, causing the camera to shake.
    /// The impulse is generated at the camera's own position so the ImpactRadius never blocks reception.
    /// Requires a CinemachineImpulseListener on the Main Camera to receive the signal.
    /// </summary>
    public class CombatCameraShake : MonoBehaviour
    {
        [Header("Impulse Source")]
        [Tooltip("CinemachineImpulseSource die de shake uitzendt. Als leeg gelaten wordt de eerste in de scene gebruikt (Cinematic Manager).")]
        [SerializeField] private CinemachineImpulseSource impulseSource;

        [Tooltip("Camera waarop de shake wordt toegepast. Als leeg gelaten wordt Camera.main gebruikt.")]
        [SerializeField] private UnityEngine.Camera targetCamera;

        [Header("Critical Hit Shake")]
        [Tooltip("Sterkte van de shake bij een critical hit. Schaalt op de DefaultVelocity van de ImpulseSource.")]
        [SerializeField] [Range(0f, 5f)] private float criticalShakeForce = 1.5f;

        [Tooltip("Richting en sterkte als override op DefaultVelocity. Als (0,0,0) wordt DefaultVelocity gebruikt.")]
        [SerializeField] private Vector3 criticalShakeVelocityOverride = Vector3.zero;

        private void OnEnable()
        {
            CombatEvents.OnDamageDealt += HandleDamageDealt;
        }

        private void OnDisable()
        {
            CombatEvents.OnDamageDealt -= HandleDamageDealt;
        }

        /// <summary>
        /// Fires the impulse when a critical hit lands. Ignores normal hits.
        /// </summary>
        private void HandleDamageDealt(
            CombatantController attacker,
            CombatantController target,
            SkillData skill,
            int damage,
            bool isCritical)
        {
            if (!isCritical)
                return;

            CinemachineImpulseSource source = ResolveImpulseSource();

            if (source == null)
            {
                Debug.LogWarning("[CombatCameraShake] Geen CinemachineImpulseSource gevonden in de scene!");
                return;
            }

            FireShake(source);
        }

        /// <summary>
        /// Generates the impulse at the camera's world position so the ImpactRadius never blocks reception.
        /// Uses velocity override if set, otherwise scales DefaultVelocity by criticalShakeForce.
        /// </summary>
        private void FireShake(CinemachineImpulseSource source)
        {
            Vector3 firePosition = ResolveCameraPosition();

            Vector3 velocity = criticalShakeVelocityOverride != Vector3.zero
                ? criticalShakeVelocityOverride
                : source.DefaultVelocity * criticalShakeForce;

            source.GenerateImpulseAtPositionWithVelocity(firePosition, velocity);
        }

        /// <summary>
        /// Returns the world position of the target camera, falling back to Camera.main.
        /// </summary>
        private Vector3 ResolveCameraPosition()
        {
            if (targetCamera != null)
                return targetCamera.transform.position;

            UnityEngine.Camera main = UnityEngine.Camera.main;
            return main != null ? main.transform.position : Vector3.zero;
        }

        /// <summary>
        /// Returns the assigned impulse source or finds the first one in the scene as fallback.
        /// </summary>
        private CinemachineImpulseSource ResolveImpulseSource()
        {
            if (impulseSource == null)
                impulseSource = Object.FindFirstObjectByType<CinemachineImpulseSource>();

            return impulseSource;
        }
    }
}

