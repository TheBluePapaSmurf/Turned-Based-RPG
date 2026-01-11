# Inventory UI System

Automatische UI generator voor het Inventory System met complete referencing en input handling.

## 🚀 Quick Start

### Stap 1: Setup Init Scene (Één keer)
1. Open `Init.unity` scene
2. Maak GameObject: `GameManagers`
3. Add Component: `SaveManager`
4. Add Component: `InventoryManager`
   - Assign MonsterDatabase
   - Assign RuneDatabase  
   - Assign MaterialDatabase
5. Add Component: `GameBootstrap`
   - Set First Game Scene: "Cave 01"

**BELANGRIJK:** Init.scene moet altijd eerst laden (Build Settings index 0)

### Stap 2: Setup Test Data (Voor UI Testing)
1. Selecteer `/Managers/Inventory` GameObject
2. Add Component: `Starter Inventory`
3. Rechtermuisknop op component → **Auto-Assign Random Test Data**
4. Inspector toont nu 5 monsters, 10 runes, etc.

### Stap 3: Genereer Item Prefabs
```
Soul Casters → UI → Generate Inventory Item Prefabs
```
Klik "Generate All Item Prefabs"

### Stap 4: Genereer UI in Game Scene
1. Open je game scene (bijv. `Cave 01`)
2. Open `Soul Casters → UI → Generate Inventory UI`
3. Klik "Generate Inventory UI"

### Stap 5: Assign Prefabs
1. Selecteer `InventoryUI` GameObject
2. Assign de 4 item prefabs in Inspector:
   - MonsterItem
   - SkillItem
   - RuneItem
   - MaterialItem

## ✅ Klaar om te Testen!

1. Start vanuit **Init.scene**
2. Druk **I** → Inventory opent met test data!
3. Zie 5 monsters, 10 runes, materials, etc.

## 🎮 Testing Tools

### Runtime Testing (Play Mode)

**Debug Window:**
```
Soul Casters → Inventory → Debug Window
```

Features:
- Add currency, monsters, runes, materials
- Quick test data button (instant test setup!)
- Clear inventory
- Real-time inventory overview

**Quick Test Data:**
- 10,000 Soul Coins + 500 Crystals
- 3 Random monsters
- 5 Random runes
- 3 Random materials
- 4 Test skills

### Automatic Testing (Bij Start)

**StarterInventory Component:**
- Voeg toe aan `/Managers/Inventory`
- Auto-assign random test data
- Elke game start = Fresh test data
- Perfect voor UI testing!

## 🎯 Features

- ✅ Currency display (Soul Coins & Crystals)
- ✅ 4 Tabs (Monsters, Skills, Runes, Materials)
- ✅ Input handling (I toets via New Input System)
- ✅ Automatic time pause when open
- ✅ Monster details panel
- ✅ Real-time updates via events
- ✅ Scroll views voor grote collecties
- ✅ Save/Load integration via SaveManager
- ✅ Test data tools (Starter Inventory + Debug Window)

## 🏗️ Architectuur

- **Init.scene** → Laadt SaveManager + InventoryManager (persistent)
- **Game Scenes** → Bevatten alleen UI, geen manager duplicaten
- **PlayerOpenWorld.prefab** → Geen inventory scripts nodig
- **Databases** → Referentie catalogus (alle content in game)
- **Player Inventory** → Save data (wat speler bezit)

## 📚 Documentatie

- Setup Guide: `/Assets/00 Soulcast/Documentation/InventorySystem-Setup-Guide.md`
- UI Quick Start: `/Assets/00 Soulcast/Documentation/InventoryUI-QuickStart.md`
- Testing Guide: `/Assets/00 Soulcast/Documentation/Inventory-Testing-Guide.md`
- Database Concept: `/Assets/00 Soulcast/Documentation/Database-vs-Inventory-Concept.md`
