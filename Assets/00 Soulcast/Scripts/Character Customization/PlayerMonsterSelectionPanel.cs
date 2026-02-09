using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using System.Collections.Generic;

namespace Soulcast.CharacterCustomization
{
    public class PlayerMonsterSelectionPanel : MonoBehaviour
    {
        [Header("Element Data")]
        [SerializeField] private List<ElementData> availableElements;

        [Header("UI References")]
        [SerializeField] private TMP_Dropdown roleDropdown;
        [SerializeField] private Transform elementButtonContainer;
        [SerializeField] private Button elementButtonPrefab;
        [SerializeField] private TextMeshProUGUI selectedElementText;
        [SerializeField] private TextMeshProUGUI selectedRoleText;
        [SerializeField] private Button decreaseStarsButton;
        [SerializeField] private Button increaseStarsButton;
        [SerializeField] private TextMeshProUGUI starsText;
        [SerializeField] private TextMeshProUGUI statsPreviewText;

        [Header("Star Configuration")]
        [SerializeField] private int minStars = 2;
        [SerializeField] private int maxStars = 3;

        [Header("Events")]
        public UnityEvent<ElementData> onElementSelected;
        public UnityEvent<MonsterRole> onRoleSelected;
        public UnityEvent<int> onStarsChanged;

        private ElementData selectedElement;
        private MonsterRole selectedRole = MonsterRole.Hybrid;
        private int currentStars = 2;
        private List<Button> elementButtons = new List<Button>();

        private void Start()
        {
            SetupRoleDropdown();
            SetupElementButtons();
            SetupStarButtons();
            UpdateDisplay();
        }

        private void SetupRoleDropdown()
        {
            if (roleDropdown == null) return;

            roleDropdown.ClearOptions();
            List<string> roleNames = new List<string>();

            foreach (MonsterRole role in System.Enum.GetValues(typeof(MonsterRole)))
            {
                roleNames.Add(GetDutchRoleName(role));
            }

            roleDropdown.AddOptions(roleNames);
            roleDropdown.value = (int)selectedRole;
            roleDropdown.onValueChanged.AddListener(OnRoleChanged);
        }

        private void SetupElementButtons()
        {
            if (elementButtonContainer == null || elementButtonPrefab == null) return;
            if (availableElements == null || availableElements.Count == 0)
            {
                Debug.LogWarning("[PlayerMonsterSelectionPanel] Geen availableElements toegewezen in Inspector!");
                return;
            }

            foreach (var element in availableElements)
            {
                if (element == null) continue;

                Button btn = Instantiate(elementButtonPrefab, elementButtonContainer);
                
                Image btnImage = btn.GetComponent<Image>();
                if (btnImage != null)
                {
                    if (element.Icon != null)
                    {
                        btnImage.sprite = element.Icon;
                    }
                }

                ElementData capturedElement = element;
                btn.onClick.AddListener(() => SelectElement(capturedElement));

                elementButtons.Add(btn);
            }
        }

        private void SetupStarButtons()
        {
            if (decreaseStarsButton != null)
            {
                decreaseStarsButton.onClick.AddListener(() => ChangeStars(-1));
            }

            if (increaseStarsButton != null)
            {
                increaseStarsButton.onClick.AddListener(() => ChangeStars(1));
            }
        }

        public void SelectElement(ElementData element)
        {
            selectedElement = element;
            UpdateDisplay();
            onElementSelected?.Invoke(element);
        }

        private void OnRoleChanged(int index)
        {
            selectedRole = (MonsterRole)index;
            UpdateDisplay();
            onRoleSelected?.Invoke(selectedRole);
        }

        private void ChangeStars(int delta)
        {
            int newStars = Mathf.Clamp(currentStars + delta, minStars, maxStars);
            if (newStars != currentStars)
            {
                currentStars = newStars;
                UpdateDisplay();
                onStarsChanged?.Invoke(currentStars);
            }
        }

        private void UpdateDisplay()
        {
            if (selectedElementText != null)
            {
                selectedElementText.text = selectedElement != null ? $"Element: {selectedElement.ElementName}" : "Element: Geen";
            }

            if (selectedRoleText != null)
            {
                selectedRoleText.text = $"Rol: {GetDutchRoleName(selectedRole)}";
            }

            if (starsText != null)
            {
                string stars = "";
                for (int i = 0; i < currentStars; i++)
                {
                    stars += "⭐";
                }
                starsText.text = stars;
            }

            if (decreaseStarsButton != null)
            {
                decreaseStarsButton.interactable = currentStars > minStars;
            }

            if (increaseStarsButton != null)
            {
                increaseStarsButton.interactable = currentStars < maxStars;
            }

            UpdateStatsPreview();
        }

        private void UpdateStatsPreview()
        {
            if (statsPreviewText == null) return;

            BaseStats previewStats = MonsterStatGenerator.GenerateStatsForRole(selectedRole, currentStars);
            
            statsPreviewText.text = $"<b>Statistieken Voorbeeld:</b>\n" +
                                   $"HP: {previewStats.healthPoints}\n" +
                                   $"ATK: {previewStats.attack}\n" +
                                   $"DEF: {previewStats.defense}\n" +
                                   $"SPD: {previewStats.speed}\n" +
                                   $"CRIT Rate: {previewStats.criticalRate}%\n" +
                                   $"CRIT DMG: {previewStats.criticalDamage}%\n" +
                                   $"ACC: {previewStats.accuracy}%\n" +
                                   $"RES: {previewStats.resistance}%";
        }

        private string GetDutchRoleName(MonsterRole role)
        {
            return role switch
            {
                MonsterRole.Attacker => "Attacker",
                MonsterRole.Defender => "Defender",
                MonsterRole.Support => "Support",
                MonsterRole.Hybrid => "Hybrid",
                MonsterRole.HP => "Tank",
                MonsterRole.Assassin => "Assasin",
                _ => role.ToString()
            };
        }

        public ElementData GetSelectedElement() => selectedElement;
        public MonsterRole GetSelectedRole() => selectedRole;
        public int GetSelectedStars() => currentStars;

        public bool HasValidSelection()
        {
            return selectedElement != null;
        }
    }
}
