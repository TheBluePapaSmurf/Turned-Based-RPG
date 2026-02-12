# Elemental Skill Variant System - Complete Setup Guide

## 🎯 Overzicht

Het **Elemental Skill Variant System** maakt één modulaire skill die zich **volledig aanpast** aan het element type van de speler:

✅ **Skill Naam** - "Fireball" vs "Waterball" vs "Earthball"  
✅ **Beschrijving** - Unieke tekst per element  
✅ **Icon** - Verschillende sprites per element  
✅ **VFX** - Element-specifieke visual effects  
✅ **Effects** - Optioneel verschillende status effects per element  

**Eén skill asset = Alle elementen ondersteund!**

---

## 📦 Wat Je Nodig Hebt

### VFX Assets (Per Element)
```
/Assets/00 Soulcast/Data/VFX/Wizard/
├── Fireball VFX.asset      ← Create → Soul Casters → VFX → VFX Configuration
├── Waterball VFX.asset     ← Create → Soul Casters → VFX → VFX Configuration
└── Earthball VFX.asset     ← Create → Soul Casters → VFX → VFX Configuration
```

### Icon Sprites (Per Element)
```
/Assets/00 Soulcast/2D/Icons/Skills/
├── Fireball_Icon.png       ← Fire skill icon
├── Waterball_Icon.png      ← Water skill icon
└── Earthball_Icon.png      ← Earth skill icon
```

---

## 🛠️ Complete Setup - Stap voor Stap

### **Stap 1: Creëer VFX Configuraties** (Eenmalig per element)

Voor elk element, maak een VFX Configuration:

1. **Right-click** in `/Assets/00 Soulcast/Data/VFX/Wizard/`
2. `Create` → `Soul Casters` → `VFX` → `VFX Configuration`
3. Naam: `"Fireball VFX"`

4. **Configureer Fireball VFX:**
```
VFX ID: "Fireball_Projectile"
VFX Type: Projectile
VFX Prefab: [Sleep je fire particle prefab hiernaartoe]
Impact VFX Prefab: [Sleep fire explosion prefab hiernaartoe]
Projectile Speed: 15
Use Homing: ✓
Spawn Sound: Fire_Launch.wav
Impact Sound: Fire_Explosion.wav
```

5. **Herhaal voor Water en Earth:**
   - Waterball VFX (blauwe particles)
   - Earthball VFX (bruine particles)

---

### **Stap 2: Creëer Elemental Skill Variants Asset**

1. **Right-click** in `/Assets/00 Soulcast/Data/Skills/Player/Wizard/`
2. `Create` → `Soul Casters` → `Data` → `Elemental Skill Variants`
3. Naam: `"Magic Ball Variants"`

4. **Configureer de Variants:**

#### Elemental Variants: Size = 3

**[0] Fire Variant:**
```
Element Type: Fire
Skill Name: "Fireball"
Description: "Launches a blazing ball of fire that explodes on impact, dealing fire damage and potentially burning enemies."
Icon: [Sleep Fireball_Icon.png hiernaartoe]
VFX Configuration: Fireball VFX
Elemental Effects: [Leeg - gebruik basis effects]
```

**[1] Water Variant:**
```
Element Type: Water
Skill Name: "Waterball"
Description: "Hurls a sphere of pressurized water that splashes enemies, dealing water damage and potentially slowing them."
Icon: [Sleep Waterball_Icon.png hiernaartoe]
VFX Configuration: Waterball VFX
Elemental Effects: [Optioneel - voeg Slow effect toe]
```

**[2] Earth Variant:**
```
Element Type: Earth
Skill Name: "Earthball"
Description: "Throws a heavy boulder that crashes into enemies, dealing earth damage and potentially stunning them."
Icon: [Sleep Earthball_Icon.png hiernaartoe]
VFX Configuration: Earthball VFX
Elemental Effects: [Optioneel - voeg Stun effect toe]
```

#### Default Variant (Optioneel):
```
Skill Name: "Magic Ball"
Description: "A basic magical projectile."
Icon: [Neutral icon]
VFX Configuration: [Neutral VFX]
```

