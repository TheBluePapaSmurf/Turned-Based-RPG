# Combat VFX System

## Quick Start

### 1. Setup CombatVFXManager
Voeg `CombatVFXManager` toe aan je Combat Systems GameObject.

### 2. Maak VFX Configuratie
Create → Soul Casters → VFX → VFX Configuration

### 3. Configureer VFX
- **VFX ID**: Unieke naam (bijv. "Fireball_Impact")
- **VFX Type**: Hit, Blast, Beam, of Projectile
- **VFX Prefab**: Je particle system
- **Settings**: Speed, homing, damage, audio

### 4. Animation Event
In Animator, voeg event toe:
- Function: `SpawnVFXById`
- String: Je VFX ID

## VFX Types

### Hit
Impact effecten op target. Past damage toe + sound.

### Blast  
AOE explosies. Spawnt op positie.

### Beam
Laser/lightning stralen. Dynamische lengte tussen origin en target.

### Projectile
Tracking projectiles. Homing behavior naar target.

## Damage Flow

Animation Event → VFX Spawn → Track Target → Hit → Damage + Sound

## Best Practices

- Gebruik duidelijke VFX IDs (Skill_Type_Effect)
- Hit VFX op exact impact frame
- Projectiles 5-10 frames voor impact
- Limiteer particles (< 100)
- Audio volume 0.5-0.8

## Debugging

Check console voor:
- VFX configuration niet gevonden
- Missing prefab
- Target tracking issues
