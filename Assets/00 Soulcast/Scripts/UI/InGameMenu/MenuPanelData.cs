using UnityEngine;
using UnityEngine.InputSystem;

namespace Soulcast.UI.InGameMenu
{
    [CreateAssetMenu(fileName = "New Menu Panel", menuName = "Soulcast/UI/Menu Panel Data")]
    public class MenuPanelData : ScriptableObject
    {
        [Header("Panel Info")]
        [Tooltip("Unieke ID voor dit panel")]
        public string panelId;
        
        [Tooltip("Naam die op de button wordt weergegeven")]
        public string displayName;
        
        [Tooltip("Icon voor de menu button")]
        public Sprite icon;
        
        [Tooltip("Omschrijving van het panel (voor tooltips)")]
        [TextArea(2, 4)]
        public string description;

        [Header("Panel Settings")]
        [Tooltip("De panel prefab die moeten worden geopend")]
        public GameObject panelPrefab;
        
        [Tooltip("Volgorde in het menu (lager = eerder)")]
        public int sortOrder;
        
        [Tooltip("Is dit panel beschikbaar in het menu?")]
        public bool isAvailableInMenu = true;

        [Header("Shortcut Settings")]
        [Tooltip("Kan dit panel geopend worden met een shortcut?")]
        public bool hasShortcut;
        
        [Tooltip("Keyboard key to open this panel (e.g., Key.I for Inventory)")]
        public Key shortcutKey = Key.None;
        
        [Tooltip("Display text voor de shortcut (bijv. 'I')")]
        public string shortcutDisplayText;

        [Header("Requirements (Optional)")]
        [Tooltip("Minimum player level vereist om dit panel te openen")]
        public int minimumLevel = 1;
        
        [Tooltip("Moet quest voltooid zijn? (laat leeg voor geen requirement)")]
        public string requiredQuestId;
    }
}
