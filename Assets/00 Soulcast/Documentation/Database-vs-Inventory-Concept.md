# Database vs Inventory - Conceptuele Uitleg

## ❓ Het Misverstand

**VRAAG:** "Als ik alle 700 runes in de RuneDatabase sleep, heeft de speler dan niet gelijk alle runes unlocked?"

**ANTWOORD:** **NEE!** Databases en Inventory zijn twee compleet verschillende systemen.

---

## 📚 Wat zijn Databases?

Databases zijn **referentie catalogi** van alle content die **IN DE GAME BESTAAT**, niet wat de speler **BEZIT**.

### Analogie: Pokémon Spel

```
┌─────────────────────────────────────────┐
│  Pokédex (= Database)                   │
│  ────────────────────────────────────   │
│  #001 Bulbasaur     ← Bestaat in game   │
│  #002 Ivysaur       ← Bestaat in game   │
│  #003 Venusaur      ← Bestaat in game   │
│  ... (151 Pokemon)                      │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│  Je Team (= Player Inventory)           │
│  ────────────────────────────────────   │
│  Pikachu Lv 25      ← JE HEBT deze      │
│  Charmander Lv 12   ← JE HEBT deze      │
│                                          │
│  (Je hebt NIET alle 151 Pokemon!)       │
└─────────────────────────────────────────┘
```

De Pokédex bevat alle 151 Pokemon, maar je **bezit** er maar 2!

---

## 🎮 Soulcast Voorbeeld

### MonsterDatabase (Referentie)
```csharp
MonsterDatabase.asset
├── Fire Slime          ← Kan spawnen in level 1-5
├── Water Slime         ← Kan spawnen in level 1-5
├── Ancient Dragon      ← Kan spawnen in level 50+
├── Demon Lord          ← Kan spawnen in final boss
└── ... (alle 500+ monsters)
```

### Player InventoryData (Bezit)
```csharp
SaveData.inventoryData
├── collectedMonsters:
│   ├── "inst_001" → Fire Slime (Level 5, 3 stars)
│   └── "inst_002" → Water Slime (Level 3, 2 stars)
│
└── (Speler heeft ALLEEN deze 2 monsters!)
```

**Speler heeft:**
- ✅ Fire Slime
- ✅ Water Slime
- ❌ Ancient Dragon (niet unlocked)
- ❌ Demon Lord (niet unlocked)

---

## 🔄 Hoe Werkt Het Systeem?

### 1. Database Setup (One-time, door developer)

```csharp
// Developer vult database met ALLE content
MonsterDatabase
├── AddMonster(Fire_Slime)
├── AddMonster(Water_Slime)
├── AddMonster(Ancient_Dragon)
└── ... (700+ monsters)

// Dit betekent NIET dat speler ze heeft!
```

### 2. Runtime: Speler Krijgt Monster

```csharp
public void DefeatBoss()
{
    // 1. Lookup monster uit DATABASE (referentie)
    MonsterData dragonData = monsterDatabase.GetMonsterById("ANCIENT_DRAGON");
    
    // 2. Check of speler deze al heeft
    if (!inventoryManager.HasMonster(dragonData))
    {
        // 3. Voeg toe aan SPELER INVENTORY (save data)
        inventoryManager.AddMonster(dragonData, level: 50, stars: 5);
        
        // 4. Save naar disk
        SaveManager.Instance.SaveGame();
    }
    
    // Database blijft onveranderd!
}
```

### 3. Save Data Structuur

```json
{
  "saveVersion": 1,
  "inventoryData": {
    "currencies": {
      "SoulCoins": 5000,
      "Crystals": 250
    },
    "collectedMonsters": [
      {
        "instanceId": "inst_12345",
        "monsterId": "FIRE_SLIME",
        "level": 5,
        "stars": 3,
        "currentHP": 100,
        "currentMP": 50
      }
    ],
    "collectedSkillIds": ["FIREBALL", "HEAL"],
    "runeInstances": [],
    "materials": {
      "LOW_MAGIC_ESSENCE": 10,
      "FIRE_CRYSTAL": 5
    }
  }
}
```

**Alleen dit wordt opgeslagen!** Niet de hele database.

---

## 🛠️ Databases Vullen (Developer Only)

### Methode 1: Context Menu (Ingebouwd)

1. Selecteer `MonsterDatabase.asset` in Project
2. Rechtermuisknop → **Refresh Monster List**
3. Scant ALLE MonsterData assets in het project
4. Voegt ze toe aan database

