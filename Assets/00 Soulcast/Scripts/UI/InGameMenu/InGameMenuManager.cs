using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;
using Soulcast.SaveSystem;
using Soulcast.SceneManagement;

namespace Soulcast.UI.InGameMenu
{
    public class InGameMenuManager : MonoBehaviour
    {
        public static InGameMenuManager Instance { get; private set; }

        public static event Action OnMenuOpened;
        public static event Action OnMenuClosed;
        public static event Action<string> OnPanelOpened;
        public static event Action<string> OnPanelClosed;

        [Header("References")]
        [SerializeField] private GameObject menuRootObject;
        [SerializeField] private Transform panelContainer;
        [SerializeField] private CanvasGroup menuCanvasGroup;

        [Header("Button Configuration (Optional - for dynamic buttons)")]
        [Tooltip("Optioneel: Container voor dynamisch gegenereerde menu buttons")]
        [SerializeField] private Transform buttonContainer;
        [Tooltip("Optioneel: Prefab voor dynamisch gegenereerde buttons")]
        [SerializeField] private GameObject menuButtonPrefab;

        [Header("Menu Configuration")]
        [SerializeField] private List<MenuPanelData> menuPanels = new List<MenuPanelData>();

        [Header("Input Settings")]
        [Tooltip("Key to toggle menu open/close")]
        [SerializeField] private Key toggleMenuKey = Key.Escape;

        [Header("Return to Main Menu")]
        [Tooltip("Button die de speler terugbrengt naar het hoofdmenu")]
        [SerializeField] private Button returnToMainMenuButton;
        [Tooltip("De Main Menu scene waarnaar genavigeerd wordt")]
        [SerializeField] private SceneReference mainMenuScene = new SceneReference();

        [Header("Animation Settings")]
        [SerializeField] private float fadeInDuration = 0.2f;
        [SerializeField] private float fadeOutDuration = 0.15f;

        private Dictionary<string, MenuPanel> instantiatedPanels = new Dictionary<string, MenuPanel>();
        private Dictionary<string, MenuButton> menuButtons = new Dictionary<string, MenuButton>();
        private MenuPanel currentOpenPanel;
        private bool isMenuOpen;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (menuCanvasGroup == null)
                menuCanvasGroup = menuRootObject.GetComponent<CanvasGroup>();

            InitializeMenu();
            RegisterReturnToMainMenuButton();
        }

        private void Update()
        {
            // Check keyboard input
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            // Check for toggle menu key
            if (GetKeyPressed(keyboard, toggleMenuKey))
            {
                // ESC behavior: First close panel, then close menu
                if (currentOpenPanel != null)
                {
                    CloseCurrentPanel();
                }
                else
                {
                    ToggleMenu();
                }
            }

            // Check for panel shortcuts (only when menu is open)
            if (isMenuOpen)
            {
                foreach (var panelData in menuPanels.Where(p => p.hasShortcut))
                {
                    if (panelData.shortcutKey != Key.None && GetKeyPressed(keyboard, panelData.shortcutKey))
                    {
                        OpenPanel(panelData.panelId);
                    }
                }
            }
        }

