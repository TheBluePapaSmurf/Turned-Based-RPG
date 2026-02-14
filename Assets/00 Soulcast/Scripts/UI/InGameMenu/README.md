# 🎮 In-Game Menu System

Modulair menu systeem voor Soulcast met ESC toggle, shortcuts en dynamische panels.

---

## ✨ FEATURES

✅ **ESC Toggle** - Open/sluit menu met ESC
✅ **Shortcuts** - Open panels direct met toetsen (I, P, M, etc.)
✅ **Modulair** - Makkelijk nieuwe panels toevoegen
✅ **Animaties** - Smooth fade in/out met DOTween
✅ **Pause** - Game pauzeert wanneer menu open is
✅ **Flexible** - Configureerbaar via ScriptableObjects

---

## 📁 FILE STRUCTURE

```
/Assets/00 Soulcast/Scripts/UI/InGameMenu/
├── MenuPanelData.cs              # ScriptableObject voor panel config
├── InGameMenuManager.cs          # Hoofdmanager
├── MenuPanel.cs                  # Base class voor alle panels
├── MenuButton.cs                 # Button component
├── MenuNotification.cs           # Notification systeem
├── Panels/
│   ├── ShopPanel.cs             # Voorbeeld: Shop panel
│   └── InventoryPanel.cs        # Voorbeeld: Inventory panel
├── SETUP_GUIDE.md               # Gedetailleerde setup instructies
└── README.md                    # Dit bestand
```

---

## 🚀 QUICK START

### 1. Input Actions Setup
Open `PlayerInputActions.inputactions` en voeg toe aan **UI** Action Map:

```
Cancel (ESC) - Voor menu toggle
OpenInventory (I) - Voor inventory shortcut
OpenShop (P) - Voor shop shortcut
... (meer shortcuts optioneel)
```

### 2. Scene Setup
Maak in je open world scene:

```
Canvas
└── InGameMenu (GameObject)
    ├── InGameMenuManager (Component)
    ├── CanvasGroup
    ├── Background (Image)
    ├── MenuPanel
    │   ├── ButtonContainer (voor menu buttons)
    │   └── Footer
    └── PanelContainer (voor panels)
```

### 3. Create Menu Button Prefab
Create `/Assets/00 Soulcast/Prefabs/UI/MenuButton.prefab`:

```
MenuButton
├── Button
├── Icon (Image)
├── NameText (TextMeshProUGUI)
└── ShortcutIndicator
    └── ShortcutText (TextMeshProUGUI)
```

### 4. Create Panel Prefabs
Example `/Assets/00 Soulcast/Prefabs/UI/Panels/ShopPanel.prefab`:

```
ShopPanel
├── ShopPanel (Component)
├── CanvasGroup
├── Background
├── Header
│   ├── Title
│   └── CloseButton
└── Content
```

### 5. Create MenuPanelData Assets
Right-click > **Create > Soulcast > UI > Menu Panel Data**

Configure voor elk panel:
- Panel ID: `"shop"`
- Display Name: `"Shop"`
- Icon: `[sprite]`
- Panel Prefab: `[ShopPanel prefab]`
- Sort Order: `0`
- Has Shortcut: `true`
- Shortcut Action Name: `"OpenShop"`
- Shortcut Display Text: `"P"`

### 6. Configure InGameMenuManager
Assign in Inspector:
- Menu Root Object
- Button Container
- Panel Container  
- Menu Canvas Group
- Menu Button Prefab
- Add all MenuPanelData assets to Menu Panels list

---

## 💡 USAGE EXAMPLES

### Open Menu Programmatically
```csharp
InGameMenuManager.Instance.OpenMenu();
```

### Close Menu
```csharp
InGameMenuManager.Instance.CloseMenu();
```

### Toggle Menu
```csharp
InGameMenuManager.Instance.ToggleMenu();
```

### Open Specific Panel
```csharp
InGameMenuManager.Instance.OpenPanel("shop");
```

