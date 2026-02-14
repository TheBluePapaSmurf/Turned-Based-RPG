# 🎴 Summon Panel - Complete Setup Guide

Gebaseerd op je screenshot met DOTween animaties!

---

## 📐 LAYOUT STRUCTURE

```
SummonPanel (MenuPanel)
├── Background (Image - dark overlay)
├── TopBar
│   ├── BackButton
│   └── CurrencyDisplay
│       ├── SoulCoinsDisplay
│       │   ├── Icon
│       │   └── ValueText
│       └── CrystalsDisplay
│           ├── Icon
│           └── ValueText
├── ContentArea
│   ├── LeftPanel (Summon Type Buttons)
│   │   ├── CommonButton
│   │   │   ├── Icon
│   │   │   └── Label
│   │   ├── MythicalButton
│   │   │   ├── Icon
│   │   │   └── Label
│   │   └── LegendaryButton
│   │       ├── Icon
│   │       └── Label
│   ├── CenterDisplay
│   │   ├── BannerImage (Animated!)
│   │   ├── SummonTypeText (Title)
│   │   ├── DescriptionText
│   │   └── SoulStoneInfo
│   │       ├── Icon
│   │       └── RequirementText
│   └── RightPanel (Summon Actions)
│       ├── SummonOnceButton
│       │   ├── Label ("Free Summon" / "Summon 1x")
│       │   ├── CostIcon
│       │   └── CostText
│       └── SummonTenButton
│           ├── Label ("Summon x10")
│           ├── CostIcon
│           └── CostText
└── ResultPanel (Popup)
    ├── DarkOverlay
    ├── MonsterCard
    │   ├── MonsterIcon
    │   ├── MonsterName
    │   ├── MonsterStars
    │   └── CloseButton
    └── ParticleEffects (Optional)
```

---

## 🎨 STEP 1: CREATE PREFAB STRUCTURE

### A. Create Base GameObject
1. Create Empty: "SummonPanel"
2. Add `RectTransform` (Full screen)
3. Add `CanvasGroup`
4. Add `SummonPanel` component (script)
5. Add `SummonUI` component (script)

### B. Add Background
```
SummonPanel
└── Background
    - RectTransform: Stretch to full
    - Image: Semi-transparent dark (0,0,0,0.8)
```

### C. Create TopBar with Currency
```
TopBar
├── Anchor: Top
├── Height: 80px
├── BackButton (left)
└── CurrencyDisplay (right)
    ├── SoulCoinsDisplay
    │   ├── Icon (Image - coin icon)
    │   └── ValueText (TMP - "1,234")
    └── CrystalsDisplay
        ├── Icon (Image - crystal icon)
        └── ValueText (TMP - "56")
```

### D. Create Left Panel (Type Selection)
```
LeftPanel
├── Anchor: Left
├── Width: 200px
├── Vertical Layout Group
│   - Spacing: 10
│   - Child Alignment: Upper Center
├── CommonButton
│   ├── Button Component
│   ├── Image (Background)
│   ├── Icon (Image - common scroll)
│   └── Label (TMP - "Common")
├── MythicalButton
│   ├── Button Component
│   ├── Image (Background)
│   ├── Icon (Image - mythical scroll)
│   └── Label (TMP - "Mythical")
└── LegendaryButton
    ├── Button Component
    ├── Image (Background)
    ├── Icon (Image - legendary scroll)
    └── Label (TMP - "Legendary")
```

### E. Create Center Display
```
CenterDisplay
├── Anchor: Center
├── Size: 600x400
├── CanvasGroup (for fade animation!)
├── BannerImage
│   - Image: Summon banner sprite
│   - RectTransform: Fill parent
├── Overlay (gradient for text readability)
├── TextContainer
│   ├── SummonTypeText (TMP)
│   │   - Text: "Mythical Summon"
│   │   - Font Size: 48
│   │   - Alignment: Center
│   │   - Color: Gold
│   ├── DescriptionText (TMP)
│   │   - Text: "Gather Mystical Scrolls to summon\n3-5★ Monsters!"
│   │   - Font Size: 24
│   │   - Alignment: Center
│   └── SoulStoneInfo
│       ├── Icon (Image)
│       └── RequirementText (TMP)
│           - Text: "Available: 10"
└── SummonButtons (Bottom)
    ├── SummonOnceButton
    │   ├── Label: "Free Summon" or "Summon 1x"
    │   └── CostText: "1"
    └── SummonTenButton
        ├── Label: "Summon x10"  
        └── CostText: "10"
```

