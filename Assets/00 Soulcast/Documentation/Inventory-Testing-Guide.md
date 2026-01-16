# Inventory Testing Guide

## ✅ Ja, Het Inventory Systeem Bestaat Al!

Het `InventoryManager` houdt automatisch bij welke monsters, runes, skills en materials de speler heeft geunlocked. Deze data wordt opgeslagen in `SaveData.inventoryData`.

---

## 🧪 Methode 1: Starter Inventory (Automatisch bij Start)

### Setup

1. **Voeg StarterInventory toe aan Init.scene:**
   - Selecteer `/Managers/Inventory` GameObject
   - Add Component → `Starter Inventory`

2. **Configureer Starter Items:**
   ```
   Starter Inventory (Script)
   ├── ✓ Enable Starter Inventory
   ├── ✓ Clear Existing Inventory
   ├── Starter Soul Coins: 5000
   ├── Starter Crystals: 250
   ├── Starter Soul Stones:
   │   ├── Normal Soul Stone: 15
   │   ├── Mythical Soul Stone: 8
   │   └── Legendary Soul Stone: 3
   ├── Starter Monsters: [Sleep 3-5 MonsterData assets hier]
   ├── Default Monster Level: 5
   ├── Default Monster Stars: 3
   ├── Starter Runes: [Sleep 5-10 RuneData assets hier]
   ├── Starter Materials: [Sleep materials hier]
   └── Default Material Amount: 10
   ```

3. **Auto-Assign Random Test Data (Optioneel):**
   - Rechtermuisknop op `StarterInventory` component
   - Klik **Auto-Assign Random Test Data**
   - Automatisch 5 monsters, 10 runes, 5 materials toegewezen!

### Gebruik

**Play Mode:**
- Start game → Speler krijgt automatisch starter inventory
- Perfect voor testen van Inventory UI!

**Console Output:**
```
[StarterInventory] Giving starter inventory...
[StarterInventory] Added 5000 Soul Coins
[StarterInventory] Added 250 Crystals
[StarterInventory] Added 15x Normal Soul Stone
[StarterInventory] Added 8x Mythical Soul Stone
[StarterInventory] Added 3x Legendary Soul Stone
[StarterInventory] Added monster: Fire Slime (Lv.5, 3★)
[StarterInventory] Added monster: Water Slime (Lv.5, 3★)
[StarterInventory] Added rune: Blade of Swiftness
[StarterInventory] Starter inventory granted successfully!
```

---

## 🎮 Methode 2: Debug Window (Runtime Testing)

### Open Debug Window

```
Menu: Soul Casters → Inventory → Debug Window
```

**Let op:** Werkt alleen in **Play Mode**!

### Features

#### **Currency Management**
```
Amount: [100]
[Add Soul Coins] [Add Crystals]

Current:
Soul Coins: 5000
Crystals: 250
```

#### **Monster Management**
```
Monster: [Sleep MonsterData asset]
Level: [1-40 slider]
Stars: [1-6 slider]

[Add Monster]
```

#### **Rune Management**
```
Rune: [Sleep RuneData asset]
[Add Rune]
```

#### **Material Management**
```
Material: [Sleep MaterialData asset]
Amount: [10]
[Add Material]
```

#### **Inventory Overview**
```
Total Monsters: 3
Total Runes: 5
Total Materials: 2
Collected Skills: 4

[Clear All Inventory]
[Add Quick Test Data]  ← Nieuw! Super handig!
```

### Quick Test Data Button

Klikt op **"Add Quick Test Data"** voegt automatisch toe:
- ✅ 10,000 Soul Coins
- ✅ 500 Crystals
- ✅ 3 Random Monsters (level 1-10, stars 1-6)
- ✅ 5 Random Runes
- ✅ 3 Random Materials (5-20 stuks)
- ✅ 4 Test Skills (FIREBALL, HEAL, SHIELD, LIGHTNING_BOLT)

**Perfect voor snel testen!**

---

## 🔍 Inventory Data Inspecteren

### Runtime Check (Play Mode)

```csharp
using Soulcast.Inventory;

// Check monsters
Debug.Log($"Player has {InventoryManager.Instance.Monsters.Count} monsters");

foreach (var monster in InventoryManager.Instance.Monsters)
{
    Debug.Log($"- {monster.MonsterData.MonsterName} (Lv.{monster.Level}, {monster.Stars}★)");
}

// Check runes
Debug.Log($"Player has {InventoryManager.Instance.Runes.Count} runes");

// Check currency
int coins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);
Debug.Log($"Soul Coins: {coins}");
```

