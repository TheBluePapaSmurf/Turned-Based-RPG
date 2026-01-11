# Inventory System - Technical Documentation

## Overview

Het Inventory System is een volledig data-gedreven systeem voor het beheren van alle verzamelde items in Soul Casters: Legends Reborn. Het systeem integreert naadloos met het bestaande Save System en gebruikt events voor decoupling.

## Features

✅ **Monster Collection** - Verzamel en beheer monsters met unieke instances  
✅ **Currency Management** - Twee currency types: Soul Coins en Crystals  
✅ **Rune Storage** - Opslag voor verzamelde runes  
✅ **Material System** - Evolution materials met stack sizes  
✅ **Skill Collection** - Track verzamelde skills voor de speler  
✅ **Save Integration** - Automatische save/load via SaveManager  
✅ **Event System** - Events voor UI updates en gameplay reacties

## Quick Start

### 1. Setup Databases

Maak drie database assets aan:
- Right-click in Project → `Soul Casters/Database/Monster Database`
- Right-click in Project → `Soul Casters/Database/Rune Database`
- Right-click in Project → `Soul Casters/Database/Material Database`

Refresh elke database via context menu: "Refresh [Type] List"

### 2. Setup Scene

1. Create GameObject: `InventoryManager`
2. Add Component: `InventoryManager`
3. Assign de drie databases in de Inspector

### 3. Basic Usage

```csharp
// Add currency
InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, 1000);

// Add monster
MonsterInstance monster = InventoryManager.Instance.AddMonster(monsterData, level: 5, stars: 3);

// Add material
InventoryManager.Instance.AddMaterial(materialData, amount: 10);
```

## API Reference

Zie InventorySystem.md voor volledige API documentatie.

## Testing

Open `Soul Casters > Inventory > Debug Window` tijdens Play Mode om het systeem te testen.