### F. Create Result Panel (Popup)
```
ResultPanel
├── Initially: SetActive(false)
├── CanvasGroup (for fade animation!)
├── DarkOverlay (blocks background)
│   - Image: Black (0,0,0,0.8)
├── MonsterCard
│   ├── Background (rounded panel)
│   ├── MonsterIcon (Image)
│   ├── MonsterName (TMP)
│   ├── MonsterStars (TMP - "★★★★★")
│   ├── ParticleEffect (Optional)
│   └── CloseButton
└── Celebration VFX (Optional)
```

---

## 🔧 STEP 2: CONFIGURE SUMMONUI COMPONENT

Select `SummonPanel` → Find `SummonUI` component:

### Summon Type Selection
```
Summon Types (Size: 3)

Element 0 - Common:
  Type Name: "Common"
  Soul Stone: [CommonSoulStone asset]
  Banner Image: [Common banner sprite]
  Description: "Summon 1-3★ Monsters!"
  Min Stars: 1
  Max Stars: 3
  Type Button: [CommonButton reference]

Element 1 - Mythical:
  Type Name: "Mythical"
  Soul Stone: [MythicalSoulStone asset]
  Banner Image: [Mythical banner sprite]
  Description: "Gather Mystical Scrolls to summon\n3-5★ Monsters!"
  Min Stars: 3
  Max Stars: 5
  Type Button: [MythicalButton reference]

Element 2 - Legendary:
  Type Name: "Legendary"
  Soul Stone: [LegendarySoulStone asset]
  Banner Image: [Legendary banner sprite]
  Description: "Summon 4-6★ Legendary Monsters!"
  Min Stars: 4
  Max Stars: 6
  Type Button: [LegendaryButton reference]
```

### Center Display References
```
Center Banner Image: [BannerImage]
Summon Type Text: [SummonTypeText]
Summon Description Text: [DescriptionText]
Required Soul Stones Text: [RequirementText]
Soul Stone Icon: [SoulStoneIcon]
Center Display Group: [CenterDisplay CanvasGroup]
```

### Summon Buttons
```
Summon Once Button: [SummonOnceButton]
Summon Once Cost Text: [Cost text for 1x]
Summon Ten Button: [SummonTenButton]
Summon Ten Cost Text: [Cost text for 10x]
```

### Currency Display
```
Soul Coins Text: [SoulCoinsDisplay ValueText]
Crystals Text: [CrystalsDisplay ValueText]
```

### Result Display
```
Summon Result Panel: [ResultPanel GameObject]
Result Monster Icon: [MonsterCard MonsterIcon]
Result Monster Name: [MonsterCard MonsterName]
Result Monster Stars: [MonsterCard MonsterStars]
Close Result Button: [MonsterCard CloseButton]
Result Panel Group: [ResultPanel CanvasGroup]
```

### Animation Settings
```
Banner Switch Duration: 0.5
Summon Animation Duration: 1.5
Result Fade In Duration: 0.5
```

---

## 🎭 ANIMATIONS INCLUDED

### Animation 1: Banner Switch (Fade + Content Change)
**Wanneer:** Type button wordt geklikt

**Effect:**
1. Fade out current banner (0.25s)
2. Swap banner image + update text
3. Fade in new banner (0.25s)

**Code:**
```csharp
centerDisplayGroup.DOFade(0f, 0.25f)
    .OnComplete(() => UpdateContent())
    .Append(centerDisplayGroup.DOFade(1f, 0.25f));
```

### Animation 2: Summon Animation (Scale + Rotate + Callback)
**Wanneer:** Summon button wordt geklikt

**Effect:**
1. Banner scales up to 1.2x
2. Rotates 360° 
3. Scales back to normal
4. Callback executes summon

**Code:**
```csharp
centerBannerImage.transform.DOScale(1.2f, 0.45f)
    .Join(DORotate(360))
    .OnComplete(() => ExecuteSummon())
    .Append(DOScale(1f, 0.45f));
```

---

## 🎨 VISUAL STYLING TIPS

### Colors
```
Selected Button: RGB(255, 204, 77) - Gold
Normal Button: RGB(100, 100, 100) - Grey
Common: RGB(200, 200, 200) - Silver
Mythical: RGB(128, 0, 255) - Purple
Legendary: RGB(255, 165, 0) - Orange/Gold
```

