# Summon System Troubleshooting Guide

## CRITICAL: Summon Cost System

**⚠️ BELANGRIJK: Om te summonen heb je TWEE dingen nodig:**

1. **1x Soul Stone** (de specifieke stone: Normal, Mythical, of Legendary)
2. **Soul Coins** (valuta om de summon te betalen)

**Kosten per Soul Stone:**
- Normal Soul Stone: 1,000 Soul Coins + 1 Normal Stone
- Mythical Soul Stone: 10,000 Soul Coins + 1 Mythical Stone  
- Legendary Soul Stone: 50,000 Soul Coins + 1 Legendary Stone

Je kunt NIET summonen als je:
- ❌ Geen Soul Stone hebt (ook al heb je voldoende coins)
- ❌ Niet genoeg Soul Coins hebt (ook al heb je de stone)

## Probleem: Summon Buttons Werken Niet

### Diagnostische Stappen

#### 1. Check Console Logs bij Openen Summon Tab

Wanneer je de Summon tab opent, zou je deze logs moeten zien:

```
[SummonButton] OnEnable: Button listener added for Normal Soul Stone
[SummonButton] UpdateDisplay for Normal Soul Stone: Stones=15, Coins=100000/1000, CanSummon=True
[SummonButton] OnEnable: Button listener added for Mythical Soul Stone
[SummonButton] UpdateDisplay for Mythical Soul Stone: Stones=8, Coins=100000/10000, CanSummon=True
[SummonButton] OnEnable: Button listener added for Legendary Soul Stone
[SummonButton] UpdateDisplay for Legendary Soul Stone: Stones=3, Coins=100000/50000, CanSummon=True
```

**Als je deze logs NIET ziet:**
- SummonPanel wordt niet actief gemaakt
- Check InventoryUI → ShowSummonTab() functionaliteit
- Check of summonPanel reference correct is in InventoryUI component

#### 2. Check Button Click Logging

Wanneer je op een summon button klikt, zou je moeten zien:

```
[SummonButton] Button clicked for Normal Soul Stone
[SummonButton] Calling SummonMonster for Normal Soul Stone
```

**Als je deze log WEL ziet maar er gebeurt niets:**
- Probleem ligt in SummonSystem.SummonMonster()
- Ga naar stap 3

**Als je deze log NIET ziet:**
- Button onClick listener is niet correct
- Check of button component interactable is (zie stap 4)

#### 3. Check SummonSystem Logs

Bij een succesvolle summon:

```
Summoned Orc (3 stars) using Normal Soul Stone!
```

**Mogelijke errors:**

```
ERROR: MonsterDatabase not assigned in InventoryManager!
```
→ **Fix:** Ga naar Init scene → /Managers/Inventory → InventoryManager component
   → Wijs `/Assets/00 Soulcast/Data/MonsterDatabase.asset` toe aan Monster Database field

```
WARNING: Geen monsters gevonden met X sterren
```
→ **Fix:** MonsterDatabase bevat geen monsters met deze star rating
   → Check MonsterDatabase asset en voeg monsters toe met juiste stars

```
WARNING: Niet genoeg Normal Soul Stone. Nodig: 1
```
→ **Fix:** Je hebt niet genoeg soul stones
   → Check StarterInventory is enabled
   → Check console voor "[StarterInventory] Added Xx Normal Soul Stone"

#### 4. Check Button Interactable State

In de Inspector tijdens Play Mode:
```
1. Open Inventory (druk 'I')
2. Ga naar Summon tab
3. Selecteer een summon button in Hierarchy:
   /InventoryCanvas/InventoryUI/.../SummonPanel/SummonContent/Normal Soul Stone Button
4. Check Button component:
   → Interactable moet ✓ zijn (aangevinkt)
   → Als dit unchecked is, heb je niet genoeg stones
```

### Veelvoorkomende Problemen & Oplossingen

#### Probleem: "SummonSystem.Instance is null"

**Diagnose:**
```
[SummonButton] SummonSystem.Instance is null!
```

**Oplossing:**
1. Open Init.unity scene
2. Check of `/Managers/SummonSystem` GameObject bestaat
3. Check of het `SummonSystem` component heeft
4. Als het niet bestaat:
   - Maak nieuw GameObject `/Managers/SummonSystem`
   - Add Component → `SummonSystem`

