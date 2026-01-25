# Combat VFX System - Complete Overview

## ✨ Wat is dit systeem?

Een volledig modulair VFX systeem voor Soul Casters combat dat:
- ✅ VFX spawnt via animation events
- ✅ Automatisch damage + sound toepast bij hit
- ✅ Projectiles die targets zelfstandig vinden (homing)
- ✅ Beams die dynamisch in lengte aanpassen
- ✅ Hit particles correct op targets toepast

## 📦 Components

### Core Scripts

1. **VFXType.cs** - Enum definities voor VFX types
2. **VFXConfiguration.cs** - Configuratie class voor VFX settings
3. **VFXConfigurationData.cs** - ScriptableObject wrapper
4. **CombatVFXManager.cs** - Singleton manager (op Combat Systems)
5. **VFXAnimationEventReceiver.cs** - Ontvangt animation events
6. **VFXSpawner.cs** - Spawnt en configureert VFX
7. **VFXProjectile.cs** - Tracking projectile behavior
8. **VFXBeam.cs** - Dynamic beam scaling behavior

### Editor Scripts

9. **VFXConfigurationEditor.cs** - Custom inspector met tips

## 🎯 VFX Types

### 🎯 Hit
- **Gebruik**: Direct impact op target
- **Spawnt**: Op target positie, volgt target
- **Damage**: Bij spawn + impact sound
- **Voorbeeld**: Sword slash, punch impact

### 💥 Blast
- **Gebruik**: AOE explosies, magic bursts
- **Spawnt**: Op caster/target locatie, statisch
- **Damage**: Bij spawn
- **Voorbeeld**: Fireball explosion, ice burst

### ⚡ Beam
- **Gebruik**: Laser beams, lightning, energy rays
- **Spawnt**: Tussen origin en target
- **Gedrag**: Real-time lengte aanpassing, LineRenderer
- **Damage**: Continuous ticking mogelijk
- **Voorbeeld**: Lightning bolt, laser beam

### 🎆 Projectile
- **Gebruik**: Fireballs, arrows, magic missiles
- **Spawnt**: Bij caster (hand)
- **Gedrag**: Beweegt naar target met homing
- **Damage**: Bij impact + sound effect
- **Voorbeeld**: Fireball, ice spike, arrow

## 🔄 Workflow

### 1. Setup VFXManager
```
Scene: Combat Systems GameObject
Component: CombatVFXManager
Library: Voeg VFX configurations toe
```

### 2. Maak VFX Configuration
```
Create → Soul Casters → VFX → VFX Configuration
Configure: ID, Type, Prefab, Settings
Add to: VFXManager library
```

### 3. Animation Event
```
Animator → Animation Clip → Add Event
Function: SpawnVFXById
String: "YourVFXID"
```

### 4. Automatic Flow
```
Animation Event Triggers
    ↓
VFXAnimationEventReceiver
    ↓
VFXSpawner creates effect
    ↓
VFXProjectile/Beam tracks target
    ↓
On Hit: Damage + Sound
```

## ⚙️ Features

### Projectile Features
- ✅ Automatic target tracking
- ✅ Homing behavior (configurable strength)
- ✅ Collision detection
- ✅ Auto-destroy after lifetime
- ✅ Damage on impact + sound

### Beam Features
- ✅ Dynamic length scaling
- ✅ Real-time origin → target tracking
- ✅ LineRenderer integration
- ✅ Raycast collision
- ✅ Particle system scaling
- ✅ Continuous damage

### Hit/Blast Features
- ✅ Instant spawn op target
- ✅ Parent to target (follows)
- ✅ Auto-destroy timing
- ✅ Impact sound sync
- ✅ Damage delay option

## 🎮 Integration met Combat

Het systeem integreert met:
- ✅ **SkillExecutorWithQTE** - Automatic target setup
- ✅ **CombatAnimationController** - VFX receiver component
- ✅ **CombatantController** - Visual representation access
- ✅ **SkillData** - Skill VFX configurations

### Damage Flow
```csharp
// Automatisch via VFX hit
VFX Impact
    ↓
Damage Callback
    ↓
Target.TakeDamage()
    ↓
Impact Sound
```

## 📋 Quick Setup Checklist

**Scene Setup:**
- [ ] CombatVFXManager op Combat Systems
- [ ] VFX configurations in library

