# Inventory System - Complete Setup Guide

## 🎯 Setup voor Init.scene (Één keer uitvoeren)

### Stap 1: Open Init.scene

Open `/Assets/00 Soulcast/Scenes/Init.unity`

### Stap 2: Maak GameManagers GameObject

1. Rechtermuisknop in Hierarchy → Create Empty
2. Naam: `GameManagers`
3. Dit GameObject bevat alle persistent managers

### Stap 3: Voeg SaveManager toe

1. Selecteer `GameManagers`
2. Add Component → Search: `SaveManager`
3. ✓ SaveManager wordt automatisch persistent (DontDestroyOnLoad)

### Stap 4: Voeg InventoryManager toe

1. Selecteer `GameManagers` (of maak een nieuw GameObject)
2. Add Component → Search: `InventoryManager`
3. In de Inspector, assign de databases:
   - **Monster Database**: Sleep `MonsterDatabase` asset hierin
   - **Rune Database**: Sleep `RuneDatabase` asset hierin
   - **Material Database**: Sleep `MaterialDatabase` asset hierin

### Stap 5: Databases Aanmaken (als nog niet gedaan)

#### MonsterDatabase
```
Assets → Create → Soulcast → Combat → Monster Database
```
Sla op in: `/Assets/00 Soulcast/Data/MonsterDatabase.asset`

#### RuneDatabase
```
Assets → Create → Soulcast → Combat → Rune Database
```
Sla op in: `/Assets/00 Soulcast/Data/RuneDatabase.asset`

#### MaterialDatabase
```
Assets → Create → Soulcast → Inventory → Material Database
```
Sla op in: `/Assets/00 Soulcast/Data/MaterialDatabase.asset`

## 🎮 Scene Flow Architectuur

### Init.scene (Bootstrap)
```
Init Scene
├── GameManagers
│   ├── SaveManager (DontDestroyOnLoad)
│   └── InventoryManager (DontDestroyOnLoad)
└── (Scene Transition Logic)
```

**Taak van Init.scene:**
1. Initialiseer SaveManager
2. Initialiseer InventoryManager
3. Check of er een save file bestaat
4. Laad save data (of maak nieuwe data)
5. Laad eerste game scene (bijv. Cave 01)

### Game Scenes (Cave 01, PlayerHouse, etc.)
```
Cave 01
├── Player (instantiated at runtime of via prefab)
├── Environment
└── (Geen managers nodig!)
```

**InventoryManager & SaveManager zijn al beschikbaar:**
- Via Singleton pattern: `InventoryManager.Instance`
- Via Singleton pattern: `SaveManager.Instance`
- Persistent door alle scenes heen

## 🔧 PlayerOpenWorld.prefab Setup

### ❌ NIET Nodig

Je hoeft **GEEN** van deze scripts toe te voegen aan PlayerOpenWorld.prefab:
- ❌ InventoryManager
- ❌ SaveManager

### ✅ WEL Aanwezig in Prefab

De Player prefab bevat wel:
- Player movement scripts
- Character controller
- Animation controller
- (Eventueel: Interaction system)

## 💾 Save/Load Flow

### Automatisch Opslaan

`SaveManager` slaat automatisch op bij:
- **Application Quit** → `OnApplicationQuit()`
- **Application Pause** (mobile) → `OnApplicationPause()`

### Handmatig Opslaan

```csharp
using Soulcast.SaveSystem;

public class SavePoint : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SaveManager.Instance.SaveGame();
            Debug.Log("Game saved!");
        }
    }
}
```

### Laden bij Start

In **Init.scene** wordt automatisch geladen:
```csharp
private void InitializeSaveData()
{
    if (SaveExists())
    {
        LoadGame();  // ← Laadt InventoryData automatisch
    }
    else
    {
        currentSaveData = new SaveData();
    }
}
```

### InventoryManager Synchronisatie

`InventoryManager` registreert zich automatisch bij SaveManager:

```csharp
private void RegisterSaveSystem()
{
    SaveManager.OnBeforeSave += () => SaveState(SaveManager.Instance.GetCurrentSaveData());
    SaveManager.OnAfterLoad += () => LoadState(SaveManager.Instance.GetCurrentSaveData());
}
```

## 🧪 Testen

### Test 1: Save/Load Werkt

