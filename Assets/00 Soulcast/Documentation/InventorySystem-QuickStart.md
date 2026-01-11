# Inventory System - Quick Start Guide

## Setup (5 minuten)

### Stap 1: Databases Aanmaken

1. **Monster Database**
   - Right-click in `/Assets/00 Soulcast/Data/` → Create → Soul Casters → Database → Monster Database
   - Naam: `MonsterDatabase`
   - Right-click op asset → "Refresh Monster List"

2. **Rune Database**
   - Right-click in `/Assets/00 Soulcast/Data/` → Create → Soul Casters → Database → Rune Database
   - Naam: `RuneDatabase`
   - Right-click op asset → "Refresh Rune List"

3. **Material Database**
   - Right-click in `/Assets/00 Soulcast/Data/` → Create → Soul Casters → Database → Material Database
   - Naam: `MaterialDatabase`
   - Right-click op asset → "Refresh Material List"

### Stap 2: InventoryManager Setup

1. Maak een GameObject in je scene: `InventoryManager`
2. Add Component → `InventoryManager`
3. Assign de drie databases in de Inspector:
   - Monster Database
   - Rune Database
   - Material Database
4. GameObject wordt automatisch DontDestroyOnLoad

### Stap 3: Test Materials Aanmaken (Optioneel)

Maak een paar test materials:

1. Right-click in `/Assets/00 Soulcast/Data/Materials/` → Create → Soul Casters → Data → Material Data

**Voorbeeld Materials:**

```
Low Magic Essence
- Type: Evolution
- Rarity: Common
- Max Stack: 999

Mid Magic Essence
- Type: Evolution
- Rarity: Uncommon
- Max Stack: 999

High Magic Essence
- Type: Evolution
- Rarity: Rare
- Max Stack: 999

Awakening Stone
- Type: Awakening
- Rarity: Epic
- Max Stack: 999

Devilmon
- Type: SkillUpgrade
- Rarity: Legendary
- Max Stack: 99
```

## Testen

### In-Game Testen

Start Play Mode en open: **Soul Casters → Inventory → Debug Window**

Test functies:
- ✅ Add Soul Coins / Crystals
- ✅ Add Monster (selecteer MonsterData, kies level/stars)
- ✅ Add Rune (selecteer RuneData)
- ✅ Add Material (selecteer MaterialData, kies amount)
- ✅ View inventory overview

### Code Testen

```csharp
using UnityEngine;
using Soulcast.Inventory;
using Soulcast.Combat.Data;

public class InventoryTester : MonoBehaviour
{
    [SerializeField] private MonsterData testMonster;
    [SerializeField] private MaterialData testMaterial;

    private void Start()
    {
        TestCurrency();
        TestMonster();
        TestMaterial();
    }

    private void TestCurrency()
    {
        // Add currency
        InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, 1000);
        InventoryManager.Instance.AddCurrency(CurrencyType.Crystals, 100);

        // Check currency
        int coins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);
        Debug.Log($"Soul Coins: {coins}");

        // Spend currency
        bool success = InventoryManager.Instance.SpendCurrency(CurrencyType.SoulCoins, 500);
        Debug.Log($"Spent 500 coins: {success}");
    }

    private void TestMonster()
    {
        if (testMonster == null) return;

        // Add monster
        var monster = InventoryManager.Instance.AddMonster(testMonster, level: 5, stars: 3);
        Debug.Log($"Added monster: {monster.MonsterName} (Lv.{monster.CurrentLevel}, {monster.CurrentStars}★)");

        // Get all monsters
        var allMonsters = InventoryManager.Instance.GetAllMonsters();
        Debug.Log($"Total monsters: {allMonsters.Count}");
    }

    private void TestMaterial()
    {
        if (testMaterial == null) return;

        // Add material
        InventoryManager.Instance.AddMaterial(testMaterial, 10);

        // Check material
        int count = InventoryManager.Instance.GetMaterialCount(testMaterial.MaterialId);
        Debug.Log($"{testMaterial.MaterialName}: {count}");

        // Remove material
        bool success = InventoryManager.Instance.RemoveMaterial(testMaterial.MaterialId, 3);
        Debug.Log($"Removed 3 materials: {success}");
    }
}
```

