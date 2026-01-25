# VFX System Integration Guide

## Architectuur Overzicht

Het VFX systeem is geïntegreerd met SkillData voor maximale flexibiliteit en minimale dubbele configuratie.

```
SkillData (Primary)
├── Cast VFX → Launch projectile, charging effect
├── Impact VFX → Explosion, impact effect
└── Hit VFXs[] → Per-hit effects (multi-hit skills)
    ↓
VFXConfigurationLibrary (Global)
└── Shared VFX configurations
    ↓
VFXAnimationEventReceiver (Local fallback)
└── Character-specific VFX overrides
```

## VFX Resolution Priority

Bij een `SpawnVFXById("Fireball_Launch")` call zoekt het systeem in deze volgorde:

1. **Current Skill VFX** (hoogste prioriteit)
   - `skill.CastVFX`
   - `skill.ImpactVFX`
   - `skill.HitVFXs[]`

2. **VFX Library** (global shared)
   - `CombatVFXManager.vfxLibrary`

3. **Local VFX** (character override)
   - `VFXAnimationEventReceiver.vfxConfigurations[]`

## Integration met Combat Flow

### A. Via SkillData (Automatisch)

**Setup:**
```
SkillData → VFX Configuration (Advanced)
├── Cast VFX: VFX_Fireball_Projectile
└── Impact VFX: VFX_Fireball_Explosion
```

**Runtime:**
```csharp
// In SkillExecutorWithQTE
CombatVFXManager.Instance.SpawnSkillVFX(skill, caster, targets);
// → Spawnt automatisch skill.CastVFX als die bestaat
```

**Voordelen:**
- ✅ Geen animation events nodig
- ✅ VFX gekoppeld aan skill data
- ✅ Makkelijk te beheren per skill
- ✅ Works out-of-the-box

### B. Via Animation Events (Handmatig)

**Setup:**
```
Animator → Animation Clip → Add Event
Function: SpawnVFXById
String: "Fireball_Launch"
```

**Runtime:**
```csharp
// VFXAnimationEventReceiver.SpawnVFXById("Fireball_Launch")
// 1. Check current skill
// 2. Check VFX library  
// 3. Check local configs
// → Spawnt eerste match
```

**Voordelen:**
- ✅ Frame-perfecte timing
- ✅ Flexibele event scheduling
- ✅ Multiple VFX per animation
- ✅ Animator preview support

## Use Cases

### Use Case 1: Simple Single-Hit Skill

**SkillData: `BasicPunch`**
```
Impact VFX: VFX_Punch_Impact
```

**Result:**
- Automatisch spawnt bij skill execution
- Hit effect op target
- Damage + sound sync

### Use Case 2: Projectile Skill

**SkillData: `Fireball`**
```
Cast VFX: VFX_Fireball_Projectile
Impact VFX: VFX_Fireball_Explosion
```

**Animation Event (optioneel voor timing):**
```
Frame 12: SpawnVFXById("Fireball_Launch")
```

**Result:**
- Cast VFX spawnt bij skill start (of animation event)
- Projectile vliegt naar target
- Impact VFX spawnt bij collision
- Damage applied on hit

### Use Case 3: Beam Skill

**SkillData: `Lightning`**
```
Cast VFX: VFX_Lightning_Beam
```

**Animation Event:**
```
Frame 8: SpawnVFXById("Lightning_Beam")
```

**Result:**
- Beam spawnt en connects caster → target
- Dynamische lengte update
- Continuous damage mogelijk
- Auto-destroy na duration

### Use Case 4: Multi-Hit Combo

**SkillData: `SwordCombo`**
```
Number Of Hits: 3
Hit VFXs:
  [0] VFX_Slash_Light
  [1] VFX_Slash_Medium
  [2] VFX_Slash_Heavy_Finisher
```

**Code Integration:**
```csharp
for (int i = 0; i < skill.NumberOfHits; i++)
{
    CombatVFXManager.Instance.SpawnSkillHitVFX(
        skill, i, caster, target, damageCallback
    );
    yield return new WaitForSeconds(hitDelay);
}
```

