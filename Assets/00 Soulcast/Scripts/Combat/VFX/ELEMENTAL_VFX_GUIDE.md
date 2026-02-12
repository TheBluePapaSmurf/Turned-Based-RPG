# Elemental VFX System - Setup Guide

## 📋 Overzicht

Het **Elemental VFX System** maakt het mogelijk om automatisch VFX te wisselen op basis van het **Element Type** van de caster. Perfect voor Wizard skills die verschillende elementen moeten ondersteunen!

### Voordelen
✅ **Eén skill** voor alle elementen  
✅ **Automatische VFX selectie** op basis van caster element  
✅ **Gemakkelijk uitbreidbaar** naar nieuwe elementen  
✅ **Geen code duplicatie** - alle stats blijven hetzelfde  

---

## 🎯 Hoe Het Werkt

```
Player (Fire Element) cast "Elemental Projectile"
         ↓
Systeem detecteert: caster.Monster.Element = Fire
         ↓
GetVFXConfiguration(ElementType.Fire)
         ↓
Returnt: Fireball VFX Config
         ↓
Spawns: Fire particles & explosions
```

---

## 🛠️ Setup Instructies

### Stap 1: Creëer Element-Specific VFX Configuraties

Voor elk element, maak een VFX Configuration aan:

1. **Right-click** in Project window
2. `Create` → `Soul Casters` → `VFX` → `VFX Configuration`
3. Maak de volgende configs:

```
/Assets/00 Soulcast/Data/VFX/Wizard/
├── Fireball VFX.asset      ← Fire element
├── Waterball VFX.asset     ← Water element
└── Earthball VFX.asset     ← Earth element
```

4. Configureer elke VFX:
   - **VFX ID:** Unieke naam (bijv. "Fireball_Projectile")
   - **VFX Type:** Projectile
   - **VFX Prefab:** Sleep je fire/water/earth particle prefab
   - **Impact VFX:** Impact effect
   - **Settings:** Snelheid, homing, etc.

---

### Stap 2: Creëer Elemental VFX Configuration

1. **Right-click** in Project window
2. `Create` → `Soul Casters` → `VFX` → `Elemental VFX Configuration`
3. Naam: **"Wizard Projectile Elemental VFX"**

4. **Configureer de mappings:**
   ```
   Elemental Mappings: Size = 3
   
   [0] Element Type: Fire
       VFX Configuration: Fireball VFX
   
   [1] Element Type: Water
       VFX Configuration: Waterball VFX
   
   [2] Element Type: Earth
       VFX Configuration: Earthball VFX
   
   Default VFX: (Optioneel - fallback als element niet gevonden)
   ```

---

### Stap 3: Setup Wizard Skill

1. Open je Wizard skill (bijv. "Elemental Projectile")
2. In de Inspector:

```
VFX Configuration:
├── VFX Configuration: [Leeg of neutral fallback]
└── Elemental VFX Configuration: Wizard Projectile Elemental VFX ← Sleep hier!
```

**Belangrijk:** Het veld "Elemental VFX Configuration" heeft prioriteit boven "VFX Configuration"!

---

### Stap 4: Test Het Systeem

1. Start een combat encounter
2. Selecteer een Wizard met **Fire** element
3. Cast de skill → Ziet fire particles
4. Wissel naar **Water** wizard
5. Cast dezelfde skill → Ziet water particles

---

## 🎮 Voorbeeld Use Cases

### Wizard Elemental Projectile

**Skill:** Elemental Projectile  
**Element Mappings:**
- Fire → Red flames with explosion
- Water → Blue water splash
- Earth → Brown rocks with dust cloud

### Wizard Elemental Blast (AOE)

**Skill:** Elemental Blast  
**Element Mappings:**
- Fire → Fire explosion (orange/red)
- Water → Water burst (blue)
- Earth → Earth shockwave (brown/green)

### Wizard Elemental Buff

