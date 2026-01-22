TURN-BASED COMBAT CAMERA SYSTEM
================================

## Overzicht

Dit systeem implementeert een turn-based combat camera zoals in Honkai Star Rail:
- Camera focust op actieve SPELER character tijdens hun beurt
- Camera keert terug naar overview wanneer VIJAND aan de beurt is

## Setup (KLAAR ✓)

De volgende items zijn al geconfigureerd in CombatTestScene:

### 1. Cinemachine Cameras

**CM_OverviewCamera** (Position: 0, 4, -6, Rotation: 15°, 0, 0)
- FOV: 55°
- Priority: 100 (actief by default)
- Toont volledige arena met alle combatants
- Positie: Iets verhoogd en achter het speelveld

**CM_PlayerFocusCamera** (Inactive by default)
- FOV: 45° (smaller = closer zoom)
- Priority: 0 (inactief by default, wordt 100 tijdens player turn)
- Components:
  * CinemachineFollow: Follow Offset (0, 1.5, -3) = 1.5m omhoog, 3m terug
  * CinemachineRotationComposer: Target Offset (0, 1, 0) = kijk naar body height
  * Position Damping: (1, 1, 1) = smooth maar responsive
  * Rotation Damping: (0.5, 0.5) = smooth camera rotation

### 2. Controller Script

**TurnBasedCameraController.cs**
Location: /Combat Arena/Combat Systems/Turn-Based Camera Controller

Settings:
- Overview Priority: 10
- Focus Priority: 100
- Focus Offset: (0, 1.5, -3)
- Look At Offset: (0, 1, 0)
- Damping: 1

### 3. Event Integration

Het systeem luistert naar:
- `CombatEvents.OnTurnStart` → Switch camera based on team
- `CombatEvents.OnCombatStart` → Activeer overview
- `CombatEvents.OnCombatEnd` → Terug naar overview

## Hoe Het Werkt

### Camera Switching Logic

```
OnTurnStart(combatant):
  IF combatant.Team == CombatTeam.Player:
    → Focus camera op deze player character
    → Set playerFocusCamera.Priority = 100
    → Set overviewCamera.Priority = 10
    → Camera blend naar player view
  
  ELSE (Enemy team):
    → Activeer overview camera
    → Set overviewCamera.Priority = 100
    → Set playerFocusCamera.Priority = 0
    → Camera blend naar overview
```

### Camera Blend

CinemachineBrain op Main Camera:
- Default Blend: EaseInOut, 0.5 seconds
- Blend Update: LateUpdate
- Update Method: SmartUpdate

## Testing

1. Start Play mode in CombatTestScene
2. Observeer:
   - Bij start: Overview camera actief
   - Player turn begint: Camera zoom naar actieve player character
   - Enemy turn begint: Camera terug naar overview
   - Camera blend is smooth (0.5s transition)

## Aanpassen

### Camera Posities Tweaken

**Overview Camera:**
```
Transform: Position (0, 4, -6), Rotation (15, 0, 0)
- Hogere Y = meer van bovenaf
- Lagere Z = verder weg
- X rotation = kijkhoek omlaag
```

**Player Focus Camera:**
```
Follow Offset: (0, 1.5, -3)
- Y = hoogte boven character
- Z = afstand achter character (negatief!)
- X = links/rechts offset

Target Offset: (0, 1, 0)
- Y = waar camera naar kijkt (body height)
```

### FOV Aanpassen

Close-up shot: FOV 40-45
Medium shot: FOV 50-55
Wide shot: FOV 60-70

### Damping Aanpassen

Position Damping (Follow):
- (0.5, 0.5, 0.5) = zeer responsive
- (1, 1, 1) = balanced
- (2, 2, 2) = smooth/heavy

Rotation Damping (Composer):
- (0.2, 0.2) = snappy
- (0.5, 0.5) = balanced
- (1, 1) = smooth

## Troubleshooting

**Camera switch niet?**
→ Check Console voor "[TurnBasedCameraController]" logs
→ Verify CombatEvents.OnTurnStart wordt aangeroepen
→ Check dat combatant.VisualRepresentation niet null is

**Camera te snel/langzaam?**
→ Adjust DefaultBlend.Time op CinemachineBrain (Main Camera)
→ Of adjust Damping settings op camera components

**Camera kijkt verkeerde kant?**
→ Adjust TargetOffset op CinemachineRotationComposer
→ Positieve Y = kijk hoger, negatieve Y = kijk lager

**Te dichtbij/te ver?**
→ Adjust FollowOffset.z (afstand)
→ Adjust FollowOffset.y (hoogte)
→ Adjust FOV voor zoom effect

## Geavanceerde Features (Optioneel)

### Per-Character Camera Offsets

Verschillende characters kunnen verschillende camera settings vereisen:
- Grote characters: Verhoog Y offset
- Kleine characters: Verlaag Y offset
- Flying characters: Pas lookAt offset aan

Je kunt dit implementeren in TurnBasedCameraController.cs:
```csharp
private void FocusOnPlayerCharacter(CombatantController combatant)
{
    // Custom offset based on character size/type
    Vector3 offset = focusOffset;
    if (combatant.Monster.MonsterData.Size == MonsterSize.Large)
    {
        offset.y += 1f; // Extra height for large monsters
    }
    
    // Apply offset via composition component...
}
```

### Dynamic Camera Based on Action

Voor speciale skills kan de camera tijdelijk veranderen:
- Heavy attack: Shake + close-up
- AoE skill: Wide shot
- Support skill: Stay on overview

### Camera Shake on Impact

TurnBasedCameraController kan uitgebreid worden om camera shake te triggeren:
```csharp
CombatEvents.OnDamageDealt += (amount) => {
    if (amount > heavyHitThreshold) {
        TriggerCameraShake(shakeIntensity);
    }
};
```

## Files

Script:
- /Assets/00 Soulcast/Scripts/Combat/Camera/TurnBasedCameraController.cs

Scene Setup:
- CombatTestScene:
  * /CM_OverviewCamera
  * /CM_PlayerFocusCamera
  * /Combat Arena/Combat Systems/Turn-Based Camera Controller
  * /Main Camera (CinemachineBrain)

Related Systems:
- /Assets/00 Soulcast/Scripts/Combat/Core/CombatEvents.cs
- /Assets/00 Soulcast/Scripts/Combat/Core/TurnController.cs
- /Assets/00 Soulcast/Scripts/Combat/Core/CombatManager.cs

## Credits

Gebaseerd op Honkai Star Rail turn-based camera system.
Gebruikt Cinemachine 3.1.5 voor Unity 6.
