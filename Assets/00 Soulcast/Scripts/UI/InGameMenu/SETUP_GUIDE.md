# In-Game Menu System - Setup Guide

## 📋 Overview
Modulair menu systeem voor Soulcast met ondersteuning voor ESC toggle, shortcuts en dynamische panels.

---

## 🎮 INPUT SYSTEM SETUP

### Step 1: Open PlayerInputActions
1. Open `/Assets/00 Soulcast/Scripts/Player/PlayerInputActions.inputactions`
2. Ga naar de **UI** Action Map (of maak deze aan als deze niet bestaat)

### Step 2: Add Cancel Action (ESC)
In de **UI** Action Map:
```
Action Name: Cancel
Action Type: Button
Binding: Keyboard > Escape
```

### Step 3: Add Shortcut Actions (Optional)
Voeg shortcuts toe voor direct openen van panels:

```
Action Name: OpenInventory
Action Type: Button
Binding: Keyboard > I

Action Name: OpenShop
Action Type: Button  
Binding: Keyboard > P

Action Name: OpenMap
Action Type: Button
Binding: Keyboard > M

Action Name: OpenParty
Action Type: Button
Binding: Keyboard > L
```

### Step 4: Save & Generate C# Class
1. Click **Save Asset**
2. Click **Generate C# Class** (indien nodig)
3. Apply changes

---

## 🏗️ SCENE SETUP

### Step 1: Create Canvas Structure
Create in de **Cave 01** scene (of andere open world scene):

```
Canvas (Screen Space - Overlay)
├── InGameMenu (GameObject)
│   ├── InGameMenuManager (Component)
│   ├── CanvasGroup (Component)
│   ├── Background (Image - dark semi-transparent)
│   ├── MenuPanel (Vertical Layout Group)
│   │   ├── Header
│   │   │   └── Title (TextMeshPro - "Menu")
│   │   ├── ButtonContainer (Horizontal/Grid Layout Group)
│   │   │   └── (Menu buttons spawn here)
│   │   └── Footer
│   │       └── CloseHint (TextMeshPro - "Press ESC to close")
│   └── PanelContainer (Empty Transform)
│       └── (Panels spawn here)
```

### Step 2: Configure InGameMenuManager
1. Drag **InGameMenuManager** to `InGameMenu` GameObject
2. Assign references:
   - **Menu Root Object**: `InGameMenu` GameObject
   - **Button Container**: `ButtonContainer` Transform
   - **Panel Container**: `PanelContainer` Transform
   - **Menu Canvas Group**: `InGameMenu` CanvasGroup

---

## 📦 CREATE MENU BUTTON PREFAB

### Step 1: Create Prefab
Create: `Assets/00 Soulcast/Prefabs/UI/MenuButton.prefab`

Structure:
```
MenuButton (Button)
├── MenuButton (Component)
├── Background (Image)
├── Icon (Image)
├── NameText (TextMeshProUGUI)
└── ShortcutIndicator (GameObject)
    └── ShortcutText (TextMeshProUGUI)
```

Layout example:
```
+-------------------+
| [Icon]  Name      |
|         [I]       |
+-------------------+
```

### Step 2: Configure MenuButton Component
- **Button**: Auto-assigned
- **Icon Image**: `Icon` Image component
- **Name Text**: `NameText` TextMeshProUGUI
- **Shortcut Text**: `ShortcutText` TextMeshProUGUI
- **Shortcut Indicator**: `ShortcutIndicator` GameObject

---

## 🎨 CREATE PANEL PREFABS

### Example: Shop Panel

Create: `Assets/00 Soulcast/Prefabs/UI/Panels/ShopPanel.prefab`

Structure:
```
ShopPanel (GameObject)
├── ShopPanel (Component)
├── CanvasGroup (Component)
├── Background (Image - semi-transparent)
├── Header
│   ├── Title (TextMeshProUGUI - "Shop")
│   └── CloseButton (Button)
└── Content
    └── (Shop specific content here)
```

### Configure ShopPanel Component
- **Close Button**: `CloseButton` Button
- **Canvas Group**: Auto-assigned
- **Fade In Duration**: 0.2
- **Fade Out Duration**: 0.15

---

## 📝 CREATE MENU PANEL DATA ASSETS

### Step 1: Create ScriptableObjects
Create in: `Assets/00 Soulcast/Data/UI/MenuPanels/`

Right-click > **Create > Soulcast > UI > Menu Panel Data**

### Example: Shop Panel Data
```
Panel ID: "shop"
Display Name: "Shop"
Icon: [Shop icon sprite]
Description: "Buy and sell items"
Panel Prefab: ShopPanel prefab
Sort Order: 0
Is Available In Menu: ✓

Shortcut Settings:
  Has Shortcut: ✓
  Shortcut Action Name: "OpenShop"
  Shortcut Display Text: "P"
```

### Example Panel Data for All Menus

**Shop** (Sort: 0)
- Panel ID: `shop`
- Shortcut: `P`
- Action: `OpenShop`

**Inventory** (Sort: 1)
- Panel ID: `inventory`
- Shortcut: `I`
- Action: `OpenInventory`

**Mail** (Sort: 2)
- Panel ID: `mail`
- Shortcut: `M`
- Action: `OpenMail`

