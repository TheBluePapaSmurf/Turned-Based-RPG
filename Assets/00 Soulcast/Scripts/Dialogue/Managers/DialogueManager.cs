using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.DialogueSystem
{
    public class DialogueManager : MonoBehaviour
    {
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

        public bool IsDialogueActive { get; private set; }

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

            if (node.isEndNode || node.choices.Count == 0)
            {
                EndDialogue();
                return;
            }

            List<DialogueChoice> availableChoices = node.GetAvailableChoices(historyData);
            OnChoicesAvailable?.Invoke(availableChoices);
        }

        public void EndDialogue()
        {
            if (currentDialogue != null)
            {
                DialogueHistoryTracker.Instance.MarkDialogueCompleted(currentDialogue.dialogueId);
                OnDialogueEnded?.Invoke(currentDialogue);
            }

            StopVoiceOver();

            currentDialogue = null;
            currentNode = null;
            IsDialogueActive = false;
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