**Verificatie:**
SummonSystem auto-creates itself, dus dit zou niet moeten gebeuren. Als het wel gebeurt:
- Check of beide scenes geladen zijn (Init + Cave 01)
- Check Play Mode logs voor SummonSystem initialization

---

#### Probleem: "InventoryManager.Instance is null"

**Diagnose:**
```
[SummonButton] InventoryManager.Instance is null for Normal Soul Stone
```

**Oplossing:**
1. Open Init.unity scene  
2. Verify `/Managers/Inventory` bestaat
3. Check InventoryManager component is attached
4. InventoryManager MOET ALTIJD in Init scene zijn

---

#### Probleem: Buttons Zijn Grayed Out (Disabled)

**Diagnose Scenario 1 - Geen Soul Stones:**
```
[SummonButton] UpdateDisplay for Normal Soul Stone: Stones=0, Coins=100000/1000, CanSummon=False
```
**Betekenis:** Je hebt 0 Normal Soul Stones (maar wel voldoende coins)

**Oplossing:**
1. Check StarterInventory in Init scene:
   ```
   /Managers/Inventory
   └── StarterInventory component
       └── Enable Starter Inventory: ✓
       └── Starter Soul Stones:
           • Element 0: Normal Soul Stone, Amount: 15
           • Element 1: Mythical Soul Stone, Amount: 8
           • Element 2: Legendary Soul Stone, Amount: 3
   ```

2. Als StarterInventory enabled is maar je krijgt geen stones:
   - Check console voor "[StarterInventory] Added Xx Soul Stone" logs
   - Als deze logs er niet zijn:
     → StarterInventory.Start() wordt niet aangeroepen
     → Check of Inventory GameObject active is

**Diagnose Scenario 2 - Niet Genoeg Soul Coins:**
```
[SummonButton] UpdateDisplay for Legendary Soul Stone: Stones=3, Coins=1000/50000, CanSummon=False
```
**Betekenis:** Je hebt 3 Legendary Stones maar slechts 1,000 coins (nodig: 50,000)

**Oplossing:**
1. Check StarterInventory Soul Coins:
   ```
   /Managers/Inventory
   └── StarterInventory component
       └── Starter Soul Coins: 1500000  (default voor testing)
   ```

2. Als je niet genoeg coins krijgt:
   - Check console voor "[StarterInventory] Added X Soul Coins"
   - Verhoog `starterSoulCoins` waarde in StarterInventory component
   - Recommended voor testing: 1,500,000 (genoeg voor 30 Legendary summons)

**Diagnose Scenario 3 - Beide Requirements Niet Voldaan:**
```
[SummonButton] UpdateDisplay for Normal Soul Stone: Stones=0, Coins=0/1000, CanSummon=False
```
**Betekenis:** Geen stones EN geen coins

**Oplossing:**
- StarterInventory is waarschijnlijk niet actief
- Check `enableStarterInventory` checkbox
- Of right-click StarterInventory → "Give Starter Inventory"

---

#### Probleem: "MonsterDatabase not assigned"

**Diagnose:**
```
ERROR: MonsterDatabase not assigned in InventoryManager!
```

**Oplossing:**
```
1. Open Init.unity scene
2. Select /Managers/Inventory
3. InventoryManager component:
   → Monster Database: /Assets/00 Soulcast/Data/MonsterDatabase.asset
```

**Verificatie:**
Check dat MonsterDatabase asset minimaal 1 monster bevat met stars 1-5.

---

#### Probleem: Geen Monsters Met X Stars

**Diagnose:**
```
WARNING: Geen monsters gevonden met 3 sterren
```

**Oplossing:**
1. Open MonsterDatabase asset: `/Assets/00 Soulcast/Data/MonsterDatabase.asset`
2. Check of er monsters zijn met de gewenste star rating
3. Voor testing: Voeg test monsters toe:
   ```
   1-star: Basic monsters
   2-star: Uncommon monsters  
   3-star: Rare monsters
   4-star: Epic monsters
   5-star: Legendary monsters
   ```

4. Elke MonsterData asset moet correct `starLevel` hebben ingesteld

---

#### Probleem: OnClick Event Werkt Niet

**Diagnose:**
```
// Geen logs bij klikken op button
```

**Mogelijke oorzaken:**

