using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat;
using System;

namespace Soulcast.CharacterCustomization
{
    public class CombatStyleSelectionPanel : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI styleNameText;
        [SerializeField] private TextMeshProUGUI styleDescriptionText;
        [SerializeField] private TextMeshProUGUI rangeTypeText;
        [SerializeField] private TextMeshProUGUI speedModifierText;
        [SerializeField] private Button confirmButton;

        [Header("Style Buttons")]
        [SerializeField] private Button knightButton;
        [SerializeField] private Button berserkerButton;
        [SerializeField] private Button assassinButton;
        [SerializeField] private Button rangerButton;
        [SerializeField] private Button wizardButton;
        [SerializeField] private Button lancerButton;

        [Header("Combat Style Database")]
        [SerializeField] private CombatStyleDatabase styleDatabase;

        private CombatStyle selectedStyle = CombatStyle.Knight;
        private Button[] styleButtons;

        public event Action<CombatStyle> OnStyleConfirmed;
        public event Action<CombatStyle> OnStyleSelected;

        private void Awake()
        {
            styleButtons = new Button[]
            {
                knightButton,
                berserkerButton,
                assassinButton,
                rangerButton,
                wizardButton,
                lancerButton
            };

            SetupButtons();
        }

        private void SetupButtons()
        {
            if (knightButton != null)
                knightButton.onClick.AddListener(() => SelectStyle(CombatStyle.Knight));
            
            if (berserkerButton != null)
                berserkerButton.onClick.AddListener(() => SelectStyle(CombatStyle.Berserker));
            
            if (assassinButton != null)
                assassinButton.onClick.AddListener(() => SelectStyle(CombatStyle.Assassin));
            
            if (rangerButton != null)
                rangerButton.onClick.AddListener(() => SelectStyle(CombatStyle.Ranger));
            
            if (wizardButton != null)
                wizardButton.onClick.AddListener(() => SelectStyle(CombatStyle.Wizard));
            
            if (lancerButton != null)
                lancerButton.onClick.AddListener(() => SelectStyle(CombatStyle.Lancer));

            if (confirmButton != null)
                confirmButton.onClick.AddListener(ConfirmSelection);
        }

        public void ShowPanel()
        {
            if (panel != null)
            {
                panel.SetActive(true);
            }

            if (titleText != null)
            {
                titleText.text = "Klasse Selectie";
            }

            SelectStyle(CombatStyle.Knight);
        }

        public void HidePanel()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        private void SelectStyle(CombatStyle style)
        {
            selectedStyle = style;
            OnStyleSelected?.Invoke(selectedStyle);
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (styleNameText != null)
            {
                styleNameText.text = CombatStyleData.GetDisplayName(selectedStyle);
            }

            if (styleDescriptionText != null)
            {
                styleDescriptionText.text = CombatStyleData.GetDescription(selectedStyle);
            }

            if (rangeTypeText != null)
            {
                string rangeType = CombatStyleData.GetRangeType(selectedStyle);
                rangeTypeText.text = $"Bereik: {rangeType}";
            }

            if (speedModifierText != null)
            {
                float speedMod = CombatStyleData.GetMoveSpeedModifier(selectedStyle);
                string speedText = speedMod > 1f ? $"+{(speedMod - 1f) * 100f:F0}%" : 
                                   speedMod < 1f ? $"-{(1f - speedMod) * 100f:F0}%" : "Normaal";
                speedModifierText.text = $"Snelheid: {speedText}";
            }

            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            int selectedIndex = (int)selectedStyle;

            for (int i = 0; i < styleButtons.Length; i++)
            {
                if (styleButtons[i] != null)
                {
                    ColorBlock colors = styleButtons[i].colors;
                    
                    if (i == selectedIndex)
                    {
                        colors.normalColor = new Color(0.8f, 0.8f, 0.2f);
                    }
                    else
                    {
                        colors.normalColor = Color.white;
                    }
                    
                    styleButtons[i].colors = colors;
                }
            }
        }

        private void ConfirmSelection()
        {
            OnStyleConfirmed?.Invoke(selectedStyle);
            Debug.Log($"[CombatStyleSelectionPanel] Confirmed combat style: {selectedStyle}");
        }

        public CombatStyle GetSelectedStyle()
        {
            return selectedStyle;
        }

        public void SetSelectedStyle(CombatStyle style)
        {
            SelectStyle(style);
        }
    }
}
