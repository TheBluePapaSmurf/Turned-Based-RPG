using UnityEngine;
using Soulcast.SaveSystem;
using Soulcast.CharacterCustomization;

namespace Soulcast.Combat.Player
{
    public class PlayerCombatAppearanceLoader : MonoBehaviour
    {
        [SerializeField] private CharacterCustomizer characterCustomizer;

        private void Start()
        {
            LoadPlayerAppearance();
        }

        private void LoadPlayerAppearance()
        {
            if (characterCustomizer == null)
            {
                Debug.LogWarning("[PlayerCombatAppearanceLoader] CharacterCustomizer is not assigned!");
                return;
            }

            if (SaveManager.Instance == null)
            {
                Debug.LogWarning("[PlayerCombatAppearanceLoader] SaveManager not found!");
                return;
            }

            SaveData saveData = SaveManager.Instance.GetCurrentSaveData();
            if (saveData?.playerCharacter == null)
            {
                Debug.LogWarning("[PlayerCombatAppearanceLoader] No player character data found in save!");
                return;
            }

            CharacterAppearanceData appearanceData = saveData.playerCharacter.ToCharacterAppearanceData();

            characterCustomizer.ApplyAppearance(appearanceData);

            Debug.Log($"[PlayerCombatAppearanceLoader] Loaded player appearance: Gender={appearanceData.gender}, Body={appearanceData.bodyIndex}, Head={appearanceData.headIndex}, Hair={appearanceData.hairIndex}");
        }

        private void OnValidate()
        {
            if (characterCustomizer == null)
            {
                characterCustomizer = GetComponent<CharacterCustomizer>();
            }
        }
    }
}
