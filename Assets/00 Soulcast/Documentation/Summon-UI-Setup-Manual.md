# Summon UI - Handmatige Setup Instructies

Omdat de UI setup complex is, volg deze stappen om het Summon systeem UI handmatig in te stellen:

## Stap 1: SummonPanel Aanmaken

1. Selecteer `/InventoryCanvas/InventoryUI/MainPanel/ContentArea`
2. Right-click → UI → Panel
3. Hernoem naar `SummonPanel`
4. Disable de andere panels (MonstersPanel, SkillsPanel, etc.) standaard
5. Disable SummonPanel ook (wordt enabled via tab button)

## Stap 2: SummonUI Component Toevoegen

1. Selecteer `SummonPanel`
2. Add Component → `SummonUI`

## Stap 3: Summon Buttons Aanmaken

Maak drie button containers:

### Normal Summon Button
1. Create Empty GameObject onder SummonPanel: `NormalSummonButton`
2. Add Component → Image (voor achtergrond)
3. Add Component → Button
4. Add Component → `SummonButton`
5. Add Child: TextMeshProUGUI → `StoneTypeText`
6. Add Child: TextMeshProUGUI → `StoneCountText`
7. Add Child: TextMeshProUGUI → `StarRangeText`
8. Add Child: TextMeshProUGUI → `CostText`

### Mythical Summon Button
Herhaal bovenstaande stappen voor `MythicalSummonButton`

### Legendary Summon Button
Herhaal bovenstaande stappen voor `LegendarySummonButton`

## Stap 4: Result Panel Aanmaken

1. Create Panel onder SummonPanel: `ResultPanel`
2. Set active = false (wordt getoond na summon)
3. Add Child: Image → `ResultMonsterIcon`
4. Add Child: TextMeshProUGUI → `ResultMonsterName`
5. Add Child: TextMeshProUGUI → `ResultMonsterStars`
6. Add Child: Button → `CloseButton`

## Stap 5: Feedback Text

1. Add TextMeshProUGUI onder SummonPanel: `FeedbackText`
2. Set active = false (wordt getoond bij errors)

## Stap 6: Assign References in SummonUI

Selecteer SummonPanel en assign in Inspector:

**Summon Buttons:**
- Normal Summon Button → NormalSummonButton
- Mythical Summon Button → MythicalSummonButton
- Legendary Summon Button → LegendarySummonButton

**Result Display:**
- Summon Result Panel → ResultPanel
- Result Monster Icon → ResultMonsterIcon
- Result Monster Name → ResultMonsterName
- Result Monster Stars → ResultMonsterStars
- Close Result Button → CloseButton

**Feedback:**
- Feedback Text → FeedbackText

## Stap 7: Assign References per SummonButton

Voor elke button (Normal, Mythical, Legendary):

Selecteer de button GameObject en assign in SummonButton component:
- Summon Button → Button component
- Stone Type Text → StoneTypeText
- Stone Count Text → StoneCountText
- Star Range Text → StarRangeText
- Cost Text → CostText
- Button Image → Image component

## Stap 8: Tab Button Koppelen

Je hebt al een SummonTab button. Nu moet je deze koppelen aan het panel:

1. Zoek een bestaand tab script (bijv. op MonstersTab)
2. Kopieer dit naar SummonTab
3. Laat het SummonPanel activeren/deactiveren

Of gebruik een eenvoudige UI controller die tabs beheert.

## Stap 9: Testing

1. Add `SummonTestHelper` component aan een GameObject in scene
2. Right-click component → "Add All Soul Stones"
3. Play mode
4. Klik op Summon Tab
5. Test de summon buttons

## Optioneel: Styling

- Pas kleuren aan voor enabled/disabled states
- Voeg icons toe voor Soul Stone types
- Voeg animaties toe voor summon resultaat
- Style de result panel met frames/borders
