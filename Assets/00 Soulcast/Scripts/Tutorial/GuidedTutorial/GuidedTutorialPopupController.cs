using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Controls the reusable tutorial popup UI prefab.
    /// Displays a title, description, and a continue button for each step.
    /// </summary>
    public class GuidedTutorialPopupController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueButtonText;

        [Header("Settings")]
        [Tooltip("Text shown on the continue button for all steps except the last.")]
        [SerializeField] private string nextStepLabel = "Next";
        [Tooltip("Text shown on the continue button for the last step.")]
        [SerializeField] private string finalStepLabel = "Got it!";

        /// <summary>Invoked when the player presses the continue button.</summary>
        public event Action onContinuePressed;

        private void Awake()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(HandleContinuePressed);
            }

            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(HandleContinuePressed);
            }
        }

        /// <summary>Populates the popup with step data and makes it visible.</summary>
        public void ShowStep(GuidedTutorialStep step, bool isLastStep)
        {
            if (titleText != null)
            {
                titleText.text = step.title;
            }

            if (descriptionText != null)
            {
                descriptionText.text = step.description;
            }

            if (continueButtonText != null)
            {
                continueButtonText.text = isLastStep ? finalStepLabel : nextStepLabel;
            }

            gameObject.SetActive(true);
        }

        /// <summary>Hides the popup.</summary>
        public void Hide()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Handles the continue button click.</summary>
        private void HandleContinuePressed()
        {
            onContinuePressed?.Invoke();
        }
    }
}
