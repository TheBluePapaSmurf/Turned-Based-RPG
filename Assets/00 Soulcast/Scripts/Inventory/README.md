# Inventory System

Een volledig data-gedreven inventory systeem voor Soul Casters: Legends Reborn met support voor monsters, runes, materials, skills en currencies.

## 📦 Features

- ✅ **Monster Collection** - Verzamel unieke monster instances
- ✅ **Dual Currency System** - Soul Coins & Crystals
- ✅ **Rune Storage** - Opslag voor verzamelde runes
- ✅ **Material Management** - Evolution materials met stack limits
- ✅ **Skill Collection** - Track verzamelde skills
- ✅ **Auto-Save Integration** - Werkt met bestaand SaveManager systeem
- ✅ **Event-Driven** - Decoupled architecture met events
- ✅ **Database System** - Centralized asset management

## 📁 Folder Structure

```
/Inventory
├── /Core
│   └── InventoryManager.cs           # Main singleton manager
├── /Data
│   ├── CurrencyType.cs               # Currency enum
│   ├── InventoryData.cs              # Serializable save data
│   ├── MaterialData.cs               # Material ScriptableObject
│   ├── MaterialDatabase.cs           # Material database
│   ├── MonsterDatabase.cs            # Monster database
│   └── RuneDatabase.cs               # Rune database
├── /Editor
│   └── InventoryDebugWindow.cs       # Debug tools (Play Mode only)
├── /Testing
│   └── InventorySystemTester.cs      # Automated test suite
└── README.md
```

## 🚀 Quick Start

### 1. Setup Databases (One-time)

Create drie database assets in `/Assets/00 Soulcast/Data/`:

```
Soul Casters → Database → Monster Database
Soul Casters → Database → Rune Database  
Soul Casters → Database → Material Database
```

Right-click elk → "Refresh [Type] List" om assets te scannen.

### 2. Scene Setup

1. Create GameObject: `InventoryManager`
2. Add Component: `InventoryManager`
3. Assign databases in Inspector
4. Done! (wordt automatisch DontDestroyOnLoad)

### 3. Basic Usage

```csharp
// Add currency
InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, 1000);

// Add monster
var monster = InventoryManager.Instance.AddMonster(monsterData, level: 5, stars: 3);

// Add material
InventoryManager.Instance.AddMaterial(materialData, amount: 10);

// Check currency
bool canBuy = InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, 500);
```

## 🧪 Testing

### Option 1: Debug Window (Editor)
Open `Soul Casters → Inventory → Debug Window` tijdens Play Mode

### Option 2: Test Script
Add `InventorySystemTester` component en wijs test assets toe
- Right-click component → "Run All Tests"
- Check Console voor resultaten

## 📚 Documentation

- **Quick Start**: `/Assets/00 Soulcast/Documentation/InventorySystem-QuickStart.md`
- **Full Docs**: `/Assets/00 Soulcast/Documentation/InventorySystem.md`

## 🎯 Common Use Cases

### Shop System
```csharp
if (InventoryManager.Instance.SpendCurrency(CurrencyType.SoulCoins, price))
{
    InventoryManager.Instance.AddMonster(monsterData);
}
```

### Evolution System
```csharp
if (InventoryManager.Instance.RemoveMaterial(materialId, amount))
{
    monster.UpgradeStars();
}
```

### Quest Rewards
```csharp
InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, 500);
InventoryManager.Instance.AddMaterial(material, 10);
```

## 🔔 Events

```csharp
InventoryManager.OnCurrencyChanged += (type, amount) => { };
InventoryManager.OnMonsterAdded += (monster) => { };
InventoryManager.OnMaterialChanged += (materialId, amount) => { };
// ... en meer
```

## 💾 Save System Integration

Automatisch via `ISaveable` interface:
- Saved bij `SaveManager.OnBeforeSave`
- Loaded bij `SaveManager.OnAfterLoad`
- Data in `SaveData.inventoryData`

## ⚙️ Configuration

### Material Types
- Evolution
- Awakening
- SkillUpgrade
- Crafting
- Special

### Material Rarities
- Common
- Uncommon
- Rare
- Epic
- Legendary

### Currency Types
- SoulCoins (main currency)
- Crystals (premium currency)

## 🔧 Troubleshooting

| Problem | Solution |
|---------|----------|
| InventoryManager not found | Add GameObject with InventoryManager component |
| Databases empty | Refresh databases via context menu |
| Data lost after scene reload | Call `SaveManager.Instance.SaveGame()` |
| Events not triggering | Subscribe in `OnEnable()`, unsubscribe in `OnDisable()` |

## 🎨 Architecture

```
InventoryManager (Runtime)
├── InventoryData (Serializable)
│   ├── Currencies
│   ├── Monsters (SerializableMonsterInstance)
│   ├── Skills (string IDs)
│   ├── Runes (SerializableRuneInstance)
│   └── Materials (Dictionary<string, int>)
└── Databases (ScriptableObjects)
    ├── MonsterDatabase
    ├── RuneDatabase
    └── MaterialDatabase
```

## 📋 Dependencies

- `Soulcast.Combat` - MonsterInstance, RuneData, etc.
- `Soulcast.SaveSystem` - ISaveable, SaveManager
- `ES3` (Easy Save 3) - Serialization

## 🚧 Future Enhancements

- [ ] Inventory capacity limits
- [ ] Advanced filtering/sorting
- [ ] Batch operations
- [ ] Favorite/lock system
- [ ] Search functionality
- [ ] Rune upgrade integration

## 📝 Version

**Version**: 1.0  
**Created**: Iteratie 4 - Progression Systems  
**Unity Version**: 6000.3
