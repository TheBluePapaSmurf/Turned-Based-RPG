using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

namespace Soulcast.SaveSystem
{
    public class SceneTransitionController : MonoBehaviour
    {
        private static SceneTransitionController instance;
        public static SceneTransitionController Instance => instance;

        [Header("UI References")]
        [SerializeField] private CanvasGroup fadeCanvasGroup;

        [Header("Transition Settings")]
        [SerializeField] private float fadeDurationInSeconds = 1.0f;

        [Header("Audio Settings")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip transitionSoundEffect;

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

            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 0f;
            }

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        public void TransitionToScene(string targetSceneName, string spawnPointName)
        {
            if (isTransitioning)
            {
                Debug.LogWarning("Scene transition already in progress.");
                return;
            }

            StartCoroutine(TransitionCoroutine(targetSceneName, spawnPointName));
        }

        private IEnumerator TransitionCoroutine(string targetSceneName, string spawnPointName)
        {
            isTransitioning = true;

            if (transitionSoundEffect != null && audioSource != null)
            {
                audioSource.PlayOneShot(transitionSoundEffect);
            }

            yield return StartCoroutine(FadeOut());

            PlayerPrefs.SetString("TargetSpawnPointName", spawnPointName);
            PlayerPrefs.Save();

            SceneTransitionManager.Instance.LoadScene(targetSceneName);

            yield return new WaitForSeconds(0.5f);

            yield return StartCoroutine(FadeIn());

            isTransitioning = false;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            string targetSpawnPointName = PlayerPrefs.GetString("TargetSpawnPointName", "");

            if (!string.IsNullOrEmpty(targetSpawnPointName))
            {
                RepositionPlayerAtSpawnPoint(targetSpawnPointName);
                PlayerPrefs.DeleteKey("TargetSpawnPointName");
            }
        }

        private void RepositionPlayerAtSpawnPoint(string spawnPointName)
        {
            SpawnPoint[] allSpawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

            foreach (SpawnPoint spawnPoint in allSpawnPoints)
            {
                if (spawnPoint.SpawnPointName == spawnPointName)
                {
                    PlayerSpawner playerSpawner = FindFirstObjectByType<PlayerSpawner>();

                    if (playerSpawner != null)
                    {
                        playerSpawner.SetSpawnPoint(spawnPoint.transform);

                        GameObject existingPlayer = playerSpawner.GetSpawnedPlayer();
                        if (existingPlayer != null)
                        {
                            existingPlayer.transform.position = spawnPoint.transform.position;
                            existingPlayer.transform.rotation = spawnPoint.transform.rotation;
                            Debug.Log($"Player repositioned to {spawnPointName}");
                        }
                    }
                    else
                    {
                        Debug.LogWarning("PlayerSpawner not found in the scene!");
                    }

                    return;
                }
            }

            Debug.LogWarning($"Spawn point '{spawnPointName}' not found in the scene!");
        }

        private IEnumerator FadeOut()
        {
            float elapsedTime = 0f;

            while (elapsedTime < fadeDurationInSeconds)
            {
                elapsedTime += Time.deltaTime;
                float alpha = Mathf.Clamp01(elapsedTime / fadeDurationInSeconds);
                fadeCanvasGroup.alpha = alpha;
                yield return null;
            }

            fadeCanvasGroup.alpha = 1f;
        }

        private IEnumerator FadeIn()
        {
            float elapsedTime = 0f;

            while (elapsedTime < fadeDurationInSeconds)
            {
                elapsedTime += Time.deltaTime;
                float alpha = 1f - Mathf.Clamp01(elapsedTime / fadeDurationInSeconds);
                fadeCanvasGroup.alpha = alpha;
                yield return null;
            }

            fadeCanvasGroup.alpha = 0f;
        }
    }
}