**Skill:** Elemental Shield  
**Element Mappings:**
- Fire → Flame aura
- Water → Water shield
- Earth → Stone armor

---

## 📝 Technical Details

### VFX Selection Priority

Het systeem zoekt VFX in deze volgorde:

1. **Elemental VFX Configuration** → Kijkt naar caster element
2. **Default VFX** (in Elemental Config) → Fallback
3. **Standard VFX Configuration** → Laatste fallback

### Code Flow

```csharp
// In VFXAnimationEventReceiver.cs
ElementType casterElement = currentCaster.Monster.Element;
VFXConfigurationData vfxConfig = currentSkill.GetVFXConfiguration(casterElement);
```

### Supported Element Types

```csharp
public enum ElementType
{
    Neutral,   // Fallback
    Fire,      // Vuur
    Water,     // Water
    Earth,     // Aarde
    Wind,      // Wind
    Light,     // Licht
    Dark       // Duisternis
}
```

---

## 🔧 Uitbreiden Naar Nieuwe Elementen

### Toevoegen Wind Element

1. Maak nieuwe VFX: **"Windball VFX.asset"**
2. Open **"Wizard Projectile Elemental VFX"**
3. Vergroot Elemental Mappings size met 1
4. Nieuwe mapping:
   - Element Type: **Wind**
   - VFX Configuration: **Windball VFX**

**Klaar!** Alle Wizard skills ondersteunen nu automatisch Wind element.

---

## ⚠️ Troubleshooting

### VFX spawnt niet
- **Check:** Is Elemental VFX Configuration ingevuld op de skill?
- **Check:** Heeft de mapping een VFX voor dit element?
- **Check:** Is de VFX ID correct in de animation event?

### Verkeerde VFX spawnt
- **Check:** Welk element heeft de caster? (Debug log toont dit)
- **Check:** Is de mapping correct geconfigureerd?
- **Check:** Is er een Default VFX ingesteld als fallback?

### Debug Logging
```
[VFXAnimationEventReceiver] ✗ VFX 'Projectile_VFX' niet gevonden!
- Caster Element: Fire              ← Check dit!
- Skill: Elemental Projectile
- Elemental VFX: Yes                ← Moet Yes zijn
```

---

## 🎨 Best Practices

### 1. Consistente Naming
```
Fireball VFX      ← Fire variant
Waterball VFX     ← Water variant
Earthball VFX     ← Earth variant
```

### 2. Shared Settings
Gebruik vergelijkbare settings voor alle element variants:
- Zelfde projectile speed
- Zelfde homing strength
- Zelfde impact timing

### 3. VFX ID Convention
```
"Wizard_Projectile_Fire"   ← Descriptief
"Wizard_Blast_Water"       ← Element duidelijk
"Wizard_Buff_Earth"        ← Consistent formaat
```

### 4. Fallback VFX
Altijd een Default VFX instellen voor edge cases:
- Neutral element monsters
- Testing zonder volledig element systeem
- Future-proofing voor nieuwe elementen

---

## 📚 Related Files

- **ElementalVFXConfigurationData.cs** - Hoofdscript
- **SkillData.cs** - Uitgebreid met `GetVFXConfiguration()`
- **VFXAnimationEventReceiver.cs** - VFX spawning met element support
- **ElementType.cs** - Element type definitie

---

## 💡 Advanced Tips

### Multi-Element Skills
Voor skills die meerdere elementen combineren:

```csharp
// Custom implementatie in SkillData
public VFXConfigurationData GetCombinedElementVFX(ElementType element1, ElementType element2)
{
    // Logica voor gecombineerde elementen
}
```

### Dynamic Element Switching
Voor transformatie mechanics:

```csharp
// Monster kan element veranderen
monster.SetElement(ElementType.Fire);
// VFX update automatisch bij volgende skill cast
```

---

**Gemaakt door:** Bezi AI Assistant  
**Versie:** 1.0  
**Laatst bijgewerkt:** 2024