1. Start vanuit **Init.scene**
2. Open Debug Window: `Soul Casters → Inventory → Debug Window`
3. Voeg items toe:
   - Currency: 1000 Soul Coins
   - Test monster
   - Materials
4. Stop Play Mode
5. Start opnieuw vanuit **Init.scene**
6. Check Debug Window → Items zijn geladen! ✓

### Test 2: Scene Transitions

1. Start in Init.scene
2. Voeg inventory items toe
3. Laad nieuwe scene: `SceneManager.LoadScene("Cave 01")`
4. Check `InventoryManager.Instance` → Items zijn nog steeds aanwezig! ✓

## 📂 Aanbevolen Folder Structuur

```
/Assets/00 Soulcast/
├── /Scenes/
│   ├── Init.unity                 ← Bootstrap scene (altijd eerst laden)
│   ├── Cave 01.unity              ← Game scenes
│   ├── Player house room.unity
│   └── ...
├── /Data/
│   ├── MonsterDatabase.asset      ← Assign aan InventoryManager
│   ├── RuneDatabase.asset         ← Assign aan InventoryManager
│   └── MaterialDatabase.asset     ← Assign aan InventoryManager
├── /Prefabs/
│   └── PlayerOpenWorld.prefab     ← Geen managers nodig
└── /Scripts/
    ├── /Inventory/
    │   └── /Core/
    │       └── InventoryManager.cs
    └── /Saving/
        └── /Core/
            └── SaveManager.cs
```

## 🔄 Build Settings Setup

**KRITIEK voor Production:**

1. Open **File → Build Settings**
2. Voeg scenes toe in **DEZE** volgorde:
   ```
   [0] Init.unity                 ← Index 0 = First scene to load!
   [1] Cave 01.unity
   [2] Player house room.unity
   [3] ... (andere game scenes)
   ```

3. Init.scene MOET als eerste scene staan!

## 🐛 Troubleshooting

### Probleem: "InventoryManager Instance is null"

**Oorzaak:** Game is niet gestart vanuit Init.scene

**Oplossing:**
- Altijd starten vanuit Init.scene
- Of: Zet InventoryManager GameObject in elke test scene

### Probleem: "Save data niet geladen"

**Oorzaak:** Init.scene bevat geen SaveManager

**Oplossing:**
- Voeg SaveManager toe aan Init.scene
- Check dat InventoryManager databases zijn assigned

### Probleem: "Items verdwijnen bij scene change"

**Oorzaak:** InventoryManager is niet persistent

**Oplossing:**
- Check of `DontDestroyOnLoad(gameObject)` wordt aangeroepen in `Awake()`
- Bekijk InventoryManager.cs regel 64

## ✅ Checklist

- [ ] Init.scene bevat GameObject met `SaveManager` component
- [ ] Init.scene bevat GameObject met `InventoryManager` component
- [ ] InventoryManager heeft alle 3 databases assigned
- [ ] Build Settings: Init.scene staat op index 0
- [ ] PlayerOpenWorld.prefab bevat GEEN manager components
- [ ] Game start altijd vanuit Init.scene

## 📖 Code Voorbeeld: Scene Bootstrap

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;
using Soulcast.SaveSystem;
using Soulcast.Inventory;

namespace Soulcast
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private string firstGameScene = "Cave 01";

        private void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            // Managers initialiseren automatisch via Singleton pattern
            var saveManager = SaveManager.Instance;
            var inventoryManager = InventoryManager.Instance;

            Debug.Log("✓ SaveManager initialized");
            Debug.Log("✓ InventoryManager initialized");

            // Laad save data (gebeurt automatisch in Awake van managers)
            
            // Start eerste game scene
            LoadFirstScene();
        }

        private void LoadFirstScene()
        {
            Debug.Log($"Loading first game scene: {firstGameScene}");
            SceneManager.LoadScene(firstGameScene);
        }
    }
}
```

Voeg dit script toe aan Init.scene om automatisch de eerste scene te laden!

---

## 🎯 Samenvatting

✅ **Init.scene** = Bootstrap scene met SaveManager + InventoryManager  
✅ **Managers** = DontDestroyOnLoad (persistent door alle scenes)  
✅ **PlayerOpenWorld.prefab** = Geen manager components nodig  
✅ **Save/Load** = Automatisch via events  
✅ **Scene Flow** = Init → Game Scenes (managers blijven actief)  

Het systeem is perfect opgezet voor jouw architectuur! 🚀
