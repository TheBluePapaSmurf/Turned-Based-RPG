using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Singleton manager that orchestrates guided tutorial playback.
    /// Holds a configurable list of GuidedTutorialData assets and drives the popup UI
    /// through each tutorial's steps in sequence.
    /// </summary>
    public class GuidedTutorialManager : MonoBehaviour
    {
        public static GuidedTutorialManager Instance { get; private set; }

        [Header("Tutorial Library")]
        [Tooltip("All available guided tutorials. Assign ScriptableObject assets here.")]
        [SerializeField] private List<GuidedTutorialData> tutorials = new List<GuidedTutorialData>();

        [Header("Popup Reference")]
        [Tooltip("Reference to the reusable popup prefab instance in the scene UI.")]
        [SerializeField] private GuidedTutorialPopupController popupController;

        /// <summary>Fires when any tutorial finishes, passing its tutorialId.</summary>
        public static event Action<string> OnTutorialCompleted;

        private GuidedTutorialData activeTutorial;
        private int currentStepIndex;
        private bool isTutorialActive;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            GuidedTutorialSaveService.LoadFromDisk();
        }

        private void OnEnable()
        {
            if (popupController != null)
            {
                popupController.onContinuePressed += HandleContinuePressed;
            }
        }

        private void OnDisable()
        {
            if (popupController != null)
            {
                popupController.onContinuePressed -= HandleContinuePressed;
            }
        }

        // ── Public API ──────────────────────────────────────────────────

        /// <summary>
        /// Starts a tutorial by its unique ID. Does nothing if the tutorial was already completed
        /// or if another tutorial is currently active.
        /// </summary>
        public bool TryStartTutorial(string tutorialId)
        {
            if (isTutorialActive)
            {
                Debug.LogWarning($"[GuidedTutorialManager] Cannot start '{tutorialId}' — another tutorial is active.");
                return false;
            }

            if (GuidedTutorialSaveService.IsCompleted(tutorialId))
            {
                Debug.Log($"[GuidedTutorialManager] Tutorial '{tutorialId}' already completed. Skipping.");
                return false;
            }

            var tutorialData = FindTutorialById(tutorialId);
            if (tutorialData == null)
            {
                Debug.LogError($"[GuidedTutorialManager] Tutorial with id '{tutorialId}' not found in library.");
                return false;
            }

            if (tutorialData.steps == null || tutorialData.steps.Count == 0)
            {
                Debug.LogWarning($"[GuidedTutorialManager] Tutorial '{tutorialId}' has no steps.");
                return false;
            }

            if (popupController == null)
            {
                Debug.LogError("[GuidedTutorialManager] Popup controller reference is not assigned.");
                return false;
            }

            activeTutorial = tutorialData;
            currentStepIndex = 0;
            isTutorialActive = true;

            Debug.Log($"[GuidedTutorialManager] Starting tutorial: '{tutorialId}' ({tutorialData.steps.Count} steps)");
            ShowCurrentStep();
            return true;
        }

        /// <summary>Returns true if a tutorial is currently being shown.</summary>
        public bool IsTutorialActive => isTutorialActive;

        /// <summary>Forces the active tutorial to end early without marking it as completed.</summary>
        public void CancelActiveTutorial()
        {
            if (!isTutorialActive)
                return;

            Debug.Log($"[GuidedTutorialManager] Tutorial '{activeTutorial.tutorialId}' cancelled.");
            CleanUpActiveTutorial(markCompleted: false);
        }

        /// <summary>Resets all tutorial completion data (new game support).</summary>
        public void ResetAllTutorials()
        {
            GuidedTutorialSaveService.ResetAll();
        }

        // ── Step navigation ─────────────────────────────────────────────

        /// <summary>Shows the current step in the popup UI.</summary>
        private void ShowCurrentStep()
        {
            var step = activeTutorial.steps[currentStepIndex];
            bool isLastStep = currentStepIndex >= activeTutorial.steps.Count - 1;

            popupController.ShowStep(step, isLastStep);
        }

        /// <summary>Advances to the next step or completes the tutorial.</summary>
        private void HandleContinuePressed()
        {
            if (!isTutorialActive)
                return;

            currentStepIndex++;

            if (currentStepIndex < activeTutorial.steps.Count)
            {
                ShowCurrentStep();
            }
            else
            {
                CompleteTutorial();
            }
        }

        /// <summary>Marks the tutorial as completed, hides the popup, and fires events.</summary>
        private void CompleteTutorial()
        {
            string completedId = activeTutorial.tutorialId;
            Debug.Log($"[GuidedTutorialManager] Tutorial '{completedId}' completed.");

            CleanUpActiveTutorial(markCompleted: true);
            OnTutorialCompleted?.Invoke(completedId);
        }

        /// <summary>Cleans up state and optionally persists completion.</summary>
        private void CleanUpActiveTutorial(bool markCompleted)
        {
            if (markCompleted && activeTutorial != null)
            {
                GuidedTutorialSaveService.MarkCompleted(activeTutorial.tutorialId);
            }

            popupController.Hide();
            activeTutorial = null;
            currentStepIndex = 0;
            isTutorialActive = false;
        }

        // ── Helpers ─────────────────────────────────────────────────────

        /// <summary>Finds a tutorial data asset by its unique ID.</summary>
        private GuidedTutorialData FindTutorialById(string tutorialId)
        {
            for (int i = 0; i < tutorials.Count; i++)
            {
                if (tutorials[i] != null && tutorials[i].tutorialId == tutorialId)
                {
                    return tutorials[i];
                }
            }

            return null;
        }
    }
}
