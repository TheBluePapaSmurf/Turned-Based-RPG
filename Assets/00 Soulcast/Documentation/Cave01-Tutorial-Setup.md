# Cave 01 Tutorial Setup Guide

## Overzicht

De Cave 01 scene is uitgerust met een volledig Tutorial System dat spelers begeleidt door de basis mechanics met UI highlights en éénmalige triggers.

## Scene Setup

De volgende GameObjects zijn toegevoegd:

```
Cave 01
├── Tutorial System/
│   ├── TutorialManager              # Beheert tutorial flow
│   └── TutorialUITracker            # Trackt UI interacties
├── Dialogue Canvas/
│   └── TutorialUIManager            # UI arrows/highlights
└── SpawnPoint_Testing
    └── TutorialPlayerSpawnTrigger   # Trigger bij spawn
```

## Setup Instructies

### Stap 1: Tutorial Sequence Asset Aanmaken

1. Open Unity Editor
2. Ga naar menu: **Tools → Tutorial → Create Cave 01 Tutorial Asset**
3. Dit maakt `/Assets/00 Soulcast/Resources/Tutorial/Cave01_TutorialSequence.asset` aan

### Stap 2: Tutorial Sequence Toewijzen

1. Open de **Cave 01** scene
2. Selecteer het GameObject: **Tutorial System → TutorialManager**
3. In de Inspector:
   - Sleep `Cave01_TutorialSequence.asset` naar het **Tutorial Sequence** veld
   - Verify **Enable Tutorial** = `true`
   - **Reset Tutorial On New Game** = `true`
   - **Show Debug Logs** = `true`

### Stap 3: TutorialUIManager Verificatie

1. Selecteer GameObject: **Dialogue Canvas → TutorialUIManager**
2. In de Inspector:
   - **Tutorial Canvas**: Zou automatisch ingesteld moeten zijn op `Dialogue Canvas`
   - Settings zijn al geconfigureerd
   
**Note:** De TutorialUIManager gebruikt de Dialogue Canvas zodat tutorial UI elements op dezelfde canvas verschijnen als dialogen.

### Stap 4: Testen

1. Start Play Mode in Cave 01 scene
2. Verwacht gedrag:
   - Na 1 seconde: Tutorial stap 1 start
   - Arrow + pulse verschijnt bij Inventory button
   - Bij Inventory openen: nieuwe arrow bij Runes tab
   - Bij Runes tab openen: nieuwe arrow bij Team tab
   - Bij Team panel openen: tutorial compleet

## Tutorial Sequence Overzicht

De `Cave01_TutorialSequence` bevat 4 stappen:

### Stap 1: Welkom
- **Trigger**: OnPlayerSpawn (na 1 sec)
- **Auto Progress**: Ja → stap 2

### Stap 2: Open Inventory
- **UI Highlight**: Arrow + Pulse bij ESC Button
- **Tekst**: "▼ Open je Inventory"
- **Conditie**: Inventory moet geopend worden
- **Auto Progress**: Ja → stap 3

### Stap 3: Bekijk Runes
- **UI Highlight**: Arrow + Pulse bij Runes Tab
- **Tekst**: "▲ Bekijk je Runes"
- **Conditie**: Rune panel moet geopend worden
- **Auto Progress**: Ja → stap 4

### Stap 4: Bekijk Team
- **UI Highlight**: Arrow + Pulse bij Team Tab
- **Tekst**: "▲ Bekijk je Team"
- **Conditie**: Team panel moet geopend worden
- **Auto Progress**: Nee (laatste stap)

## Troubleshooting

### Tutorial start niet
- Check of `TutorialManager.enableTutorial = true`
- Check of Tutorial Sequence asset is toegewezen
- Check Console voor debug logs

### UI Highlights verschijnen niet
- Verify UI element paths in Tutorial Sequence
- Check of TutorialUIManager correct is gekoppeld aan Dialogue Canvas
- Open Console voor errors

### Canvas Error
- TutorialUIManager MOET een child zijn van Dialogue Canvas
- De `tutorialCanvas` field moet verwijzen naar de Canvas component op Dialogue Canvas

## Integration Details

### InventoryUI
- `OnInventoryOpened()` → roept `TutorialUITracker.RecordInventoryOpened()`
- `ShowRunesTab()` → roept `TutorialUITracker.RecordRunePanelOpened()`
- `ShowTeamTab()` → roept `TutorialUITracker.RecordTeamPanelOpened()`

### SaveSystem
- Tutorial progress wordt automatisch opgeslagen in `SaveData.tutorialProgress`
- `SaveManager` heeft `GetTutorialProgress()` en `SaveTutorialProgress()` methods

## Volgende Stappen

1. **Dialogen Toevoegen**: Maak welkom/instructie dialogen en sleep ze naar tutorial stappen
2. **UI Paths Verificeren**: Test of alle UI element paths kloppen met je hierarchy
3. **Custom Tutorial Stappen**: Voeg eigen stappen toe in de Tutorial Sequence asset
4. **Zone Triggers**: Voeg TutorialTriggerZone components toe voor specifieke gebieden

## Files

### Aangepaste Files
- `/Assets/00 Soulcast/Scripts/Inventory/UI/InventoryUI.cs`
- `/Assets/00 Soulcast/Scripts/Saving/Core/SaveData.cs`
- `/Assets/00 Soulcast/Scripts/Saving/Core/SaveManager.cs`

### Nieuwe Files
- Complete Tutorial System in `/Assets/00 Soulcast/Scripts/Tutorial/`
- Editor tools in `/Assets/00 Soulcast/Scripts/Tutorial/Editor/`

Zie ook: `/Assets/00 Soulcast/Documentation/Tutorial-System-Documentation.md` voor technische details.