1. **EventSystem Missing:**
   ```
   Check Hierarchy voor EventSystem GameObject
   → Als niet aanwezig: GameObject → UI → Event System
   ```

2. **Button Blocked door ander UI Element:**
   ```
   In Hierarchy:
   → Check of SummonResultPanel active is (moet false zijn)
   → Check Canvas Raycaster op InventoryCanvas
   ```

3. **Button Component Incorrect:**
   ```
   Select button in Hierarchy
   → Check Button component exists
   → Interactable moet checked zijn
   → Transition: Color Tint (normaal)
   ```

---

## Snelle Test Procedure

### Complete Test Flow

```
1. Start Unity Editor
2. Open Init.unity scene
3. Verify Hierarchy:
   /Managers
   ├── Inventory (StarterInventory enabled)
   └── SummonSystem

4. Enter Play Mode
5. Console check:
   ✓ [StarterInventory] Added 15x Normal Soul Stone
   ✓ [StarterInventory] Added 8x Mythical Soul Stone
   ✓ [StarterInventory] Added 3x Legendary Soul Stone

6. Press 'I' to open Inventory
7. Click Summon Tab
8. Console check:
   ✓ [SummonButton] OnEnable: Button listener added...
   ✓ [SummonButton] UpdateDisplay for Normal Soul Stone: CanSummon=True

9. Click Normal Soul Stone Button
10. Console check:
    ✓ [SummonButton] Button clicked for Normal Soul Stone
    ✓ [SummonButton] Calling SummonMonster for Normal Soul Stone
    ✓ Summoned Orc (3 stars) using Normal Soul Stone!

11. Result popup should appear showing:
    - Monster icon
    - Monster name
    - Monster stars (★★★)
```

### Als Test Faalt

**Bij Stap 5:** StarterInventory probleem → Check component settings
**Bij Stap 8:** Button setup probleem → Check SummonButton component references
**Bij Stap 10:** onClick probleem → Check EventSystem & Button interactable
**Bij Stap 10 (geen summon log):** SummonSystem probleem → Check MonsterDatabase

---

## Debug Commands

### Via Console (tijdens Play Mode)

```csharp
// Get soul stone count
InventoryManager.Instance.GetSoulStone(soulStoneData);

// Add soul stones manually
InventoryManager.Instance.AddSoulStone(soulStoneData, 10);

// Check if can summon
SummonSystem.Instance.CanSummon(soulStoneData);

// Force summon
SummonSystem.Instance.SummonMonster(soulStoneData);
```

### Context Menu Options

**StarterInventory:**
- Right-click component → "Give Starter Inventory"
- Right-click component → "Auto-Assign Random Test Data"

**SummonTestHelper:**
- Right-click component → "Add All Soul Stones"
- Right-click component → "Test First Summon"

---

## Bekende Issues

### Issue: Button OnClick Fires Twice
**Symptoom:** Monster wordt dubbel gesummoned
**Oorzaak:** Button listener toegevoegd in zowel OnEnable als Inspector
**Fix:** Gebruik alleen OnEnable voor onClick listeners (huidige implementatie)

### Issue: CanSummon Always False
**Symptoom:** Buttons altijd disabled ondanks voldoende stones
**Diagnose:** Check `InventoryManager.Instance.HasSoulStone()` return value
**Fix:** Verify soul stone ID matching (moet exact dezelfde asset zijn)

### Issue: Soul Stones Not Persisting
**Symptoom:** Stones verdwijnen na scene reload
**Oorzaak:** SaveManager niet correct geconfigureerd
**Fix:** Check SaveManager in Init scene, verify autosave enabled

---

## Contact & Support

Als het probleem blijft bestaan na deze stappen:

1. **Gather Diagnostics:**
   - Full console log vanaf Play Mode start
   - Screenshot van InventoryManager Inspector
   - Screenshot van SummonButton Inspector
   - Screenshot van SummonPanel hierarchy

2. **Check Documentation:**
   - `Summon-UI-Generator-Guide.md`
   - `Inventory-Testing-Guide.md`
   - `Summoning-System-Complete.md` (indien aanwezig)

3. **Verify Project Setup:**
   - Unity Version: 6000.3
   - All scripts compiled without errors
   - Both Init.unity and Cave 01.unity scenes loaded
