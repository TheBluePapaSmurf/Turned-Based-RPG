using UnityEngine;
using UnityEngine.InputSystem;
using DamageNumbersPro;

namespace Soulcast.SceneManagement
{
    /// <summary>
    /// Modular teleporter component. Place on a trigger collider in the scene.
    /// Supports both same-scene and cross-scene teleportation via TeleporterConfiguration.
    /// Uses the SceneTransitionController for fade transitions and audio.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Teleporter : MonoBehaviour
    {
        [Header("Configuration")]
        [Tooltip("ScriptableObject that defines where this teleporter goes and how the transition behaves.")]
        [SerializeField] private TeleporterConfiguration configuration;

        [Header("Interaction")]
        [Tooltip("If true, the player must press Interact to activate the teleporter. If false, stepping on it triggers immediately.")]
        [SerializeField] private bool requiresInteraction = true;

        [Tooltip("Layer mask for detecting the player.")]
        [SerializeField] private LayerMask playerLayerMask;

        [Header("Interact Prompt")]
        [Tooltip("DamageNumbersPro text prefab for the 3D interact prompt above the teleporter.")]
        [SerializeField] private DamageNumber interactTextPrefab;

        [Tooltip("Height offset above the teleporter where the prompt spawns.")]
        [SerializeField] private float promptHeightOffset = 2f;

        [Tooltip("Text displayed on the interact prompt.")]
        [SerializeField] private string promptText = "[E] Teleport";

        [Header("Cooldown")]
        [Tooltip("Seconds before this teleporter can be used again after activation.")]
        [SerializeField] private float cooldownInSeconds = 2f;

        private PlayerInputActions inputActions;
        private DamageNumber activePromptInstance;
        private bool isPlayerInRange;
        private float lastActivationTime = -999f;

        private void Awake()
        {
            inputActions = new PlayerInputActions();

            // Ensure the collider is a trigger
            Collider teleporterCollider = GetComponent<Collider>();
            if (teleporterCollider != null)
            {
                teleporterCollider.isTrigger = true;
            }
        }

        private void OnEnable()
        {
            if (requiresInteraction)
            {
                inputActions.Player.Interact.performed += HandleInteractPerformed;
                inputActions.Player.Interact.Enable();
            }
        }

        private void OnDisable()
        {
            if (requiresInteraction)
            {
                inputActions.Player.Interact.performed -= HandleInteractPerformed;
                inputActions.Player.Interact.Disable();
            }

            DestroyPromptInstance();
        }

        private void OnValidate()
        {
            if (configuration == null)
            {
                Debug.LogWarning($"[Teleporter] '{gameObject.name}' has no TeleporterConfiguration assigned!", this);
            }
        }

        // ────────────────────────────────────────────────────────────────
        // Trigger Detection
        // ────────────────────────────────────────────────────────────────

        private void OnTriggerEnter(Collider other)
        {
            if (!IsPlayerCollider(other)) return;

            isPlayerInRange = true;

            if (requiresInteraction)
            {
                SpawnPromptInstance();
            }
            else if (CanActivate())
            {
                ActivateTeleporter();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!IsPlayerCollider(other)) return;

            isPlayerInRange = false;
            DestroyPromptInstance();
        }

        // ────────────────────────────────────────────────────────────────
        // Input Handling
        // ────────────────────────────────────────────────────────────────

        /// <summary>Handles the interact input action (E key).</summary>
        private void HandleInteractPerformed(InputAction.CallbackContext context)
        {
            if (!isPlayerInRange || !CanActivate()) return;

            ActivateTeleporter();
        }

        // ────────────────────────────────────────────────────────────────
        // Teleport Execution
        // ────────────────────────────────────────────────────────────────

        /// <summary>Activates the teleporter based on its configuration.</summary>
        private void ActivateTeleporter()
        {
            if (configuration == null)
            {
                Debug.LogError($"[Teleporter] Cannot activate '{gameObject.name}' - no configuration assigned!", this);
                return;
            }

            if (SceneTransitionController.Instance == null)
            {
                Debug.LogError("[Teleporter] SceneTransitionController instance not found! Make sure the TransitionCanvas is in the Init scene.");
                return;
            }

            lastActivationTime = Time.time;
            DestroyPromptInstance();

            float fadeDuration = configuration.HasCustomFadeDuration ? configuration.CustomFadeDuration : -1f;

            switch (configuration.TeleportMode)
            {
                case TeleportMode.SameScene:
                    ExecuteSameSceneTeleport(fadeDuration);
                    break;

                case TeleportMode.CrossScene:
                    ExecuteCrossSceneTeleport(fadeDuration);
                    break;
            }

            Debug.Log($"[Teleporter] '{configuration.TeleporterName}' activated. Mode: {configuration.TeleportMode}, Target: SpawnPoint_{configuration.TargetSpawnLabel}");
        }

        /// <summary>Teleports the player to a different SpawnPoint within the current scene.</summary>
        private void ExecuteSameSceneTeleport(float fadeDuration)
        {
            SceneTransitionController.Instance.LocalTeleport(
                configuration.TargetSpawnLabel,
                configuration.TransitionSound,
                fadeDuration
            );
        }

        /// <summary>Loads a new scene and spawns the player at the target SpawnPoint.</summary>
        private void ExecuteCrossSceneTeleport(float fadeDuration)
        {
            if (configuration.TargetScene == null || !configuration.TargetScene.IsValid)
            {
                Debug.LogError($"[Teleporter] '{configuration.TeleporterName}' is set to CrossScene but has no valid target scene!");
                return;
            }

            if (configuration.HasCustomFadeDuration)
            {
                SceneTransitionController.Instance.TransitionToScene(
                    configuration.TargetScene,
                    configuration.TargetSpawnLabel,
                    configuration.TransitionSound,
                    fadeDuration
                );
            }
            else
            {
                SceneTransitionController.Instance.TransitionToScene(
                    configuration.TargetScene,
                    configuration.TargetSpawnLabel,
                    configuration.TransitionSound
                );
            }
        }

        // ────────────────────────────────────────────────────────────────
        // Prompt
        // ────────────────────────────────────────────────────────────────

        /// <summary>Spawns the interact prompt above the teleporter.</summary>
        private void SpawnPromptInstance()
        {
            if (interactTextPrefab == null || activePromptInstance != null) return;

            Vector3 spawnPosition = transform.position + Vector3.up * promptHeightOffset;
            activePromptInstance = interactTextPrefab.Spawn(spawnPosition, promptText, transform);
        }

        /// <summary>Destroys the active interact prompt.</summary>
        private void DestroyPromptInstance()
        {
            if (activePromptInstance != null)
            {
                activePromptInstance.DestroyDNP();
                activePromptInstance = null;
            }
        }

        // ────────────────────────────────────────────────────────────────
        // Utility
        // ────────────────────────────────────────────────────────────────

        /// <summary>Checks if the collider belongs to the player using the layer mask.</summary>
        private bool IsPlayerCollider(Collider other)
        {
            return ((1 << other.gameObject.layer) & playerLayerMask) != 0;
        }

        /// <summary>Checks if the teleporter can be activated (not on cooldown, no active transition).</summary>
        private bool CanActivate()
        {
            if (SceneTransitionController.Instance != null && SceneTransitionController.Instance.IsTransitioning)
                return false;

            return Time.time - lastActivationTime >= cooldownInSeconds;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Color teleporterColor = configuration != null && configuration.TeleportMode == TeleportMode.CrossScene
                ? new Color(0.3f, 0.6f, 1f, 0.3f)
                : new Color(0.3f, 1f, 0.6f, 0.3f);

            Gizmos.color = teleporterColor;

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                Gizmos.DrawCube(col.bounds.center, col.bounds.size);
            }
            else
            {
                Gizmos.DrawWireSphere(transform.position, 1f);
            }
        }

        private void OnDrawGizmosSelected()
        {
            string label = configuration != null
                ? $"{configuration.TeleporterName}\n{configuration.TeleportMode} -> {configuration.TargetSpawnLabel}"
                : "NO CONFIG";

            UnityEditor.Handles.Label(transform.position + Vector3.up * (promptHeightOffset + 0.5f), label);
        }
#endif
    }
}