---

### **Stap 3: Setup de Wizard Skill**

1. **Open of creëer** je Wizard skill: `"Magic Ball.asset"`

2. **Basis Configuratie:**
```
Identity:
├── Skill Name: "Magic Ball"        ← Fallback naam
├── Skill Type: Normal
└── Description: "Generic magic projectile"  ← Fallback beschrijving

Elemental Variants:
└── [Sleep "Magic Ball Variants" hiernaartoe] ← BELANGRIJK!

Targeting:
├── Target Type: Enemy
├── Number of Targets: 1
└── Range Type: Ranged

Energy:
├── Energy Cost: 60
└── Energy Regen Per Turn: 0

Effects:
└── [0] Damage (1.8x Attack scaling)

VFX Configuration: [Leeg - gebruikt elemental variants]
Icon: [Leeg - gebruikt elemental variants]
```

**Belangrijk:** De `Elemental Variants` field moet ingevuld zijn!

---

## 🎮 Hoe Het Werkt In-Game

### Scenario 1: Fire Wizard Cast Skill

```
Player: Fire Wizard
Skill: Magic Ball (base asset)
         ↓
System detecteert: caster.Monster.Element = Fire
         ↓
Haalt Fire variant op:
├── Naam wordt: "Fireball"
├── Beschrijving: "Launches a blazing ball of fire..."
├── Icon: Fireball_Icon.png
├── VFX: Fireball VFX (red particles)
└── Effects: Basis damage effects
         ↓
UI toont: "Fireball" met fire icon
         ↓
Player cast → Fire particles spawnen
```

### Scenario 2: Water Wizard Cast Dezelfde Skill

```
Player: Water Wizard
Skill: Magic Ball (HETZELFDE base asset!)
         ↓
System detecteert: caster.Monster.Element = Water
         ↓
Haalt Water variant op:
├── Naam wordt: "Waterball"
├── Beschrijving: "Hurls a sphere of pressurized water..."
├── Icon: Waterball_Icon.png
├── VFX: Waterball VFX (blue particles)
└── Effects: Basis damage + Slow effect
         ↓
UI toont: "Waterball" met water icon
         ↓
Player cast → Water particles spawnen
```

**Same skill asset, different element = Complete transformation!** ✨

---

## 💡 Advanced Features

### Custom Effects Per Element

In de Elemental Variants, kun je `Elemental Effects` toevoegen:

**Fireball (Fire):**
```
Elemental Effects: Size = 2
[0] Damage (2.0x Attack)
[1] Debuff: Burn (3 turns, 70% chance)
```

**Waterball (Water):**
```
Elemental Effects: Size = 2
[0] Damage (1.8x Attack)
[1] Debuff: Slow (2 turns, 80% chance)
```

**Earthball (Earth):**
```
Elemental Effects: Size = 2
[0] Damage (2.2x Attack)
[1] Debuff: Stun (1 turn, 50% chance)
```

**Result:** Elke element heeft unieke effecten terwijl het dezelfde skill is!

---

## 📊 API Reference

### SkillData - Nieuwe Methoden

```csharp
// Get element-specific skill name
string skillName = skill.GetSkillName(ElementType.Fire);
// Returns: "Fireball"

// Get element-specific description
string desc = skill.GetDescription(ElementType.Water);
// Returns: "Hurls a sphere of pressurized water..."

// Get element-specific icon
Sprite icon = skill.GetIcon(ElementType.Earth);
// Returns: Earthball_Icon sprite

// Get element-specific VFX
VFXConfigurationData vfx = skill.GetVFXConfiguration(ElementType.Fire);
// Returns: Fireball VFX

// Get element-specific effects
List<SkillEffect> effects = skill.GetEffects(ElementType.Water);
// Returns: Custom water effects or base effects
```

---

## 🔍 Troubleshooting

### Skill toont basis naam in plaats van element naam