### Open via Shortcut
```csharp
// Opens menu if closed, then opens panel
InGameMenuManager.Instance.OpenPanelByShortcut("shop");
```

---

## 🎨 CREATE CUSTOM PANEL

### Step 1: Create Panel Script
```csharp
using UnityEngine;
using TMPro;

namespace Soulcast.UI.InGameMenu.Panels
{
    public class MyCustomPanel : MenuPanel
    {
        [Header("Custom Panel")]
        [SerializeField] private TextMeshProUGUI titleText;

        protected override void OnInitialize()
        {
            base.OnInitialize();
            if (titleText != null && PanelData != null)
                titleText.text = PanelData.displayName;
        }

        protected override void OnOpen()
        {
            base.OnOpen();
            LoadData();
        }

        protected override void OnRefresh()
        {
            base.OnRefresh();
            LoadData();
        }

        private void LoadData()
        {
            // Your panel logic here
        }
    }
}
```

### Step 2: Create Panel Prefab
1. Create prefab with your panel script
2. Add CanvasGroup component
3. Design UI layout
4. Assign references in Inspector

### Step 3: Create MenuPanelData
1. Right-click > Create > Soulcast > UI > Menu Panel Data
2. Configure panel settings
3. Add to InGameMenuManager's Menu Panels list

**Done!** 🎉

---

## 📋 SUGGESTED PANELS

| Panel | Sort | Shortcut | Description |
|-------|------|----------|-------------|
| Inventory | 0 | I | Player items |
| Shop | 1 | P | Buy/sell items |
| Mail | 2 | M | Messages & rewards |
| Summoning | 3 | S | Summon monsters |
| Monster Collection | 4 | C | View monsters |
| Rune Collection | 5 | R | View runes |
| Soul Caster | 6 | - | Character customization |
| Klerenkast | 7 | - | Outfits |
| Arena | 8 | A | PvP battles |
| Raids | 9 | - | Co-op content |
| Dungeon | 10 | D | Dungeon battles |
| Trial | 11 | - | Challenge mode |
| Party | 12 | L | Party management |

---

## 🔧 ADVANCED FEATURES

### Panel Requirements
Edit `CanOpenPanel()` in InGameMenuManager:

```csharp
private bool CanOpenPanel(MenuPanelData panelData)
{
    // Level check
    if (playerLevel < panelData.minimumLevel)
    {
        ShowNotification($"Requires level {panelData.minimumLevel}");
        return false;
    }

    // Quest check
    if (!string.IsNullOrEmpty(panelData.requiredQuestId))
    {
        if (!QuestManager.IsQuestCompleted(panelData.requiredQuestId))
        {
            ShowNotification("Complete required quest first!");
            return false;
        }
    }

    return true;
}
```

### Panel Lifecycle Hooks
```csharp
protected override void OnInitialize()    // Called once when panel is created
protected override void OnOpen()          // Called when panel starts opening
protected override void OnOpened()        // Called after fade-in completes
protected override void OnClose()         // Called when panel starts closing
protected override void OnClosed()        // Called after fade-out completes
protected override void OnRefresh()       // Called when data needs refresh
```

---

## ❓ TROUBLESHOOTING

**Menu doesn't open with ESC:**
- Check Input Actions have "Cancel" action
- Verify InGameMenuManager has PlayerInput component
- Check action map is enabled

**Shortcuts don't work:**
- Verify shortcut action names match Input Actions
- Check MenuPanelData has hasShortcut = true
- Ensure shortcutActionName is correct

**Panel doesn't show:**
- Check panel prefab has MenuPanel component
- Verify PanelData.panelPrefab is assigned
- Check Panel Container is assigned in manager

**Animation issues:**
- Verify CanvasGroup is on both menu and panels
- Check DOTween is installed
- Ensure fade durations > 0

---

## 📖 FULL DOCUMENTATION

See `SETUP_GUIDE.md` for detailed setup instructions and examples.

---

**Happy menu building!** 🎮✨
