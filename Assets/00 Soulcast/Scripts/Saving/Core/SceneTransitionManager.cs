using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Soulcast.SaveSystem
{
    public class SceneTransitionManager : MonoBehaviour
    {
        private static SceneTransitionManager instance;
        public static SceneTransitionManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<SceneTransitionManager>();
                    if (instance == null)
                    {
                        GameObject managerObject = new GameObject("SceneTransitionManager");
                        instance = managerObject.AddComponent<SceneTransitionManager>();
                    }
                }
                return instance;
            }
        }

        [Header("Scene Names")]
        [SerializeField] private string characterCreatorSceneName = "Character Creator";
        [SerializeField] private string firstLevelSceneName = "SampleScene";

        private bool isTransitioning = false;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadCharacterCreator()
        {
            LoadScene(characterCreatorSceneName);
        }

        public void LoadFirstLevel()
        {
            LoadScene(firstLevelSceneName);
        }

        public void LoadScene(string sceneName)
        {
            if (isTransitioning)
            {
                Debug.LogWarning("Scene transition already in progress.");
                return;
            }

            StartCoroutine(LoadSceneAsync(sceneName));
        }

        public void LoadSceneByIndex(int sceneIndex)
        {
            if (isTransitioning)
            {
                Debug.LogWarning("Scene transition already in progress.");
                return;
            }

            StartCoroutine(LoadSceneByIndexAsync(sceneIndex));
        }

        private IEnumerator LoadSceneAsync(string sceneName)
        {
            isTransitioning = true;

            Debug.Log($"Loading scene: {sceneName}");

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            isTransitioning = false;
            Debug.Log($"Scene loaded: {sceneName}");
        }

        private IEnumerator LoadSceneByIndexAsync(int sceneIndex)
        {
            isTransitioning = true;

            Debug.Log($"Loading scene by index: {sceneIndex}");

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);

            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            isTransitioning = false;
            Debug.Log($"Scene loaded: {SceneManager.GetActiveScene().name}");
        }

        public string GetCharacterCreatorSceneName()
        {
            return characterCreatorSceneName;
        }

        public string GetFirstLevelSceneName()
        {
            return firstLevelSceneName;
        }
    }
}
