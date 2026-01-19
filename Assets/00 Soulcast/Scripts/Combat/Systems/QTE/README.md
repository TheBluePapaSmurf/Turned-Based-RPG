# QTE System - Quick Start Guide

Complete implementatie van het Quick Time Event systeem voor combat skills.

## 🎯 Overzicht

Het QTE systeem voegt interactieve input-challenges toe aan combat skills, waardoor spelers de effectiviteit van hun vaardigheden kunnen versterken.

### Features
- **4 QTE Types:** Tapping, Swiping, Drawing, Shouting
- **Data-Driven:** Complete configuratie via ScriptableObjects
- **Performance-Based:** Damage/Heal multipliers afhankelijk van prestaties
- **Uitbreidbaar:** Eenvoudig nieuwe QTE types toevoegen
- **Energy Refund:** Bij timeout krijgt speler energie terug

## 📁 File Structuur

```
/Assets/00 Soulcast/Scripts/Combat/Systems/QTE/
├── Core/
│   ├── QTEType.cs                    # Enums voor types en results
│   ├── QTEOutcome.cs                 # Result data met multipliers
│   ├── IQTEPrefab.cs                 # Interface voor QTE controllers
│   ├── QTEManager.cs                 # Singleton manager
│   ├── QTEConfigData.cs              # ScriptableObject configuratie
│   └── BaseQTEController.cs          # Abstract base class
├── Execution/
│   └── SkillExecutorWithQTE.cs       # Skill execution met QTE support
└── Implementations/
    ├── TappingQTEController.cs       # Tap input QTE
    ├── SwipingQTEController.cs       # Swipe gesture QTE
    ├── DrawingQTEController.cs       # Shape drawing QTE
    └── ShoutingQTEController.cs      # Voice/hold input QTE
```

## 🚀 Setup Stappen

### 1. Maak QTE Config Asset

```
Project Window:
Right Click → Create → Soul Casters → Data → QTE Config
```

**Naam:** `QTE Configuration`  
**Locatie:** `/Assets/00 Soulcast/Data/Combat/`

### 2. Configureer QTE Config

Open het asset en stel in:

#### Default Settings
- **Default Time Limit:** `2.0` (seconds)
- **Default Difficulty:** `1`

#### Success Thresholds
- **Perfect Threshold:** `0.95` (95%)
- **Good Threshold:** `0.75` (75%)
- **OK Threshold:** `0.50` (50%)

#### Perfect Multipliers
- **Damage:** `2.0x`
- **Heal:** `1.5x`
- **Buff Chance:** `1.5x`
- **Debuff Chance:** `1.5x`

#### Good Multipliers
- **Damage:** `1.5x`
- **Heal:** `1.3x`
- **Buff Chance:** `1.3x`
- **Debuff Chance:** `1.3x`

#### OK Multipliers
- **Damage:** `1.2x`
- **Heal:** `1.1x`
- **Buff Chance:** `1.1x`
- **Debuff Chance:** `1.1x`

#### Failure Penalties
- **All:** `0.5x`

#### Timeout Settings
- **All:** `0.7x`
- **Refund Energy:** `✓`
- **Refund Percentage:** `0.5` (50%)

### 3. Maak QTE Prefabs

Voor elk QTE type maak je een Canvas prefab:

#### Tapping QTE Prefab

```
Hierarchy:
Right Click → UI → Canvas

TappingQTE (Canvas)
├── Panel (Background)
├── InstructionText (TextMeshPro)
├── CounterText (TextMeshPro)
├── VolumeBar (Slider)
└── ProgressBar (Slider)
```

**Component Setup:**
1. Add `TappingQTEController` component
2. Configureer settings:
   - Base Taps Required: `5`
   - Tap Window: `0.2` seconds
3. Link UI references in inspector
4. Stel kleuren in voor feedback

**Sla op als:** `/Assets/00 Soulcast/Prefabs/Combat/QTE/TappingQTE.prefab`

#### Swiping QTE Prefab

```
SwipingQTE (Canvas)
├── Panel (Background)
├── InstructionText (TextMeshPro)
├── DirectionArrow (Image)
└── ProgressBar (Slider)
```