        private bool GetKeyPressed(Keyboard keyboard, Key key)
        {
            // Map Key enum to keyboard keys
            switch (key)
            {
                case Key.Escape: return keyboard.escapeKey.wasPressedThisFrame;
                case Key.A: return keyboard.aKey.wasPressedThisFrame;
                case Key.B: return keyboard.bKey.wasPressedThisFrame;
                case Key.C: return keyboard.cKey.wasPressedThisFrame;
                case Key.D: return keyboard.dKey.wasPressedThisFrame;
                case Key.E: return keyboard.eKey.wasPressedThisFrame;
                case Key.F: return keyboard.fKey.wasPressedThisFrame;
                case Key.G: return keyboard.gKey.wasPressedThisFrame;
                case Key.H: return keyboard.hKey.wasPressedThisFrame;
                case Key.I: return keyboard.iKey.wasPressedThisFrame;
                case Key.J: return keyboard.jKey.wasPressedThisFrame;
                case Key.K: return keyboard.kKey.wasPressedThisFrame;
                case Key.L: return keyboard.lKey.wasPressedThisFrame;
                case Key.M: return keyboard.mKey.wasPressedThisFrame;
                case Key.N: return keyboard.nKey.wasPressedThisFrame;
                case Key.O: return keyboard.oKey.wasPressedThisFrame;
                case Key.P: return keyboard.pKey.wasPressedThisFrame;
                case Key.Q: return keyboard.qKey.wasPressedThisFrame;
                case Key.R: return keyboard.rKey.wasPressedThisFrame;
                case Key.S: return keyboard.sKey.wasPressedThisFrame;
                case Key.T: return keyboard.tKey.wasPressedThisFrame;
                case Key.U: return keyboard.uKey.wasPressedThisFrame;
                case Key.V: return keyboard.vKey.wasPressedThisFrame;
                case Key.W: return keyboard.wKey.wasPressedThisFrame;
                case Key.X: return keyboard.xKey.wasPressedThisFrame;
                case Key.Y: return keyboard.yKey.wasPressedThisFrame;
                case Key.Z: return keyboard.zKey.wasPressedThisFrame;
                case Key.Digit1: return keyboard.digit1Key.wasPressedThisFrame;
                case Key.Digit2: return keyboard.digit2Key.wasPressedThisFrame;
                case Key.Digit3: return keyboard.digit3Key.wasPressedThisFrame;
                case Key.Digit4: return keyboard.digit4Key.wasPressedThisFrame;
                case Key.Digit5: return keyboard.digit5Key.wasPressedThisFrame;
                case Key.Digit6: return keyboard.digit6Key.wasPressedThisFrame;
                case Key.Digit7: return keyboard.digit7Key.wasPressedThisFrame;
                case Key.Digit8: return keyboard.digit8Key.wasPressedThisFrame;
                case Key.Digit9: return keyboard.digit9Key.wasPressedThisFrame;
                case Key.Digit0: return keyboard.digit0Key.wasPressedThisFrame;
                case Key.Space: return keyboard.spaceKey.wasPressedThisFrame;
                case Key.Enter: return keyboard.enterKey.wasPressedThisFrame;
                case Key.Tab: return keyboard.tabKey.wasPressedThisFrame;
                default: return false;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (returnToMainMenuButton != null)
                returnToMainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        }

        /// <summary>Koppelt de Return to Main Menu button listener.</summary>
        private void RegisterReturnToMainMenuButton()
        {
            if (returnToMainMenuButton != null)
                returnToMainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }

        /// <summary>
        /// Slaat het spel op en keert terug naar het hoofdmenu via een black fade-out.
        /// Wordt aangeroepen door de Return to Main Menu button.
        /// </summary>
        public void ReturnToMainMenu()
        {
            if (!mainMenuScene.IsValid)
            {
                Debug.LogError("[InGameMenuManager] Main Menu scene is niet ingesteld in de Inspector!");
                return;
            }

            if (SceneTransitionController.Instance == null)
            {
                Debug.LogError("[InGameMenuManager] SceneTransitionController niet gevonden!");
                return;
            }

            if (SceneTransitionController.Instance.IsTransitioning)
            {
                Debug.LogWarning("[InGameMenuManager] Transitie al bezig, Return to Main Menu genegeerd.");
                return;
            }

            // Zet button uit om dubbel klikken te voorkomen
            if (returnToMainMenuButton != null)
                returnToMainMenuButton.interactable = false;

            // 1. Sla op
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SaveGame();
                Debug.Log("[InGameMenuManager] Spel opgeslagen voor terugkeer naar hoofdmenu.");
            }
            else
            {
                Debug.LogWarning("[InGameMenuManager] SaveManager niet gevonden — opslaan overgeslagen.");
            }

            // 2. Fade out + laad Main Menu
            SceneTransitionController.Instance.TransitionToScene(mainMenuScene);
        }

        private void InitializeMenu()
        {
            menuRootObject.SetActive(false);
            
            // Only create buttons if we have the required components
            if (buttonContainer != null && menuButtonPrefab != null)
            {
                CreateDynamicButtons();
            }
            else
            {
                Debug.Log("[InGameMenuManager] Using custom button setup. Dynamic button creation skipped.");
            }
        }

        private void CreateDynamicButtons()
        {
            var sortedPanels = menuPanels
                .Where(p => p != null && p.isAvailableInMenu)
                .OrderBy(p => p.sortOrder)
                .ToList();

            foreach (var panelData in sortedPanels)
            {
                CreateMenuButton(panelData);
            }
        }

