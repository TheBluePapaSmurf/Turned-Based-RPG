using Soulcast.SaveSystem;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.CharacterCustomization
{
    public class CharacterCustomizationUI : MonoBehaviour
    {
        [Header("Character Reference")]
        [SerializeField] private CharacterCustomizer characterCustomizer;

        [Header("Player Combat Prefab")]
        [SerializeField] 
        [Tooltip("Optional: If not assigned, will load from Resources/Prefabs/Combat/PlayerCombat")]
        private GameObject playerCombatPrefab;
        
        [Header("Combat Style Skill Set")]
        [SerializeField] private CombatStyleSkillSet combatStyleSkillSet;
        
        [Header("Portrait Capture")]
        [SerializeField] private CharacterPortraitCapture portraitCapture;

        [Header("Name Input Panel")]
        [SerializeField] private CharacterNameInputPanel nameInputPanel;
        
        [Header("Combat Style Selection")]
        [SerializeField] private CombatStyleSelectionPanel combatStylePanel;
        
        [Header("Player Monster Selection")]
        [SerializeField] private PlayerMonsterSelectionPanel monsterSelectionPanel;
        [SerializeField] private GameObject appearancePanel;
        [SerializeField] private GameObject combatStylePanelObject;
        [SerializeField] private GameObject monsterPanel;

        [Header("Gender Selection")]
        [SerializeField] private Button maleButton;
        [SerializeField] private Button femaleButton;
        [SerializeField] private TextMeshProUGUI genderLabel;

        [Header("Body Customization")]
        [SerializeField] private Button bodyPreviousButton;
        [SerializeField] private Button bodyNextButton;
        [SerializeField] private TextMeshProUGUI bodyLabel;

        [Header("Head Customization")]
        [SerializeField] private Button headPreviousButton;
        [SerializeField] private Button headNextButton;
        [SerializeField] private TextMeshProUGUI headLabel;

        [Header("Hair Customization")]
        [SerializeField] private Button hairPreviousButton;
        [SerializeField] private Button hairNextButton;
        [SerializeField] private TextMeshProUGUI hairLabel;

        [Header("Eyes Customization")]
        [SerializeField] private Button eyesPreviousButton;
        [SerializeField] private Button eyesNextButton;
        [SerializeField] private TextMeshProUGUI eyesLabel;

        [Header("Mouth Customization")]
        [SerializeField] private Button mouthPreviousButton;
        [SerializeField] private Button mouthNextButton;
        [SerializeField] private TextMeshProUGUI mouthLabel;

        [Header("Other Buttons")]
        [SerializeField] private Button randomizeButton;
        [SerializeField] private Button confirmAppearanceButton;
        [SerializeField] private Button confirmMonsterButton;
        [SerializeField] private Button backButton;
        
        private CharacterAppearanceData savedAppearance;
        private CombatStyle savedCombatStyle;
        private string savedPlayerName;
        private enum CreationStep { Appearance, CombatStyle, MonsterSelection, NameInput, Complete }
        private CreationStep currentStep = CreationStep.Appearance;

        private void OnEnable()
        {
            SetupButtonListeners();
            SetupNamePanelListeners();
            SetupCombatStylePanelListeners();
            UpdateAllLabels();
            ShowStep(CreationStep.Appearance);
        }

        private void OnDisable()
        {
            RemoveButtonListeners();
            RemoveNamePanelListeners();
            RemoveCombatStylePanelListeners();
        }

        private void SetupButtonListeners()
        {
            if (maleButton != null) maleButton.onClick.AddListener(OnMaleButtonClicked);
            if (femaleButton != null) femaleButton.onClick.AddListener(OnFemaleButtonClicked);

            if (bodyPreviousButton != null) bodyPreviousButton.onClick.AddListener(() => OnBodyChanged(-1));
            if (bodyNextButton != null) bodyNextButton.onClick.AddListener(() => OnBodyChanged(1));

            if (headPreviousButton != null) headPreviousButton.onClick.AddListener(() => OnHeadChanged(-1));
            if (headNextButton != null) headNextButton.onClick.AddListener(() => OnHeadChanged(1));

            if (hairPreviousButton != null) hairPreviousButton.onClick.AddListener(() => OnHairChanged(-1));
            if (hairNextButton != null) hairNextButton.onClick.AddListener(() => OnHairChanged(1));

            if (eyesPreviousButton != null) eyesPreviousButton.onClick.AddListener(() => OnEyesChanged(-1));
            if (eyesNextButton != null) eyesNextButton.onClick.AddListener(() => OnEyesChanged(1));

            if (mouthPreviousButton != null) mouthPreviousButton.onClick.AddListener(() => OnMouthChanged(-1));
            if (mouthNextButton != null) mouthNextButton.onClick.AddListener(() => OnMouthChanged(1));

            if (randomizeButton != null) randomizeButton.onClick.AddListener(OnRandomizeButtonClicked);
            if (confirmAppearanceButton != null) confirmAppearanceButton.onClick.AddListener(OnConfirmAppearanceClicked);
            if (confirmMonsterButton != null) confirmMonsterButton.onClick.AddListener(OnConfirmMonsterClicked);
            if (backButton != null) backButton.onClick.AddListener(OnBackButtonClicked);
        }

        private void RemoveButtonListeners()
        {
            if (maleButton != null) maleButton.onClick.RemoveListener(OnMaleButtonClicked);
            if (femaleButton != null) femaleButton.onClick.RemoveListener(OnFemaleButtonClicked);

            if (bodyPreviousButton != null) bodyPreviousButton.onClick.RemoveAllListeners();
            if (bodyNextButton != null) bodyNextButton.onClick.RemoveAllListeners();

            if (headPreviousButton != null) headPreviousButton.onClick.RemoveAllListeners();
            if (headNextButton != null) headNextButton.onClick.RemoveAllListeners();

            if (hairPreviousButton != null) hairPreviousButton.onClick.RemoveAllListeners();
            if (hairNextButton != null) hairNextButton.onClick.RemoveAllListeners();

            if (eyesPreviousButton != null) eyesPreviousButton.onClick.RemoveAllListeners();
            if (eyesNextButton != null) eyesNextButton.onClick.RemoveAllListeners();

            if (mouthPreviousButton != null) mouthPreviousButton.onClick.RemoveAllListeners();
            if (mouthNextButton != null) mouthNextButton.onClick.RemoveAllListeners();

            if (randomizeButton != null) randomizeButton.onClick.RemoveListener(OnRandomizeButtonClicked);
            if (confirmAppearanceButton != null) confirmAppearanceButton.onClick.RemoveListener(OnConfirmAppearanceClicked);
            if (confirmMonsterButton != null) confirmMonsterButton.onClick.RemoveListener(OnConfirmMonsterClicked);
            if (backButton != null) backButton.onClick.RemoveListener(OnBackButtonClicked);
        }

        private void SetupNamePanelListeners()
        {
            if (nameInputPanel != null)
            {
                nameInputPanel.onNameConfirmed.AddListener(OnNameConfirmed);
                nameInputPanel.onNameCancelled.AddListener(OnNameCancelled);
            }
        }

        private void RemoveNamePanelListeners()
        {
            if (nameInputPanel != null)
            {
                nameInputPanel.onNameConfirmed.RemoveListener(OnNameConfirmed);
                nameInputPanel.onNameCancelled.RemoveListener(OnNameCancelled);
            }
        }

        private void SetupCombatStylePanelListeners()
        {
            if (combatStylePanel != null)
            {
                combatStylePanel.OnStyleConfirmed += OnCombatStyleConfirmed;
                combatStylePanel.OnStyleSelected += OnCombatStyleSelected;
            }
        }

        private void RemoveCombatStylePanelListeners()
        {
            if (combatStylePanel != null)
            {
                combatStylePanel.OnStyleConfirmed -= OnCombatStyleConfirmed;
                combatStylePanel.OnStyleSelected -= OnCombatStyleSelected;
            }
        }

        private void OnMaleButtonClicked()
        {
            characterCustomizer.SetGender(GenderType.Male);
            UpdateAllLabels();
        }

        private void OnFemaleButtonClicked()
        {
            characterCustomizer.SetGender(GenderType.Female);
            UpdateAllLabels();
        }

        private void OnBodyChanged(int direction)
        {
            characterCustomizer.CycleBody(direction);
            UpdateBodyLabel();
        }

        private void OnHeadChanged(int direction)
        {
            characterCustomizer.CycleHead(direction);
            UpdateHeadLabel();
        }

        private void OnHairChanged(int direction)
        {
            characterCustomizer.CycleHair(direction);
            UpdateHairLabel();
        }

        private void OnEyesChanged(int direction)
        {
            characterCustomizer.CycleEyes(direction);
            UpdateEyesLabel();
        }

        private void OnMouthChanged(int direction)
        {
            characterCustomizer.CycleMouth(direction);
            UpdateMouthLabel();
        }

        private void OnRandomizeButtonClicked()
        {
            characterCustomizer.RandomizeAppearance();
            UpdateAllLabels();
        }

        private void OnConfirmAppearanceClicked()
        {
            savedAppearance = characterCustomizer.GetCurrentAppearance();
            ShowStep(CreationStep.MonsterSelection);
        }

        private void OnCombatStyleConfirmed(CombatStyle style)
        {
            savedCombatStyle = style;
            savedAppearance = characterCustomizer.GetCurrentAppearance();
            Debug.Log($"[CharacterCustomizationUI] Combat style confirmed: {style}");
            Debug.Log($"[CharacterCustomizationUI] Weapon indices saved - Sword:{savedAppearance.swordIndex}, Shield:{savedAppearance.shieldIndex}, Spear:{savedAppearance.spearIndex}, Bow:{savedAppearance.bowIndex}, Wand:{savedAppearance.wandIndex}");
            ShowStep(CreationStep.NameInput);
        }

        private void OnCombatStyleSelected(CombatStyle style)
        {
            if (characterCustomizer != null)
            {
                characterCustomizer.SetWeaponsByCombatStyle(style);
            }
        }
        
        private void OnConfirmMonsterClicked()
        {
            if (monsterSelectionPanel == null)
            {
                Debug.LogError("Monster selection panel is not assigned!");
                return;
            }

            if (!monsterSelectionPanel.HasValidSelection())
            {
                Debug.LogWarning("⚠️ Selecteer eerst een element voordat je doorgaat!");
                return;
            }

            ShowStep(CreationStep.CombatStyle);
        }
        
        private void OnBackButtonClicked()
        {
            if (currentStep == CreationStep.MonsterSelection)
            {
                ShowStep(CreationStep.Appearance);
            }
            else if (currentStep == CreationStep.CombatStyle)
            {
                ShowStep(CreationStep.MonsterSelection);
            }
            else if (currentStep == CreationStep.NameInput)
            {
                ShowStep(CreationStep.CombatStyle);
            }
        }

        private void ShowStep(CreationStep step)
        {
            currentStep = step;
            
            if (appearancePanel != null) appearancePanel.SetActive(step == CreationStep.Appearance);
            if (combatStylePanelObject != null) combatStylePanelObject.SetActive(step == CreationStep.CombatStyle);
            if (monsterPanel != null) monsterPanel.SetActive(step == CreationStep.MonsterSelection);
            
            if (combatStylePanel != null)
            {
                if (step == CreationStep.CombatStyle)
                {
                    combatStylePanel.ShowPanel();
                }
                else
                {
                    combatStylePanel.HidePanel();
                }
            }
            
            if (nameInputPanel != null)
            {
                if (step == CreationStep.NameInput)
                {
                    nameInputPanel.ShowPanel();
                }
                else
                {
                    nameInputPanel.HidePanel();
                }
            }
            
            if (backButton != null)
            {
                bool showBackButton = step == CreationStep.CombatStyle || step == CreationStep.MonsterSelection || step == CreationStep.NameInput;
                backButton.gameObject.SetActive(showBackButton);
            }
        }

        private void OnNameConfirmed(string playerName)
        {
            savedPlayerName = playerName;
            Debug.Log($"Character creation confirmed: Name={playerName}, Gender={savedAppearance.gender}, CombatStyle={savedCombatStyle}");

            CapturePortraitAndFinalize(playerName, savedAppearance, savedCombatStyle);
        }
        
        private void CapturePortraitAndFinalize(string playerName, CharacterAppearanceData appearance, CombatStyle combatStyle)
        {
            if (portraitCapture == null)
            {
                Debug.LogWarning("[CharacterCustomizationUI] PortraitCapture not assigned, proceeding without portrait.");
                FinalizeCharacterCreation(playerName, appearance, combatStyle, null);
                return;
            }

            if (characterCustomizer != null)
            {
                portraitCapture.SetCharacterTarget(characterCustomizer.transform);
            }

            portraitCapture.onPortraitCaptured.RemoveAllListeners();
            portraitCapture.onPortraitCaptured.AddListener((sprite) =>
            {
                FinalizeCharacterCreation(playerName, appearance, combatStyle, sprite);
            });

            portraitCapture.CapturePortrait();
        }

        private void OnNameCancelled()
        {
            Debug.Log("Player cancelled name input, returning to monster selection.");
            ShowStep(CreationStep.MonsterSelection);
        }

        private void FinalizeCharacterCreation(string playerName, CharacterAppearanceData appearance, CombatStyle combatStyle, Sprite portrait)
        {
            var playerCharacterModule = PlayerCharacterSaveModule.Instance;

            if (playerCharacterModule != null)
            {
                playerCharacterModule.SaveCharacter(playerName, appearance, combatStyle);
                Debug.Log($"Character '{playerName}' saved successfully!");
            }

            if (monsterSelectionPanel != null && monsterSelectionPanel.HasValidSelection())
            {
                CreatePlayerMonster(playerName, appearance, combatStyle, portrait);
            }
            else
            {
                Debug.LogWarning("Monster selectie niet compleet!");
            }

            SceneTransitionManager.Instance.LoadFirstLevel();
        }

        private void CreatePlayerMonster(string playerName, CharacterAppearanceData appearance, CombatStyle combatStyle, Sprite portrait)
        {
            ElementData selectedElement = monsterSelectionPanel.GetSelectedElement();
            MonsterRole selectedRole = monsterSelectionPanel.GetSelectedRole();
            int selectedStars = monsterSelectionPanel.GetSelectedStars();

            MonsterData playerMonsterData = PlayerMonsterFactory.CreatePlayerMonsterData(
                playerName,
                appearance,
                selectedElement,
                selectedRole,
                selectedStars
            );

            if (portrait != null)
            {
                PlayerPortraitManager.SavePortrait(portrait);
                Debug.Log($"[CharacterCustomizationUI] Portrait saved to persistent storage for {playerName}");
            }

            RuntimeAnimatorController animatorController = PlayerMonsterFactory.GetAnimatorForCombatStyle(combatStyle);
            
            // Load PlayerCombat prefab from Resources if not assigned in Inspector
            GameObject combatPrefab = playerCombatPrefab;
            if (combatPrefab == null)
            {
                combatPrefab = PlayerMonsterFactory.LoadPlayerCombatPrefab();
            }
            
            if (combatPrefab != null)
            {
                PlayerMonsterFactory.AssignPlayerVisuals(
                    playerMonsterData,
                    portrait: portrait,
                    modelPrefab: combatPrefab,
                    animator: animatorController
                );
                
                if (portrait != null)
                {
                    Debug.Log($"[CharacterCustomizationUI] Assigned runtime portrait to {playerName}");
                }
                
                if (animatorController != null)
                {
                    Debug.Log($"[CharacterCustomizationUI] Assigned {combatStyle} animator controller to {playerName}");
                }
                
                Debug.Log($"[CharacterCustomizationUI] Assigned PlayerCombatPrefab to {playerName}");
            }
            else
            {
                Debug.LogError("[CharacterCustomizationUI] PlayerCombatPrefab could not be loaded! Check Inspector assignment or Resources folder.");
            }
            
            if (combatStyleSkillSet != null)
            {
                PlayerMonsterFactory.AssignSkillsByCombatStyle(playerMonsterData, combatStyle, combatStyleSkillSet);
            }
            else
            {
                Debug.LogWarning("[CharacterCustomizationUI] CombatStyleSkillSet is not assigned in Inspector!");
            }

            SerializablePlayerMonsterData serializedMonster = PlayerMonsterFactory.SerializePlayerMonster(playerMonsterData);
            
            var playerCharacterModule = PlayerCharacterSaveModule.Instance;
            if (playerCharacterModule != null && serializedMonster != null)
            {
                playerCharacterModule.SetPlayerMonsterData(serializedMonster);
                SaveManager.Instance.SaveGame();
                Debug.Log($"[CharacterCustomizationUI] Player monster data serialized and saved for {playerName}");
            }
            else
            {
                Debug.LogError("[CharacterCustomizationUI] PlayerCharacterSaveModule not found or serialization failed!");
            }

            MonsterInstance playerInstance = new MonsterInstance(
                playerMonsterData,
                level: 1,
                stars: selectedStars,
                isEnemy: false,
                chapterId: 0,
                existingInstanceId: null,
                isPlayerCharacter: true
            );

            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.AddMonster(playerMonsterData, level: 1, stars: selectedStars, isPlayerCharacter: true);
                Debug.Log($"[CharacterCustomizationUI] Player monster '{playerName}' added to inventory!");
            }
            else
            {
                Debug.LogError("[CharacterCustomizationUI] InventoryManager not found! Player monster not added.");
            }
        }

        private void UpdateAllLabels()
        {
            UpdateGenderLabel();
            UpdateBodyLabel();
            UpdateHeadLabel();
            UpdateHairLabel();
            UpdateEyesLabel();
            UpdateMouthLabel();
        }

        private void UpdateGenderLabel()
        {
            if (genderLabel != null && characterCustomizer != null)
            {
                CharacterAppearanceData appearance = characterCustomizer.GetCurrentAppearance();
                genderLabel.text = appearance.gender.ToString();
            }
        }

        private void UpdateBodyLabel()
        {
            if (bodyLabel != null && characterCustomizer != null)
            {
                CharacterAppearanceData appearance = characterCustomizer.GetCurrentAppearance();
                bodyLabel.text = $"Body {appearance.bodyIndex + 1}";
            }
        }

        private void UpdateHeadLabel()
        {
            if (headLabel != null && characterCustomizer != null)
            {
                CharacterAppearanceData appearance = characterCustomizer.GetCurrentAppearance();
                headLabel.text = $"Head {appearance.headIndex + 1}";
            }
        }

        private void UpdateHairLabel()
        {
            if (hairLabel != null && characterCustomizer != null)
            {
                CharacterAppearanceData appearance = characterCustomizer.GetCurrentAppearance();
                hairLabel.text = $"Hair {appearance.hairIndex + 1}";
            }
        }

        private void UpdateEyesLabel()
        {
            if (eyesLabel != null && characterCustomizer != null)
            {
                CharacterAppearanceData appearance = characterCustomizer.GetCurrentAppearance();
                eyesLabel.text = $"Eyes {appearance.eyeIndex + 1}";
            }
        }

        private void UpdateMouthLabel()
        {
            if (mouthLabel != null && characterCustomizer != null)
            {
                CharacterAppearanceData appearance = characterCustomizer.GetCurrentAppearance();
                mouthLabel.text = $"Mouth {appearance.mouthIndex + 1}";
            }
        }

        public void SetCharacterCustomizer(CharacterCustomizer customizer)
        {
            characterCustomizer = customizer;
            UpdateAllLabels();
        }
    }
}
