using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.DialogueSystem
{
    public class DialogueManager : MonoBehaviour
    {
        [Header("Auto-Continue Settings")]
        [SerializeField] private bool autoAdvanceSingleChoice = true;
        [SerializeField] private float autoAdvanceDelay = 0.5f;
        [SerializeField] private bool waitForTypewriterToFinish = true;

        [Header("Input Protection")]
        [SerializeField] private float inputCooldownAfterDialogueEnd = 0.3f;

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
        private float lastDialogueEndTime = -999f;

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

        public void StartDialogue(Dialogue dialogue)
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
            IsDialogueActive = true;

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

            if (selectedChoice.endsDialogue || selectedChoice.targetNodeId == -1)
            {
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
                EndDialogue();
                return;
            }

            List<DialogueChoice> availableChoices = node.GetAvailableChoices(historyData);

            if (availableChoices.Count == 0)
            {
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

            if (currentDialogue != null)
            {
                DialogueHistoryTracker.Instance.MarkDialogueCompleted(currentDialogue.dialogueId);
                OnDialogueEnded?.Invoke(currentDialogue);
            }

            StopVoiceOver();

            currentDialogue = null;
            currentNode = null;
            IsDialogueActive = false;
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