**Nadeel:** Scant hele project (langzaam bij 700+ assets)

### Methode 2: Auto-Populate Tool (Nieuw!)

```
Soul Casters → Database → Auto-Populate Databases
```

**Voordelen:**
- ✅ Scant alleen opgegeven folders
- ✅ Veel sneller (alleen relevante folders)
- ✅ Batch operaties (alle databases tegelijk)
- ✅ Preview van aantal gevonden assets

**Gebruik:**
1. Open tool: `Soul Casters → Database → Auto-Populate Databases`
2. Assign databases (wordt automatisch gedaan)
3. Klik **Populate All Databases**
4. Klaar! 700 runes geladen in 1 klik

---

## 📊 Data Flow Diagram

```
┌──────────────────────────────────────────────────────┐
│  GAME CONTENT (Developer creates)                    │
├──────────────────────────────────────────────────────┤
│                                                       │
│  /Assets/Data/Monsters/                              │
│  ├── FireSlime.asset     ─┐                          │
│  ├── WaterSlime.asset     ├─► MonsterDatabase.asset  │
│  └── AncientDragon.asset ─┘    (700+ references)    │
│                                                       │
│  /Assets/Data/Runes/                                 │
│  ├── Blade_Slot1.asset   ─┐                          │
│  ├── Blade_Slot2.asset    ├─► RuneDatabase.asset     │
│  └── ... (700 runes)     ─┘    (700+ references)    │
│                                                       │
└──────────────────────────────────────────────────────┘
                          │
                          ▼
┌──────────────────────────────────────────────────────┐
│  RUNTIME (Game running)                              │
├──────────────────────────────────────────────────────┤
│                                                       │
│  Player defeats boss                                 │
│         │                                             │
│         ▼                                             │
│  monsterDatabase.GetMonster("ANCIENT_DRAGON")        │
│         │                                             │
│         ▼                                             │
│  inventoryManager.AddMonster(dragonData)             │
│         │                                             │
│         ▼                                             │
│  SaveData.inventoryData.collectedMonsters.Add(...)   │
│         │                                             │
│         ▼                                             │
└──────────────────────────────────────────────────────┘
                          │
                          ▼
┌──────────────────────────────────────────────────────┐
│  SAVE FILE (GameSave.es3)                            │
├──────────────────────────────────────────────────────┤
│                                                       │
│  {                                                    │
│    "inventoryData": {                                │
│      "collectedMonsters": [                          │
│        {                                              │
│          "instanceId": "inst_001",                   │
│          "monsterId": "ANCIENT_DRAGON",  ← Saved!    │
│          "level": 50,                                │
│          "stars": 5                                  │
│        }                                              │
│      ]                                                │
│    }                                                  │
│  }                                                    │
│                                                       │
│  (Database is NIET opgeslagen!)                      │
│                                                       │
└──────────────────────────────────────────────────────┘
```

---

## ✅ Samenvatting

| Aspect | Database | Player Inventory |
|--------|----------|------------------|
| **Wat is het?** | Referentie catalogus | Speler bezit |
| **Bevat** | ALLE mogelijke items | ALLEEN unlocked items |
| **Aantal items** | 700+ (alle game content) | 0-100 (wat speler heeft) |
| **Verandert tijdens spel?** | ❌ NEE (static) | ✅ JA (dynamic) |
| **Wordt opgeslagen?** | ❌ NEE (asset file) | ✅ JA (save file) |
| **Setup door** | Developer | Speler (tijdens gameplay) |

---

## 🎯 Conclusie

**Databases in slepen = Speler heeft alles unlocked?**
- ❌ **FOUT!** Databases zijn referenties, geen inventory

**Hoe krijgt speler items?**
- ✅ Via gameplay: drops, rewards, shops
- ✅ Code: `InventoryManager.AddMonster()`
- ✅ Wordt opgeslagen in SaveData

**700 Runes handmatig slepen?**
- ❌ Gebruik: `Soul Casters → Database → Auto-Populate Databases`
- ✅ Of: Context Menu → Refresh Rune List

---

## 📚 Zie Ook

- [Inventory System Quick Start](/Assets/00 Soulcast/Documentation/InventorySystem-QuickStart.md)
- [Inventory System Setup Guide](/Assets/00 Soulcast/Documentation/InventorySystem-Setup-Guide.md)