### Button States
```
Normal: Alpha 0.8, Scale 1.0
Hover: Alpha 1.0, Scale 1.05
Pressed: Alpha 0.9, Scale 0.95
Disabled: Alpha 0.4, Greyscale
```

### Fonts
```
Title (Type Name): 48px, Bold, Gold
Description: 24px, Regular, White
Cost/Stats: 20px, Bold, Yellow
```

---

## 📦 STEP 3: CREATE SOUL STONE ASSETS

Create 3 SoulStoneData ScriptableObjects:

### Common Soul Stone
```
Right-click > Create > Soulcast > Items > Soul Stone Data

Name: "Common Soul Stone"
Soul Stone Type: Common
Icon: [Common scroll icon]
```

### Mythical Soul Stone
```
Name: "Mythical Soul Stone"
Soul Stone Type: Mythical
Icon: [Mythical scroll icon]
```

### Legendary Soul Stone
```
Name: "Legendary Soul Stone"
Soul Stone Type: Legendary
Icon: [Legendary scroll icon]
```

---

## 🔗 STEP 4: LINK TO MENU SYSTEM

### A. Create MenuPanelData
```
Right-click > Create > Soulcast > UI > Menu Panel Data

Panel ID: "summoning"
Display Name: "Summoning"
Icon: [Summon icon]
Description: "Summon new monsters!"
Panel Prefab: [SummonPanel prefab]
Sort Order: 3
Has Shortcut: ✓
Shortcut Action Name: "OpenSummoning"
Shortcut Display Text: "S"
```

### B. Add to InGameMenuManager
1. Select `InGameMenu` in hierarchy
2. Find `InGameMenuManager`
3. Add `Summoning.asset` to Menu Panels array

### C. Link Button in CustomMenuButtonConnector
```
Button Mappings:
  ...
  Element X:
    Button: [Your Summoning Button]
    Panel Id: "summoning"
    Display Name: "Summoning"
```

---

## ✅ TESTING CHECKLIST

### Basic Functionality
- [ ] Panel opens from menu
- [ ] Currency displays (even if 0)
- [ ] 3 type buttons visible

### Type Selection
- [ ] Click Common → Banner changes
- [ ] Click Mythical → Banner changes  
- [ ] Click Legendary → Banner changes
- [ ] Selected button highlights (gold color)
- [ ] Description updates per type
- [ ] Available count updates

### Summon Buttons
- [ ] Buttons disabled when not enough stones
- [ ] Buttons enabled when enough stones
- [ ] 1x summon works
- [ ] 10x summon works
- [ ] Cost text updates

### Animations
- [ ] Banner fade animation on type switch
- [ ] Banner scale+rotate on summon
- [ ] Result popup fades in smoothly
- [ ] Result scales from 0 to 1

### Result Display
- [ ] Monster icon shows
- [ ] Monster name displays
- [ ] Stars display correctly
- [ ] Close button works
- [ ] Can summon again after closing

---

## 🐛 TROUBLESHOOTING

### "Button doesn't switch banner"
➡️ Check:
- Type Button is assigned in Summon Types array
- Banner Image is assigned in Center Display
- CanvasGroup is on CenterDisplay parent

### "Summon button always disabled"
➡️ Check:
- Soul Stone asset is assigned
- InventoryManager.Instance exists
- Soul stones in inventory (add via dev tools)

### "Animation doesn't play"
➡️ Check:
- DOTween is installed
- CanvasGroup is assigned
- Animation Duration > 0

### "Result panel doesn't show"
➡️ Check:
- Result Panel has CanvasGroup
- SummonSystem events are working
- Result Panel initially inactive

---

## 💡 ENHANCEMENT IDEAS

### Visual Polish
- Add particle effects on summon
- Screen shake on legendary summon
- Rarity glow around banner
- Animated background

### Gameplay Features
- Daily free summon
- Pity system counter
- Summon history log
- Guaranteed 4★ on 10x

### Audio
- Type switch sound
- Summon cast sound
- Result reveal sound (vary by rarity)
- Background music

---

## 🎯 QUICK TEST SETUP

1. Create simple SummonPanel prefab
2. Add 3 buttons (use placeholders)
3. Add center image
4. Assign to SummonUI component
5. Test type switching
6. Add animations
7. Test summon (give yourself soul stones!)

---

**Je Summon Panel is nu klaar! 🎴✨**