        public void ToggleMenu()
        {
            if (isMenuOpen)
                CloseMenu();
            else
                OpenMenu();
        }

        private void CreateMenuButton(MenuPanelData panelData)
        {
            if (menuButtonPrefab == null || buttonContainer == null)
            {
                Debug.LogError("[InGameMenuManager] Menu button prefab or container is null!");
                return;
            }

            GameObject buttonObj = Instantiate(menuButtonPrefab, buttonContainer);
            MenuButton menuButton = buttonObj.GetComponent<MenuButton>();
            
            if (menuButton != null)
            {
                menuButton.Initialize(panelData, () => OpenPanel(panelData.panelId));
                menuButtons[panelData.panelId] = menuButton;
            }
        }

        public void OpenMenu()
        {
            if (isMenuOpen) return;

            menuRootObject.SetActive(true);
            isMenuOpen = true;

            menuCanvasGroup.alpha = 0f;
            menuCanvasGroup.interactable = false;
            menuCanvasGroup.blocksRaycasts = true;

            menuCanvasGroup.DOFade(1f, fadeInDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    menuCanvasGroup.interactable = true;
                });

            OnMenuOpened?.Invoke();
        }

        public void CloseMenu()
        {
            if (!isMenuOpen) return;

            if (currentOpenPanel != null)
            {
                CloseCurrentPanel();
            }

            isMenuOpen = false;
            menuCanvasGroup.interactable = false;

            menuCanvasGroup.DOFade(0f, fadeOutDuration)
                .SetEase(Ease.InQuad)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    menuRootObject.SetActive(false);
                });

            OnMenuClosed?.Invoke();
        }

        public void OpenPanel(string panelId)
        {
            var panelData = menuPanels.FirstOrDefault(p => p.panelId == panelId);
            if (panelData == null)
            {
                Debug.LogError($"[InGameMenuManager] Panel '{panelId}' not found!");
                return;
            }

            if (!CanOpenPanel(panelData))
            {
                Debug.LogWarning($"[InGameMenuManager] Cannot open panel '{panelId}' - requirements not met.");
                return;
            }

            // Check if panel is already open - don't re-open it
            if (currentOpenPanel != null && currentOpenPanel.PanelData?.panelId == panelId)
            {
                Debug.Log($"[InGameMenuManager] Panel '{panelId}' is already open.");
                return;
            }

            // Close current panel if different panel is open
            if (currentOpenPanel != null)
            {
                CloseCurrentPanel();
            }

            // Get or create panel instance
            if (!instantiatedPanels.TryGetValue(panelId, out MenuPanel panel))
            {
                GameObject panelObj = Instantiate(panelData.panelPrefab, panelContainer);
                panel = panelObj.GetComponent<MenuPanel>();
                
                if (panel == null)
                {
                    Debug.LogError($"[InGameMenuManager] Panel prefab '{panelData.panelPrefab.name}' does not have MenuPanel component!");
                    Destroy(panelObj);
                    return;
                }

                panel.Initialize(panelData);
                instantiatedPanels[panelId] = panel;
                Debug.Log($"[InGameMenuManager] Instantiated new panel '{panelId}'.");
            }
            else
            {
                Debug.Log($"[InGameMenuManager] Reusing existing panel '{panelId}'.");
            }

            currentOpenPanel = panel;
            panel.Open();
            
            OnPanelOpened?.Invoke(panelId);
        }

        public void CloseCurrentPanel()
        {
            if (currentOpenPanel == null) return;

            string panelId = currentOpenPanel.PanelData?.panelId;
            Debug.Log($"[InGameMenuManager] Closing panel '{panelId}'.");
            
            currentOpenPanel.Close();
            currentOpenPanel = null;
            
            if (!string.IsNullOrEmpty(panelId))
            {
                OnPanelClosed?.Invoke(panelId);
            }
        }

        private bool CanOpenPanel(MenuPanelData panelData)
        {
            return true;
        }

        public void RefreshCurrentPanel()
        {
            currentOpenPanel?.Refresh();
        }

        public bool IsMenuOpen => isMenuOpen;
        
        public bool IsPanelOpen => currentOpenPanel != null;
    }
}
