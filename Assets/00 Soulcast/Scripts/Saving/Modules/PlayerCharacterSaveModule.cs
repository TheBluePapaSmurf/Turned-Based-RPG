using UnityEngine;
using Soulcast.CharacterCustomization;
using Soulcast.Combat;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Handles saving and loading of the player character: appearance indexes, combat style,
    /// class, element, level stats, and the runtime-created player monster data.
    /// </summary>
    public class PlayerCharacterSaveModule : MonoBehaviour, ISaveModule
    {
        private static PlayerCharacterSaveModule instance;
        public static PlayerCharacterSaveModule Instance => instance;

        [Header("References")]
        [SerializeField] private CharacterCustomizer characterCustomizer;

        [Header("Settings")]
        [SerializeField] private bool loadOnStart;

        private PlayerCharacterSaveData currentData = new PlayerCharacterSaveData();

        public string SaveKey => GameStrings.SaveKeys.PlayerCharacter;

        /// <summary>
        /// Provides read access to the current player character data.
        /// </summary>
        public PlayerCharacterData CharacterData => currentData.characterData;

        /// <summary>
        /// Provides read access to the serialized player monster data.
        /// </summary>
        public SerializablePlayerMonsterData PlayerMonsterData => currentData.playerMonsterData;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(this);
                return;
            }
            instance = this;
        }

        private void Start()
        {
            if (loadOnStart)
            {
                ApplyCharacterAppearance();
            }
        }

        /// <summary>
        /// Captures the current character state and writes it to the save file.
        /// </summary>
        public void SaveToFile(string fileName)
        {
            CaptureCharacterState();

            ES3.Save(SaveKey, currentData, fileName);
            Debug.Log($"[PlayerCharacterSaveModule] Saved character: {currentData.characterData.playerName}, CombatStyle: {(CombatStyle)currentData.characterData.combatStyle}");
        }

        /// <summary>
        /// Reads player character data from file and caches it in memory.
        /// </summary>
        public void LoadFromFile(string fileName)
        {
            if (!ES3.KeyExists(SaveKey, fileName))
            {
                Debug.Log("[PlayerCharacterSaveModule] No saved player character data found.");
                return;
            }

            currentData = ES3.Load<PlayerCharacterSaveData>(SaveKey, fileName);
            if (currentData == null)
            {
                currentData = new PlayerCharacterSaveData();
                Debug.LogWarning("[PlayerCharacterSaveModule] Loaded data was null, using defaults.");
                return;
            }

            Debug.Log($"[PlayerCharacterSaveModule] Loaded character: {currentData.characterData?.playerName ?? "Unknown"}");
        }

        /// <summary>
        /// Resets player character data for a new game.
        /// </summary>
        public void ResetToDefault()
        {
            currentData = new PlayerCharacterSaveData();
            Debug.Log("[PlayerCharacterSaveModule] Player character data reset to default.");
        }

        /// <summary>
        /// Saves character appearance, combat style, and player monster data from the character creator.
        /// Called by CharacterCustomizationUI after character creation.
        /// </summary>
        public void SaveCharacter(string playerName, CharacterAppearanceData appearance, CombatStyle combatStyle)
        {
            currentData.characterData = new PlayerCharacterData(playerName, appearance);
            currentData.characterData.combatStyle = (int)combatStyle;

            Debug.Log($"[PlayerCharacterSaveModule] Character set: {playerName}, Combat Style: {combatStyle}");
        }

        /// <summary>
        /// Sets the serialized player monster data used to reconstruct the runtime monster.
        /// </summary>
        public void SetPlayerMonsterData(SerializablePlayerMonsterData monsterData)
        {
            currentData.playerMonsterData = monsterData;
            Debug.Log($"[PlayerCharacterSaveModule] Player monster data set: {monsterData?.monsterName ?? "null"}");
        }

        /// <summary>
        /// Applies the saved appearance to the CharacterCustomizer if available.
        /// </summary>
        public void ApplyCharacterAppearance()
        {
            if (characterCustomizer == null)
            {
                Debug.LogWarning("[PlayerCharacterSaveModule] CharacterCustomizer reference is missing.");
                return;
            }

            if (currentData.characterData == null || string.IsNullOrEmpty(currentData.characterData.playerName))
            {
                Debug.Log("[PlayerCharacterSaveModule] No character data to apply.");
                return;
            }

            CharacterAppearanceData appearance = currentData.characterData.ToCharacterAppearanceData();
            characterCustomizer.ApplyAppearance(appearance);
            Debug.Log($"[PlayerCharacterSaveModule] Applied appearance for: {currentData.characterData.playerName}");
        }

        /// <summary>
        /// Returns the saved player name.
        /// </summary>
        public string GetSavedPlayerName()
        {
            return currentData.characterData?.playerName ?? "";
        }

        /// <summary>
        /// Returns the saved appearance data.
        /// </summary>
        public CharacterAppearanceData GetSavedAppearance()
        {
            return currentData.characterData?.ToCharacterAppearanceData() ?? new CharacterAppearanceData();
        }

        /// <summary>
        /// Returns true if character data has been saved.
        /// </summary>
        public bool HasSavedCharacter()
        {
            return currentData.characterData != null
                && !string.IsNullOrEmpty(currentData.characterData.playerName);
        }

        /// <summary>
        /// Sets the CharacterCustomizer reference for runtime appearance application.
        /// </summary>
        public void SetCharacterCustomizer(CharacterCustomizer customizer)
        {
            characterCustomizer = customizer;
        }

        /// <summary>
        /// Captures the current character appearance from the customizer without overwriting
        /// explicit character data during new game setup.
        /// </summary>
        private void CaptureCharacterState()
        {
            if (SaveManager.Instance != null && SaveManager.Instance.IsNewGame)
            {
                Debug.Log("[PlayerCharacterSaveModule] Skipping capture during new game setup.");
                return;
            }

            if (characterCustomizer == null) return;

            CharacterAppearanceData appearance = characterCustomizer.GetCurrentAppearance();
            string existingName = currentData.characterData?.playerName ?? "";
            int existingCombatStyle = currentData.characterData?.combatStyle ?? 0;

            currentData.characterData = new PlayerCharacterData(existingName, appearance);
            currentData.characterData.combatStyle = existingCombatStyle;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }
}
