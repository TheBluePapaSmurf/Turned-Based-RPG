# Summon UI Generator - Handleiding

## Automatische UI Generatie

**Unity Menu: `Soul Casters > UI > Generate Summon UI`**

### Wat wordt gegenereerd?

✅ **Summon Buttons** - Automatisch voor elke SoulStoneData asset  
✅ **Result Popup** - Toont summoned monster met stars  
✅ **Feedback System** - Error en success berichten  
✅ **Auto-linking** - Alle component referenties gekoppeld  

### Vereisten

Voordat je de generator runt:

1. **SummonPanel** moet bestaan in je scene
2. **SoulStoneData assets** moeten aanwezig zijn (minimaal 1)
3. **InventoryUI** component moet in de scene zitten

### Gebruik

1. Open je scene (bijv. Cave 01.unity)
2. Menu: `Soul Casters > UI > Generate Summon UI`
3. Klik op "Generate Summon UI" knop
4. UI wordt automatisch aangemaakt en gekoppeld

## Gegenereerde Structuur

```
SummonPanel
├── SummonContent
│   ├── Normal Soul Stone Button     (SummonButton component)
│   ├── Mythical Soul Stone Button   (SummonButton component)
│   └── Legendary Soul Stone Button  (SummonButton component)
├── SummonResultPanel
│   └── ContentPanel
│       ├── ResultMonsterIcon
│       ├── ResultMonsterName
│       ├── ResultMonsterStars
│       └── CloseButton
└── FeedbackText
```

## Component Referenties

### SummonButton (per button)
- `soulStone` → SoulStoneData asset
- `summonButton` → Button component
- `stoneNameText` → Naam weergave
- `stoneCountText` → Aantal in bezit
- `costText` → Summon cost
- `starRangeText` → Mogelijk star bereik
- `stoneIcon` → Icon image
- `buttonBackground` → Background image

### SummonUI (op SummonPanel)
- `summonButtons[]` → Array van alle SummonButton componenten
- `summonResultPanel` → Result popup GameObject
- `resultMonsterIcon` → Monster sprite display
- `resultMonsterName` → Monster naam text
- `resultMonsterStars` → Stars display
- `closeResultButton` → Sluiten knop
- `feedbackText` → Feedback berichten

### InventoryUI (auto-gekoppeld)
- `summonTabButton` → SummonTab button voor navigatie
- `summonPanel` → SummonPanel GameObject

## Na Generatie

### 1. Icons Toevoegen (Aanbevolen)

```
1. Importeer soul stone icon sprites
2. Stel Texture Type in op "Sprite (2D and UI)"
3. Wijs toe aan SoulStoneData assets:
   - NormalSoulStone.asset → icon field
   - MythicalSoulStone.asset → icon field
   - LegendarySoulStone.asset → icon field
```

### 2. Kleuren Aanpassen (Optioneel)

De generator gebruikt standaard kleuren:
- **Panel Background**: RGB(38, 38, 51)
- **Button Color**: RGB(77, 102, 153)
- **Text Color**: Wit

Pas aan via Image en TextMeshProUGUI components.

### 3. Testen

#### Methode 1: StarterInventory (Aanbevolen)

De gemakkelijkste manier om te testen:

```
1. Open Init.unity scene
2. Selecteer /Managers/Inventory GameObject
3. In StarterInventory component:
   - Enable Starter Inventory: ✓
   - Starter Soul Stones zijn al geconfigureerd:
     • Normal Soul Stone: 15
     • Mythical Soul Stone: 8
     • Legendary Soul Stone: 3
4. Enter Play Mode
5. Open Inventory (druk 'I')
6. Klik op Summon tab
7. Test summon functionaliteit!
```

**Auto-Assign Soul Stones:**
- Rechtermuisklik op `StarterInventory` component
- `Auto-Assign Random Test Data` → Configureert automatisch alle soul stones

#### Methode 2: SummonTestHelper

Voor snelle development testing:

```
1. Voeg SummonTestHelper component toe aan GameObject
2. Configureer test entries per soul stone type
3. Context Menu: "Add All Soul Stones"
4. Test summon functionaliteit
```

## Troubleshooting

| Probleem | Oplossing |
|----------|-----------|
| "SummonPanel niet gevonden" | Maak GameObject "SummonPanel" aan in scene |
| "Geen SoulStoneData assets" | Maak minimaal 1 SoulStoneData asset aan |
| Buttons niet enabled | Check InventoryManager availableSoulStones lijst |
| Events niet ontvangen | Verificeer SummonSystem in Init scene |

## API Quick Reference

### InventoryManager
```csharp
GetSoulStone(SoulStoneData)
AddSoulStone(SoulStoneData, int)
SpendSoulStone(SoulStoneData, int)
HasSoulStone(SoulStoneData, int)
```

### SummonSystem
```csharp
SummonMonster(SoulStoneData) → MonsterInstance
CanSummon(SoulStoneData) → bool
GetSummonCost(SoulStoneData) → int
```

### Events
```csharp
InventoryManager.OnSoulStoneChanged(SoulStoneData, int)
SummonSystem.OnMonsterSummoned(MonsterInstance, SoulStoneData)
SummonSystem.OnSummonFailed(SoulStoneData, string)
```

## Handmatige Aanpassingen

Als je de UI wilt customizen:

1. **Layout**: Pas VerticalLayoutGroup op SummonContent aan
2. **Spacing**: Wijzig spacing in layout component
3. **Button Size**: RectTransform sizeDelta per button
4. **Fonts**: TextMeshProUGUI font en size aanpassen

De generator maakt een solide basis die je naar wens kunt aanpassen!
