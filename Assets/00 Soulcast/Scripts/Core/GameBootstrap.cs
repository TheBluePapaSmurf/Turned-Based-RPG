using UnityEngine;
using UnityEngine.SceneManagement;
using Soulcast.SaveSystem;
using Soulcast.Inventory;

namespace Soulcast.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Scene Configuration")]
        [SerializeField] private string firstGameScene = "Cave 01";
        [SerializeField] private float sceneLoadDelay = 0.5f;

        [Header("Debug")]
        [SerializeField] private bool skipToFirstScene = true;
        [SerializeField] private bool showDebugLogs = true;

        private void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            LogDebug("=== Game Bootstrap Started ===");

            InitializeManagers();

            if (skipToFirstScene)
            {
                Invoke(nameof(LoadFirstScene), sceneLoadDelay);
            }
            else
            {
                LogDebug("Staying in Init scene (skipToFirstScene = false)");
            }
        }

        private void InitializeManagers()
        {
            var saveManager = SaveManager.Instance;
            if (saveManager != null)
            {
                LogDebug("✓ SaveManager initialized");
            }
            else
            {
                Debug.LogError("✗ SaveManager initialization failed!");
            }

            var inventoryManager = InventoryManager.Instance;
            if (inventoryManager != null)
            {
                LogDebug("✓ InventoryManager initialized");
            }
            else
            {
                Debug.LogError("✗ InventoryManager initialization failed!");
            }
        }

        private void LoadFirstScene()
        {
            if (string.IsNullOrEmpty(firstGameScene))
            {
                Debug.LogError("First game scene is not configured!");
                return;
            }

            LogDebug($"Loading first game scene: {firstGameScene}");
            SceneManager.LoadScene(firstGameScene);
        }

        private void LogDebug(string message)
        {
            if (showDebugLogs)
            {
                Debug.Log($"[GameBootstrap] {message}");
            }
        }

        #if UNITY_EDITOR
        [ContextMenu("Test: Force Load First Scene")]
        private void TestForceLoadFirstScene()
        {
            LoadFirstScene();
        }
        #endif
    }
}
