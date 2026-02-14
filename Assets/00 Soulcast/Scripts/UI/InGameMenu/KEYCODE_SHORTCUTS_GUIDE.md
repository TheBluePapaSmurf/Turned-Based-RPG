# ⌨️ KeyCode Shortcuts - Setup Guide

Simpele keyboard shortcuts zonder Input System action maps!

---

## ✅ **WAT ER VERANDERD IS**

### **Verwijderd:**
- ❌ PlayerInput component op InGameMenu
- ❌ UI Action Map dependency
- ❌ InputAction callbacks
- ❌ Action map switching
- ❌ Complex input setup

### **Toegevoegd:**
- ✅ `KeyCode toggleMenuKey` in Inspector
- ✅ `KeyCode shortcutKey` per MenuPanelData
- ✅ Simple `Input.GetKeyDown()` checks
- ✅ Works during `Time.timeScale = 0`!

---

## 🎮 **HOE HET WERKT**

### **InGameMenuManager Update():**
```csharp
private void Update()
{
    // Toggle menu (ESC)
    if (Input.GetKeyDown(toggleMenuKey))
    {
        ToggleMenu();
    }

    // Panel shortcuts (only when menu is open)
    if (isMenuOpen)
    {
        foreach (var panelData in menuPanels)
        {
            if (panelData.hasShortcut && 
                panelData.shortcutKey != KeyCode.None &&
                Input.GetKeyDown(panelData.shortcutKey))
            {
                OpenPanel(panelData.panelId);
            }
        }
    }
}
```

---

## 🔧 **SETUP STAPPEN**

### **1. InGameMenuManager Settings**

Open scene → Select `/InGameMenu` GameObject:

```
InGameMenuManager Component:

Input Settings:
  Toggle Menu Key: Escape ← Druk ESC om menu te openen/sluiten
```

### **2. MenuPanelData Assets**

Voor elk panel asset:

#### **Shop Panel:**
```
Shortcut Settings:
  ✓ Has Shortcut: true
  Shortcut Key: P (KeyCode.P)
  Shortcut Display Text: "P"
```

#### **Inventory Panel:**
```
Shortcut Settings:
  ✓ Has Shortcut: true
  Shortcut Key: I (KeyCode.I)
  Shortcut Display Text: "I"
```

#### **Monster Collection:**
```
Shortcut Settings:
  ✓ Has Shortcut: true
  Shortcut Key: M (KeyCode.M)
  Shortcut Display Text: "M"
```

#### **Summoning:**
```
Shortcut Settings:
  ✓ Has Shortcut: true
  Shortcut Key: S (KeyCode.S)
  Shortcut Display Text: "S"
```

---

## 📋 **AANBEVOLEN SHORTCUTS**

```
ESC    - Toggle Menu (InGameMenuManager)
I      - Inventory
P      - Shop
M      - Monster Collection
R      - Rune Collection
C      - Soul Caster
W      - Wardrobe
A      - Arena
D      - Dungeon
T      - Trial
Y      - Party
```

---

## ✅ **VOORDELEN**

### **1. Simpeler**
- Geen Input System action maps nodig
- Geen PlayerInput conflicts
- Direct KeyCode in Inspector

### **2. Flexibeler**
- Change shortcuts without editing Input Actions
- Per-panel configuration
- Easy to see in Inspector

### **3. Werkt Altijd**
- No PlayerInput dependency
- No action map switching
- Works during Time.timeScale = 0

---

## 🎯 **TESTING**

### **In Play Mode:**

**Menu Toggle:**
- [ ] Press ESC → Menu opens
- [ ] Press ESC → Menu closes
- [ ] Works tijdens gameplay
- [ ] Works tijdens pauze

**Shortcuts (Menu Open):**
- [ ] Press I → Inventory panel opens
- [ ] Press P → Shop panel opens
- [ ] Press M → Monster Collection opens
- [ ] Press S → Summoning opens
- [ ] Current panel closes when new one opens

**UI Interaction:**
- [ ] Buttons clickable
- [ ] Buttons hoverable
- [ ] Mouse cursor visible
- [ ] No PlayerInput conflicts

---

## 🐛 **TROUBLESHOOTING**

### **"ESC doesn't work"**
```
Check:
1. toggleMenuKey = KeyCode.Escape in Inspector
2. InGameMenuManager is active
3. No errors in console
4. Time.timeScale doesn't matter (uses unscaled input)
```

### **"Shortcuts don't work"**
```
Check:
1. Menu is open (shortcuts only work when menu open)
2. MenuPanelData.hasShortcut = true
3. MenuPanelData.shortcutKey != KeyCode.None
4. Panel is in menuPanels array
```

### **"Buttons don't click"**
```
This should be fixed now!
- No more PlayerInput conflicts
- EventSystem still works
- GraphicRaycaster still works
```

---

## 💡 **ADVANCED: SHORTCUT OUTSIDE MENU**

Als je shortcuts wilt die panels direct openen (zonder eerst menu te openen):

```csharp
// In InGameMenuManager.Update():
private void Update()
{
    // Toggle menu
    if (Input.GetKeyDown(toggleMenuKey))
    {
        ToggleMenu();
    }

    // Global shortcuts (always active)
    if (Input.GetKeyDown(KeyCode.I))
    {
        if (!isMenuOpen)
            OpenMenu();
        OpenPanel("inventory");
    }
    
    // Panel shortcuts (only when menu open)
    if (isMenuOpen)
    {
        foreach (var panelData in menuPanels)
        {
            if (panelData.hasShortcut && 
                panelData.shortcutKey != KeyCode.None &&
                Input.GetKeyDown(panelData.shortcutKey))
            {
                OpenPanel(panelData.panelId);
            }
        }
    }
}
```

---

## 📊 **COMPARISON**

### **Before (Input System):**
```
❌ Complex setup
❌ Action maps required
❌ PlayerInput conflicts
❌ Action map switching needed
❌ Multiple components
```

### **After (KeyCode):**
```
✅ Simple Inspector setup
✅ No action maps
✅ No PlayerInput conflicts
✅ No switching needed
✅ Single component
```

---

## 🎮 **EXAMPLE CONFIGURATION**

### **Complete Setup:**

**InGameMenuManager:**
```
Toggle Menu Key: Escape
```

**MenuPanelData Assets:**
```
Shop.asset:
  Has Shortcut: ✓
  Shortcut Key: P
  Display Text: "P"

Inventory.asset:
  Has Shortcut: ✓
  Shortcut Key: I
  Display Text: "I"

Summoning.asset:
  Has Shortcut: ✓
  Shortcut Key: S
  Display Text: "S"
```

**Usage:**
```
1. Press ESC → Menu opens
2. Press I → Inventory panel opens
3. Press S → Summoning panel opens
4. Press ESC → Menu closes
```

---

## ✅ **CHECKLIST**

- [ ] InGameMenuManager has Toggle Menu Key (ESC)
- [ ] PlayerInput removed from InGameMenu
- [ ] Each MenuPanelData has shortcut key set
- [ ] No compilation errors
- [ ] Test ESC toggle
- [ ] Test panel shortcuts
- [ ] Test button clicks
- [ ] Works during Time.timeScale = 0

---

**Setup compleet! Test het nu: ESC → Menu! I → Inventory!** ⌨️✨
