using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using DamageNumbersPro;

namespace Soulcast.Puzzles
{
    /// <summary>
    /// Interactive lever that rotates a linked RotatingTrackSegment to a specific angle.
    /// Each lever can set its own pair of track angles (state A and state B),
    /// enabling multiple levers to control different rotation ranges on the same or different track segments.
    /// </summary>
    public class TrackSwitchLever : MonoBehaviour
    {
        [Header("Linked Track Segment")]
        [Tooltip("The rotating track segment that should move when this lever is pulled.")]
        [SerializeField] private RotatingTrackSegment linkedTrackSegment;

        [Header("Track Angles")]
        [Tooltip("Angle (degrees) to set on the track segment when the lever is in state A.")]
        [SerializeField] private float trackAngleStateA = 0f;

        [Tooltip("Angle (degrees) to set on the track segment when the lever is in state B.")]
        [SerializeField] private float trackAngleStateB = 90f;

        [Header("Interaction")]
        [Tooltip("Range within which the player can interact with the lever.")]
        [SerializeField] private float interactionRange = 2f;

        [Tooltip("Layer mask for detecting the player.")]
        [SerializeField] private LayerMask playerLayerMask;

        [Header("Interact Prompt")]
        [Tooltip("DamageNumbersPro InteractText prefab to show as 3D prompt above the lever.")]
        [SerializeField] private DamageNumber interactTextPrefab;

        [Tooltip("Height offset above the lever where the prompt spawns.")]
        [SerializeField] private float promptHeightOffset = 1.5f;

        [Tooltip("Text displayed on the interact prompt.")]
        [SerializeField] private string promptText = "[E] Pull Lever";

        [Header("Lever Animation")]
        [Tooltip("Transform of the lever handle to rotate when pulled.")]
        [SerializeField] private Transform leverHandle;

        [Tooltip("Rotation angle in degrees when the lever is in state A.")]
        [SerializeField] private float leverAngleA = -30f;

        [Tooltip("Rotation angle in degrees when the lever is in state B.")]
        [SerializeField] private float leverAngleB = 30f;

        [Tooltip("How fast the lever rotates (degrees per second).")]
        [SerializeField] private float leverRotationSpeed = 180f;

        [Tooltip("Axis around which the lever handle rotates (local space).")]
        [SerializeField] private LeverRotationAxis rotationAxis = LeverRotationAxis.X;

        [Header("Audio")]
        [Tooltip("Sound played when the lever is pulled.")]
        [SerializeField] private AudioClip leverPullSound;

        [Header("Events")]
        [SerializeField] private UnityEvent onLeverPulled;

        private PlayerInputActions inputActions;
        private DamageNumber activePromptInstance;
        private bool isPlayerInRange;
        private bool isLeverInStateA = true;
        private bool isAnimating;
        private float currentLeverAngle;
        private float targetLeverAngle;

        private void Awake()
        {
            inputActions = new PlayerInputActions();

            currentLeverAngle = leverAngleA;
            targetLeverAngle = leverAngleA;
            ApplyLeverAngle(leverAngleA);
        }

        private void OnEnable()
        {
            inputActions.Player.Interact.performed += HandleInteractPerformed;
            inputActions.Player.Interact.Enable();
        }

        private void OnDisable()
        {
            inputActions.Player.Interact.performed -= HandleInteractPerformed;
            inputActions.Player.Interact.Disable();
            DestroyPrompt();
        }

        private void Update()
        {
            CheckPlayerProximity();
            AnimateLever();
        }

        // ────────────────────────────────────────────────────────────────
        // Player Proximity
        // ────────────────────────────────────────────────────────────────

        /// <summary>Detects whether the player is within interaction range of the lever.</summary>
        private void CheckPlayerProximity()
        {
            Collider[] nearbyColliders = Physics.OverlapSphere(
                transform.position,
                interactionRange,
                playerLayerMask,
                QueryTriggerInteraction.Ignore
            );

            bool playerNearby = nearbyColliders.Length > 0;

            if (playerNearby && !isPlayerInRange)
                SpawnPrompt();

            if (!playerNearby && isPlayerInRange)
                DestroyPrompt();

            isPlayerInRange = playerNearby;
        }

        // ────────────────────────────────────────────────────────────────
        // Input
        // ────────────────────────────────────────────────────────────────

        /// <summary>Handles the interact input to pull the lever.</summary>
        private void HandleInteractPerformed(InputAction.CallbackContext context)
        {
            if (!isPlayerInRange || isAnimating)
                return;

            PullLever();
        }