### Save File Check

Na save (quit game):
1. Navigeer naar save locatie
2. Open `GameSave.es3` (met text editor)
3. Zoek naar `inventoryData`:

```json
{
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
    "runeInstances": [...],
    "materials": {...}
  }
}
```

---

## 🎯 Test Scenario's

### Scenario 1: Test Inventory UI

**Doel:** Verifieer dat UI correct monsters/runes toont

**Setup:**
1. Voeg `StarterInventory` toe aan Init scene
2. Auto-assign random test data
3. Start game

**Verwacht:**
- Inventory UI toont 5 monsters
- Monsters tab toont correct level/stars
- Runes tab toont 10 runes
- Materials tab toont materials met quantities

---

### Scenario 2: Test Save/Load

**Doel:** Verifieer dat inventory persisteert

**Setup:**
1. Start game
2. Open Debug Window → Add Quick Test Data
3. Noteer aantal items
4. Stop Play Mode
5. Start opnieuw

**Verwacht:**
- Items zijn NIET meer aanwezig (data verloren)
- Dit is correct! Save gebeurt alleen bij quit

**Fix:** Voeg auto-save toe of gebruik `SaveManager.Instance.SaveGame()` handmatig

---

### Scenario 3: Test Real-time Updates

**Doel:** Verifieer dat UI updates bij inventory changes

**Setup:**
1. Start game met Inventory UI open (druk "I")
2. Open Debug Window (kan naast elkaar!)
3. Add monster via Debug Window
4. Bekijk Inventory UI

**Verwacht:**
- ✅ Inventory UI update automatisch
- ✅ Nieuwe monster verschijnt in lijst
- ✅ Counter update

---

## 📊 Comparison: Starter vs Debug Window

| Aspect | Starter Inventory | Debug Window |
|--------|-------------------|--------------|
| **Wanneer?** | Bij game start | During Play Mode |
| **Setup** | One-time config | Per session |
| **Use Case** | Testing UI at start | Runtime debugging |
| **Auto-assign** | ✅ Ja (context menu) | ✅ Ja (quick test data) |
| **Persistent** | ✅ Elke game start | ❌ Alleen current session |
| **Best voor** | UI/UX testing | Gameplay testing |

---

## 💡 Pro Tips

### Tip 1: Combine Both Methods

```
Init.scene
└── /Managers/Inventory
    ├── InventoryManager
    └── StarterInventory  ← Geeft starter items

Game Loop:
1. Start → Starter inventory loaded
2. Play → Use Debug Window voor extra tests
3. Test → UI updates real-time
```

### Tip 2: Disable Starter for Production

```csharp
[SerializeField] private bool enableStarterInventory = false;  // ← Set to false!
```

### Tip 3: Use Context Menu

Rechtermuisknop op `StarterInventory`:
```
[Give Starter Inventory]  ← Manual trigger in Play Mode
[Auto-Assign Random Test Data]  ← Auto-fill test data
```

### Tip 4: Quick Test Loop

```
1. Add StarterInventory to Init scene
2. Auto-assign random test data
3. Enable "Clear Existing Inventory"
4. Start Play Mode
5. Test UI
6. Stop
7. Repeat (fresh test data each time!)
```

---

## ✅ Checklist: Setup voor UI Testing

- [ ] Init.scene open
- [ ] `/Managers/Inventory` GameObject bestaat
- [ ] `InventoryManager` component toegevoegd
- [ ] Databases toegewezen (Monster, Rune, Material)
- [ ] `StarterInventory` component toegevoegd
- [ ] ✓ Enable Starter Inventory
- [ ] Auto-assign random test data uitgevoerd
- [ ] Inventory UI gegenereerd in game scene
- [ ] Play Mode → Items aanwezig!
- [ ] Druk "I" → UI opent met test data

---

## 🚀 Klaar om te Testen!

Je hebt nu **twee krachtige tools**:

1. **StarterInventory** → Automatische test data bij start
2. **Debug Window** → Runtime inventory manipulation

Gebruik samen voor complete testing workflow! 🎮