**Summoning** (Sort: 3)
- Panel ID: `summoning`
- Shortcut: `S`
- Action: `OpenSummoning`

**Monster Collection** (Sort: 4)
- Panel ID: `monsters`
- Shortcut: `C`
- Action: `OpenMonsters`

**Rune Collection** (Sort: 5)
- Panel ID: `runes`
- Shortcut: `R`
- Action: `OpenRunes`

**Soul Caster** (Sort: 6)
- Panel ID: `soulcaster`
- Shortcut: None

**Klerenkast** (Sort: 7)
- Panel ID: `wardrobe`
- Shortcut: None

**Arena** (Sort: 8)
- Panel ID: `arena`
- Shortcut: `A`
- Action: `OpenArena`

**Raids** (Sort: 9)
- Panel ID: `raids`
- Shortcut: None

**Dungeon** (Sort: 10)
- Panel ID: `dungeon`
- Shortcut: `D`
- Action: `OpenDungeon`

**Trial** (Sort: 11)
- Panel ID: `trial`
- Shortcut: None

**Party** (Sort: 12)
- Panel ID: `party`
- Shortcut: `L`
- Action: `OpenParty`

---

## 🔧 ADD MENU PANELS TO MANAGER

1. Open `InGameMenuManager` in Inspector
2. Set **Menu Panels** list size to desired count (e.g., 13)
3. Drag all MenuPanelData assets into the list
4. Drag **MenuButton** prefab to **Menu Button Prefab** field

---

## 🎯 CREATE CUSTOM PANELS

### Template:
```csharp
using UnityEngine;
using TMPro;

namespace Soulcast.UI.InGameMenu.Panels
{
    public class YourCustomPanel : MenuPanel
    {
        [Header("Custom Panel References")]
        [SerializeField] private TextMeshProUGUI titleText;

        protected override void OnInitialize()
        {
            base.OnInitialize();
            
            if (titleText != null && PanelData != null)
            {
                titleText.text = PanelData.displayName;
            }
        }

        protected override void OnOpen()
        {
            base.OnOpen();
            // Called when panel opens
            LoadData();
        }

        protected override void OnOpened()
        {
            base.OnOpened();
            // Called after fade-in animation completes
        }

        protected override void OnClose()
        {
            base.OnClose();
            // Called when panel starts closing
        }

        protected override void OnClosed()
        {
            base.OnClosed();
            // Called after fade-out animation completes
        }

        protected override void OnRefresh()
        {
            base.OnRefresh();
            // Called when panel needs to refresh data
            LoadData();
        }

        private void LoadData()
        {
            // Load your panel-specific data here
        }
    }
}
```

---

## 🚀 USAGE

### Open Menu (via code)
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

### Open Panel by Shortcut (opens menu if closed)
```csharp
InGameMenuManager.Instance.OpenPanelByShortcut("shop");
```

### Check if Menu is Open
```csharp
if (InGameMenuManager.Instance.IsMenuOpen)
{
    // Menu is open
}
```

### Refresh Current Panel
```csharp
InGameMenuManager.Instance.RefreshCurrentPanel();
```

---

## 🎨 STYLING TIPS

### Menu Background
- Color: Black with 70-80% transparency
- Add blur effect (optional)

### Buttons
- Hover effect: Scale 1.05 or color change
- Click feedback: Scale 0.95
- Disable state: 50% opacity

### Panels
- Background: Semi-transparent dark
- Border: Subtle glow/outline
- Shadow: Soft drop shadow

### Animations
- Menu open/close: Fade + scale
- Panel transitions: Slide or fade
- Button hover: Scale spring

---

## ✅ TESTING CHECKLIST

- [ ] ESC opens menu
- [ ] ESC closes menu when open
- [ ] ESC closes panel first, then menu
- [ ] All menu buttons appear in correct order
- [ ] Clicking button opens correct panel
- [ ] Shortcuts work when menu is closed
- [ ] Shortcuts work when menu is open
- [ ] Only one panel can be open at a time
- [ ] Closing panel returns to menu
- [ ] Time.timeScale pauses when menu open
- [ ] Time.timeScale resumes when menu closes

---

## 🔮 FUTURE EXTENSIONS

### Add New Panel (3 steps):
1. Create panel prefab with MenuPanel component
2. Create MenuPanelData ScriptableObject
3. Add to InGameMenuManager's Menu Panels list

### Add Shortcut:
1. Add Input Action to PlayerInputActions
2. Set `Has Shortcut` = true on MenuPanelData
3. Set `Shortcut Action Name` to match Input Action
4. Set `Shortcut Display Text` (e.g., "I")

### Add Requirements:
Edit `CanOpenPanel()` in InGameMenuManager:
```csharp
private bool CanOpenPanel(MenuPanelData panelData)
{
    // Example: Level requirement
    if (playerLevel < panelData.minimumLevel)
    {
        ShowNotification($"Requires level {panelData.minimumLevel}");
        return false;
    }

    // Example: Quest requirement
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

---

## 📞 SUPPORT

For issues or questions, check:
- InGameMenuManager logs in Console
- Panel initialization in OnInitialize()
- Input Actions are enabled
- Prefab references are assigned correctly
