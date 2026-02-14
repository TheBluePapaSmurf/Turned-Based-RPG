# 🔮 Soul Stone Data - Setup Guide

Je Soul Stone Data assets hebben nu nieuwe velden voor banner image en description!

---

## ✨ **NIEUWE VELDEN**

### **Banner Image**
- **Type:** Sprite
- **Gebruikt voor:** De grote central banner image in het Summon Panel
- **Locatie:** Center Display in SummonPanel prefab

### **Description**
- **Type:** Text (multi-line)
- **Gebruikt voor:** Beschrijving van wat je kan summonen met deze stone
- **Locatie:** Description text in SummonPanel prefab

---

## 📋 **SOUL STONE DATA STRUCTURE**

```
Soul Stone Asset:
├── Basic Info
│   ├── Stone Name: "Normal Soul Stone"
│   ├── Rarity: Normal/Mythical/Legendary
│   └── Icon: [Small icon sprite]
├── UI Display ⭐ NEW!
│   ├── Banner Image: [Large banner sprite]
│   └── Description: "Summon common monsters..."
├── Summon Configuration
│   └── Summon Cost: 1
└── Star Drop Rates
    └── Array of star weights
```

---

## 🎨 **BANNER IMAGE REQUIREMENTS**

### Aanbevolen Formaat:
```
Resolution: 1024x512 px (2:1 ratio)
Format: PNG with transparency
Size: < 2MB
Import Settings:
  - Texture Type: Sprite (2D and UI)
  - Max Size: 1024
  - Compression: High Quality
```

### Voorbeelden:
```
Normal Stone Banner:
  - Thema: Common/grey aesthetic
  - Kleur: Silver, white, grey tones
  - Style: Simple, clean

Mythical Stone Banner:
  - Thema: Mystical/purple aesthetic
  - Kleur: Purple, blue, magical glow
  - Style: Mystical circles, runes

Legendary Stone Banner:
  - Thema: Legendary/gold aesthetic
  - Kleur: Gold, orange, divine light
  - Style: Epic effects, divine patterns
```

---

## 📝 **DESCRIPTION TEKST VOORBEELDEN**

### Normal Soul Stone
```
"Gather Normal Scrolls to summon common monsters!

Perfect for beginners starting their journey.
Monsters range from 1-3 stars.

Cost: 1 Normal Soul Stone per summon"
```

### Mythical Soul Stone
```
"Harness the power of Mystical Scrolls!

Summon powerful 3-5 star monsters with 
mystical abilities and rare skills.

Cost: 1 Mythical Soul Stone per summon"
```

### Legendary Soul Stone
```
"Unleash the might of Legendary Scrolls!

Only the strongest 4-6 star monsters 
with legendary powers await you!

Cost: 1 Legendary Soul Stone per summon"
```

---

## 🔧 **SETUP STEPS**

### **1. Update NormalSoulStone.asset**

1. Open `/Assets/00 Soulcast/Data/Soul Stones/NormalSoulStone.asset`
2. Ga naar **UI Display** section
3. Assign:

```
Banner Image: [Drag normal banner sprite here]
Description: 
  "Gather Normal Scrolls to summon common monsters!
  
  Perfect for beginners starting their journey.
  Monsters range from 1-3 stars."
```

4. Save Asset

### **2. Create/Update MythicalSoulStone.asset**

Indien niet bestaat:
- Right-click → Create → Soul Casters → Items → Soul Stone
- Name: `MythicalSoulStone`

Configure:
```
Basic Info:
  Stone Name: "Mythical Soul Stone"
  Rarity: Mythical
  Icon: [Mythical scroll icon]

UI Display:
  Banner Image: [Mythical banner sprite]
  Description: [Mythical description]

Summon Configuration:
  Summon Cost: 1

Star Drop Rates (Size: 3):
  Element 0: Stars: 3, Weight: 40
  Element 1: Stars: 4, Weight: 40
  Element 2: Stars: 5, Weight: 20
```

### **3. Create/Update LegendarySoulStone.asset**

Configure:
```
Basic Info:
  Stone Name: "Legendary Soul Stone"
  Rarity: Legendary
  Icon: [Legendary scroll icon]

UI Display:
  Banner Image: [Legendary banner sprite]
  Description: [Legendary description]

Summon Configuration:
  Summon Cost: 1

Star Drop Rates (Size: 3):
  Element 0: Stars: 4, Weight: 30
  Element 1: Stars: 5, Weight: 50
  Element 2: Stars: 6, Weight: 20
```

