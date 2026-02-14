# ⏸️ Time.timeScale = 0 - Complete Guide

Hoe de InGameMenu en Summon Panel werken tijdens pauze!

---

## 🎯 **HUIDIGE SETUP**

### **InGameMenuManager - Pauze Behavior:**
```csharp
public void OpenMenu()
{
    Time.timeScale = 0f;  // ← GAME PAUZEREN
    // Menu fade in animatie...
}

public void CloseMenu()
{
    Time.timeScale = 1f;  // ← GAME HERVATTEN
    // Menu fade out animatie...
}
```

---

## ✅ **WAT WERKT TIJDENS PAUZE**

### **1. Unity UI Buttons - JA! ✅**
```
Unity UI buttons werken ALTIJD, ongeacht Time.timeScale!
- Button clicks
- Button hover states
- Button animations (Animator independent)
- onClick events
```

### **2. DOTween met .SetUpdate(true) - JA! ✅**
```csharp
// Alle animaties in SummonUI hebben dit al:
centerDisplayGroup.DOFade(1f, 0.5f)
    .SetUpdate(true);  // ← Werkt tijdens pauze!
```

**Geïmplementeerd in:**
- ✅ Banner switch animatie (regel 192)
- ✅ Button highlight animatie (regel 228)
- ✅ Summon ritual animatie (regel 296)
- ✅ Result popup animatie (regel 341)
- ✅ Result hide animatie (regel 351)

### **3. Input System - JA! ✅**
```csharp
PlayerInput component werkt tijdens pauze
- ESC toggle menu
- Shortcut keys
- Button interactions
```

---

## ❌ **WAT NIET WERKT TIJDENS PAUZE**

### **1. Update() Loops**
```csharp
// Deze stopt tijdens pauze:
void Update()
{
    transform.position += Vector3.forward * Time.deltaTime;
    // Time.deltaTime = 0 wanneer paused!
}
```

### **2. Coroutines met WaitForSeconds**
```csharp
// Deze wacht NIET tijdens pauze:
IEnumerator Example()
{
    yield return new WaitForSeconds(1f); // ← Blokkeert!
}

// Gebruik in plaats daarvan:
yield return new WaitForSecondsRealtime(1f); // ← Werkt!
```

### **3. Animators zonder Update Mode**
```csharp
// Animator moet ingesteld zijn op:
Animator.updateMode = AnimatorUpdateMode.UnscaledTime;
```

### **4. Physics**
```csharp
// Rigidbody beweging stopt:
rigidbody.velocity = Vector3.forward;  // ← Werkt niet!

// FixedUpdate() wordt niet aangeroepen tijdens pauze
```

---

## 🎮 **SUMMON PANEL - VOLLEDIGE ANALYSE**

### **Button Clicks - ✅ WERKT**
```csharp
// In InitializeButtons():
summonTypes[i].typeButton.onClick.AddListener(() => {
    SelectSummonType(index);  // ← Wordt aangeroepen!
});

// Unity buttons negeren Time.timeScale!
```

### **Banner Switch - ✅ WERKT**
```csharp
private void AnimateBannerSwitch(int typeIndex)
{
    Sequence switchSequence = DOTween.Sequence();
    switchSequence.Append(centerDisplayGroup.DOFade(0f, 0.25f))
        .AppendCallback(() => UpdateContent())
        .Append(centerDisplayGroup.DOFade(1f, 0.25f))
        .SetUpdate(true);  // ← Belangrijk!
}
```

### **Text Updates - ✅ WERKT**
```csharp
// Direct text updates (geen Time.deltaTime):
summonTypeText.text = "Mythical Summon";
summonDescriptionText.text = typeData.GetDescription();
// Deze zijn instant!
```

### **Summon Execution - ✅ WERKT**
```csharp
private void PerformSummon(int amount)
{
    PlaySummonAnimation(() => {
        // Callback wordt aangeroepen na animatie
        SummonSystem.Instance.SummonMonster(soulStone);
    });
}

// SummonMonster() is een direct function call
// Geen coroutines, geen Update() dependencies
```

### **Result Popup - ✅ WERKT**
```csharp
private void ShowResultPanel(MonsterInstance monster)
{
    Sequence resultSequence = DOTween.Sequence();
    resultSequence.Append(resultPanelGroup.DOFade(1f, 0.5f))
        .Join(resultPanelGroup.transform.DOScale(Vector3.one, 0.5f))
        .SetUpdate(true);  // ← Werkt tijdens pauze!
}
```

---

## 🧪 **TESTING CHECKLIST**