**Component Setup:**
1. Add `SwipingQTEController` component
2. Configureer settings:
   - Swipe Threshold: `50` pixels
   - Base Swipes Required: `3`
3. Assign arrow sprites (Up, Down, Left, Right)
4. Link UI references

**Sla op als:** `/Assets/00 Soulcast/Prefabs/Combat/QTE/SwipingQTE.prefab`

#### Drawing QTE Prefab

```
DrawingQTE (Canvas)
├── Panel (Background)
├── InstructionText (TextMeshPro)
├── ShapeTemplate (Image)
├── DrawingLine (GameObject with LineRenderer)
└── ProgressBar (Slider)
```

**Component Setup:**
1. Add `DrawingQTEController` component
2. Configureer settings:
   - Accuracy Threshold: `0.75` (75%)
   - Min Points Required: `20`
3. Assign shape sprites (Circle, Triangle, Square, Star)
4. Setup LineRenderer voor drawing feedback
5. Link UI references

**Sla op als:** `/Assets/00 Soulcast/Prefabs/Combat/QTE/DrawingQTE.prefab`

#### Shouting QTE Prefab

```
ShoutingQTE (Canvas)
├── Panel (Background)
├── InstructionText (TextMeshPro)
├── VolumeBar (Slider)
├── FeedbackText (TextMeshPro)
└── ProgressBar (Slider)
```

**Component Setup:**
1. Add `ShoutingQTEController` component
2. Configureer settings:
   - Volume Threshold: `0.5`
   - Required Duration: `1.0` seconds
   - Use Microphone: `false` (gebruik keyboard fallback)
   - Shout Key: `Space`
3. Link UI references

**Sla op als:** `/Assets/00 Soulcast/Prefabs/Combat/QTE/ShoutingQTE.prefab`

### 4. Link Prefabs in QTE Config

Open het `QTE Configuration` asset:

**QTE Mappings:**
- **Tapping** → `TappingQTE.prefab`
- **Swiping** → `SwipingQTE.prefab`
- **Drawing** → `DrawingQTE.prefab`
- **Shouting** → `ShoutingQTE.prefab`

### 5. Setup QTE Manager in Scene

In je Combat Scene (bijv. `CombatTestScene`):

```
Hierarchy:
Create Empty → "QTE Manager"
```

**Component Setup:**
1. Add `QTEManager` component
2. Assign `QTE Configuration` asset
3. Create UI container:
   - Create Canvas child: "QTE Container"
   - Canvas Scaler: Scale with Screen Size
   - Reference Resolution: `1920 x 1080`
4. Assign container Transform to QTE Manager

**Hierarchy Result:**
```
QTE Manager
└── QTE Container (Canvas)
```

### 6. Configureer Skills met QTE

Open je SkillData assets in de Inspector:

**Bijvoorbeeld voor "Fireball" skill:**

```
QTE Configuration:
├── Requires QTE: ✓
├── QTE Type: "Tapping"
├── QTE Difficulty: 2
└── QTE Time Limit: 2.5
```

**QTE Type Opties:**
- `"None"` - Geen QTE
- `"Tapping"` - Rapid tapping
- `"Swiping"` - Directional swipes
- `"Drawing"` - Shape drawing
- `"Shouting"` - Voice/hold input

**Difficulty Levels:**
- `1` - Tutorial/Easy
- `2` - Normal
- `3` - Intermediate
- `4` - Hard
- `5` - Expert/Ultimate

## 🎮 Gameplay Flow

### Player Perspective

1. **Selecteer skill** in combat
2. **Animatie speelt** af
3. **QTE verschijnt** met instructies
4. **Input uitvoeren** binnen time limit
5. **Resultaat tonen** (Perfect/Good/OK/Fail/Timeout)
6. **Skill effect** wordt toegepast met multipliers

### Performance Rewards

| Result | Damage | Heal | Buff/Debuff | Energy |
|--------|--------|------|-------------|---------|
| Perfect | 2.0x | 1.5x | 1.5x | - |
| Good | 1.5x | 1.3x | 1.3x | - |
| OK | 1.2x | 1.1x | 1.1x | - |
| Fail | 0.5x | 0.5x | 0.5x | - |
| Timeout | 0.7x | 0.7x | 0.7x | 50% refund |

