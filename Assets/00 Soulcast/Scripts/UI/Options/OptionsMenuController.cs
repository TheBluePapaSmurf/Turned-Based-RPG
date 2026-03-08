using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Soulcast.UI.Options
{
    /// <summary>
    /// Controls the Options menu overlay that sits on top of the Main Menu.
    /// Manages the three tabs — Controls, Language, Graphics — and handles
    /// open/close animations. Wire the Options button in MainMenuController
    /// to call OpenOptionsMenu().
    /// </summary>
    public class OptionsMenuController : MonoBehaviour
    {
        [Header("Options Panel Root")]
        [Tooltip("Root CanvasGroup of the entire Options overlay")]
        [SerializeField] private CanvasGroup optionsPanelCanvasGroup;

        [Header("Tab Buttons")]
        [SerializeField] private Button controlsTabButton;
        [SerializeField] private Button languageTabButton;
        [SerializeField] private Button graphicsTabButton;

        [Header("Tab Panels")]
        [SerializeField] private GameObject controlsPanel;
        [SerializeField] private GameObject languagePanel;
        [SerializeField] private GameObject graphicsPanel;

        [Header("Tab Highlight Images")]
        [Tooltip("Underline or highlight image shown under the active tab button")]
        [SerializeField] private Image controlsTabHighlight;
        [SerializeField] private Image languageTabHighlight;
        [SerializeField] private Image graphicsTabHighlight;

        [Header("Navigation")]
        [Tooltip("Back button that closes the Options overlay")]
        [SerializeField] private Button backButton;

        [Header("Animation")]
        [SerializeField] private float fadeInDuration  = 0.25f;
        [SerializeField] private float fadeOutDuration = 0.2f;

        private GameObject currentActivePanel;

        private void Awake()
        {
            // Start hidden
            if (optionsPanelCanvasGroup != null)
            {
                optionsPanelCanvasGroup.alpha          = 0f;
                optionsPanelCanvasGroup.interactable   = false;
                optionsPanelCanvasGroup.blocksRaycasts = false;
            }

            gameObject.SetActive(false);
        }

        private void Start()
        {
            RegisterTabButtons();
            RegisterBackButton();
        }

        /// <summary>Hooks up tab button click listeners.</summary>
        private void RegisterTabButtons()
        {
            if (controlsTabButton  != null) controlsTabButton .onClick.AddListener(OnControlsTabClicked);
            if (languageTabButton  != null) languageTabButton .onClick.AddListener(OnLanguageTabClicked);
            if (graphicsTabButton  != null) graphicsTabButton .onClick.AddListener(OnGraphicsTabClicked);
        }

        /// <summary>Hooks up the back button click listener.</summary>
        private void RegisterBackButton()
        {
            if (backButton != null)
                backButton.onClick.AddListener(CloseOptionsMenu);
        }

        // ── Tab click handlers ───────────────────────────────────────────────

        private void OnControlsTabClicked()  => ActivateTab(controlsPanel,  controlsTabHighlight);
        private void OnLanguageTabClicked()  => ActivateTab(languagePanel,  languageTabHighlight);
        private void OnGraphicsTabClicked()  => ActivateTab(graphicsPanel,  graphicsTabHighlight);

        /// <summary>Deactivates the previous panel and activates the given one.</summary>
        private void ActivateTab(GameObject targetPanel, Image tabHighlight)
        {
            if (currentActivePanel == targetPanel)
                return;

            // Deactivate previous panel
            if (currentActivePanel != null)
                currentActivePanel.SetActive(false);

            // Hide all highlights then show the active one
            SetAllHighlightsInactive();

            if (tabHighlight != null)
                tabHighlight.enabled = true;

            // Activate new panel
            if (targetPanel != null)
                targetPanel.SetActive(true);

            currentActivePanel = targetPanel;
        }

        /// <summary>Disables all tab highlight images.</summary>
        private void SetAllHighlightsInactive()
        {
            if (controlsTabHighlight  != null) controlsTabHighlight .enabled = false;
            if (languageTabHighlight  != null) languageTabHighlight .enabled = false;
            if (graphicsTabHighlight  != null) graphicsTabHighlight .enabled = false;
        }

        // ── Open / Close ─────────────────────────────────────────────────────

        /// <summary>Opens the Options overlay and shows the Controls tab by default.</summary>
        public void OpenOptionsMenu()
        {
            gameObject.SetActive(true);

            // Default to Controls tab on every open
            ActivateTab(controlsPanel, controlsTabHighlight);

            if (optionsPanelCanvasGroup == null)
                return;

            optionsPanelCanvasGroup.alpha          = 0f;
            optionsPanelCanvasGroup.interactable   = false;
            optionsPanelCanvasGroup.blocksRaycasts = true;

            optionsPanelCanvasGroup
                .DOFade(1f, fadeInDuration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    optionsPanelCanvasGroup.interactable = true;
                });
        }

        /// <summary>Closes the Options overlay with a fade-out.</summary>
        public void CloseOptionsMenu()
        {
            if (optionsPanelCanvasGroup == null)
            {
                gameObject.SetActive(false);
                return;
            }

            optionsPanelCanvasGroup.interactable = false;

            optionsPanelCanvasGroup
                .DOFade(0f, fadeOutDuration)
                .SetEase(Ease.InQuad)
                .OnComplete(() =>
                {
                    optionsPanelCanvasGroup.blocksRaycasts = false;
                    gameObject.SetActive(false);
                });
        }

        // ── Cleanup ──────────────────────────────────────────────────────────

        private void OnDestroy()
        {
            if (controlsTabButton  != null) controlsTabButton .onClick.RemoveListener(OnControlsTabClicked);
            if (languageTabButton  != null) languageTabButton .onClick.RemoveListener(OnLanguageTabClicked);
            if (graphicsTabButton  != null) graphicsTabButton .onClick.RemoveListener(OnGraphicsTabClicked);
            if (backButton         != null) backButton         .onClick.RemoveListener(CloseOptionsMenu);

            DOTween.Kill(optionsPanelCanvasGroup);
        }
    }
}
