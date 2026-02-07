using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Soulcast.DialogueSystem
{
    public class DialogueManager : MonoBehaviour
    {
        [Header("Auto-Continue Settings")]
        [SerializeField] private bool autoAdvanceSingleChoice = true;
        [SerializeField] private float autoAdvanceDelay = 0.5f;
        [SerializeField] private bool waitForTypewriterToFinish = true;

        [Header("End Node Settings")]
        [SerializeField] private float endNodeDisplayDelay = 2.0f;
        [SerializeField] private bool waitForTypewriterOnEndNode = true;
        [SerializeField] private bool allowSkipEndNode = true;
        [SerializeField] private float endNodeSkipInputDelay = 0.3f;

        [Header("Input Protection")]
        [SerializeField] private float inputCooldownAfterDialogueEnd = 0.3f;

        [Header("Player Control")]
        [SerializeField] private bool disablePlayerMovement = true;
        [SerializeField] private string playerTag = "Player";

        private string currentSpeakerOverride = "";
        private static DialogueManager instance;
        public static DialogueManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<DialogueManager>();
                    if (instance == null)
                    {
                        GameObject managerObject = new GameObject("DialogueManager");
                        instance = managerObject.AddComponent<DialogueManager>();
                    }
                }
                return instance;
            }
        }

        private Dialogue currentDialogue;
        private DialogueNode currentNode;
        private AudioSource voiceOverAudioSource;
        private Coroutine autoAdvanceCoroutine;
        private Coroutine endNodeCoroutine;
        private float lastDialogueEndTime = -999f;
        private bool isWaitingForEndNodeClose = false;
        private float endNodeStartTime;
        private MonoBehaviour playerMovementController;
        private bool wasPlayerMovementEnabled = false;

        public bool IsDialogueActive { get; private set; }

        public bool CanStartNewDialogue()
        {
            return !IsDialogueActive && Time.time >= lastDialogueEndTime + inputCooldownAfterDialogueEnd;
        }

        public static event Action<Dialogue> OnDialogueStarted;
        public static event Action<Dialogue> OnDialogueEnded;
        public static event Action<DialogueNode> OnNodeChanged;
        public static event Action<List<DialogueChoice>> OnChoicesAvailable;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            voiceOverAudioSource = gameObject.AddComponent<AudioSource>();
            voiceOverAudioSource.playOnAwake = false;
            voiceOverAudioSource.spatialBlend = 0f;
        }

        private void Update()
        {
            if (isWaitingForEndNodeClose && allowSkipEndNode)
            {
                if (Time.time >= endNodeStartTime + endNodeSkipInputDelay && CheckSkipInput())
                {
                    Debug.Log("[DialogueManager] Player skipped end node display");
                    if (endNodeCoroutine != null)
                    {
                        StopCoroutine(endNodeCoroutine);
                        endNodeCoroutine = null;
                    }
                    isWaitingForEndNodeClose = false;
                    EndDialogue();
                }
            }
        }

        private bool CheckSkipInput()
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.spaceKey.wasPressedThisFrame ||
                    Keyboard.current.enterKey.wasPressedThisFrame ||
                    Keyboard.current.eKey.wasPressedThisFrame)
                {
                    return true;
                }
            }

            if (Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                return true;
            }

            if (Gamepad.current != null &&
                Gamepad.current.aButton.wasPressedThisFrame)
            {
                return true;
            }

            return false;
        }

        private void FindAndDisablePlayerMovement()
        {
            if (!disablePlayerMovement)
            {
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag(playerTag);

            if (player == null)
            {
                player = GameObject.Find("Player");
            }

            if (player == null)
            {
                player = GameObject.Find("PlayerCharacter Variant");
            }

            if (player == null)
            {
                var playerInput = FindFirstObjectByType<PlayerInput>();
                if (playerInput != null)
                {
                    player = playerInput.gameObject;
                }
            }

            if (player != null)
            {
                playerMovementController = player.GetComponent(System.Type.GetType("Soulcast.Player.PlayerMovementController")) as MonoBehaviour;

                if (playerMovementController != null)
                {
                    wasPlayerMovementEnabled = playerMovementController.enabled;

                    System.Reflection.MethodInfo stopMovementMethod = playerMovementController.GetType().GetMethod("StopMovement");
                    if (stopMovementMethod != null)
                    {
                        stopMovementMethod.Invoke(playerMovementController, null);
                        Debug.Log($"[DialogueManager] Stopped player movement on {player.name}");
                    }

                    playerMovementController.enabled = false;
                    Debug.Log($"[DialogueManager] Disabled PlayerMovementController on {player.name}");
                }
                else
                {
                    Debug.LogWarning($"[DialogueManager] Could not find PlayerMovementController on {player.name}");
                }
            }
            else
            {
                Debug.LogWarning("[DialogueManager] Could not find Player object to disable movement");
            }
        }

        private void RestorePlayerMovement()
        {
            if (playerMovementController != null && wasPlayerMovementEnabled)
            {
                playerMovementController.enabled = true;
                Debug.Log($"[DialogueManager] Re-enabled PlayerMovementController");
            }

            playerMovementController = null;
            wasPlayerMovementEnabled = false;
        }

        public void StartDialogue(Dialogue dialogue, string speakerNameOverride = "")
        {
            if (dialogue == null)
            {
                Debug.LogError("Cannot start dialogue: Dialogue is null");
                return;
            }

            if (!CanStartNewDialogue())
            {
                Debug.Log($"Cannot start dialogue: Still in cooldown period ({Time.time - lastDialogueEndTime:F2}s since last end)");
                return;
            }

            currentDialogue = dialogue;
            currentSpeakerOverride = speakerNameOverride;
            IsDialogueActive = true;
            isWaitingForEndNodeClose = false;

            FindAndDisablePlayerMovement();

            DialogueNode startNode = dialogue.GetStartNode();
            if (startNode == null)
            {
                Debug.LogError($"Cannot start dialogue '{dialogue.dialogueId}': Start node not found");
                EndDialogue();
                return;
            }

            OnDialogueStarted?.Invoke(dialogue);
            MoveToNode(startNode);
        }

        public string GetCurrentSpeakerName()
        {
            if (!string.IsNullOrEmpty(currentSpeakerOverride))
            {
                return currentSpeakerOverride;
            }

            return currentNode != null ? currentNode.speakerName : "";
        }

        public void MakeChoice(int choiceIndex)
        {
            if (!IsDialogueActive || currentNode == null)
            {
                Debug.LogWarning("Cannot make choice: No active dialogue or current node");
                return;
            }

            if (autoAdvanceCoroutine != null)
            {
                StopCoroutine(autoAdvanceCoroutine);
                autoAdvanceCoroutine = null;
            }

            DialogueHistoryData historyData = DialogueHistoryTracker.Instance.GetHistoryData();
            List<DialogueChoice> availableChoices = currentNode.GetAvailableChoices(historyData);

            if (choiceIndex < 0 || choiceIndex >= availableChoices.Count)
            {
                Debug.LogError($"Invalid choice index: {choiceIndex}");
                return;
            }

            DialogueChoice selectedChoice = availableChoices[choiceIndex];

            DialogueHistoryTracker.Instance.RecordChoice(
                currentDialogue.dialogueId,
                currentNode.nodeId,
                choiceIndex,
                selectedChoice.choiceText
            );

            foreach (string actionFlag in selectedChoice.customActionFlags)
            {
                DialogueHistoryTracker.Instance.SetCustomFlag(actionFlag, "true");
            }

            if (selectedChoice.endsDialogue)
            {
                Debug.Log($"[DialogueManager] Choice '{selectedChoice.choiceText}' has endsDialogue = true. Ending dialogue.");
                EndDialogue();
                return;
            }
            
            if (selectedChoice.targetNodeId == -1)
            {
                Debug.LogWarning($"[DialogueManager] Choice '{selectedChoice.choiceText}' has targetNodeId = -1! Choice is not linked to any node. Ending dialogue. Make sure to link this choice to a target node in the Dialogue Editor graph view!");
                EndDialogue();
                return;
            }

            DialogueNode nextNode = currentDialogue.GetNodeById(selectedChoice.targetNodeId);
            if (nextNode == null)
            {
                Debug.LogError($"Target node {selectedChoice.targetNodeId} not found");
                EndDialogue();
                return;
            }

            MoveToNode(nextNode);
        }

        private void MoveToNode(DialogueNode node)
        {
            if (node == null)
            {
                EndDialogue();
                return;
            }

            DialogueHistoryData historyData = DialogueHistoryTracker.Instance.GetHistoryData();

            if (!node.AreConditionsMet(historyData))
            {
                Debug.LogWarning($"Node {node.nodeId} conditions not met, ending dialogue");
                EndDialogue();
                return;
            }

            currentNode = node;
            OnNodeChanged?.Invoke(node);

            if (node.voiceOverClip != null)
            {
                PlayVoiceOver(node.voiceOverClip);
            }

            if (node.isEndNode)
            {
                OnChoicesAvailable?.Invoke(new List<DialogueChoice>());

                endNodeStartTime = Time.time;

                if (endNodeCoroutine != null)
                {
                    StopCoroutine(endNodeCoroutine);
                }
                endNodeCoroutine = StartCoroutine(EndNodeDelayCoroutine());
                return;
            }

            List<DialogueChoice> availableChoices = node.GetAvailableChoices(historyData);

            if (availableChoices.Count == 0)
            {
                if (node.nextNodeId != -1)
                {
                    DialogueNode nextNode = currentDialogue.GetNodeById(node.nextNodeId);
                    if (nextNode != null)
                    {
                        if (autoAdvanceCoroutine != null)
                        {
                            StopCoroutine(autoAdvanceCoroutine);
                        }
                        autoAdvanceCoroutine = StartCoroutine(AutoAdvanceToNextNode(nextNode));
                        OnChoicesAvailable?.Invoke(new List<DialogueChoice>());
                        return;
                    }
                    else
                    {
                        Debug.LogError($"Node {node.nodeId} has nextNodeId {node.nextNodeId} but target node not found");
                    }
                }
                
                Debug.LogWarning($"Node {node.nodeId} has no choices and is not marked as end node. Auto-closing dialogue.");
                EndDialogue();
                return;
            }

            if (availableChoices.Count == 1 && autoAdvanceSingleChoice)
            {
                OnChoicesAvailable?.Invoke(new List<DialogueChoice>());

                if (autoAdvanceCoroutine != null)
                {
                    StopCoroutine(autoAdvanceCoroutine);
                }
                autoAdvanceCoroutine = StartCoroutine(AutoAdvanceCoroutine(availableChoices[0]));
            }
            else
            {
                OnChoicesAvailable?.Invoke(availableChoices);
            }
        }

        private IEnumerator EndNodeDelayCoroutine()
        {
            isWaitingForEndNodeClose = true;

            if (waitForTypewriterOnEndNode)
            {
                TypewriterEffect typewriter = FindFirstObjectByType<TypewriterEffect>();
                if (typewriter != null)
                {
                    while (typewriter.IsTyping)
                    {
                        yield return null;
                    }
                }
            }

            yield return new WaitForSeconds(endNodeDisplayDelay);

            isWaitingForEndNodeClose = false;
            EndDialogue();
            endNodeCoroutine = null;
        }
        
        private IEnumerator AutoAdvanceToNextNode(DialogueNode nextNode)
        {
            if (waitForTypewriterToFinish)
            {
                TypewriterEffect typewriter = FindFirstObjectByType<TypewriterEffect>();
                if (typewriter != null)
                {
                    while (typewriter.IsTyping)
                    {
                        yield return null;
                    }
                }
            }

            yield return new WaitForSeconds(autoAdvanceDelay);

            if (IsDialogueActive && nextNode != null)
            {
                MoveToNode(nextNode);
            }
            
            autoAdvanceCoroutine = null;
        }

        private IEnumerator AutoAdvanceCoroutine(DialogueChoice singleChoice)
        {
            if (waitForTypewriterToFinish)
            {
                TypewriterEffect typewriter = FindFirstObjectByType<TypewriterEffect>();
                if (typewriter != null)
                {
                    while (typewriter.IsTyping)
                    {
                        yield return null;
                    }
                }
            }

            yield return new WaitForSeconds(autoAdvanceDelay);

            if (IsDialogueActive && currentNode != null)
            {
                if (singleChoice.endsDialogue || singleChoice.targetNodeId == -1)
                {
                    EndDialogue();
                    yield break;
                }

                DialogueNode nextNode = currentDialogue.GetNodeById(singleChoice.targetNodeId);
                if (nextNode == null)
                {
                    Debug.LogError($"Target node {singleChoice.targetNodeId} not found");
                    EndDialogue();
                    yield break;
                }

                DialogueHistoryTracker.Instance.RecordChoice(
                    currentDialogue.dialogueId,
                    currentNode.nodeId,
                    0,
                    singleChoice.choiceText
                );

                foreach (string actionFlag in singleChoice.customActionFlags)
                {
                    DialogueHistoryTracker.Instance.SetCustomFlag(actionFlag, "true");
                }

                MoveToNode(nextNode);
            }

            autoAdvanceCoroutine = null;
        }

        public void EndDialogue()
        {
            if (autoAdvanceCoroutine != null)
            {
                StopCoroutine(autoAdvanceCoroutine);
                autoAdvanceCoroutine = null;
            }

            if (endNodeCoroutine != null)
            {
                StopCoroutine(endNodeCoroutine);
                endNodeCoroutine = null;
            }

            if (currentDialogue != null)
            {
                DialogueHistoryTracker.Instance.MarkDialogueCompleted(currentDialogue.dialogueId);
                OnDialogueEnded?.Invoke(currentDialogue);
            }

            StopVoiceOver();
            RestorePlayerMovement();

            currentDialogue = null;
            currentNode = null;
            currentSpeakerOverride = "";
            IsDialogueActive = false;
            isWaitingForEndNodeClose = false;
            lastDialogueEndTime = Time.time;
        }

        private void PlayVoiceOver(AudioClip clip)
        {
            if (voiceOverAudioSource != null && clip != null)
            {
                voiceOverAudioSource.Stop();
                voiceOverAudioSource.clip = clip;
                voiceOverAudioSource.Play();
            }
        }

        private void StopVoiceOver()
        {
            if (voiceOverAudioSource != null && voiceOverAudioSource.isPlaying)
            {
                voiceOverAudioSource.Stop();
            }
        }

        public DialogueNode GetCurrentNode()
        {
            return currentNode;
        }

        public Dialogue GetCurrentDialogue()
        {
            return currentDialogue;
        }
    }
}
