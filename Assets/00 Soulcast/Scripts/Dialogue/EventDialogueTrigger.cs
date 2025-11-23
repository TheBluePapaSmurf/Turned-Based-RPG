using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using Soulcast;

namespace Soulcast.DialogueSystem
{
    public class EventDialogueTrigger : MonoBehaviour
    {
        [Header("Event Settings")]
        [SerializeField, ReadOnly] private string eventId;
        [SerializeField] private bool triggerOnlyOnce = true;

        [Header("Dialogue Settings")]
        [SerializeField] private Dialogue dialogue;
        private DialogueTrigger interactiveTrigger;
        [SerializeField] private string speakerNameOverride = "";

        [Header("Trigger Settings")]
        [SerializeField] private TriggerType triggerType = TriggerType.ZoneEntry;
        [SerializeField] private float triggerDistance = 5f;
        [SerializeField] private string playerTag = "Player";

        [Header("Visual & Audio Feedback")]
        [SerializeField] private GameObject popupMarkerPrefab;
        [SerializeField] private AudioClip popupSound;
        [SerializeField] private Transform markerSpawnPoint;
        [SerializeField] public float markerHeightOffset = 2f;

        [Header("NPC Movement")]
        [SerializeField] private bool moveTowardsPlayer = true;
        [SerializeField] private float stopDistanceFromPlayer = 2f;
        [SerializeField] private float movementSpeed = 3f;

        [Header("Debug")]
        [SerializeField] private bool showDebugInfo = true;

        private Vector3 originalPosition;
        private Quaternion originalRotation;
        private bool hasTriggered = false;
        private Transform playerTransform;
        private NavMeshAgent navAgent;
        private AudioSource audioSource;
        private GameObject spawnedMarker;
        private bool isDialoguePlaying = false;
        private MonoBehaviour playerMovementController;
        private bool wasPlayerMovementEnabled = false;

        public enum TriggerType
        {
            ZoneEntry,
            PlayerProximity,
            ManualTrigger
        }

        private void Awake()
        {
            originalPosition = transform.position;
            originalRotation = transform.rotation;

            audioSource = GetComponent<AudioSource>();
            if (audioSource == null && popupSound != null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 1f;
            }

            navAgent = GetComponent<NavMeshAgent>();
            if (navAgent == null)
            {
                Debug.LogError($"[EventDialogueTrigger] NavMeshAgent component required on {gameObject.name}");
            }
            else
            {
                navAgent.enabled = false;
            }

            if (markerSpawnPoint == null)
            {
                markerSpawnPoint = transform;
            }

            interactiveTrigger = GetComponent<DialogueTrigger>();
            if (interactiveTrigger != null)
            {
                interactiveTrigger.enabled = false;
                if (showDebugInfo)
                {
                    Debug.Log($"[EventDialogueTrigger] Disabled DialogueTrigger until event completes");
                }
            }
        }

        private void Start()
        {
            if (string.IsNullOrEmpty(eventId))
            {
                GenerateEventId();
            }

            if (triggerOnlyOnce && DialogueHistoryTracker.Instance != null)
            {
                hasTriggered = DialogueHistoryTracker.Instance.HasEventBeenTriggered(eventId);
                if (hasTriggered)
                {
                    if (showDebugInfo)
                    {
                        Debug.Log($"[EventDialogueTrigger] Event '{eventId}' already triggered. Component disabled.");
                    }
                    enabled = false;
                    EnableInteractiveTrigger();
                }
            }
        }

        private void OnValidate()
        {
            GenerateEventId();
        }

        private void GenerateEventId()
        {
            if (dialogue != null)
            {
                string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                eventId = $"{sceneName}_{gameObject.name}_{dialogue.dialogueId}_event";
            }
            else
            {
                string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                eventId = $"{sceneName}_{gameObject.name}_event";
            }

            eventId = eventId.Replace(" ", "_").Replace("(", "").Replace(")", "");
        }

