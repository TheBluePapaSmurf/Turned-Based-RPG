# 🎮 Custom InGameMenu - Setup Guide

Je hebt een custom menu layout met meerdere button containers. Deze guide helpt je om alles te linken!

---

## ✅ COMPONENTS TOEGEVOEGD

Op je `/UI Folder/InGameMenu` GameObject zijn nu:
- ✅ `InGameMenuManager` - Hoofdmanager
- ✅ `CanvasGroup` - Voor fade animaties
- ✅ `CustomMenuButtonConnector` - Om je buttons te linken
- ✅ `PlayerInput` - Al aanwezig

---

## 📋 JE MENU STRUCTUUR

```
InGameMenu
├── InGameMenuPanel
│   ├── TopButtons (Valuta display)
│   ├── CurrencyPanel
│   ├── LeftContainer
│   │   ├── Logo
│   │   └── ButtonContainer
│   │       ├── Dungeon Btn
│   │       ├── Trail Btn
│   │       ├── Party
│   │       ├── Arena Btn
│   │       └── Raids Btn
│   └── RightContainer
│       ├── CasterButtonContainer
│       │   └── (Caster buttons)
│       └── MonsterButton
│           └── (Monster buttons)
```

---

## 🔗 STAP 1: BUTTON LINKEN

### A. Select CustomMenuButtonConnector
1. Select `/UI Folder/InGameMenu` in Hierarchy
2. Zoek `CustomMenuButtonConnector` component in Inspector
3. Click **"Auto-Find Buttons"** (context menu) om alle buttons te vinden

### B. Link Buttons Manually
Als auto-find niet werkt, set handmatig:

#### Left Container Buttons:
```
Button Mappings (size: 5)

Element 0:
  Button: Dungeon Btn
  Panel Id: "dungeon"
  Display Name: "Dungeon"

Element 1:
  Button: Trail Btn
  Panel Id: "trial"
  Display Name: "Trial"

Element 2:
  Button: Party
  Panel Id: "party"
  Display Name: "Party"

Element 3:
  Button: Arena Btn
  Panel Id: "arena"
  Display Name: "Arena"

Element 4:
  Button: Raids Btn
  Panel Id: "raids"
  Display Name: "Raids"
```

#### Right Container - Caster Buttons:
Voeg toe aan je `buttonMappings` array:
```
Element 5:
  Button: [Caster button 1]
  Panel Id: "soulcaster"
  Display Name: "Soul Caster"

Element 6:
  Button: [Caster button 2]
  Panel Id: "wardrobe"
  Display Name: "Klerenkast"
```

#### Right Container - Monster Buttons:
```
Element 7:
  Button: [Monster button 1]
  Panel Id: "monsters"
  Display Name: "Monster Collection"

Element 8:
  Button: [Monster button 2]
  Panel Id: "runes"
  Display Name: "Rune Collection"
```

---

## 🔗 STAP 2: TOP BUTTONS LINKEN

Voor je **TopButtons** (Shop, Inventory, Mail, Summoning), voeg een TWEEDE `CustomMenuButtonConnector` toe:

1. Select `/UI Folder/InGameMenu/InGameMenuPanel/TopButtons`
2. Add Component → `CustomMenuButtonConnector`
3. Link je top buttons:

```
Button Mappings (size: 4)

Element 0:
  Button: [Shop Button]
  Panel Id: "shop"
  Display Name: "Shop"

Element 1:
  Button: [Inventory Button]
  Panel Id: "inventory"
  Display Name: "Inventory"

Element 2:
  Button: [Mail Button]
  Panel Id: "mail"
  Display Name: "Mail"

Element 3:
  Button: [Summoning Button]
  Panel Id: "summoning"
  Display Name: "Summoning"
```

---

## 📦 STAP 3: MENU PANEL DATA AANMAKEN

Create MenuPanelData assets voor elk panel:

### Quick Method:
1. `Soulcast > UI > Create Menu Panel Data`
2. Click **"Create Quick Set (All Default Panels)"**
3. Dit maakt 13 MenuPanelData assets in `/Assets/00 Soulcast/Data/UI/MenuPanels/`

### Manual Method:
Right-click in Project → `Create > Soulcast > UI > Menu Panel Data`

Voor elk panel (Shop, Inventory, etc.):
```
Panel ID: "shop"              ← MOET MATCHEN met button mapping!
Display Name: "Shop"
Description: "Buy and sell items"
Panel Prefab: [ShopPanel prefab]  ← Create later
Sort Order: 0
Is Available In Menu: ✓
Has Shortcut: ✓
Shortcut Action Name: "OpenShop"
Shortcut Display Text: "P"
```

---

## 🎨 STAP 4: PANEL PREFABS MAKEN

Voor elk panel type, create een prefab:

### Example: Shop Panel

#### A. Create Panel GameObject
1. Create Empty GameObject
2. Name: "ShopPanel"
3. Add `RectTransform`
4. Add `CanvasGroup`
5. Add your panel script (e.g., `ShopPanel.cs`)

#### B. Design Panel UI
```
ShopPanel
├── Background (Image - semi-transparent)
├── Header
│   ├── Title (TextMeshPro - "Shop")
│   └── CloseButton (Button)
└── Content
    └── [Your shop UI here]
```

#### C. Configure ShopPanel Component
- **Close Button**: Assign CloseButton
- **Canvas Group**: Auto-assigned
- **Fade In Duration**: 0.2
- **Fade Out Duration**: 0.15