### **Tijdens Pauze (Menu Open):**
- [ ] ESC opent menu → `Time.timeScale = 0`
- [ ] Click Normal button → Banner switcht
- [ ] Click Mythical button → Banner switcht
- [ ] Click Legendary button → Banner switcht
- [ ] Button highlight werkt (goud kleur)
- [ ] Text updates (type name, description)
- [ ] Summon 1x button clickable
- [ ] Summon 10x button clickable
- [ ] Summon animatie speelt
- [ ] Result popup verschijnt
- [ ] Close result button werkt
- [ ] ESC sluit menu → `Time.timeScale = 1`

### **Tijdens Gameplay (Menu Closed):**
- [ ] Game speelt normaal
- [ ] Enemies bewegen
- [ ] Player kan bewegen
- [ ] Physics werkt
- [ ] Time.timeScale = 1.0

---

## 🔧 **DEBUGGING TIPS**

### **Als Buttons Niet Werken:**

**1. Check Button Component:**
```csharp
// In Unity Inspector:
Button Component:
  ✓ Interactable: true
  ✓ Navigation: None (or Automatic)
  ✓ Transition: Color Tint
  ✓ Target Graphic: Image component
```

**2. Check Raycast Target:**
```csharp
// Image component:
Image:
  ✓ Raycast Target: true  ← BELANGRIJK!
```

**3. Check Canvas Settings:**
```csharp
Canvas:
  ✓ Render Mode: Screen Space - Overlay
  ✓ Graphic Raycaster component aanwezig
```

**4. Check CanvasGroup:**
```csharp
CanvasGroup:
  ✓ Interactable: true  ← Niet false!
  ✓ Blocks Raycasts: true  ← Belangrijk!
```

### **Console Test:**
```csharp
// In OnEnable() of Start():
Debug.Log($"[SummonUI] Time.timeScale: {Time.timeScale}");
Debug.Log($"[SummonUI] Buttons initialized: {summonTypes.Length}");

// In button click handler:
Debug.Log($"[SummonUI] Button clicked! Type: {typeIndex}");
Debug.Log($"[SummonUI] Time.timeScale during click: {Time.timeScale}");
```

---

## 💡 **BEST PRACTICES**

### **DO's:**
✅ Use `.SetUpdate(true)` on all DOTween animations in UI
✅ Use Unity UI buttons (not custom raycasting)
✅ Use direct function calls (not coroutines for instant actions)
✅ Use `WaitForSecondsRealtime` instead of `WaitForSeconds`
✅ Set Animator.updateMode = AnimatorUpdateMode.UnscaledTime

### **DON'Ts:**
❌ Don't rely on Time.deltaTime in Update() for UI
❌ Don't use coroutines with WaitForSeconds for UI
❌ Don't forget `.SetUpdate(true)` on DOTween
❌ Don't use FixedUpdate() for UI logic
❌ Don't use Physics for UI interactions

---

## 📊 **PERFORMANCE IMPACT**

### **Time.timeScale = 0:**
```
✅ Benefits:
  - Instant pauze (geen gradual slowdown)
  - Physics stop (geen CPU usage)
  - Update() loops stop (performance win)

⚠️ Considerations:
  - Audio moet apart gepauzeerd worden
  - Particle systems stoppen (tenzij unscaled time)
  - Animator moet UnscaledTime mode hebben
```

---

## 🎯 **SAMENVATTING**

### **Voor Summon Panel:**

**Alles werkt tijdens pauze! ✅**
1. Button clicks ✅
2. Banner animations ✅
3. Text updates ✅
4. Summon execution ✅
5. Result popup ✅

**Waarom?**
- Unity UI negeerde Time.timeScale voor input
- Alle DOTween animaties hebben `.SetUpdate(true)`
- Geen coroutines met WaitForSeconds
- Geen Update() dependencies
- Geen physics dependencies

---

## 🐛 **TROUBLESHOOTING SCENARIOS**

### **Scenario 1: "Buttons doen niks"**
```
Mogelijke oorzaken:
1. CanvasGroup.interactable = false
2. Button.interactable = false
3. No GraphicRaycaster on Canvas
4. EventSystem missing in scene

Fix:
- Check all CanvasGroup components
- Check button Inspector settings
- Add GraphicRaycaster to Canvas
- Add EventSystem if missing
```

### **Scenario 2: "Animaties spelen niet"**
```
Mogelijke oorzaken:
1. Vergeten .SetUpdate(true)
2. Duration = 0
3. Target object inactive

Fix:
- Add .SetUpdate(true) to all DOTween calls
- Set duration > 0
- Ensure target GameObjects are active
```

### **Scenario 3: "Summon werkt niet"**
```
Mogelijke oorzaken:
1. SummonSystem uses coroutines with WaitForSeconds
2. InventoryManager update loop dependency
3. Monster instantiation uses physics

Fix:
- Use WaitForSecondsRealtime
- Use events instead of Update() checks
- Use direct instantiation (not AddForce)
```

---

**Je Summon Panel zou volledig moeten werken tijdens pauze! Alle code is al correct geïmplementeerd! 🎮✨**
