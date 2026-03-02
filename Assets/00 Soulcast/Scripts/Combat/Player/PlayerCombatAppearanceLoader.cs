using UnityEngine;
using Soulcast.SaveSystem;
using Soulcast.CharacterCustomization;

namespace Soulcast.Combat.Player
{
    public class PlayerCombatAppearanceLoader : MonoBehaviour
    {
        [SerializeField] private CharacterCustomizer characterCustomizer;
        [SerializeField] private Animator animator;

        private void Start()
        {
            LoadPlayerAppearanceAndStyle();
        }

        private void LoadPlayerAppearanceAndStyle()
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

            CombatStyle combatStyle = (CombatStyle)saveData.playerCharacter.combatStyle;
            LoadCombatStyleAnimator(combatStyle);

            Debug.Log($"[PlayerCombatAppearanceLoader] Loaded player appearance: Gender={appearanceData.gender}, Body={appearanceData.bodyIndex}, Head={appearanceData.headIndex}, Hair={appearanceData.hairIndex}, CombatStyle={combatStyle}");
        }

        private void LoadCombatStyleAnimator(CombatStyle style)
        {
            if (animator == null)
            {
                Debug.LogWarning("[PlayerCombatAppearanceLoader] Animator is not assigned!");
                return;
            }

            // First try CombatStyleData (initialized from CombatStyleDatabase asset).
            RuntimeAnimatorController animatorController = CombatStyleData.GetAnimatorForStyle(style);

            // Fallback: load directly from Resources using the same paths as PlayerMonsterFactory.
            if (animatorController == null)
            {
                string resourcePath = style switch
                {
                    CombatStyle.Knight    => "Animator/Player/CombatStyles/SwordAndShieldStance",
                    CombatStyle.Berserker => "Animator/Player/CombatStyles/THS_Stance",
                    CombatStyle.Assassin  => "Animator/Player/CombatStyles/DoubleSwordStance",
                    CombatStyle.Ranger    => "Animator/Player/CombatStyles/BowAndArrowStance",
                    CombatStyle.Wizard    => "Animator/Player/CombatStyles/MagicWandStance",
                    CombatStyle.Lancer    => "Animator/Player/CombatStyles/SpearStance",
                    _                     => null
                };

                if (!string.IsNullOrEmpty(resourcePath))
                {
                    animatorController = Resources.Load<RuntimeAnimatorController>(resourcePath);

                    if (animatorController == null)
                    {
                        Debug.LogError($"[PlayerCombatAppearanceLoader] Resources fallback failed for style '{style}' at path: {resourcePath}");
                    }
                    else
                    {
                        Debug.Log($"[PlayerCombatAppearanceLoader] Loaded animator via Resources fallback for style: {style}");
                    }
                }
            }

            if (animatorController != null)
            {
                animator.runtimeAnimatorController = animatorController;
                Debug.Log($"[PlayerCombatAppearanceLoader] Assigned animator for style: {style}");
            }
            else
            {
                Debug.LogWarning($"[PlayerCombatAppearanceLoader] No animator controller found for style: {style}");
            }
        }

        private void OnValidate()
        {
            if (characterCustomizer == null)
            {
                characterCustomizer = GetComponent<CharacterCustomizer>();
            }
            
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
        }
    }
}
