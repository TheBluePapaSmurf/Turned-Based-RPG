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

            Debug.Log("Player spawned successfully.");
            return spawnedPlayer;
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

            if (!SaveManager.Instance.SaveExists())
            {
                Debug.Log("No saved character found. Using default appearance.");
                return;
            }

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
