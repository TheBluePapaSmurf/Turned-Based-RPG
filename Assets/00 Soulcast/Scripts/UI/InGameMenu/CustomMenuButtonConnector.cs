using UnityEngine;
using UnityEngine.UI;
using System;

namespace Soulcast.UI.InGameMenu
{
    public class CustomMenuButtonConnector : MonoBehaviour
    {
        [System.Serializable]
        public class ButtonPanelMapping
        {
            [Tooltip("De Unity button in de scene")]
            public Button button;
            
            [Tooltip("De panel ID die geopend moet worden (moet matchen met MenuPanelData.panelId)")]
            public string panelId;
            
            [Tooltip("Optionele display naam (voor debugging)")]
            public string displayName;
        }

        [Header("Button Mappings")]
        [Tooltip("Koppel alle buttons aan hun panel IDs")]
        public ButtonPanelMapping[] buttonMappings;

        private void Start()
        {
            ConnectButtons();
        }

        private void OnDestroy()
        {
            DisconnectButtons();
        }

        private void ConnectButtons()
        {
            if (buttonMappings == null) return;

            foreach (var mapping in buttonMappings)
            {
                if (mapping.button != null && !string.IsNullOrEmpty(mapping.panelId))
                {
                    mapping.button.onClick.AddListener(() => OnButtonClicked(mapping.panelId));
                }
            }

            Debug.Log($"[CustomMenuButtonConnector] Connected {buttonMappings.Length} buttons");
        }

        private void DisconnectButtons()
        {
            if (buttonMappings == null) return;

            foreach (var mapping in buttonMappings)
            {
                if (mapping.button != null)
                {
                    mapping.button.onClick.RemoveAllListeners();
                }
            }
        }

        private void OnButtonClicked(string panelId)
        {
            Debug.Log($"[CustomMenuButtonConnector] Button clicked for panel '{panelId}'.");
            
            if (InGameMenuManager.Instance != null)
            {
                InGameMenuManager.Instance.OpenPanel(panelId);
            }
            else
            {
                Debug.LogError("[CustomMenuButtonConnector] InGameMenuManager not found!");
            }
        }

        [ContextMenu("Auto-Find Buttons")]
        private void AutoFindButtons()
        {
            Button[] buttons = GetComponentsInChildren<Button>(true);
            buttonMappings = new ButtonPanelMapping[buttons.Length];

            for (int i = 0; i < buttons.Length; i++)
            {
                buttonMappings[i] = new ButtonPanelMapping
                {
                    button = buttons[i],
                    panelId = "",
                    displayName = buttons[i].gameObject.name
                };
            }

            Debug.Log($"[CustomMenuButtonConnector] Found {buttons.Length} buttons. Please set their panel IDs.");
        }
    }
}
