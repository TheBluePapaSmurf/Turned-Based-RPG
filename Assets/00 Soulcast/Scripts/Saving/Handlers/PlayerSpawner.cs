using UnityEngine;
using Soulcast.CharacterCustomization;

namespace Soulcast.SaveSystem
{
    public class PlayerSpawner : MonoBehaviour
    {
        [Header("Player Prefab")]
        [SerializeField] private GameObject playerCharacterPrefab;

        [Header("Spawn Settings")]
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private bool spawnOnStart = true;

        [Header("References")]
        [SerializeField] private CharacterCustomizationData customizationData;

        [Header("Camera Settings")]
        [SerializeField] private string headBoneName = "FollowTarget";

        private GameObject spawnedPlayer;
        private CharacterCustomizer spawnedCustomizer;

        private void Start()
        {
            if (spawnOnStart)
            {
                SpawnPlayer();
            }
        }

        public GameObject SpawnPlayer()
        {
            if (playerCharacterPrefab == null)
            {
                Debug.LogError("Player Character Prefab is not assigned to PlayerSpawner!");
                return null;
            }

            Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : Vector3.zero;
            Quaternion spawnRotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
            
            if (Combat.Core.CombatTransitionManager.Instance != null && Combat.Core.CombatTransitionManager.Instance.HasReturnScene)
            {
                spawnPosition = Combat.Core.CombatTransitionManager.Instance.PlayerReturnPosition;
                spawnRotation = Combat.Core.CombatTransitionManager.Instance.PlayerReturnRotation;
                Debug.Log($"[PlayerSpawner] Spawning player at saved position: {spawnPosition}");
            }

            spawnedPlayer = Instantiate(playerCharacterPrefab, spawnPosition, spawnRotation);
            spawnedPlayer.name = "Player";

            spawnedCustomizer = spawnedPlayer.GetComponent<CharacterCustomizer>();

            if (spawnedCustomizer == null)
            {
                Debug.LogError("Spawned player does not have CharacterCustomizer component!");
                return spawnedPlayer;
            }

            if (customizationData != null)
            {
                AssignCustomizationDataToPlayer(spawnedCustomizer);
            }

            LoadSavedCharacterAppearance();
            AssignPlayerToCamera();

            Debug.Log("Player spawned successfully.");
            return spawnedPlayer;
        }

        private void AssignPlayerToCamera()
        {
            UnityEngine.Camera mainCamera = UnityEngine.Camera.main;

            if (mainCamera == null)
            {
                Debug.LogWarning("Main Camera not found. Camera will not follow player.");
                return;
            }

            Soulcast.Camera.CameraFollowController cameraFollower = mainCamera.GetComponent<Soulcast.Camera.CameraFollowController>();

            if (cameraFollower == null)
            {
                Debug.LogWarning("CameraFollowController not found on Main Camera. Camera will not follow player.");
                return;
            }

            Transform headTransform = FindHeadBone(spawnedPlayer.transform);

            if (headTransform != null)
            {
                cameraFollower.SetPlayerTarget(headTransform);
                Debug.Log($"Camera target set to player head: {headTransform.name}");
            }
            else
            {
                cameraFollower.SetPlayerTarget(spawnedPlayer.transform);
                Debug.LogWarning($"Head bone '{headBoneName}' not found. Using player root transform for camera target.");
            }
        }

        private Transform FindHeadBone(Transform parent)
        {
            if (parent.name.Equals(headBoneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return parent;
            }

            foreach (Transform child in parent)
            {
                Transform result = FindHeadBone(child);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        private void AssignCustomizationDataToPlayer(CharacterCustomizer customizer)
        {
            var customizerType = customizer.GetType();
            var field = customizerType.GetField("customizationData",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);

            if (field != null)
            {
                field.SetValue(customizer, customizationData);
            }
        }

        private void LoadSavedCharacterAppearance()
        {
            if (spawnedCustomizer == null)
            {
                Debug.LogWarning("Cannot load character appearance - CharacterCustomizer is null.");
                return;
            }

            if (SaveManager.Instance == null)
            {
                Debug.LogWarning("[PlayerSpawner] SaveManager not found.");
                return;
            }

            // Use in-memory save data directly so new game data is available even before
            // the first write to disk completes.
            SaveData saveData = SaveManager.Instance.GetCurrentSaveData();

            if (saveData.playerCharacter != null && !string.IsNullOrEmpty(saveData.playerCharacter.playerName))
            {
                CharacterAppearanceData appearance = saveData.playerCharacter.ToCharacterAppearanceData();
                spawnedCustomizer.ApplyAppearance(appearance);

                Debug.Log($"Loaded character appearance for: {saveData.playerCharacter.playerName}");
            }
            else
            {
                Debug.Log("No character data found in save file. Using default appearance.");
            }
        }

        public GameObject GetSpawnedPlayer()
        {
            return spawnedPlayer;
        }

        public CharacterCustomizer GetSpawnedCustomizer()
        {
            return spawnedCustomizer;
        }

        public void SetSpawnPoint(Transform newSpawnPoint)
        {
            spawnPoint = newSpawnPoint;
        }
    }
}