## Events Subscriben

```csharp
using UnityEngine;
using Soulcast.Inventory;

public class InventoryUIController : MonoBehaviour
{
    private void OnEnable()
    {
        InventoryManager.OnCurrencyChanged += HandleCurrencyChanged;
        InventoryManager.OnMonsterAdded += HandleMonsterAdded;
        InventoryManager.OnMaterialChanged += HandleMaterialChanged;
    }

    private void OnDisable()
    {
        InventoryManager.OnCurrencyChanged -= HandleCurrencyChanged;
        InventoryManager.OnMonsterAdded -= HandleMonsterAdded;
        InventoryManager.OnMaterialChanged -= HandleMaterialChanged;
    }

    private void HandleCurrencyChanged(CurrencyType type, int newAmount)
    {
        Debug.Log($"{type} changed to {newAmount}");
        // Update UI hier
    }

    private void HandleMonsterAdded(MonsterInstance monster)
    {
        Debug.Log($"New monster added: {monster.MonsterName}");
        // Show notification, update monster list UI
    }

    private void HandleMaterialChanged(string materialId, int newAmount)
    {
        Debug.Log($"Material {materialId} changed to {newAmount}");
        // Update material UI
    }
}
```

## Veel Voorkomende Patronen

### Shop System

```csharp
public bool BuyMonster(MonsterData monsterData, int price)
{
    if (!InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, price))
    {
        Debug.Log("Not enough coins!");
        return false;
    }

    if (InventoryManager.Instance.SpendCurrency(CurrencyType.SoulCoins, price))
    {
        InventoryManager.Instance.AddMonster(monsterData);
        return true;
    }

    return false;
}
```

### Quest Rewards

```csharp
public void GiveQuestReward()
{
    InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, 500);
    InventoryManager.Instance.AddMaterial(essenceMaterial, 10);
    Debug.Log("Quest reward claimed!");
}
```

### Evolution Check

```csharp
public bool CanEvolve(string monsterInstanceId)
{
    var monster = InventoryManager.Instance.GetMonsterByInstanceId(monsterInstanceId);
    
    if (monster.CurrentStars >= 6)
        return false;
    
    // Check materials
    return InventoryManager.Instance.HasMaterial("LOW_MAGIC_ESSENCE", 10) &&
           InventoryManager.Instance.HasMaterial("MID_MAGIC_ESSENCE", 5);
}
```

## Save & Load

Het inventory wordt automatisch gesaved/geladen via het SaveManager systeem:

```csharp
// Manual save
SaveManager.Instance.SaveGame();

// Manual load
SaveManager.Instance.LoadGame();
```

Data wordt opgeslagen in: `GameSave.es3` via Easy Save 3.

## Troubleshooting

**Problem**: Databases zijn leeg na refresh
- **Solution**: Zorg dat je MonsterData/RuneData/MaterialData assets hebt aangemaakt

**Problem**: InventoryManager niet gevonden
- **Solution**: Zorg dat GameObject met InventoryManager component in scene bestaat

**Problem**: Data verdwijnt na Play Mode
- **Solution**: Roep `SaveManager.Instance.SaveGame()` aan om data te persisteren

**Problem**: Events worden niet getriggerd
- **Solution**: Subscribe in `OnEnable()`, unsubscribe in `OnDisable()`

## Volgende Stappen

Nu je het Inventory System werkend hebt, kun je:

1. ✅ **Evolution System** implementeren
2. ✅ **Shop System** bouwen
3. ✅ **Quest/Reward System** integreren
4. ✅ **Inventory UI** maken
5. ✅ **Monster leveling met materials** toevoegen
