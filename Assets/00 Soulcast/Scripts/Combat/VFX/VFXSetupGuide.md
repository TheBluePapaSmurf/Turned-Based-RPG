# VFX System Setup Guide

## Stap 1: VFX Library Setup

1. **Maak VFX Library aan**
   - Right Click in Project → Create → Soul Casters → VFX → VFX Configuration Library
   - Naam: `MainVFXLibrary` (of een andere logische naam)
   - Bewaar in `/Assets/00 Soulcast/VFX/`

2. **Koppel Library aan Manager**
   - Open je `Combat Systems` GameObject in de scene
   - Find `CombatVFXManager` component
   - Sleep `MainVFXLibrary` naar het "VFX Library" veld
   - Configureer global settings:
     - ✓ Enable VFX
     - ✓ Enable Audio  
     - Global VFX Volume: 0.7

## Stap 2: VFX Configuration aanmaken

### Voor elke skill visual effect:

1. **Maak VFX Configuratie aan**
   - Right Click in Project → Create → Soul Casters → VFX → VFX Configuration
   - Naam: `VFX_[SkillName]_[Type]` (bijv. `VFX_Fireball_Projectile`)
   - Bewaar in `/Assets/00 Soulcast/VFX/Configs/`

2. **Configureer de VFX**

#### Identification
- **VFX ID**: Unieke naam voor animation event (bijv. "Fireball_Launch")

#### VFX Type Settings
- **VFX Type**: Kies type (Hit, Blast, Beam, Projectile)
- **Trigger Timing**: Wanneer effect triggert
  - OnCast: Bij begin skill
  - OnImpact: Bij contact
  - OnHit: Bij damage moment
  - Continuous: Doorlopend

#### Prefabs
- **VFX Prefab**: Sleep je particle system prefab hier naartoe

#### Spawn Settings
- **Spawn Offset**: Positie offset (bijv. (0, 0, 0.5) voor voor hand)
- **Rotation Offset**: Rotatie aanpassing
- **Scale Multiplier**: Grootte (1.0 = normaal)

#### Type-Specific Settings

**Voor Projectiles:**
- Projectile Speed: 10-20 m/s
- Use Homing: ✓ (aan voor tracking)
- Homing Strength: 5 (standaard)
- Projectile Lifetime: 5 seconden

**Voor Beams:**
- Max Beam Length: 30-50 meter
- Beam Update Rate: 30 fps
- Beam Collision Mask: Alles

**Voor Hit/Blast:**
- Auto Destroy After: 2-3 seconden (of 0 voor particle duration)

#### Audio
- **Spawn Sound**: Sound bij spawn (cast sound)
- **Impact Sound**: Sound bij hit/impact
- **Audio Volume**: 0.5 - 0.8

#### Damage Application
- ✓ **Apply Damage On Hit**: Aan voor automatische damage
- **Damage Delay**: 0 (of 0.05-0.1 voor timing)

3. **Voeg toe aan VFX Library**
   - Open `MainVFXLibrary` asset
   - Vind "VFX Configurations" lijst
   - Vergroot size met +1
   - Sleep je nieuwe VFX Configuration in de lijst

## Stap 3: VFX koppelen aan Skills (Aanbevolen)

1. **Open je SkillData**
   - Bijvoorbeeld: `BasicAttack`, `FireballSkill`, etc.

2. **Configureer VFX onder "VFX Configuration (Advanced)"**
   - **Cast VFX**: VFX bij begin skill (projectile launch, charging effect)
   - **Impact VFX**: VFX bij impact/hit (explosion, slash effect)
   - **Hit VFXs**: Array voor multi-hit skills (elk hit eigen VFX)

3. **Sleep VFX Configurations**
   - Sleep je VFX Configuration Data assets naar deze fields
   - Bijvoorbeeld: `VFX_Fireball_Projectile` → Cast VFX
   - `VFX_Fireball_Explosion` → Impact VFX

**Voordeel:** VFX zit nu gekoppeld aan je skill en wordt automatisch gebruikt!

## Stap 4: Animation Events (Optioneel)

Als je specifieke timing wilt per animation frame:

