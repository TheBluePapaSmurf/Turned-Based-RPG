using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Soulcast.SaveSystem;
using Soulcast.Audio;
using Soulcast.UI.Options;

namespace Soulcast.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Button continueButton;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button quitButton;

        [Header("Options Menu")]
        [SerializeField] private OptionsMenuController optionsMenuController;

        [Header("Audio")]
        [SerializeField] private AudioClip mainMenuMusic;

        [Header("Scene Settings")]
        [SerializeField] private string characterCreatorSceneName = GameStrings.SceneNames.CharacterCreator;
        [SerializeField] private string gameSceneName = GameStrings.SceneNames.DefaultGame;

        private void Start()
        {
            InitializeButtons();
            PlayBackgroundMusic();
        }

        private void InitializeButtons()
        {
            bool hasSaveFile = SaveManager.Instance != null && SaveManager.Instance.SaveExists();

            if (continueButton != null)
            {
                continueButton.interactable = hasSaveFile;
                continueButton.onClick.AddListener(OnContinueClicked);
            }

            if (newGameButton != null)
            {
                newGameButton.onClick.AddListener(OnNewGameClicked);
            }

            if (optionsButton != null)
            {
                optionsButton.onClick.AddListener(OnOptionsClicked);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitClicked);
            }

            Debug.Log($"[MainMenuController] Initialized - Save file exists: {hasSaveFile}");
        }

        private void PlayBackgroundMusic()
        {
            if (AudioManager.Instance != null && mainMenuMusic != null)
            {
                AudioManager.Instance.PlayMusicWithFade(mainMenuMusic, GameConstants.UI.DefaultMusicFadeDuration, true);
            }
        }

        private void OnContinueClicked()
        {
            Debug.Log("[MainMenuController] Continue clicked - Loading existing save");

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.LoadGame();
                
                string savedScene = SaveManager.Instance.GetCurrentSavedScene();
                
                if (!string.IsNullOrEmpty(savedScene))
                {
                    Debug.Log($"[MainMenuController] Loading saved scene: {savedScene}");
                    SceneManager.LoadScene(savedScene);
                }
                else
                {
                    Debug.LogWarning("[MainMenuController] No saved scene found, loading default game scene");
                    LoadGameScene();
                }
            }
            else
            {
                Debug.LogError("[MainMenuController] SaveManager not found!");
                LoadGameScene();
            }
        }

        private void OnNewGameClicked()
        {
            Debug.Log("[MainMenuController] New Game clicked - Starting new save");

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.StartNewGame();
            }

            if (!string.IsNullOrEmpty(characterCreatorSceneName))
            {
                Debug.Log($"[MainMenuController] Loading Character Creator: {characterCreatorSceneName}");
                SceneManager.LoadScene(characterCreatorSceneName);
            }
            else
            {
                Debug.LogWarning("[MainMenuController] Character Creator scene not set, loading default game scene");
                LoadGameScene();
            }
        }

        private void OnOptionsClicked()
        {
            Debug.Log("[MainMenuController] Options clicked");

            if (optionsMenuController != null)
            {
                optionsMenuController.OpenOptionsMenu();
            }
            else
            {
                Debug.LogWarning("[MainMenuController] OptionsMenuController is not assigned!");
            }
        }

        private void OnQuitClicked()
        {
            Debug.Log("[MainMenuController] Quit clicked - Exiting application");

            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        private void LoadGameScene()
        {
            if (!string.IsNullOrEmpty(gameSceneName))
            {
                SceneManager.LoadScene(gameSceneName);
            }
            else
            {
                Debug.LogError("[MainMenuController] Game scene name is not set!");
            }
        }

        private void OnDestroy()
        {
            if (continueButton != null)
                continueButton.onClick.RemoveListener(OnContinueClicked);

            if (newGameButton != null)
                newGameButton.onClick.RemoveListener(OnNewGameClicked);

            if (optionsButton != null)
                optionsButton.onClick.RemoveListener(OnOptionsClicked);

            if (quitButton != null)
                quitButton.onClick.RemoveListener(OnQuitClicked);
        }
    }
}
