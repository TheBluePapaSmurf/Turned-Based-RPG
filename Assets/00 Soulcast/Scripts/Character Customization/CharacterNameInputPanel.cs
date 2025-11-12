using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

namespace Soulcast.CharacterCustomization
{
    public class CharacterNameInputPanel : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_InputField nameInputField;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;
        [SerializeField] private TextMeshProUGUI errorMessageText;

        [Header("Name Validation")]
        [SerializeField] private int minNameLength = 3;
        [SerializeField] private int maxNameLength = 20;

        [Header("Events")]
        public UnityEvent<string> onNameConfirmed;
        public UnityEvent onNameCancelled;

        private string currentPlayerName = "";

        private void Awake()
        {
            gameObject.SetActive(false);
            SetupButtonListeners();
            HideErrorMessage();
        }

        private void OnDestroy()
        {
            RemoveButtonListeners();
        }

        private void SetupButtonListeners()
        {
            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(OnConfirmClicked);
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.AddListener(OnCancelClicked);
            }

            if (nameInputField != null)
            {
                nameInputField.onValueChanged.AddListener(OnNameInputChanged);
            }
        }

        private void RemoveButtonListeners()
        {
            if (confirmButton != null)
            {
                confirmButton.onClick.RemoveListener(OnConfirmClicked);
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveListener(OnCancelClicked);
            }

            if (nameInputField != null)
            {
                nameInputField.onValueChanged.RemoveListener(OnNameInputChanged);
            }
        }

        public void ShowPanel()
        {
            gameObject.SetActive(true);

            if (nameInputField != null)
            {
                nameInputField.text = "";
                nameInputField.Select();
                nameInputField.ActivateInputField();
            }

            HideErrorMessage();
        }

        public void HidePanel()
        {
            gameObject.SetActive(false);
            HideErrorMessage();
        }

        private void OnNameInputChanged(string inputText)
        {
            HideErrorMessage();
        }

        private void OnConfirmClicked()
        {
            if (nameInputField == null) return;

            string playerName = nameInputField.text.Trim();

            if (ValidateName(playerName, out string errorMessage))
            {
                currentPlayerName = playerName;
                onNameConfirmed?.Invoke(playerName);
                HidePanel();
            }
            else
            {
                ShowErrorMessage(errorMessage);
            }
        }

        private void OnCancelClicked()
        {
            onNameCancelled?.Invoke();
            HidePanel();
        }

        private bool ValidateName(string name, out string errorMessage)
        {
            if (string.IsNullOrEmpty(name))
            {
                errorMessage = "Name cannot be empty";
                return false;
            }

            if (name.Length < minNameLength)
            {
                errorMessage = $"Name must be at least {minNameLength} characters";
                return false;
            }

            if (name.Length > maxNameLength)
            {
                errorMessage = $"Name cannot exceed {maxNameLength} characters";
                return false;
            }

            if (ContainsInvalidCharacters(name))
            {
                errorMessage = "Name contains invalid characters";
                return false;
            }

            errorMessage = "";
            return true;
        }

        private bool ContainsInvalidCharacters(string name)
        {
            foreach (char c in name)
            {
                if (!char.IsLetterOrDigit(c) && c != ' ' && c != '_' && c != '-')
                {
                    return true;
                }
            }
            return false;
        }

        private void ShowErrorMessage(string message)
        {
            if (errorMessageText != null)
            {
                errorMessageText.text = message;
                errorMessageText.gameObject.SetActive(true);
            }
        }

        private void HideErrorMessage()
        {
            if (errorMessageText != null)
            {
                errorMessageText.gameObject.SetActive(false);
            }
        }

        public string GetPlayerName()
        {
            return currentPlayerName;
        }
    }
}
