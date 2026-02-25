using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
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
            
            [Tooltip("Optioneel: GameObject dat aan/uit gezet moet worden")]
            public GameObject targetGameObject;
            
            [Tooltip("Optionele shortcut key (bijv. Key.I voor inventory)")]
            public Key shortcutKey = Key.None;
            
            [Tooltip("Optionele display naam (voor debugging)")]
            public string displayName;
        }

        [Header("Button Mappings")]
        [Tooltip("Koppel alle buttons aan hun panel IDs en/of GameObjects")]
        public ButtonPanelMapping[] buttonMappings;

        private void Start()
        {
            ConnectButtons();
        }

        private void Update()
        {
            CheckShortcuts();
            CheckEscapeKey();
        }

        private void OnDestroy()
        {
            DisconnectButtons();
        }

        private void CheckShortcuts()
        {
            if (buttonMappings == null) return;

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            foreach (var mapping in buttonMappings)
            {
                if (mapping.shortcutKey != Key.None && keyboard[mapping.shortcutKey].wasPressedThisFrame)
                {
                    HandleButtonAction(mapping);
                }
            }
        }

        private void CheckEscapeKey()
        {
            if (buttonMappings == null) return;

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            // Check if ESC was pressed
            if (keyboard[Key.Escape].wasPressedThisFrame)
            {
                // Find any active target GameObjects and deactivate them
                bool deactivatedAny = false;

                foreach (var mapping in buttonMappings)
                {
                    if (mapping.targetGameObject != null && mapping.targetGameObject.activeSelf)
                    {
                        mapping.targetGameObject.SetActive(false);
                        Debug.Log($"[CustomMenuButtonConnector] ESC pressed: Deactivated '{mapping.targetGameObject.name}'");
                        deactivatedAny = true;
                    }
                }

                if (!deactivatedAny)
                {
                    Debug.Log("[CustomMenuButtonConnector] ESC pressed: No active target GameObjects to deactivate");
                }
            }
        }

        private void ConnectButtons()
        {
            if (buttonMappings == null) return;

            foreach (var mapping in buttonMappings)
            {
                if (mapping.button != null)
                {
                    mapping.button.onClick.AddListener(() => HandleButtonAction(mapping));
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

        private void HandleButtonAction(ButtonPanelMapping mapping)
        {
            bool actionTaken = false;

            // First priority: Toggle GameObject if assigned
            if (mapping.targetGameObject != null)
            {
                // Check if target has a MenuPanel component
                MenuPanel menuPanel = mapping.targetGameObject.GetComponent<MenuPanel>();
                
                if (menuPanel != null)
                {
                    // Use MenuPanel API instead of direct GameObject toggle
                    if (menuPanel.IsOpen)
                    {
                        menuPanel.Close();
                        Debug.Log($"[CustomMenuButtonConnector] Closed MenuPanel on '{mapping.targetGameObject.name}' via '{mapping.displayName}'");
                    }
                    else
                    {
                        menuPanel.Open();
                        Debug.Log($"[CustomMenuButtonConnector] Opened MenuPanel on '{mapping.targetGameObject.name}' via '{mapping.displayName}'");
                    }
                }
                else
                {
                    // No MenuPanel found, use simple GameObject toggle
                    ToggleGameObject(mapping);
                }
                
                actionTaken = true;
            }

            // Second priority: Open panel if panelId is set
            if (!string.IsNullOrEmpty(mapping.panelId))
            {
                OpenPanel(mapping.panelId);
                actionTaken = true;
            }

            if (!actionTaken)
            {
                Debug.LogWarning($"[CustomMenuButtonConnector] Button '{mapping.displayName}' has no action assigned (no GameObject or panelId)");
            }
        }

        private void ToggleGameObject(ButtonPanelMapping mapping)
        {
            // Check if GameObject is already active
            if (mapping.targetGameObject.activeSelf)
            {
                // If already active, deactivate it
                mapping.targetGameObject.SetActive(false);
                Debug.Log($"[CustomMenuButtonConnector] GameObject '{mapping.targetGameObject.name}' deactivated via '{mapping.displayName}'");
            }
            else
            {
                // If inactive, activate it
                mapping.targetGameObject.SetActive(true);
                Debug.Log($"[CustomMenuButtonConnector] GameObject '{mapping.targetGameObject.name}' activated via '{mapping.displayName}'");
            }
        }

        private void OpenPanel(string panelId)
        {
            Debug.Log($"[CustomMenuButtonConnector] Opening panel '{panelId}'");
            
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
