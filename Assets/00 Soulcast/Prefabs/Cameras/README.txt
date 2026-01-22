CINEMATIC CAMERA PREFABS - SETUP INSTRUCTIES
=============================================

Deze folder bevat 5 herbruikbare Cinemachine camera prefabs voor QTE skills.

CAMERA TYPES & GEBRUIK:
------------------------

1. CM_CloseUp.prefab
   - FOV: 40° (smal, dramatisch)
   - Gebruik voor: Intense momenten, gezichtsuitdrukkingen, finale hits
   - Voorbeeld: Boss finisher moves, critical hits

2. CM_MediumShot.prefab
   - FOV: 50° (balanced)
   - Gebruik voor: Standaard attack skills, basic QTE's
   - Voorbeeld: Savage Cleave, basic melee attacks

3. CM_OverShoulder.prefab
   - FOV: 55° (slightly wide)
   - Gebruik voor: Attacker perspective, ranged attacks
   - Voorbeeld: Bow shots, spell casting vanaf attacker viewpoint

4. CM_ImpactShot.prefab
   - FOV: 60° (wider voor context)
   - Gebruik voor: Grote impact momenten, AoE skills
   - Voorbeeld: Ground slam, explosive attacks

5. CM_WideShot.prefab
   - FOV: 70° (breed overzicht)
   - Gebruik voor: Multiple targets, scene context
   - Voorbeeld: Multi-target skills, battlefield overview


STAP 1: CINEMATIC CONFIGURATION UPDATEN
----------------------------------------

1. Open: /Assets/00 Soulcast/Data/Camera/CinematicConfiguration.asset
2. Vouw "Cinematic Mappings" array uit
3. Voeg nieuwe mappings toe (of update bestaande):

   [0] TestAction (bestaand - UPDATE DEZE)
       - Cinematic Id: "TestAction"
       - Virtual Camera Prefab: Sleep CM_CloseUp.prefab hier
       - Blend Duration: 0.5
       - Camera Priority: 100
       - FOV Override: 0 (gebruik prefab default)
       - Use Shake: false
       - Shake Amplitude: 1.0
       - Shake Frequency: 2.0

   [1] OrcAttack_Basic (NIEUW)
       - Cinematic Id: "OrcAttack_Basic"
       - Virtual Camera Prefab: CM_MediumShot.prefab
       - Blend Duration: 0.3
       - Camera Priority: 100
       - Use Shake: false

   [2] OrcAttack_Heavy (NIEUW)
       - Cinematic Id: "OrcAttack_Heavy"
       - Virtual Camera Prefab: CM_ImpactShot.prefab
       - Blend Duration: 0.2
       - Camera Priority: 100
       - Use Shake: true
       - Shake Amplitude: 2.0

4. Klik "Apply" / "Save Asset"


STAP 2: CAMERA PREFABS CUSTOMIZEN (OPTIONEEL)
----------------------------------------------

Elk camera prefab kan je verder aanpassen voor perfecte cinematics:

1. Open een prefab (bijv. CM_CloseUp.prefab)
2. Selecteer root GameObject
3. Bekijk CinemachineCamera component in Inspector

INSTELLINGEN OM TE TWEAKEN:

A. LENS SETTINGS:
   - Field Of View: Pas aan voor gewenste framing
   - Near/Far Clip Plane: Voor performance/rendering

B. BODY (Position):
   - Klik "Add Component" → Cinemachine → Position Control
   - Kies tussen:
     * Follow: Camera volgt target smooth
     * Hard Look At: Camera kijkt altijd naar target
     * Orbital Follow: Camera draait rond target

C. AIM (Rotation):
   - Camera orientation en waar hij naar kijkt
   - Look At Target offset voor framing

D. NOISE (Optional - Handheld Effect):
   - Klik "Add Component" → Cinemachine → Noise
   - Choose "Basic Multi Channel Perlin"
   - Amplitude Gain: 0.3 voor subtiele handheld
   - Noise Profile: Gebruik Cinemachine presets