---

## 🎮 **SUMMON UI CONFIGURATION**

In je **SummonPanel** prefab, de `SummonUI` component:

### Summon Types Array:
```
Summon Types (Size: 3)

Element 0 - Normal:
  Type Name: "Normal"
  Soul Stone: NormalSoulStone
  Type Button: [Normal button reference]
  Banner Image Override: [Leave empty] ← Uses SoulStone.BannerImage
  Description Override: [Leave empty] ← Uses SoulStone.Description

Element 1 - Mythical:
  Type Name: "Mythical"
  Soul Stone: MythicalSoulStone
  Type Button: [Mythical button reference]
  Banner Image Override: [Optional override]
  Description Override: [Optional override]

Element 2 - Legendary:
  Type Name: "Legendary"
  Soul Stone: LegendarySoulStone
  Type Button: [Legendary button reference]
  Banner Image Override: [Optional override]
  Description Override: [Optional override]
```

**Note:** Override velden zijn optioneel! Als ze leeg zijn, wordt automatisch de banner/description uit de SoulStoneData gebruikt.

---

## 🔄 **HOW IT WORKS**

### Automatische Banner & Description:
```csharp
// In SummonUI code:

public Sprite GetBannerImage()
{
    // 1. Check for override
    if (bannerImageOverride != null)
        return bannerImageOverride;
    
    // 2. Use SoulStone banner
    return soulStone.BannerImage;
}

public string GetDescription()
{
    // 1. Check for override
    if (!string.IsNullOrEmpty(descriptionOverride))
        return descriptionOverride;
    
    // 2. Use SoulStone description
    return soulStone.Description;
}
```

### Banner Switch Animation:
```
1. Fade out current banner (0.25s)
2. Swap banner sprite (instant)
3. Update description text (instant)
4. Fade in new banner (0.25s)
```

---

## ✅ **CHECKLIST**

### Soul Stone Assets:
- [ ] NormalSoulStone heeft Banner Image
- [ ] NormalSoulStone heeft Description
- [ ] MythicalSoulStone aangemaakt
- [ ] MythicalSoulStone heeft Banner Image
- [ ] MythicalSoulStone heeft Description
- [ ] LegendarySoulStone aangemaakt
- [ ] LegendarySoulStone heeft Banner Image
- [ ] LegendarySoulStone heeft Description

### Banner Images:
- [ ] Normal banner sprite geïmporteerd
- [ ] Mythical banner sprite geïmporteerd
- [ ] Legendary banner sprite geïmporteerd
- [ ] Alle sprites zijn Sprite type
- [ ] Max size 1024px

### SummonPanel Setup:
- [ ] SummonUI heeft 3 Summon Types
- [ ] Alle Soul Stones linked
- [ ] Alle Type Buttons linked
- [ ] Center Banner Image assigned
- [ ] Description Text assigned

### Testing:
- [ ] Open Summon Panel
- [ ] Click Normal type → Banner changes
- [ ] Click Mythical type → Banner changes
- [ ] Click Legendary type → Banner changes
- [ ] Description updates per type
- [ ] Animation smooth

---

## 🎨 **BANNER CREATION TIPS**

### Design Consistency:
1. **Same size** voor alle banners (1024x512)
2. **Similar style** maar unieke kleuren
3. **Clear focus** in het midden
4. **Readable text** overlay mogelijk

### Color Themes:
```
Normal:     #C0C0C0 (Silver)
Mythical:   #8B00FF (Purple)
Legendary:  #FFD700 (Gold)
```

### Layers (bottom to top):
```
1. Background gradient
2. Mystical effects/particles
3. Central icon/symbol
4. Border/frame
5. Shine/glow effects
```

---

## 💡 **VOORBEELDEN**

### Simpele Setup (Zonder Custom Banners):
```
1. Create 3 Soul Stone assets
2. Add icon to each
3. Add description to each
4. Banner Image = NULL (gebruikt icon als fallback)
5. Link to SummonUI
6. Done!
```

### Complete Setup (Met Custom Banners):
```
1. Create 3 Soul Stone assets
2. Create 3 custom banner images
3. Import as Sprite 2D
4. Assign to Soul Stone assets
5. Write unique descriptions
6. Link to SummonUI
7. Test animations
8. Polish!
```

---

**Je Soul Stone Data is nu uitgebreid met banner en description support! 🔮✨**