        // ────────────────────────────────────────────────────────────────
        // Lever Logic
        // ────────────────────────────────────────────────────────────────

        /// <summary>Toggles the lever state and sets the linked track segment to the corresponding angle.</summary>
        private void PullLever()
        {
            isLeverInStateA = !isLeverInStateA;
            targetLeverAngle = isLeverInStateA ? leverAngleA : leverAngleB;
            isAnimating = true;

            if (linkedTrackSegment != null)
            {
                float trackAngle = isLeverInStateA ? trackAngleStateA : trackAngleStateB;
                linkedTrackSegment.SetAngle(trackAngle);
            }
            else
            {
                Debug.LogWarning($"[TrackSwitchLever] '{gameObject.name}' has no linkedTrackSegment assigned.", this);
            }

            PlayLeverSound();
            onLeverPulled?.Invoke();
        }

        /// <summary>Forces the lever to a specific state without player interaction.</summary>
        public void SetLeverState(bool stateA)
        {
            isLeverInStateA = stateA;
            float angle = stateA ? leverAngleA : leverAngleB;
            currentLeverAngle = angle;
            targetLeverAngle = angle;
            ApplyLeverAngle(angle);

            if (linkedTrackSegment != null)
                linkedTrackSegment.SetAngle(stateA ? trackAngleStateA : trackAngleStateB);
        }

        // ────────────────────────────────────────────────────────────────
        // Lever Animation
        // ────────────────────────────────────────────────────────────────

        /// <summary>Smoothly rotates the lever handle toward the target angle.</summary>
        private void AnimateLever()
        {
            if (!isAnimating || leverHandle == null)
                return;

            currentLeverAngle = Mathf.MoveTowards(
                currentLeverAngle,
                targetLeverAngle,
                leverRotationSpeed * Time.deltaTime
            );

            ApplyLeverAngle(currentLeverAngle);

            if (Mathf.Approximately(currentLeverAngle, targetLeverAngle))
                isAnimating = false;
        }

        /// <summary>Applies the lever angle to the handle transform based on the configured axis.</summary>
        private void ApplyLeverAngle(float angle)
        {
            if (leverHandle == null) return;

            leverHandle.localEulerAngles = rotationAxis switch
            {
                LeverRotationAxis.X => new Vector3(angle, leverHandle.localEulerAngles.y, leverHandle.localEulerAngles.z),
                LeverRotationAxis.Y => new Vector3(leverHandle.localEulerAngles.x, angle, leverHandle.localEulerAngles.z),
                LeverRotationAxis.Z => new Vector3(leverHandle.localEulerAngles.x, leverHandle.localEulerAngles.y, angle),
                _ => leverHandle.localEulerAngles
            };
        }

        // ────────────────────────────────────────────────────────────────
        // Audio
        // ────────────────────────────────────────────────────────────────

        /// <summary>Plays the lever pull sound effect.</summary>
        private void PlayLeverSound()
        {
            if (leverPullSound == null) return;

            if (Audio.AudioManager.Instance != null)
                Audio.AudioManager.Instance.PlaySFX(leverPullSound);
        }

        // ────────────────────────────────────────────────────────────────
        // Prompt
        // ────────────────────────────────────────────────────────────────

        /// <summary>Spawns the 3D interact prompt above the lever.</summary>
        private void SpawnPrompt()
        {
            if (interactTextPrefab == null || activePromptInstance != null) return;

            Vector3 spawnPosition = transform.position + Vector3.up * promptHeightOffset;
            activePromptInstance = interactTextPrefab.Spawn(spawnPosition, promptText, transform);
        }

        /// <summary>Destroys the active interact prompt.</summary>
        private void DestroyPrompt()
        {
            if (activePromptInstance != null)
            {
                activePromptInstance.DestroyDNP();
                activePromptInstance = null;
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.6f, 0f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, interactionRange);

            string state = isLeverInStateA ? $"State A ({trackAngleStateA}°)" : $"State B ({trackAngleStateB}°)";
            string segmentName = linkedTrackSegment != null ? linkedTrackSegment.gameObject.name : "NONE";
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * (promptHeightOffset + 0.3f),
                $"LEVER [{state}]\nSegment: {segmentName}"
            );
        }
#endif
    }

    public enum LeverRotationAxis
    {
        X,
        Y,
        Z
    }
}

