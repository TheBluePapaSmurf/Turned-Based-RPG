# 🎴 Summon Panel - Button Setup Guide

Quick guide om je summon type buttons werkend te maken!

---

## ✅ **WAT AL WERKT**

De code is al volledig geïmplementeerd:
- ✅ Button click handlers
- ✅ Banner switch animatie
- ✅ Text updates
- ✅ Button highlight visual feedback

**Je hoeft alleen de buttons te linken!**

---

## 🔧 **SETUP STAPPEN**

### **1. Open SummonPanel Prefab**
```
Location: /Assets/00 Soulcast/Prefabs/UI/SummonPanel.prefab
Double-click om te openen in Prefab mode
```

### **2. Select Root GameObject**
```
Select: "SummonPanel" (de root)
Inspector: Find "Summon UI (Script)" component
```

### **3. Configure Summon Types Array**
```
Summon Types (Size: 3)
```

#### **Element 0 - Normal:**
```
Type Name: "Normal"

Soul Stone: 
  - Click circle icon
  - Select: NormalSoulStone asset
  - Path: Assets/00 Soulcast/Data/Soul Stones/NormalSoulStone.asset

Type Button:
  - Click circle icon
  - Scene: Select "Normal Soul Stone Button" GameObject
  - Located: SummonPanel/SummonContent/Normal Soul Stone Button

Banner Image Override: None (leave empty)
Description Override: (leave empty)
```

#### **Element 1 - Mythical:**
```
Type Name: "Mythical"

Soul Stone: 
  - MythicalSoulStone asset
  - (Create if doesn't exist)

Type Button:
  - "Mythical Soul Stone Button" GameObject

Banner Image Override: None
Description Override: (leave empty)
```

#### **Element 2 - Legendary:**
```
Type Name: "Legendary"

Soul Stone: 
  - LegendarySoulStone asset
  - (Create if doesn't exist)

Type Button:
  - "Legendary Soul Stone Button" GameObject

Banner Image Override: None
Description Override: (leave empty)
```

---

### **4. Configure Button Colors**
```
Selected Button Color:
  R: 1.0 (255)
  G: 0.8 (204)
  B: 0.3 (77)
  A: 1.0 (255)
  → Gold/Yellow highlight

Normal Button Color:
  R: 1.0 (255)
  G: 1.0 (255)
  B: 1.0 (255)
  A: 0.7 (178)
  → Slightly transparent white
```

---

### **5. Link Center Display References**
```
Center Display Section:

Center Banner Image:
  - CenterDisplay/CenterBanner (Image component)

Summon Type Text:
  - CenterDisplay/Label/TypeText (TMP)

Summon Description Text:
  - CenterDisplay/TextBox/DescriptionText (TMP)

Center Display Group:
  - CenterDisplay (CanvasGroup component)
```

---

### **6. Link Summon Buttons**
```
Summon Buttons Section:

Summon Once Button:
  - CenterDisplay/ButtonContainer/Summon 1 Time BTN

Summon Once Cost Text:
  - Summon 1 Time BTN/Text (TMP)

Summon Ten Button:
  - CenterDisplay/ButtonContainer/Summon 10 timesBTN

Summon Ten Cost Text:
  - Summon 10 timesBTN/Text (TMP)
```

---

### **7. Animation Settings**
```
Banner Switch Duration: 0.5
  (How long banner fade transition takes)

Summon Animation Duration: 1.5
  (How long summon ritual animation takes)

Result Fade In Duration: 0.5
  (How long result popup takes to appear)
```

---

## 🎮 **HOE HET WERKT**

### **Initialization (OnEnable):**
```
1. Register button click listeners
2. Set Normal type as default (index 0)
3. Display Normal banner + description
4. Highlight Normal button (gold color)
```

### **Button Click Flow:**
```
Player clicks "Mythical Soul Stone Button"
   ↓
SelectSummonType(1) called
   ↓
AnimateBannerSwitch(1):
   ├─ Fade out current banner (0.25s)
   ├─ Swap sprite to Mythical banner
   ├─ Update texts (type name, description, available count)
   └─ Fade in new banner (0.25s)
   ↓
UpdateButtonVisuals(1):
   ├─ Mythical button → Gold color (selected)
   ├─ Normal button → White color (normal)
   └─ Legendary button → White color (normal)
   ↓
UpdateSummonButtonStates():
   └─ Check available soul stones
   └─ Enable/disable summon buttons
```

### **Code Behind Button Click:**
```csharp
// In InitializeButtons():
for (int i = 0; i < summonTypes.Length; i++)
{
    int index = i; // Capture for closure
    summonTypes[i].typeButton.onClick.AddListener(() => {
        SelectSummonType(index);
    });
}
```

---

## ✅ **COMPLETE CHECKLIST**

### Summon Types Setup:
- [ ] Element 0 linked (Normal)
  - [ ] Soul Stone asset assigned
  - [ ] Type Button assigned
- [ ] Element 1 linked (Mythical)
  - [ ] Soul Stone asset assigned
  - [ ] Type Button assigned
- [ ] Element 2 linked (Legendary)
  - [ ] Soul Stone asset assigned
  - [ ] Type Button assigned

### Button Colors:
- [ ] Selected color set (gold)
- [ ] Normal color set (white transparent)

### Center Display:
- [ ] Center Banner Image assigned
- [ ] Summon Type Text assigned
- [ ] Description Text assigned
- [ ] Center Display Group assigned (CanvasGroup)

### Summon Buttons:
- [ ] Summon Once Button assigned
- [ ] Summon Once Cost Text assigned
- [ ] Summon Ten Button assigned
- [ ] Summon Ten Cost Text assigned

### Soul Stone Assets:
- [ ] NormalSoulStone exists
- [ ] NormalSoulStone has Banner Image
- [ ] NormalSoulStone has Description
- [ ] MythicalSoulStone created
- [ ] LegendarySoulStone created

### Testing:
- [ ] Open SummonPanel in Play Mode
- [ ] Default shows Normal type
- [ ] Click Mythical → Banner changes
- [ ] Click Legendary → Banner changes
- [ ] Click Normal again → Banner changes
- [ ] Button highlights work (gold color)
- [ ] Description updates per type
- [ ] Animation smooth (fade in/out)

---

## 🐛 **TROUBLESHOOTING**

### "Button does nothing when clicked"
➡️ Check:
1. Type Button is assigned in Summon Types array
2. Button has Button component
3. Button is interactable

### "Banner doesn't change"
➡️ Check:
1. Center Banner Image is assigned
2. Soul Stone has Banner Image property filled
3. Center Display Group (CanvasGroup) exists

### "No animation plays"
➡️ Check:
1. Center Display Group is assigned
2. Banner Switch Duration > 0
3. DOTween is working (no errors)

### "Buttons all stay same color"
➡️ Check:
1. Buttons have Image component
2. Selected/Normal colors are different
3. Image Color Transition is set on buttons

---

## 💡 **QUICK TEST**

### Manual Test in Prefab Mode:
1. Open SummonPanel prefab
2. Select SummonPanel root
3. Inspector → Summon UI component
4. In Summon Types → Check all Type Buttons assigned
5. Save prefab

### Play Mode Test:
1. Open scene with InGameMenu
2. Play Mode
3. Open Summon Panel (ESC → Summoning button)
4. Click each soul stone button
5. Watch banner change!

---

**Once alles linked is, werken je buttons automatisch! 🎴✨**