#### D. Save as Prefab
1. Drag to `/Assets/00 Soulcast/Prefabs/UI/Panels/`
2. Name: `ShopPanel.prefab`

#### E. Link to MenuPanelData
1. Open `Shop.asset` (MenuPanelData)
2. Assign **Panel Prefab**: `ShopPanel.prefab`

---

## 🔧 STAP 5: CONFIGURE INGAMEMENUMANAGER

1. Select `/UI Folder/InGameMenu`
2. Find `InGameMenuManager` component
3. Configure:

```
Menu Root Object: InGameMenu  ✓ (already set)
Panel Container: InGameMenu   ✓ (already set)
Menu Canvas Group: [Auto-assigned]  ✓ (already set)

Button Container: [Leave empty]  ✓ (using custom buttons)
Menu Button Prefab: [Leave empty]  ✓ (using custom buttons)

Menu Panels (size: 13):  ← BELANGRIJK!
  Element 0: Shop
  Element 1: Inventory
  Element 2: Mail
  Element 3: Summoning
  Element 4: Monster Collection
  Element 5: Rune Collection
  Element 6: Soul Caster
  Element 7: Klerenkast
  Element 8: Arena
  Element 9: Raids
  Element 10: Dungeon
  Element 11: Trial
  Element 12: Party

Fade In Duration: 0.25
Fade Out Duration: 0.2
```

---

## ⌨️ STAP 6: INPUT ACTIONS

Open `PlayerInputActions.inputactions`:

### Add to UI Action Map:
```
Cancel (ESC):
  - Binding: Keyboard > Escape
  - Action Type: Button

Optional Shortcuts:
OpenShop (P):
  - Binding: Keyboard > P
  - Action Type: Button

OpenInventory (I):
  - Binding: Keyboard > I
  - Action Type: Button

OpenMap (M):
  - Binding: Keyboard > M
  - Action Type: Button

... (add more as needed)
```

---

## ✅ CHECKLIST

### Basic Setup
- [ ] CustomMenuButtonConnector toegevoegd aan InGameMenu
- [ ] Alle buttons gelinkt in Button Mappings
- [ ] Panel IDs ingevuld (moeten matchen!)
- [ ] MenuPanelData assets aangemaakt (13 stuks)
- [ ] Menu Panels array gevuld in InGameMenuManager

### Panel Setup (Per Panel)
- [ ] Panel prefab gemaakt
- [ ] Panel script toegevoegd (extends MenuPanel)
- [ ] CloseButton linked
- [ ] CanvasGroup toegevoegd
- [ ] Prefab linked in MenuPanelData

### Input Setup
- [ ] Cancel action (ESC) toegevoegd
- [ ] Shortcuts toegevoegd (optional)
- [ ] PlayerInput component heeft juiste actions

### Testing
- [ ] ESC opent menu
- [ ] ESC sluit menu
- [ ] Buttons openen correct panel
- [ ] Panel sluit met close button
- [ ] Game pauzeert (Time.timeScale = 0)

---

## 🐛 TROUBLESHOOTING

### "Button does nothing when clicked"
➡️ Check:
1. Panel ID in CustomMenuButtonConnector matches MenuPanelData.panelId
2. MenuPanelData is in InGameMenuManager.menuPanels array
3. Panel Prefab is assigned in MenuPanelData

### "Panel doesn't open"
➡️ Check Console for errors:
- "Panel 'xxx' not found!" → Panel niet in menuPanels array
- "Cannot open panel 'xxx'" → Requirements niet voldaan
- Missing prefab → Panel Prefab not assigned

### "ESC doesn't work"
➡️ Check:
1. PlayerInput component has actions assigned
2. "Cancel" action exists in UI Action Map
3. InGameMenuManager.OnToggleMenu is registered

### "Panel appears but is invisible"
➡️ Check:
1. CanvasGroup.alpha = 1 after animation
2. Panel has visible UI elements
3. Sorting order is correct

---

## 📝 BUTTON NAMING OVERZICHT

Huidige buttons in je menu (wat ik zag):

### ✅ Buttons met component (klaar voor linking):
- Dungeon Btn
- Trail Btn  
- Party
- Arena Btn
- Raids Btn

### ❓ Ontbrekende buttons (moet je nog maken/vinden):
Top Buttons:
- Shop Button
- Inventory Button
- Mail Button
- Summoning Button

Caster Buttons:
- Soul Caster Button
- Wardrobe/Klerenkast Button

Monster Buttons:
- Monster Collection Button
- Rune Collection Button

---

## 🎯 NEXT STEPS

1. **Find/Create missing buttons** in je UI
2. **Link alle buttons** via CustomMenuButtonConnector
3. **Create MenuPanelData** voor alle 13 panels
4. **Create Panel Prefabs** (start met Shop als test)
5. **Test ESC toggle** in Play Mode
6. **Test button clicks** één voor één

---

## 💡 TIPS

### Quick Test Setup
Start met één panel (bijv. Shop):
1. Create ShopPanel.asset (MenuPanelData)
2. Set panelId = "shop"
3. Create simple ShopPanel prefab
4. Link in CustomMenuButtonConnector
5. Add to InGameMenuManager.menuPanels
6. Test!

### Panel Priority
Create panels in deze volgorde:
1. **Shop** - Meest gebruikte
2. **Inventory** - Belangrijk voor items
3. **Monster Collection** - Core feature
4. **Rest** - Naar behoefte

---

**Veel succes met de setup! 🎮✨**