        private void Update()
        {
            if (hasTriggered && triggerOnlyOnce)
            {
                return;
            }

            if (triggerType == TriggerType.PlayerProximity && !isDialoguePlaying)
            {
                CheckProximityTrigger();
            }
        }

        private void CheckProximityTrigger()
        {
            if (playerTransform == null)
            {
                FindPlayer();
            }

            if (playerTransform != null)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
                if (distanceToPlayer <= triggerDistance)
                {
                    TriggerEvent();
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasTriggered && triggerOnlyOnce)
            {
                return;
            }

            if (triggerType != TriggerType.ZoneEntry)
            {
                return;
            }

            if (isDialoguePlaying)
            {
                return;
            }

            if (other.CompareTag(playerTag) || other.name.Contains("Player"))
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[EventDialogueTrigger] Player entered trigger zone: {other.name}");
                }

                playerTransform = other.transform;
                TriggerEvent();
            }
        }

        public void TriggerEvent()
        {
            if (hasTriggered && triggerOnlyOnce)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[EventDialogueTrigger] Event '{eventId}' already triggered.");
                }
                return;
            }

            if (dialogue == null)
            {
                Debug.LogError($"[EventDialogueTrigger] No dialogue assigned to {gameObject.name}");
                return;
            }

            if (DialogueManager.Instance == null)
            {
                Debug.LogError($"[EventDialogueTrigger] DialogueManager not found in scene");
                return;
            }

            if (showDebugInfo)
            {
                Debug.Log($"[EventDialogueTrigger] Triggering event: {eventId}");
            }

            hasTriggered = true;

            if (triggerOnlyOnce && DialogueHistoryTracker.Instance != null)
            {
                DialogueHistoryTracker.Instance.MarkEventTriggered(eventId);
            }

            DisablePlayerMovement();

            StartCoroutine(ExecuteEventSequence());
        }


        private IEnumerator ExecuteEventSequence()
        {
            SpawnPopupMarker();
            PlayPopupSound();

            if (spawnedMarker != null)
            {
                DialoguePopupMarker popupMarker = spawnedMarker.GetComponentInChildren<DialoguePopupMarker>();

                if (popupMarker != null)
                {
                    if (showDebugInfo)
                    {
                        Debug.Log($"[EventDialogueTrigger] Waiting for popup marker animation to complete...");
                    }

                    while (spawnedMarker != null)
                    {
                        yield return null;
                    }

                    if (showDebugInfo)
                    {
                        Debug.Log($"[EventDialogueTrigger] Popup marker destroyed. Starting NPC movement.");
                    }
                }
                else
                {
                    if (showDebugInfo)
                    {
                        Debug.LogWarning($"[EventDialogueTrigger] No DialoguePopupMarker component found. Proceeding immediately.");
                    }
                }
            }

            if (moveTowardsPlayer)
            {
                yield return StartCoroutine(MoveToPlayerAndStartDialogue());
            }
            else
            {
                StartDialogue();
            }
        }

        private void FindPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag(playerTag);

            if (player == null)
            {
                player = GameObject.Find("Player");
            }

            if (player == null)
            {
                player = GameObject.Find("PlayerCharacter Variant");
            }

            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void SpawnPopupMarker()
        {
            if (popupMarkerPrefab != null)
            {
                spawnedMarker = Instantiate(popupMarkerPrefab);
                spawnedMarker.transform.SetParent(markerSpawnPoint);

                spawnedMarker.transform.localPosition = new Vector3(0f, markerHeightOffset, 0f);
                spawnedMarker.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);

                if (showDebugInfo)
                {
                    Debug.Log($"[EventDialogueTrigger] Spawned popup marker at local position {spawnedMarker.transform.localPosition}");
                }
            }
        }

        private void PlayPopupSound()
        {
            if (audioSource != null && popupSound != null)
            {
                audioSource.PlayOneShot(popupSound);

                if (showDebugInfo)
                {
                    Debug.Log($"[EventDialogueTrigger] Playing popup sound");
                }
            }
        }

        private IEnumerator MoveToPlayerAndStartDialogue()
        {
            if (playerTransform == null)
            {
                FindPlayer();
            }

            if (playerTransform == null)
            {
                Debug.LogError($"[EventDialogueTrigger] Cannot find player to move towards");
                StartDialogue();
                yield break;
            }

            if (navAgent == null)
            {
                Debug.LogError($"[EventDialogueTrigger] NavMeshAgent is null on {gameObject.name}");
                StartDialogue();
                yield break;
            }

            navAgent.enabled = true;
            navAgent.speed = movementSpeed;
            navAgent.stoppingDistance = stopDistanceFromPlayer;

            if (showDebugInfo)
            {
                Debug.Log($"[EventDialogueTrigger] NavMeshAgent enabled. Setting destination to player at {playerTransform.position}");
            }

            navAgent.SetDestination(playerTransform.position);

            yield return new WaitForSeconds(0.1f);

            if (navAgent.pathPending)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[EventDialogueTrigger] Waiting for NavMesh path to be calculated...");
                }

                while (navAgent.pathPending)
                {
                    yield return null;
                }
            }

            if (navAgent.pathStatus == NavMeshPathStatus.PathInvalid)
            {
                Debug.LogError($"[EventDialogueTrigger] NavMesh path is invalid. Cannot reach player.");
                StartDialogue();
                yield break;
            }

            if (showDebugInfo)
            {
                Debug.Log($"[EventDialogueTrigger] Path calculated. Distance to player: {navAgent.remainingDistance:F2}");
            }

            while (navAgent.enabled && navAgent.remainingDistance > navAgent.stoppingDistance)
            {
                if (showDebugInfo && Time.frameCount % 30 == 0)
                {
                    Debug.Log($"[EventDialogueTrigger] Moving to player... Distance: {navAgent.remainingDistance:F2}");
                }
                yield return null;
            }

            if (showDebugInfo)
            {
                Debug.Log($"[EventDialogueTrigger] Reached player. Starting dialogue.");
            }

            navAgent.ResetPath();

            StartDialogue();
        }

        private void StartDialogue()
        {
            isDialoguePlaying = true;

            DialogueManager.OnDialogueEnded += OnDialogueEnded;

            DialogueManager.Instance.StartDialogue(dialogue, speakerNameOverride);
        }

        private void OnDialogueEnded(Dialogue endedDialogue)
        {
            DialogueManager.OnDialogueEnded -= OnDialogueEnded;

            if (showDebugInfo)
            {
                Debug.Log($"[EventDialogueTrigger] Dialogue ended. Returning to original position.");
            }

            if (moveTowardsPlayer)
            {
                StartCoroutine(ReturnToOriginalPosition());
            }
            else
            {
                isDialoguePlaying = false;
                RestorePlayerMovement();
                EnableInteractiveTrigger();
            }
        }

        private IEnumerator ReturnToOriginalPosition()
        {
            if (navAgent != null && navAgent.enabled)
            {
                navAgent.stoppingDistance = 1.0f;
                navAgent.SetDestination(originalPosition);

                yield return new WaitForSeconds(0.1f);

                while (navAgent.pathPending)
                {
                    yield return null;
                }

                float timeout = 10f;
                float elapsedTime = 0f;

                while (navAgent.enabled && navAgent.remainingDistance > navAgent.stoppingDistance)
                {
                    elapsedTime += Time.deltaTime;

                    if (elapsedTime >= timeout)
                    {
                        if (showDebugInfo)
                        {
                            Debug.LogWarning($"[EventDialogueTrigger] Return timeout reached. Forcing position reset.");
                        }
                        break;
                    }

                    if (showDebugInfo && Time.frameCount % 30 == 0)
                    {
                        Debug.Log($"[EventDialogueTrigger] Returning... Distance: {navAgent.remainingDistance:F2}, Stopping Distance: {navAgent.stoppingDistance:F2}");
                    }
                    yield return null;
                }

                navAgent.ResetPath();
                navAgent.stoppingDistance = 0f;
                navAgent.enabled = false;
            }

            transform.position = originalPosition;
            transform.rotation = originalRotation;

            isDialoguePlaying = false;

            RestorePlayerMovement();

            if (showDebugInfo)
            {
                Debug.Log($"[EventDialogueTrigger] Returned to original position and rotation. Player movement restored.");
            }

            if (triggerOnlyOnce)
            {
                enabled = false;
            }

            EnableInteractiveTrigger();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, triggerDistance);

            if (markerSpawnPoint != null)
            {
                Gizmos.color = Color.yellow;
                Vector3 markerPos = markerSpawnPoint.position + Vector3.up * markerHeightOffset;
                Gizmos.DrawWireSphere(markerPos, 0.3f);
                Gizmos.DrawLine(transform.position, markerPos);
            }
        }

        private void EnableInteractiveTrigger()
        {
            if (interactiveTrigger != null)
            {
                interactiveTrigger.enabled = true;
                if (showDebugInfo)
                {
                    Debug.Log($"[EventDialogueTrigger] Enabled DialogueTrigger for normal interactions");
                }
            }
        }

        private void DisablePlayerMovement()
        {
            if (playerTransform == null)
            {
                FindPlayer();
            }

            if (playerTransform == null)
            {
                if (showDebugInfo)
                {
                    Debug.LogWarning("[EventDialogueTrigger] Cannot disable player movement: player not found");
                }
                return;
            }

            GameObject player = playerTransform.gameObject;

            MonoBehaviour[] allComponents = player.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour component in allComponents)
            {
                if (component != null && component.GetType().Name == "PlayerMovementController")
                {
                    playerMovementController = component;
                    wasPlayerMovementEnabled = playerMovementController.enabled;

                    System.Reflection.MethodInfo stopMovementMethod = playerMovementController.GetType().GetMethod("StopMovement");
                    if (stopMovementMethod != null)
                    {
                        stopMovementMethod.Invoke(playerMovementController, null);
                        if (showDebugInfo)
                        {
                            Debug.Log($"[EventDialogueTrigger] Stopped player movement");
                        }
                    }

                    playerMovementController.enabled = false;
                    if (showDebugInfo)
                    {
                        Debug.Log($"[EventDialogueTrigger] Disabled PlayerMovementController");
                    }
                    return;
                }
            }

            if (showDebugInfo)
            {
                Debug.LogWarning($"[EventDialogueTrigger] PlayerMovementController not found on {player.name}");
            }
        }

        private void RestorePlayerMovement()
        {
            if (playerMovementController == null && playerTransform != null)
            {
                GameObject player = playerTransform.gameObject;
                MonoBehaviour[] allComponents = player.GetComponents<MonoBehaviour>();
                foreach (MonoBehaviour component in allComponents)
                {
                    if (component != null && component.GetType().Name == "PlayerMovementController")
                    {
                        playerMovementController = component;
                        break;
                    }
                }
            }

            if (playerMovementController != null)
            {
                playerMovementController.enabled = true;
                if (showDebugInfo)
                {
                    Debug.Log($"[EventDialogueTrigger] Re-enabled PlayerMovementController");
                }
            }
            else
            {
                if (showDebugInfo)
                {
                    Debug.LogWarning("[EventDialogueTrigger] Could not restore player movement - PlayerMovementController not found");
                }
            }

            playerMovementController = null;
            wasPlayerMovementEnabled = false;
        }



        private void OnDestroy()
        {
            DialogueManager.OnDialogueEnded -= OnDialogueEnded;
        }
    }
}
