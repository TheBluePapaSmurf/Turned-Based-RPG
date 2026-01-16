# Summoning System - Setup & Usage Guide

## Overzicht

Het Summoning System stelt spelers in staat om nieuwe monsters toe te voegen aan hun inventory door middel van **Soul Stones**. Er zijn drie types Soul Stones, elk met verschillende rariteit ranges.

## Soul Stone Types

### 1. Normal Soul Stone
- **Sterren Range**: 1-3 sterren
- **Drop Kansen** (standaard): 70% / 25% / 5%

### 2. Mythical Soul Stone
- **Sterren Range**: 3-4 sterren
- **Drop Kansen** (standaard): 65% / 35%

### 3. Legendary Soul Stone
- **Sterren Range**: 4-5 sterren
- **Drop Kansen** (standaard): 70% / 30%

## Setup Instructies

### Stap 1: Create SummonConfig Asset
1. Right-click in Project window → `Create > Soul Casters > Config > Summon Config`
2. Configureer de gewichten en kosten
3. Plaats in `/Assets/00 Soulcast/Data/`

### Stap 2: Assign References
1. Selecteer `InventoryManager` GameObject in Init scene
2. Assign het `SummonConfig` asset in de Inspector

### Stap 3: Add SummonSystem
1. Create leeg GameObject: `SummonSystem` in Init scene
2. Add `SummonSystem.cs` component

### Stap 4: Setup Summon Tab UI
1. Selecteer je `SummonTab` GameObject
2. Add `SummonUI.cs` component
3. Create drie child GameObjects voor buttons
4. Add `SummonButton.cs` aan elke button
5. Assign alle UI references

## Scripts Overview

### Core Scripts
- **`SoulStoneType.cs`**: Enum voor stone types
- **`SummonConfig.cs`**: ScriptableObject voor configuratie
- **`SummonSystem.cs`**: Main summon logica manager
- **`InventoryManager.cs`**: Uitgebreid met Soul Stone management

### UI Scripts
- **`SummonUI.cs`**: Hoofd UI controller
- **`SummonButton.cs`**: Individual button component

### Testing
- **`SummonTestHelper.cs`**: Debug utility

## Code Voorbeelden

### Soul Stones Toevoegen
```csharp
InventoryManager.Instance.AddSoulStone(SoulStoneType.Normal, 5);
```

### Monster Summonen
```csharp
MonsterInstance monster = SummonSystem.Instance.SummonMonster(SoulStoneType.Mythical);
```

### Events Luisteren
```csharp
SummonSystem.OnMonsterSummoned += (monster, stone) => 
{
    Debug.Log($"Summoned {monster.MonsterName}!");
};
```

## Testing

Add `SummonTestHelper` component aan GameObject en gebruik Context Menu:
- "Add Normal Soul Stones"
- "Test Normal Summon"
- etc.

## Troubleshooting

**"MonsterDatabase niet ingesteld"**
→ Assign MonsterDatabase in InventoryManager

**"Geen monsters gevonden"**
→ Refresh MonsterDatabase via Context Menu

**Buttons blijven disabled**
→ Check of Soul Stones correct worden toegevoegd