## 🔧 Testing

### Test in Play Mode

1. Start `CombatTestScene`
2. Gebruik skill met QTE enabled
3. Test verschillende QTE types
4. Controleer multipliers in logs

### Debug Logging

Enable in `QTEManager.cs`:
```csharp
Debug.Log($"QTE Started: {qteType}");
Debug.Log($"QTE Result: {outcome.Result}");
Debug.Log($"Performance: {outcome.PerformanceScore:F2}");
Debug.Log($"Damage Multiplier: {outcome.DamageMultiplier:F2}x");
```

### Common Issues

**QTE niet zichtbaar:**
- Check QTE Manager in scene
- Verify QTE Container Canvas
- Check prefab mappings in config

**Input werkt niet:**
- Verify Input System package installed
- Test keyboard fallback
- Check InputAction bindings

**Multipliers niet applied:**
- Check CombatManager gebruikt SkillExecutorWithQTE
- Verify skill has RequiresQTE checked
- Log QTE outcome values

## 🎨 UI Customization

### Styling Tips

**Kleuren:**
- Background: Semi-transparent dark
- Success: Green (#00FF00)
- Fail: Red (#FF0000)
- Warning: Yellow (#FFFF00)

**Fonts:**
- Instructions: Bold, 24-32pt
- Counter/Feedback: Bold, 36-48pt
- Progress: 18-24pt

**Animaties:**
- Fade in: 0.2s
- Success pulse: 0.3s
- Fail shake: 0.2s

### Responsive Design

Gebruik Canvas Scaler:
```
UI Scale Mode: Scale With Screen Size
Reference Resolution: 1920 x 1080
Match: 0.5 (Width/Height)
```

## 🔄 Uitbreiding

### Nieuwe QTE Type Toevoegen

**1. Update QTEType enum:**
```csharp
// In QTEType.cs
public enum QTEType
{
    None,
    Tapping,
    Swiping,
    Drawing,
    Shouting,
    Rhythm      // NIEUW
}
```

**2. Maak Controller:**
```csharp
// RhythmQTEController.cs
using Soulcast.Combat.QTE;

public class RhythmQTEController : BaseQTEController
{
    protected override void OnQTEStart()
    {
        // Setup rhythm game
    }
    
    protected override void OnQTEEnd()
    {
        // Cleanup
    }
}
```

**3. Maak Prefab:**
- Create Canvas UI
- Add RhythmQTEController
- Configure settings
- Save as prefab

**4. Link in Config:**
- Add to QTE Mappings array
- Select QTE Type: Rhythm
- Assign prefab

## 📊 Best Practices

### Difficulty Balancing

**Per Skill Type:**
- Basic Attacks: Geen QTE
- Normal Skills: Difficulty 1-2, 2-3s time
- Special Skills: Difficulty 3-4, 3-4s time
- Ultimate Skills: Difficulty 4-5, 4-5s time

### Performance Targets

**Success Rates:**
- Perfect: 10-20% (expert players)
- Good: 30-40% (average players)
- OK: 30-40% (casual players)
- Fail: 10-20% (expected failure)

### Input Design

1. **Forgiving Timing:** Geef spelers ruime windows
2. **Clear Feedback:** Visueel en audio
3. **Keyboard Fallback:** Voor alle QTE types
4. **Accessibility:** Overweeg assist modes

## 📝 Integration Checklist

- [ ] QTE Config asset aangemaakt
- [ ] 4 QTE prefabs gemaakt en geconfigureerd
- [ ] Prefabs gelinkt in QTE Config
- [ ] QTE Manager in scene geplaatst
- [ ] QTE Container Canvas opgezet
- [ ] Skills geconfigureerd met QTE
- [ ] CombatManager gebruikt QTE execution
- [ ] Getest in Play Mode
- [ ] UI styling afgerond
- [ ] Performance gebalanceerd

## 🎓 Next Steps

1. **Test alle QTE types** in combat
2. **Balance difficulty** per skill level
3. **Polish UI feedback** met animaties
4. **Add sound effects** voor success/fail
5. **Create tutorial** voor eerste QTE
6. **Consider accessibility** opties

Voor vragen of problemen, check de technische documentatie of debug logs!
