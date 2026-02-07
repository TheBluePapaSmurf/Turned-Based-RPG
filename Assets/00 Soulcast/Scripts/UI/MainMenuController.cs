using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Soulcast.SaveSystem;
using Soulcast.Audio;

namespace Soulcast.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Button continueButton;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button quitButton;

        [Header("Audio")]
        [SerializeField] private AudioClip mainMenuMusic;

        [Header("Scene Settings")]
        [SerializeField] private string gameSceneName = "Game";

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
                AudioManager.Instance.PlayMusicWithFade(mainMenuMusic, 2f, true);
            }
        }

        private void OnContinueClicked()
        {
            Debug.Log("[MainMenuController] Continue clicked - Loading existing save");

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.LoadGame();
            }

            LoadGameScene();
        }

        private void OnNewGameClicked()
        {
            Debug.Log("[MainMenuController] New Game clicked - Starting new save");

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.StartNewGame();
            }

            LoadGameScene();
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

            if (quitButton != null)
                quitButton.onClick.RemoveListener(OnQuitClicked);
        }
    }
}
