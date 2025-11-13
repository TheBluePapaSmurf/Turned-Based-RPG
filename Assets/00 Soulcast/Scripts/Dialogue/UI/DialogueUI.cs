using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.DialogueSystem
{
    public class DialogueUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TextMeshProUGUI npcNameText;
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private TypewriterEffect typewriterEffect;
        [SerializeField] private Transform choicesContainer;
        [SerializeField] private GameObject choiceButtonPrefab;

        [Header("Settings")]
        [SerializeField] private bool hideUIWhenInactive = true;

        private List<GameObject> currentChoiceButtons = new List<GameObject>();

        private void OnEnable()
        {
            DialogueManager.OnDialogueStarted += OnDialogueStarted;
            DialogueManager.OnDialogueEnded += OnDialogueEnded;
            DialogueManager.OnNodeChanged += OnNodeChanged;
            DialogueManager.OnChoicesAvailable += OnChoicesAvailable;
        }

        private void OnDisable()
        {
            DialogueManager.OnDialogueStarted -= OnDialogueStarted;
            DialogueManager.OnDialogueEnded -= OnDialogueEnded;
            DialogueManager.OnNodeChanged -= OnNodeChanged;
            DialogueManager.OnChoicesAvailable -= OnChoicesAvailable;
        }

        private void Start()
        {
            if (hideUIWhenInactive && dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
        }

        private void OnDialogueStarted(Dialogue dialogue)
        {
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(true);
            }
            ClearChoices();
        }

        private void OnDialogueEnded(Dialogue dialogue)
        {
            if (hideUIWhenInactive && dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
            ClearChoices();
        }

        private void OnNodeChanged(DialogueNode node)
        {
            if (node == null) return;

            if (npcNameText != null)
            {
                npcNameText.text = node.speakerName;
            }

            if (typewriterEffect != null)
            {
                typewriterEffect.TypeText(node.dialogueText);
            }
            else if (dialogueText != null)
            {
                dialogueText.text = node.dialogueText;
            }

            ClearChoices();
        }

        private void OnChoicesAvailable(List<DialogueChoice> choices)
        {
            ClearChoices();

            if (choicesContainer == null || choiceButtonPrefab == null)
            {
                Debug.LogWarning("Choices container or button prefab not assigned");
                return;
            }

            for (int choiceIndex = 0; choiceIndex < choices.Count; choiceIndex++)
            {
                DialogueChoice choice = choices[choiceIndex];
                GameObject choiceButton = Instantiate(choiceButtonPrefab, choicesContainer);

                TextMeshProUGUI buttonText = choiceButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = choice.choiceText;
                }

                Button button = choiceButton.GetComponent<Button>();
                if (button != null)
                {
                    int capturedIndex = choiceIndex;
                    button.onClick.AddListener(() => OnChoiceSelected(capturedIndex));
                }

                currentChoiceButtons.Add(choiceButton);
            }
        }

        private void OnChoiceSelected(int choiceIndex)
        {
            DialogueManager.Instance.MakeChoice(choiceIndex);
        }

        private void ClearChoices()
        {
            foreach (GameObject choiceButton in currentChoiceButtons)
            {
                Destroy(choiceButton);
            }
            currentChoiceButtons.Clear();
        }
    }
}