**Probleem:** UI toont "Magic Ball" in plaats van "Fireball"  
**Oplossing:** 
1. Check of `Elemental Variants` field is ingevuld op de skill
2. Gebruik `skill.GetSkillName(elementType)` in plaats van `skill.SkillName`
3. Zorg dat je het juiste element type doorgeeft

### VFX spawnt niet

**Probleem:** Geen VFX bij skill cast  
**Oplossing:**
1. Check of VFX Configuration is ingevuld in de variant
2. Verify dat de VFX ID matched met animation event
3. Check console voor errors

### Icon toont niet in UI

**Probleem:** Standaard icon in plaats van element icon  
**Oplossing:**
1. Gebruik `skill.GetIcon(elementType)` in UI code
2. Check of icon sprite is toegewezen in variant
3. Verify dat sprite import settings correct zijn

---

## 🎨 Best Practices

### 1. Consistente Naming Convention
```
Fire Element:
├── Skill Name: "Fireball"
├── VFX: "Fireball VFX"
├── Icon: "Fireball_Icon"
└── Sound: "Fire_Launch"

Water Element:
├── Skill Name: "Waterball"
├── VFX: "Waterball VFX"
├── Icon: "Waterball_Icon"
└── Sound: "Water_Splash"
```

### 2. Balanced Stats Across Elements
Zorg dat alle elementen vergelijkbare power levels hebben:
```
Fire: 2.0x damage + Burn (DoT)
Water: 1.8x damage + Slow (Control)
Earth: 2.2x damage + Stun (CC)
```

### 3. Shared Core Mechanics
Basis properties blijven hetzelfde:
- ✅ Energy cost
- ✅ Cooldown
- ✅ Target type
- ✅ Range type
- ✅ Number of targets

Alleen visual/thematic verschillen per element!

### 4. Always Provide Fallback
Stel altijd een Default Variant in voor:
- Neutral element monsters
- Testing scenarios
- Future-proofing

---

## 🚀 Uitbreiden Naar Nieuwe Elementen

Wil je **Wind**, **Light**, of **Dark** toevoegen?

### Stap 1: Creëer VFX
```
/Assets/00 Soulcast/Data/VFX/Wizard/
└── Windball VFX.asset  ← Nieuwe VFX config
```

### Stap 2: Update Variants
```
Open: Magic Ball Variants.asset
Elemental Variants: Size = 4  ← Vergroot met 1

[3] Wind Variant:
├── Element Type: Wind
├── Skill Name: "Windball"
├── Description: "Summons a swirling vortex..."
├── Icon: Windball_Icon
└── VFX Configuration: Windball VFX
```

**Klaar!** Alle bestaande Wizard skills ondersteunen nu automatisch Wind element.

---

## 📝 Voorbeeld Use Cases

### 1. Wizard Projectile
- Fire: Fireball
- Water: Waterball
- Earth: Earthball

### 2. Wizard AOE
- Fire: Flame Burst
- Water: Tidal Wave
- Earth: Earthquake

### 3. Wizard Buff
- Fire: Flame Shield
- Water: Water Barrier
- Earth: Stone Skin

### 4. Wizard Summon
- Fire: Fire Elemental
- Water: Water Elemental
- Earth: Earth Elemental

**Eén skill per type = 3+ varianten automatisch!**

---

## 📚 Related Files

- **ElementalSkillVariant.cs** - Variant systeem
- **SkillData.cs** - Uitgebreid met element support
- **VFXAnimationEventReceiver.cs** - VFX spawning
- **ElementType.cs** - Element definitie

---

## ✅ Quick Checklist

Setup per Wizard skill:

- [ ] Creëer VFX configs voor alle elementen
- [ ] Verzamel icon sprites voor alle elementen
- [ ] Creëer Elemental Skill Variants asset
- [ ] Configureer alle element varianten
- [ ] Koppel variants aan skill asset
- [ ] Test met Fire Wizard
- [ ] Test met Water Wizard
- [ ] Test met Earth Wizard
- [ ] Verify UI toont correcte namen/icons
- [ ] Verify VFX spawnen correct

---

**Created by:** Bezi AI Assistant  
**Version:** 2.0 - Full Modular System  
**Last Updated:** 2024