**Per Skill:**
- [ ] VFX Configuration ScriptableObject maken
- [ ] VFX ID instellen (uniek!)
- [ ] VFX Type kiezen
- [ ] Prefab toewijzen
- [ ] Settings configureren (speed, homing, etc.)
- [ ] Audio clips toewijzen
- [ ] "Apply Damage On Hit" aanvinken

**Animation:**
- [ ] Animation clip openen
- [ ] Event toevoegen op juist frame
- [ ] Function: SpawnVFXById
- [ ] String: Je VFX ID
- [ ] Testen in Play Mode

**VFX Prefab:**
- [ ] Particle System component
- [ ] (Projectile) Collider als trigger
- [ ] (Beam) LineRenderer optioneel
- [ ] Audio Source optioneel

## 🎨 Best Practices

### Naming
```
VFX_[Skill]_[Type]_[Element]
Examples:
- VFX_Fireball_Projectile_Fire
- VFX_IceSpike_Hit_Ice
- VFX_Lightning_Beam_Electric
```

### Timing
```
Projectiles: Frame 8-12 (hand motion)
Beams: Frame 5-8 (cast start)
Hit: Frame 15-20 (exact impact)
Blast: Frame 15-20 (impact/cast)
```

### Performance
```
Particles: < 100 per effect
Beam Update: 20-30 fps
Audio: 0.5-0.8 volume
Lifetime: Auto-destroy < 5s
```

### Organization
```
Assets/
  00 Soulcast/
    VFX/
      Configs/
        Fire/
        Ice/
        Lightning/
      Prefabs/
        Projectiles/
        Beams/
        Hits/
```

## 🐛 Troubleshooting

**VFX spawnt niet:**
- Check VFX ID spelling in event
- Verify config in VFXManager library  
- Check console warnings

**Verkeerde positie:**
- Adjust Spawn Offset
- Check bone names (Hand_R, Hand_L, Spine02)
- Verify spawn point logic

**Geen damage:**
- Enable "Apply Damage On Hit"
- Check target is alive
- Verify damage callback

**Projectile mist:**
- Increase Homing Strength (5 → 8)
- Decrease Speed (15 → 10)
- Add Collider to target

**Beam verkeerde lengte:**
- Adjust Max Beam Length
- Check Beam Collision Mask
- Verify origin/target transforms

## 📝 Example Configurations

### Fireball Projectile
```
VFX ID: Fireball_Launch
Type: Projectile
Speed: 15 m/s
Homing: ✓ (strength 6)
Lifetime: 5s
Spawn Offset: (0, 0, 0.5)
Apply Damage: ✓
Impact Sound: explosion.wav
Animation Event Frame: 12
```

### Lightning Beam
```
VFX ID: Lightning_Beam
Type: Beam
Max Length: 40m
Update Rate: 30 fps
Auto Destroy: 1.5s
Apply Damage: ✓
Impact Sound: zap.wav
Animation Event Frame: 8
```

### Sword Slash
```
VFX ID: Slash_Impact
Type: Hit
Auto Destroy: 1s
Damage Delay: 0.05s
Apply Damage: ✓
Impact Sound: slash.wav
Animation Event Frame: 18
```

### AOE Explosion
```
VFX ID: Explosion_Blast
Type: Blast
Scale: 2.0x
Auto Destroy: 2s
Apply Damage: ✓
Impact Sound: big_boom.wav
Animation Event Frame: 20
```

## 🚀 Advanced Features

### Custom Damage Callbacks
```csharp
CombatVFXManager.Instance.SpawnVFX(
    "CustomVFX",
    caster,
    target,
    (hitTarget) => {
        // Custom damage logic
        int damage = CalculateCustomDamage();
        hitTarget.TakeDamage(damage);
        
        // Extra effects
        ApplyBurn(hitTarget);
    }
);
```

### Runtime VFX Configuration
```csharp
VFXConfiguration config = new VFXConfiguration
{
    vfxId = "RuntimeFireball",
    vfxType = VFXType.Projectile,
    vfxPrefab = Resources.Load<GameObject>("Fireball"),
    projectileSpeed = 20f,
    useHoming = true,
    homingStrength = 8f,
    applyDamageOnHit = true
};

vfxSpawner.SpawnVFX(config);
```

### Multi-Hit VFX
```csharp
// Voor skills met numberOfHits > 1
// VFX spawnt per hit automatisch
// Elk hit triggert damage callback
```

## 📚 See Also

- **VFXSetupGuide.md** - Stap-voor-stap setup instructies
- **README.md** - Quick reference guide
- **SkillData.cs** - Skill system integration
- **CombatAnimationController.cs** - Animation system
