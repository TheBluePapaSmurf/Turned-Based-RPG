using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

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
        [SerializeField] private bool enableKeyboardNavigation = true;
        [SerializeField] private float navigationInputDelay = 0.15f;

        [Header("Visual Feedback")]
        [SerializeField] private Color selectedChoiceColor = new Color(1f, 0.9f, 0.6f, 1f);
        [SerializeField] private Color unselectedChoiceColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        [SerializeField] private float selectedChoiceScale = 1.1f;
        [SerializeField] private GameObject selectionIndicator;

        [Header("Debug")]
        [SerializeField] private bool showDebugInfo = true;

        private List<GameObject> currentChoiceButtons = new List<GameObject>();
        private int selectedChoiceIndex = 0;
        private float lastNavigationInputTime;
        private bool choicesAreActive = false;
        private PlayerInputActions inputActions;

        private void Awake()
        {
            inputActions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            inputActions?.Enable();

            DialogueManager.OnDialogueStarted += OnDialogueStarted;
            DialogueManager.OnDialogueEnded += OnDialogueEnded;
            DialogueManager.OnNodeChanged += OnNodeChanged;
            DialogueManager.OnChoicesAvailable += OnChoicesAvailable;

            if (showDebugInfo)
            {
                Debug.Log($"[DialogueUI] Subscribed to DialogueManager events");
            }
        }

        private void OnDisable()
        {
            inputActions?.Disable();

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

            if (selectionIndicator != null)
            {
                selectionIndicator.SetActive(false);
            }

            if (showDebugInfo)
            {
                Debug.Log($"[DialogueUI] Initialized");
                Debug.Log($"[DialogueUI] DialoguePanel: {(dialoguePanel != null ? dialoguePanel.name : "NULL")}");
                Debug.Log($"[DialogueUI] TypewriterEffect: {(typewriterEffect != null ? typewriterEffect.name : "NULL")}");
                Debug.Log($"[DialogueUI] ChoicesContainer: {(choicesContainer != null ? choicesContainer.name : "NULL")}");
                Debug.Log($"[DialogueUI] ChoiceButtonPrefab: {(choiceButtonPrefab != null ? choiceButtonPrefab.name : "NULL")}");
            }
        }

        private void Update()
        {
            if (enableKeyboardNavigation && choicesAreActive && currentChoiceButtons.Count > 0)
            {
                HandleKeyboardNavigation();
            }
        }

        private void HandleKeyboardNavigation()
        {
            if (Time.time < lastNavigationInputTime + navigationInputDelay)
            {
                return;
            }

            if (inputActions == null)
            {
                return;
            }

            Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();
            bool confirm = inputActions.Player.Interact.triggered;

            if (Keyboard.current != null)
            {
                confirm = confirm || Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame;
            }

            if (moveInput.y > 0.5f)
            {
                NavigateChoices(-1);
                lastNavigationInputTime = Time.time;
            }
            else if (moveInput.y < -0.5f)
            {
                NavigateChoices(1);
                lastNavigationInputTime = Time.time;
            }
            else if (confirm)
            {
                ConfirmSelectedChoice();
            }
        }

        private void NavigateChoices(int direction)
        {
            if (currentChoiceButtons.Count == 0)
            {
                return;
            }

            selectedChoiceIndex = (selectedChoiceIndex + direction + currentChoiceButtons.Count) % currentChoiceButtons.Count;

            if (showDebugInfo)
            {
                Debug.Log($"[DialogueUI] Navigated to choice index: {selectedChoiceIndex}");
            }

            UpdateChoiceVisuals();
        }

        private void ConfirmSelectedChoice()
        {
            if (selectedChoiceIndex >= 0 && selectedChoiceIndex < currentChoiceButtons.Count)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueUI] Confirmed choice: {selectedChoiceIndex}");
                }

                OnChoiceSelected(selectedChoiceIndex);
            }
        }

        private void UpdateChoiceVisuals()
        {
            for (int i = 0; i < currentChoiceButtons.Count; i++)
            {
                GameObject choiceButton = currentChoiceButtons[i];
                bool isSelected = (i == selectedChoiceIndex);

                TextMeshProUGUI buttonText = choiceButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.color = isSelected ? selectedChoiceColor : unselectedChoiceColor;
                }

                RectTransform rectTransform = choiceButton.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.localScale = isSelected ? Vector3.one * selectedChoiceScale : Vector3.one;
                }

                Image buttonImage = choiceButton.GetComponent<Image>();
                if (buttonImage != null)
                {
                    Color imageColor = buttonImage.color;
                    imageColor.a = isSelected ? 1f : 0.7f;
                    buttonImage.color = imageColor;
                }
            }

            if (selectionIndicator != null && currentChoiceButtons.Count > 0)
            {
                selectionIndicator.SetActive(true);
                RectTransform indicatorRect = selectionIndicator.GetComponent<RectTransform>();
                RectTransform selectedButtonRect = currentChoiceButtons[selectedChoiceIndex].GetComponent<RectTransform>();

                if (indicatorRect != null && selectedButtonRect != null)
                {
                    indicatorRect.SetParent(selectedButtonRect.parent);
                    indicatorRect.anchoredPosition = selectedButtonRect.anchoredPosition;
                }
            }
        }

        private void OnDialogueStarted(Dialogue dialogue)
        {
            if (showDebugInfo)
            {
                Debug.Log($"[DialogueUI] Dialogue started: {dialogue.name}");
            }

            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(true);
            }
            ClearChoices();
        }

        private void OnDialogueEnded(Dialogue dialogue)
        {
            if (showDebugInfo)
            {
                Debug.Log($"[DialogueUI] Dialogue ended: {dialogue.name}");
            }

            if (hideUIWhenInactive && dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
            ClearChoices();
        }

        private void OnNodeChanged(DialogueNode node)
        {
            if (node == null)
            {
                Debug.LogWarning($"[DialogueUI] OnNodeChanged called with null node");
                return;
            }

            if (showDebugInfo)
            {
                Debug.Log($"[DialogueUI] Node changed to ID: {node.nodeId}");
                Debug.Log($"[DialogueUI] Speaker: {node.speakerName}");
                Debug.Log($"[DialogueUI] Text: \"{node.dialogueText}\"");
            }

            if (npcNameText != null)
            {
                string speakerName = DialogueManager.Instance.GetCurrentSpeakerName();
                npcNameText.text = speakerName;

                if (showDebugInfo && !string.IsNullOrEmpty(speakerName) && speakerName != node.speakerName)
                {
                    Debug.Log($"[DialogueUI] Using overridden speaker name: '{speakerName}' (original: '{node.speakerName}')");
                }
            }

            if (typewriterEffect != null)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueUI] Using TypewriterEffect to display text");
                }
                typewriterEffect.TypeText(node.dialogueText);
            }
            else if (dialogueText != null)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueUI] Displaying text directly (no typewriter)");
                }
                dialogueText.text = node.dialogueText;
            }
            else
            {
                Debug.LogError($"[DialogueUI] No way to display dialogue text! Both typewriterEffect and dialogueText are null!");
            }

            ClearChoices();
        }


        private void OnChoicesAvailable(List<DialogueChoice> choices)
        {
            if (showDebugInfo)
            {
                Debug.Log($"[DialogueUI] Choices available: {choices.Count}");
                for (int i = 0; i < choices.Count; i++)
                {
                    Debug.Log($"[DialogueUI]   Choice {i}: \"{choices[i].choiceText}\" -> Node {choices[i].targetNodeId}");
                }
            }

            ClearChoices();

            if (choices.Count == 0)
            {
                choicesAreActive = false;
                return;
            }

            if (choicesContainer == null || choiceButtonPrefab == null)
            {
                Debug.LogWarning($"[DialogueUI] Cannot create choices: Container or prefab is null");
                return;
            }

            for (int choiceIndex = 0; choiceIndex < choices.Count; choiceIndex++)
            {
                DialogueChoice choice = choices[choiceIndex];
                GameObject choiceButton = Instantiate(choiceButtonPrefab, choicesContainer);

                if (showDebugInfo)
                {
                    Debug.Log($"[DialogueUI] Created choice button: {choice.choiceText}");
                }

                TextMeshProUGUI buttonText = choiceButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = choice.choiceText;
                }
                else
                {
                    Debug.LogWarning($"[DialogueUI] Choice button has no TextMeshProUGUI component!");
                }

                Button button = choiceButton.GetComponent<Button>();
                if (button != null)
                {
                    int capturedIndex = choiceIndex;
                    button.onClick.AddListener(() => OnChoiceSelectedByMouse(capturedIndex));
                }
                else
                {
                    Debug.LogError($"[DialogueUI] Choice button has no Button component!");
                }

                currentChoiceButtons.Add(choiceButton);
            }

            selectedChoiceIndex = 0;
            choicesAreActive = true;
            UpdateChoiceVisuals();
        }

        private void OnChoiceSelectedByMouse(int choiceIndex)
        {
            selectedChoiceIndex = choiceIndex;
            OnChoiceSelected(choiceIndex);
        }

        private void OnChoiceSelected(int choiceIndex)
        {
            if (showDebugInfo)
            {
                Debug.Log($"[DialogueUI] Choice selected: {choiceIndex}");
            }

            choicesAreActive = false;
            DialogueManager.Instance.MakeChoice(choiceIndex);
        }

        private void ClearChoices()
        {
            if (showDebugInfo && currentChoiceButtons.Count > 0)
            {
                Debug.Log($"[DialogueUI] Clearing {currentChoiceButtons.Count} choice buttons");
            }

            foreach (GameObject choiceButton in currentChoiceButtons)
            {
                Destroy(choiceButton);
            }
            currentChoiceButtons.Clear();

            if (selectionIndicator != null)
            {
                selectionIndicator.SetActive(false);
            }

            choicesAreActive = false;
            selectedChoiceIndex = 0;
        }
    }
}
