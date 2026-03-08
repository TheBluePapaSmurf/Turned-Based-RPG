using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using UnityEngine.SceneManagement;
using Soulcast.Audio;
using Soulcast.Player;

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

        [Header("Audio Routing")]
        [Tooltip("When enabled, transition sounds are played through the AudioManager singleton instead of the local AudioSource.")]
        [SerializeField] private bool useAudioManager = true;

        private bool isTransitioning = false;
        private SpawnPointLabel? pendingSpawnLabel;

        /// <summary>Fired when any transition starts (both same-scene and cross-scene).</summary>
        public static event Action OnTransitionStarted;

        /// <summary>Fired when any transition completes (both same-scene and cross-scene).</summary>
        public static event Action OnTransitionCompleted;

        public bool IsTransitioning => isTransitioning;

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

        // ────────────────────────────────────────────────────────────────
        // Cross-Scene Transition
        // ────────────────────────────────────────────────────────────────

        /// <summary>Fades out en laadt een nieuwe scene zonder speler te herpositioneren — geschikt voor het hoofdmenu.</summary>
        public void TransitionToScene(SceneReference sceneReference, AudioClip customSound = null)
        {
            if (sceneReference == null || !sceneReference.IsValid)
            {
                Debug.LogError("[SceneTransitionController] Cannot transition - SceneReference is null or invalid!");
                return;
            }

            if (isTransitioning)
            {
                Debug.LogWarning("[SceneTransitionController] Scene transition already in progress.");
                return;
            }

            StartCoroutine(CrossSceneTransitionCoroutine(sceneReference.SceneName, null, customSound));
        }

        /// <summary>Fades out, loads a new scene, repositions the player at the target spawn point, and fades back in.</summary>
        public void TransitionToScene(SceneReference sceneReference, SpawnPointLabel spawnLabel, AudioClip customSound = null)
        {
            if (sceneReference == null || !sceneReference.IsValid)
            {
                Debug.LogError("[SceneTransitionController] Cannot transition - SceneReference is null or invalid!");
                return;
            }

            if (isTransitioning)
            {
                Debug.LogWarning("[SceneTransitionController] Scene transition already in progress.");
                return;
            }

            StartCoroutine(CrossSceneTransitionCoroutine(sceneReference.SceneName, spawnLabel, customSound));
        }

        /// <summary>Overload that accepts a custom fade duration for the transition.</summary>
        public void TransitionToScene(SceneReference sceneReference, SpawnPointLabel spawnLabel, AudioClip customSound, float customFadeDuration)
        {
            if (sceneReference == null || !sceneReference.IsValid)
            {
                Debug.LogError("[SceneTransitionController] Cannot transition - SceneReference is null or invalid!");
                return;
            }

            if (isTransitioning)
            {
                Debug.LogWarning("[SceneTransitionController] Scene transition already in progress.");
                return;
            }

            StartCoroutine(CrossSceneTransitionCoroutine(sceneReference.SceneName, spawnLabel, customSound, customFadeDuration));
        }

        private IEnumerator CrossSceneTransitionCoroutine(
            string targetSceneName,
            SpawnPointLabel? spawnLabel,
            AudioClip soundEffect,
            float overrideFadeDuration = -1f)
        {
            isTransitioning = true;
            pendingSpawnLabel = spawnLabel;
            OnTransitionStarted?.Invoke();

            float fadeDuration = overrideFadeDuration > 0f ? overrideFadeDuration : fadeDurationInSeconds;

            PlayTransitionSound(soundEffect);

            yield return StartCoroutine(Fade(0f, 1f, fadeDuration));

            yield return new WaitForSeconds(sceneLoadDelayInSeconds);

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetSceneName);

            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            yield return StartCoroutine(Fade(1f, 0f, fadeDuration));

            isTransitioning = false;
            OnTransitionCompleted?.Invoke();
        }

        // ────────────────────────────────────────────────────────────────
        // Same-Scene (Local) Teleport
        // ────────────────────────────────────────────────────────────────

        /// <summary>
        /// Fades out, moves the player to the target spawn point within the current scene, and fades back in.
        /// Properly handles CharacterController by disabling it during the position change.
        /// </summary>
        public void LocalTeleport(SpawnPointLabel targetSpawnLabel, AudioClip customSound = null, float customFadeDuration = -1f)
        {
            if (isTransitioning)
            {
                Debug.LogWarning("[SceneTransitionController] Transition already in progress.");
                return;
            }

            StartCoroutine(LocalTeleportCoroutine(targetSpawnLabel, customSound, customFadeDuration));
        }

        private IEnumerator LocalTeleportCoroutine(SpawnPointLabel targetSpawnLabel, AudioClip soundEffect, float overrideFadeDuration)
        {
            isTransitioning = true;
            OnTransitionStarted?.Invoke();

            float fadeDuration = overrideFadeDuration > 0f ? overrideFadeDuration : fadeDurationInSeconds;

            PlayTransitionSound(soundEffect);

            // Freeze player input during teleport
            GameObject player = FindPlayerGameObject();
            PlayerMovementController movementController = player != null
                ? player.GetComponent<PlayerMovementController>()
                : null;

            movementController?.FreezeMovementInput();

            // Fade to black
            yield return StartCoroutine(Fade(0f, 1f, fadeDuration));

            // Find spawn point and warp player
            SpawnPoint targetSpawnPoint = FindSpawnPointByLabel(targetSpawnLabel);

            if (targetSpawnPoint == null)
            {
                Debug.LogError($"[SceneTransitionController] SpawnPoint '{targetSpawnLabel}' not found in scene '{SceneManager.GetActiveScene().name}'!");
            }
            else if (player != null)
            {
                WarpPlayerToPosition(player, targetSpawnPoint.Position, targetSpawnPoint.Rotation);
                Debug.Log($"[SceneTransitionController] Player teleported to spawn point '{targetSpawnLabel}' at {targetSpawnPoint.Position}");
            }
            else
            {
                Debug.LogError("[SceneTransitionController] No player found in scene for local teleport!");
            }

            // Small delay at full black for visual clarity
            yield return new WaitForSeconds(sceneLoadDelayInSeconds);

            // Fade back in
            yield return StartCoroutine(Fade(1f, 0f, fadeDuration));

            // Unfreeze player input
            movementController?.UnfreezeMovementInput();

            isTransitioning = false;
            OnTransitionCompleted?.Invoke();
        }

        // ────────────────────────────────────────────────────────────────
        // Player Positioning Helpers
        // ────────────────────────────────────────────────────────────────

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (pendingSpawnLabel.HasValue)
                RepositionPlayerAtSpawnPoint(pendingSpawnLabel.Value);
        }

        private void RepositionPlayerAtSpawnPoint(SpawnPointLabel spawnLabel)
        {
            SpawnPoint targetSpawnPoint = FindSpawnPointByLabel(spawnLabel);

            if (targetSpawnPoint == null)
            {
                Debug.LogWarning($"[SceneTransitionController] Spawn point '{spawnLabel}' not found in scene '{SceneManager.GetActiveScene().name}'!");
                return;
            }

            SaveSystem.PlayerSpawner playerSpawner = FindFirstObjectByType<SaveSystem.PlayerSpawner>();

            if (playerSpawner == null)
            {
                Debug.LogWarning("[SceneTransitionController] PlayerSpawner not found in the scene!");
                return;
            }

            playerSpawner.SetSpawnPoint(targetSpawnPoint.transform);

            GameObject existingPlayer = playerSpawner.GetSpawnedPlayer();
            if (existingPlayer != null)
            {
                WarpPlayerToPosition(existingPlayer, targetSpawnPoint.Position, targetSpawnPoint.Rotation);
                Debug.Log($"[SceneTransitionController] Player repositioned to spawn point '{spawnLabel}' at {targetSpawnPoint.Position}");
            }
        }

        /// <summary>
        /// Safely warps the player to a position. Disables CharacterController before
        /// setting the transform and re-enables it afterward to prevent physics conflicts.
        /// </summary>
        private void WarpPlayerToPosition(GameObject player, Vector3 position, Quaternion rotation)
        {
            CharacterController characterController = player.GetComponent<CharacterController>();

            if (characterController != null)
            {
                characterController.enabled = false;
            }

            player.transform.position = position;
            player.transform.rotation = rotation;

            if (characterController != null)
            {
                characterController.enabled = true;
            }
        }

        /// <summary>Finds the player GameObject in the scene via PlayerSpawner or by tag.</summary>
        private GameObject FindPlayerGameObject()
        {
            SaveSystem.PlayerSpawner playerSpawner = FindFirstObjectByType<SaveSystem.PlayerSpawner>();

            if (playerSpawner != null)
            {
                GameObject spawnedPlayer = playerSpawner.GetSpawnedPlayer();
                if (spawnedPlayer != null)
                    return spawnedPlayer;
            }

            // Fallback: find by tag
            return GameObject.FindGameObjectWithTag("Player");
        }

        // ────────────────────────────────────────────────────────────────
        // SpawnPoint Lookup
        // ────────────────────────────────────────────────────────────────

        /// <summary>Finds a SpawnPoint in the scene by its label.</summary>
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

        // ────────────────────────────────────────────────────────────────
        // Audio
        // ────────────────────────────────────────────────────────────────

        /// <summary>Plays the transition sound through AudioManager or the local AudioSource.</summary>
        private void PlayTransitionSound(AudioClip customClip)
        {
            AudioClip soundToPlay = customClip != null ? customClip : defaultTransitionSound;
            if (soundToPlay == null) return;

            // Prefer AudioManager when enabled
            if (useAudioManager && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(soundToPlay);
                return;
            }

            // Fallback to local AudioSource
            if (audioSource != null)
            {
                audioSource.PlayOneShot(soundToPlay);
            }
        }

        // ────────────────────────────────────────────────────────────────
        // Standalone Fade (zonder scene load)
        // ────────────────────────────────────────────────────────────────

        /// <summary>Fade het scherm naar zwart zonder een scene te laden. Geeft een Coroutine terug zodat de aanroeper kan awaiten.</summary>
        public Coroutine FadeOut(float overrideDuration = -1f)
        {
            float duration = overrideDuration > 0f ? overrideDuration : fadeDurationInSeconds;
            return StartCoroutine(Fade(0f, 1f, duration));
        }

        /// <summary>Fade het scherm terug naar beeld. Geeft een Coroutine terug zodat de aanroeper kan awaiten.</summary>
        public Coroutine FadeIn(float overrideDuration = -1f)
        {
            float duration = overrideDuration > 0f ? overrideDuration : fadeDurationInSeconds;
            return StartCoroutine(Fade(1f, 0f, duration));
        }

        // ────────────────────────────────────────────────────────────────
        // Fade Animation
        // ────────────────────────────────────────────────────────────────

        /// <summary>Lerps the fade CanvasGroup alpha from start to end over the given duration.</summary>
        private IEnumerator Fade(float fromAlpha, float toAlpha, float duration)
        {
            if (fadeCanvasGroup == null) yield break;

            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.unscaledDeltaTime;
                fadeCanvasGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, elapsedTime / duration);
                yield return null;
            }

            fadeCanvasGroup.alpha = toAlpha;
        }
    }
}
