using UnityEngine;
using UnityEngine.InputSystem;

namespace Soulcast.DialogueSystem
{
    public class DialogueTrigger : MonoBehaviour
    {
        [Header("Dialogue Settings")]
        [SerializeField] private Dialogue dialogue;
        [SerializeField] private bool triggerOnStart = false;

        [Header("Speaker Override")]
        [Tooltip("Override the speaker name in dialogue nodes with this name. Leave empty to use dialogue's original speaker names.")]
        [SerializeField] private string speakerNameOverride = "";
        [SerializeField] private bool autoUseSelfName = false;

        [Header("Interaction Settings")]
        [SerializeField] private float interactionDistance = 3f;

        [Header("Player Detection")]
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private bool autoFindPlayer = true;
        [SerializeField] private float playerSearchInterval = 0.5f;

        [Header("Debug")]
        [SerializeField] private bool showDebugInfo = true;

        private Transform playerTransform;
        private bool playerInRange = false;
        private PlayerInputActions inputActions;
        private float nextPlayerSearchTime = 0f;
        private bool hasTriggeredOnStart = false;

        public string SpeakerNameOverride => autoUseSelfName ? gameObject.name : speakerNameOverride;

        private void Awake()
        {
            inputActions = new PlayerInputActions();

            if (autoUseSelfName && string.IsNullOrEmpty(speakerNameOverride))
            {
                speakerNameOverride = gameObject.name;
            }
        }

        private void OnEnable()
        {
            inputActions?.Player.Enable();
        }

        private void OnDisable()
        {
            inputActions?.Player.Disable();
        }

        private void Start()
        {
            if (showDebugInfo)
            {
                Debug.Log($"[DialogueTrigger] Starting on {gameObject.name}");
                Debug.Log($"[DialogueTrigger] Dialogue assigned: {(dialogue != null ? dialogue.name : "NONE")}");

                if (!string.IsNullOrEmpty(SpeakerNameOverride))
                {
                    Debug.Log($"[DialogueTrigger] Speaker name will be overridden to: {SpeakerNameOverride}");
                }
            }

            FindPlayer();
        }

        private void FindPlayer()
        {
            if (!autoFindPlayer) return;

            GameObject player = GameObject.FindGameObjectWithTag(playerTag);

            if (player == null)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueTrigger] Player not found by tag '{playerTag}', searching by name...");
                }
                player = GameObject.Find("Player");
            }

            if (player == null)
            {
                player = GameObject.Find("PlayerCharacter Variant");
            }

            if (player == null)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueTrigger] Player not found by name, searching for PlayerInput component...");
                }
                var playerInput = FindFirstObjectByType<PlayerInput>();
                if (playerInput != null)
                {
                    player = playerInput.gameObject;
                }
            }

            if (player != null)
            {
                playerTransform = player.transform;
                Debug.Log($"[DialogueTrigger] Found player: {player.name} at position {player.transform.position}");

                if (triggerOnStart && dialogue != null && !hasTriggeredOnStart)
                {
                    Debug.Log($"[DialogueTrigger] Trigger on start enabled, attempting to trigger...");
                    hasTriggeredOnStart = true;
                    TriggerDialogue();
                }
            }
            else
            {
                if (showDebugInfo)
                {
                    Debug.LogWarning($"[DialogueTrigger] Player not found yet. Will keep searching...");
                }
            }
        }

        private void Update()
        {
            if (playerTransform == null && autoFindPlayer)
            {
                if (Time.time >= nextPlayerSearchTime)
                {
                    nextPlayerSearchTime = Time.time + playerSearchInterval;
                    FindPlayer();
                }
                return;
            }

            if (playerTransform == null || dialogue == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            bool wasInRange = playerInRange;
            playerInRange = distanceToPlayer <= interactionDistance;

            if (playerInRange && !wasInRange && showDebugInfo)
            {
                Debug.Log($"[DialogueTrigger] Player entered interaction range (distance: {distanceToPlayer:F2}). Press E to interact.");
            }

            if (playerInRange && DialogueManager.Instance != null && DialogueManager.Instance.CanStartNewDialogue())
            {
                if (CheckInteractionInput())
                {
                    if (showDebugInfo)
                    {
                        Debug.Log($"[DialogueTrigger] Interaction key pressed!");
                    }
                    TriggerDialogue();
                }
            }
        }

        private bool CheckInteractionInput()
        {
            if (inputActions != null && inputActions.Player.Interact.WasPressedThisFrame())
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueTrigger] Input detected via PlayerInputActions.Player.Interact");
                }
                return true;
            }

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueTrigger] Input detected via Keyboard.current.eKey (fallback)");
                }
                return true;
            }

            return false;
        }

        public void TriggerDialogue()
        {
            if (dialogue == null)
            {
                Debug.LogWarning($"[DialogueTrigger] No dialogue assigned to {gameObject.name}");
                return;
            }

            if (DialogueManager.Instance == null)
            {
                Debug.LogError($"[DialogueTrigger] DialogueManager not found in scene!");
                return;
            }

            if (!DialogueManager.Instance.CanStartNewDialogue())
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueTrigger] Cannot start dialogue - still in cooldown period or dialogue already active");
                }
                return;
            }

            Debug.Log($"[DialogueTrigger] Triggering dialogue: {dialogue.name}");
            Debug.Log($"[DialogueTrigger] Dialogue has {dialogue.nodes.Count} nodes");
            Debug.Log($"[DialogueTrigger] Start node ID: {dialogue.startNodeId}");

            DialogueManager.Instance.StartDialogue(dialogue, SpeakerNameOverride);
        }

        public void SetSpeakerNameOverride(string name)
        {
            speakerNameOverride = name;
            autoUseSelfName = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = playerInRange ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionDistance);

            if (playerInRange && playerTransform != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(transform.position, playerTransform.position);
            }

            if (playerTransform != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawLine(transform.position, playerTransform.position);
            }
        }

        private void OnDestroy()
        {
            inputActions?.Dispose();
        }
    }
}