VOORBEELD CONFIGURATIE - Close-Up:
   Body: Follow
     - Tracking Target: (Runtime assigned)
     - Follow Offset: (0, 1.5, -2) = 1.5m omhoog, 2m terug
     - Damping: (1, 1, 1) = medium smooth
   
   Aim: Look At
     - Look At Target: (Runtime assigned)
     - Tracked Object Offset: (0, 0.2, 0) = kijk iets boven center


STAP 3: TESTEN
--------------

1. Open CombatTestScene
2. Start Play mode
3. Gebruik een skill met QTE (bijv. "Savage Cleave")
4. Kijk of camera smooth blend naar cinematic view
5. Na QTE moet camera terug naar combat view

TROUBLESHOOTING:
- Camera beweegt niet? → Check of CinemachineBrain op Main Camera zit
- Geen blend? → Check blend duration in CinematicConfiguration
- Camera kijkt verkeerde kant? → Check Look At target offset in prefab
- Te snel/langzaam? → Adjust damping values


STAP 4: SKILLS LINKEN AAN CINEMATICS
-------------------------------------

Elke SkillData asset kan een cinematic gebruiken:

1. Open een SkillData (bijv. /Assets/00 Soulcast/Data/Skills/Orc/Savage Cleave.asset)
2. Vouw "Cinematic Configuration" sectie uit
3. Settings:
   - Use Cinematic: TRUE
   - Cinematic Id: "OrcAttack_Basic" (moet match met CinematicConfiguration!)
   - Target Bone Name: "Head" (of "Chest", "Spine", etc.)
   - Use Camera Shake: TRUE (voor extra impact)
   - Shake Amplitude: 1.0-2.0

4. Save asset


ADVANCED: CAMERA SEQUENCES
---------------------------

Voor langere QTE's met meerdere camera shots:

1. Maak meerdere cinematic IDs:
   - "DragonBreath_Start" → WideShot
   - "DragonBreath_Buildup" → MediumShot
   - "DragonBreath_Impact" → CloseUp

2. Gebruik Animation Events om camera's te switchen:
   - 0.0s: QTE_BEGIN("DragonBreath_Start")
   - 1.0s: CINEMATIC_SWITCH("DragonBreath_Buildup")
   - 2.0s: CINEMATIC_SWITCH("DragonBreath_Impact")
   - 3.0s: QTE_END("DragonBreath_Impact")

(Note: CINEMATIC_SWITCH is een planned feature)


TIPS & BEST PRACTICES:
-----------------------

✅ Gebruik CloseUp voor dramatische momenten
✅ MediumShot is safe default voor meeste skills
✅ ImpactShot voor grote AoE/explosive skills
✅ Blend Duration 0.3-0.5s is meist smooth
✅ Camera Priority 100 = override combat camera (10)
✅ Target bone "Head" voor character focus
✅ Use Shake op impact moment (niet tijdens hele QTE!)

❌ Vermijd te snelle blends (< 0.2s = jarring)
❌ Vermijd te brede FOV (> 80° = fisheye effect)
❌ Te veel camera shake = motion sickness
❌ Cinematics op korte (<1s) QTE's = niet smooth


PERFORMANCE NOTES:
------------------

- Cinemachine is geoptimaliseerd, maar:
  * Max 1-2 active vcams tegelijk
  * Standby Update: "Never" (default) voor inactive cameras
  * Object pooling kan later toegevoegd worden


VRAGEN / PROBLEMEN?
-------------------

Check de volgende files:
- /Assets/00 Soulcast/Scripts/Combat/Systems/Cinematics/CinematicController.cs
- /Assets/00 Soulcast/Scripts/Combat/Systems/Cinematics/CinematicConfigData.cs
- /Pages/Cinematic modulair QTE system.md (design doc)

Of vraag Bezi AI voor hulp! 🎬
