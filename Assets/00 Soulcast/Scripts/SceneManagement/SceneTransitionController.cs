using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

namespace Soulcast.SceneManagement
{
    public class SceneTransitionController : MonoBehaviour
    {
        private static SceneTransitionController instance;
        public static SceneTransitionController Instance => instance;

        [Header("UI References")]
        [SerializeField] private CanvasGroup fadeCanvasGroup;

        [Header("Transition Settings")]
        [SerializeField] private float fadeDurationInSeconds = 1.0f;
        [SerializeField] private float sceneLoadDelayInSeconds = 0.5f;

        [Header("Default Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip defaultTransitionSound;

        private bool isTransitioning = false;
        private SpawnPointLabel pendingSpawnLabel;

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
            if (instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        public void TransitionToScene(SceneReference sceneReference, SpawnPointLabel spawnLabel, AudioClip customSound = null)
        {
            if (sceneReference == null || !sceneReference.IsValid)
            {
                Debug.LogError("Cannot transition - SceneReference is null or invalid!");
                return;
            }

            if (isTransitioning)
            {
                Debug.LogWarning("Scene transition already in progress.");
                return;
            }

            StartCoroutine(TransitionCoroutine(sceneReference.SceneName, spawnLabel, customSound));
        }

        private IEnumerator TransitionCoroutine(string targetSceneName, SpawnPointLabel spawnLabel, AudioClip soundEffect)
        {
            isTransitioning = true;
            pendingSpawnLabel = spawnLabel;

            AudioClip soundToPlay = soundEffect != null ? soundEffect : defaultTransitionSound;
            if (soundToPlay != null && audioSource != null)
            {
                audioSource.PlayOneShot(soundToPlay);
            }

            yield return StartCoroutine(FadeOut());

            yield return new WaitForSeconds(sceneLoadDelayInSeconds);

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetSceneName);

            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            yield return StartCoroutine(FadeIn());

            isTransitioning = false;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            RepositionPlayerAtSpawnPoint(pendingSpawnLabel);
        }

        private void RepositionPlayerAtSpawnPoint(SpawnPointLabel spawnLabel)
        {
            SpawnPoint targetSpawnPoint = FindSpawnPointByLabel(spawnLabel);

            if (targetSpawnPoint == null)
            {
                Debug.LogWarning($"Spawn point with label '{spawnLabel}' not found in scene '{SceneManager.GetActiveScene().name}'!");
                return;
            }

            SaveSystem.PlayerSpawner playerSpawner = FindFirstObjectByType<SaveSystem.PlayerSpawner>();

            if (playerSpawner == null)
            {
                Debug.LogWarning("PlayerSpawner not found in the scene!");
                return;
            }

            playerSpawner.SetSpawnPoint(targetSpawnPoint.transform);

            GameObject existingPlayer = playerSpawner.GetSpawnedPlayer();
            if (existingPlayer != null)
            {
                existingPlayer.transform.position = targetSpawnPoint.Position;
                existingPlayer.transform.rotation = targetSpawnPoint.Rotation;
                Debug.Log($"Player repositioned to spawn point '{spawnLabel}' at {targetSpawnPoint.Position}");
            }
        }

        private SpawnPoint FindSpawnPointByLabel(SpawnPointLabel label)
        {
            SpawnPoint[] allSpawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

            foreach (SpawnPoint spawnPoint in allSpawnPoints)
            {
                if (spawnPoint.Label == label)
                {
                    return spawnPoint;
                }
            }

            return null;
        }

        private IEnumerator FadeOut()
        {
            float elapsedTime = 0f;

            while (elapsedTime < fadeDurationInSeconds)
            {
                elapsedTime += Time.deltaTime;
                fadeCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDurationInSeconds);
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
                fadeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDurationInSeconds);
                yield return null;
            }

            fadeCanvasGroup.alpha = 0f;
        }
    }
}