1. **Open de Animator Controller**
   - Selecteer je Monster
   - Open Window → Animation → Animator

2. **Selecteer Attack Animation**
   - Bijv. "BasicAttack" of "SpecialAttack"

3. **Voeg Animation Event toe**
   - Open Window → Animation → Animation
   - Selecteer je attack clip
   - Klik op het gewenste frame (bijv. frame 15 voor impact)
   - Klik op "Add Event" button (boven timeline)

4. **Configureer het Event**
   - **Function**: `SpawnVFXById`
   - **String**: Je VFX ID (bijv. "Fireball_Launch")

### Timing Tips:

**Projectiles:**
- Spawn op frame 8-12 (hand forward motion)
- Enkele frames VOOR de apex van de throw motion

**Beams:**
- Spawn op frame 5-8 (begin van cast)
- Laat beam active tot frame 25-30

**Hit Effects:**
- Spawn op EXACT impact frame (meestal frame 15-20)
- Check met slow-motion playback

**Blast Effects:**
- AOE: Spawn op impact frame
- Self-cast: Spawn op frame 5-10

## Stap 5: Test je VFX

1. **Enter Play Mode**
2. **Trigger de skill** (via je combat system)
3. **Check Console** voor debug messages:
   - "Spawning VFX: [ID]"
   - "VFX damage triggered on target: [Name]"

### Troubleshooting:

**VFX spawnt niet:**
- Check spelling van VFX ID in animation event
- Verify VFX in CombatVFXManager library
- Check console warnings

**Verkeerde positie:**
- Adjust Spawn Offset in config
- Check bone names (Hand_R, Hand_L, Spine02)

**Geen damage:**
- ✓ "Apply Damage On Hit" in config
- Check target is alive
- Verify damage callback is set in combat system

**Projectile mist:**
- Verhoog Homing Strength (5 → 8)
- Verlaag Speed (15 → 10)
- Check target heeft Collider

## Voorbeelden

### Fireball Skill Setup

**SkillData: FireballSkill**
```
Cast VFX: VFX_Fireball_Projectile
Impact VFX: VFX_Fireball_Explosion
```

**VFX_Fireball_Projectile:**
```
VFX ID: "Fireball_Launch"
Type: Projectile
Prefab: FireballProjectile
Speed: 15
Homing: ✓ (strength 6)
Spawn Offset: (0, 0, 0.5)
Impact Sound: explosion.wav
Apply Damage: ✓
```

**Animation Event (optioneel):**
- Frame: 12
- Function: SpawnVFXById
- String: "Fireball_Launch"

### Lightning Beam Skill

**SkillData: LightningSkill**
```
Cast VFX: VFX_Lightning_Beam
Impact VFX: (none)
```

**VFX_Lightning_Beam:**
```
VFX ID: "Lightning_Beam"
Type: Beam
Prefab: LightningBeam
Max Length: 40
Update Rate: 30
Auto Destroy: 1.5s
Impact Sound: electric_zap.wav
Apply Damage: ✓
```

### Multi-Hit Sword Combo

**SkillData: SwordCombo**
```
Number Of Hits: 3
Hit VFXs:
  [0] VFX_Slash_01
  [1] VFX_Slash_02  
  [2] VFX_Slash_Finisher
```

Elk hit VFX krijgt eigen timing en properties!

## Best Practices

1. **Naming Convention**: VFX_[Skill]_[Type]_[Element]
   - VFX_Fireball_Projectile_Fire
   - VFX_IceSpike_Hit_Ice

2. **Performance**:
   - Max 50-100 particles per effect
   - Beam update rate 20-30 fps
   - Reuse configurations waar mogelijk

3. **Audio**:
   - Volume 0.5-0.8 voor combat
   - Gebruik 3D audio voor projectiles
   - Impact sounds korter dan 1s

4. **Timing**:
   - Test in slow motion (Time.timeScale = 0.3)
   - Gebruik Video Recorder package
   - Check met animator timeline

5. **Organization**:
   - Maak folders: VFX/Projectiles, VFX/Beams, etc.
   - Group configurations per element
   - Use consistent naming