**Result:**
- Elk hit krijgt eigen VFX
- Escalating visual intensity
- Per-hit damage application

## Best Practices

### Organization

**Voor gedeelde VFX:**
```
VFX Library → Add to MainVFXLibrary
Use in: Multiple skills, animation events
```

**Voor skill-specific VFX:**
```
SkillData → Cast/Impact/Hit VFX fields
Use in: That skill only
```

**Voor character-specific VFX:**
```
VFXAnimationEventReceiver → vfxConfigurations[]
Use in: That character's animations
```

### Naming Conventions

**VFX Configuration Data:**
```
VFX_[Skill]_[Type]_[Element]
Examples:
- VFX_Fireball_Projectile_Fire
- VFX_IceSpike_Hit_Ice
- VFX_Lightning_Beam_Electric
```

**VFX IDs (for animation events):**
```
[Skill]_[Event]
Examples:
- "Fireball_Launch"
- "IceSpike_Impact"
- "Lightning_Beam"
```

### Performance

**SkillData VFX:** Fast lookup, no dictionary search
**Library VFX:** Cached, fast dictionary lookup
**Local VFX:** Slowest, array iteration

→ Gebruik SkillData voor frequent gebruikte VFX!

## Migration Guide

### Van oude setup naar nieuwe setup:

**Oud:**
```
CombatVFXManager.vfxLibrary[] → Grote lijst
Animation Events → Spawnt via ID lookup
```

**Nieuw:**
```
1. Maak VFXConfigurationLibrary
2. Migrate configs naar library
3. Koppel library aan manager
4. Voeg VFX toe aan SkillData fields
5. (Optioneel) Behoud animation events voor timing
```

**Voordelen:**
- ✅ Beter georganiseerd
- ✅ Skill-VFX koppeling zichtbaar
- ✅ Minder dubbele configuratie
- ✅ Makkelijker te debuggen

## Debugging Tips

**VFX spawnt niet:**
```
1. Check SkillData VFX fields
2. Check VFX Library bevat config
3. Check VFX ID spelling
4. Check console warnings
```

**Verkeerde VFX spawnt:**
```
1. Check current skill is set
2. Check VFX ID matches
3. Check priority order
```

**Multiple VFX spawnen:**
```
1. Check animation events
2. Check skill VFX settings
3. Expected als beide geconfigureerd!
```

## Code Examples

### Spawn Skill VFX (Auto)

```csharp
// In skill execution
CombatVFXManager.Instance.SpawnSkillVFX(skill, caster, targets);
// Gebruikt automatisch skill.CastVFX
```

### Spawn Specific VFX

```csharp
// Via ID
CombatVFXManager.Instance.SpawnVFX(
    "Fireball_Launch", 
    caster, 
    target, 
    damageCallback
);
```

### Spawn Multi-Hit VFX

```csharp
// Per hit
for (int i = 0; i < skill.NumberOfHits; i++)
{
    CombatVFXManager.Instance.SpawnSkillHitVFX(
        skill, 
        i, // Hit index
        caster, 
        target, 
        (t) => t.TakeDamage(damage)
    );
}
```

### Custom Damage Logic

```csharp
CombatVFXManager.Instance.SpawnVFX(
    "CustomVFX",
    caster,
    target,
    (hitTarget) => {
        // Custom damage calculation
        int baseDamage = caster.Monster.Stats.CurrentAttack;
        int finalDamage = CalculateDamage(baseDamage, hitTarget);
        
        hitTarget.TakeDamage(finalDamage);
        
        // Apply additional effects
        ApplyBurn(hitTarget, 3);
    }
);
```

## See Also

- **README.md** - Quick start guide
- **VFXSetupGuide.md** - Stap-voor-stap setup
- **SYSTEM_OVERVIEW.md** - Complete technical overview
- **SkillData.cs** - Skill system integration
