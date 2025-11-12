using Soulcast.SaveSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.CharacterCustomization
{
    public class CharacterCustomizationUI : MonoBehaviour
    {
        [Header("Character Reference")]
        [SerializeField] private CharacterCustomizer characterCustomizer;

        [Header("Name Input Panel")]
        [SerializeField] private CharacterNameInputPanel nameInputPanel;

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
        [SerializeField] private Button confirmButton;

        private void OnEnable()
        {
            SetupButtonListeners();
            SetupNamePanelListeners();
            UpdateAllLabels();
        }

        private void OnDisable()
        {
            RemoveButtonListeners();
            RemoveNamePanelListeners();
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
            if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmButtonClicked);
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
            if (confirmButton != null) confirmButton.onClick.RemoveListener(OnConfirmButtonClicked);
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

        private void OnConfirmButtonClicked()
        {
            if (nameInputPanel != null)
            {
                nameInputPanel.ShowPanel();
            }
            else
            {
                Debug.LogWarning("Name Input Panel is not assigned!");
            }
        }

        private void OnNameConfirmed(string playerName)
        {
            CharacterAppearanceData finalAppearance = characterCustomizer.GetCurrentAppearance();
            Debug.Log($"Character creation confirmed: Name={playerName}, Gender={finalAppearance.gender}, Body={finalAppearance.bodyIndex}");

            FinalizeCharacterCreation(playerName, finalAppearance);
        }

        private void OnNameCancelled()
        {
            Debug.Log("Player cancelled name input, returning to character customization.");
        }

        private void FinalizeCharacterCreation(string playerName, CharacterAppearanceData appearance)
        {
            CharacterSaveHandler saveHandler = FindFirstObjectByType<CharacterSaveHandler>();

            if (saveHandler != null)
            {
                saveHandler.SaveCharacter(playerName, appearance);
                Debug.Log($"Character '{playerName}' created and saved successfully!");

                SceneTransitionManager.Instance.LoadFirstLevel();
            }
            else
            {
                Debug.LogWarning("CharacterSaveHandler not found in scene. Character not saved.");
                Debug.Log($"Character '{playerName}' created but not saved!");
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
