using UnityEngine;
using Soulcast.CharacterCustomization;
using Soulcast.Combat;

namespace Soulcast.SaveSystem
{
    public class CharacterSaveHandler : MonoBehaviour, ISaveable
    {
        [Header("References")]
        [SerializeField] private CharacterCustomizer characterCustomizer;

        [Header("Settings")]
        [SerializeField] private bool loadOnStart = false;

        private void Start()
        {
            if (loadOnStart)
            {
                LoadCharacter();
            }
        }

        private void OnEnable()
        {
            SaveManager.OnAfterLoad += OnSaveLoaded;
        }

        private void OnDisable()
        {
            SaveManager.OnAfterLoad -= OnSaveLoaded;
        }

        public void SaveCharacter(string playerName, CharacterAppearanceData appearance, CombatStyle combatStyle)
        {
            SaveData saveData = SaveManager.Instance.GetCurrentSaveData();
            
            if (saveData == null)
            {
                Debug.LogError("SaveData is null. SaveManager may not be initialized properly.");
                return;
            }
            
            saveData.playerCharacter = new PlayerCharacterData(playerName, appearance);
            saveData.playerCharacter.combatStyle = (int)combatStyle;

            SaveManager.Instance.SaveGame();

            Debug.Log($"Character saved: {playerName}, Combat Style: {combatStyle}");
        }

        public void LoadCharacter()
        {
            if (characterCustomizer == null)
            {
                Debug.LogWarning("CharacterCustomizer reference is missing.");
                return;
            }

            if (!SaveManager.Instance.SaveExists())
            {
                Debug.Log("No saved character found.");
                return;
            }

            SaveData saveData = SaveManager.Instance.GetCurrentSaveData();

            if (saveData.playerCharacter != null && !string.IsNullOrEmpty(saveData.playerCharacter.playerName))
            {
                CharacterAppearanceData appearance = saveData.playerCharacter.ToCharacterAppearanceData();
                characterCustomizer.ApplyAppearance(appearance);

                Debug.Log($"Character loaded: {saveData.playerCharacter.playerName}");
            }
            else
            {
                Debug.Log("No character data found in save file.");
            }
        }

        public string GetSavedPlayerName()
        {
            if (SaveManager.Instance.SaveExists())
            {
                SaveData saveData = SaveManager.Instance.GetCurrentSaveData();
                return saveData.playerCharacter?.playerName ?? "";
            }
            return "";
        }

        public CharacterAppearanceData GetSavedAppearance()
        {
            if (SaveManager.Instance.SaveExists())
            {
                SaveData saveData = SaveManager.Instance.GetCurrentSaveData();
                return saveData.playerCharacter?.ToCharacterAppearanceData() ?? new CharacterAppearanceData();
            }
            return new CharacterAppearanceData();
        }

        public bool HasSavedCharacter()
        {
            if (!SaveManager.Instance.SaveExists()) return false;

            SaveData saveData = SaveManager.Instance.GetCurrentSaveData();
            return saveData.playerCharacter != null && !string.IsNullOrEmpty(saveData.playerCharacter.playerName);
        }

        public void SaveState(SaveData saveData)
        {
            // During a new game the character data is written explicitly by CharacterCustomizationUI.
            // Skipping here prevents a stale CharacterCustomizer state from overwriting it.
            if (SaveManager.Instance != null && SaveManager.Instance.IsNewGame)
            {
                Debug.Log("[CharacterSaveHandler] Skipping SaveState during new game setup.");
                return;
            }

            if (characterCustomizer != null)
            {
                CharacterAppearanceData appearance = characterCustomizer.GetCurrentAppearance();
                string playerName = GetSavedPlayerName();

                // Preserve the existing combatStyle so it is not reset to default during auto-saves.
                int existingCombatStyle = saveData.playerCharacter?.combatStyle ?? 0;

                saveData.playerCharacter = new PlayerCharacterData(playerName, appearance);
                saveData.playerCharacter.combatStyle = existingCombatStyle;
            }
        }

        public void LoadState(SaveData saveData)
        {
            if (characterCustomizer != null && saveData.playerCharacter != null)
            {
                CharacterAppearanceData appearance = saveData.playerCharacter.ToCharacterAppearanceData();
                characterCustomizer.ApplyAppearance(appearance);
            }
        }

        private void OnSaveLoaded()
        {
            if (loadOnStart)
            {
                LoadCharacter();
            }
        }

        public void SetCharacterCustomizer(CharacterCustomizer customizer)
        {
            characterCustomizer = customizer;
        }
    }
}
