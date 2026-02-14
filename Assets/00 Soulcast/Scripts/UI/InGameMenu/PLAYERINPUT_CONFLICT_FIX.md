# 🎮 PlayerInput Conflict - Fix Guide

Je hebt 2 PlayerInput components die conflicteren!

---

## 🔴 **HET PROBLEEM**

```
Scene Setup:
├── InGameMenu (PlayerInput - UI action map)
└── Player GameObject (spawned) (PlayerInput - Player action map)

Probleem:
- Beide PlayerInput components vechten om input
- UI buttons werken niet (geen hover, geen clicks)
- Input wordt "geclaimd" door één van de twee
```

---

## ✅ **OPLOSSING 1: GEBRUIK 1 PLAYERINPUT (AANBEVOLEN)**

### **Verwijder PlayerInput van InGameMenu**

De beste oplossing is om **ALLEEN** de Player GameObject PlayerInput te gebruiken, met BEIDE action maps!

#### **Setup:**

**1. Player GameObject PlayerInput:**
```
PlayerInput Component:
  Actions: PlayerInputActions.inputactions
  Default Action Map: "Player"  ← Start met Player
  Notification Behavior: InvokeCSharpEvents
```

**2. InGameMenuManager aangepast:**

Gebruik de **Player's PlayerInput** in plaats van een eigen component:

```csharp
private void SetupInputActions()
{
    // Find Player's PlayerInput (singleton of via tag)
    playerInput = FindObjectOfType<PlayerInput>();
    
    if (playerInput == null)
    {
        Debug.LogError("[InGameMenuManager] No PlayerInput found!");
        return;
    }

    var uiActionMap = playerInput.actions.FindActionMap("UI");
    // Rest blijft hetzelfde...
}
```

**3. Action Map Switching:**

Wanneer menu opent, switch naar UI action map:
```csharp
public void OpenMenu()
{
    menuRootObject.SetActive(true);
    
    // Switch naar UI action map
    if (playerInput != null)
    {
        playerInput.SwitchCurrentActionMap("UI");
        // Player actions automatisch uitgeschakeld!
    }
    
    Time.timeScale = 0f;
    OnMenuOpened?.Invoke();
}

public void CloseMenu()
{
    // Switch terug naar Player action map
    if (playerInput != null)
    {
        playerInput.SwitchCurrentActionMap("Player");
    }
    
    Time.timeScale = 1f;
    OnMenuClosed?.Invoke();
}
```

---

## ✅ **OPLOSSING 2: GEBRUIK APARTE PLAYERINPUT COMPONENTS**

Als je echt 2 PlayerInput components wilt:

### **A. Set Player Priority Higher**

```csharp
// Player GameObject:
PlayerInput:
  Actions: PlayerInputActions
  Default Action Map: "Player"
  Notification Behavior: InvokeCSharpEvents

// InGameMenu:
PlayerInput:
  Actions: PlayerInputActions  
  Default Action Map: "UI"
  Notification Behavior: InvokeCSharpEvents
  Never Auto Switch Control Schemes: true ✓
```

### **B. Enable/Disable PlayerInput When Needed**

```csharp
// InGameMenuManager:
private PlayerInput uiPlayerInput;
private PlayerInput playerPlayerInput;

private void Awake()
{
    uiPlayerInput = GetComponent<PlayerInput>();
    
    // Find player's PlayerInput
    var player = GameObject.FindGameObjectWithTag("Player");
    if (player != null)
    {
        playerPlayerInput = player.GetComponent<PlayerInput>();
    }
    
    // Start met UI input disabled
    if (uiPlayerInput != null)
        uiPlayerInput.enabled = false;
}

public void OpenMenu()
{
    menuRootObject.SetActive(true);
    
    // Enable UI input
    if (uiPlayerInput != null)
        uiPlayerInput.enabled = true;
    
    // Disable Player input
    if (playerPlayerInput != null)
        playerPlayerInput.enabled = false;
    
    Time.timeScale = 0f;
}

public void CloseMenu()
{
    // Disable UI input
    if (uiPlayerInput != null)
        uiPlayerInput.enabled = false;
    
    // Enable Player input
    if (playerPlayerInput != null)
        playerPlayerInput.enabled = true;
    
    Time.timeScale = 1f;
}
```

---

## ✅ **OPLOSSING 3: MANUAL INPUT HANDLING (GEEN PLAYERINPUT OP UI)**

Verwijder PlayerInput compleet van InGameMenu en gebruik **UnityEngine.Input**:

```csharp
// InGameMenuManager zonder PlayerInput:
private void Update()
{
    // Check ESC key manually
    if (Input.GetKeyDown(KeyCode.Escape))
    {
        OnToggleMenu();
    }
    
    // Check shortcuts manually
    if (Input.GetKeyDown(KeyCode.I))
    {
        OpenPanel("inventory");
    }
    
    // etc...
}

private void OnToggleMenu()
{
    if (isMenuOpen)
        CloseMenu();
    else
        OpenMenu();
}
```

---

## 🎯 **AANBEVOLEN SETUP**

### **Gebruik Oplossing 1 met Action Map Switching:**

**Voordelen:**
- ✅ Geen conflicten
- ✅ Clean code (1 PlayerInput)
- ✅ Automatic action map switching
- ✅ Player input automatisch uit tijdens menu

**Implementation:**

```csharp
public class InGameMenuManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction toggleMenuAction;
    
    private void Awake()
    {
        // Find Player's PlayerInput (spawned object)
        StartCoroutine(FindPlayerInputDelayed());
    }
    
    private IEnumerator FindPlayerInputDelayed()
    {
        // Wait for player to spawn
        yield return new WaitForSeconds(0.5f);
        
        playerInput = FindObjectOfType<PlayerInput>();
        
        if (playerInput == null)
        {
            Debug.LogError("[InGameMenuManager] No PlayerInput found!");
            yield break;
        }
        
        SetupInputActions();
    }
    
    private void SetupInputActions()
    {
        var uiActionMap = playerInput.actions.FindActionMap("UI");
        if (uiActionMap == null)
        {
            Debug.LogError("[InGameMenuManager] No UI action map!");
            return;
        }
        
        toggleMenuAction = uiActionMap.FindAction("Menu Toggle");
        if (toggleMenuAction != null)
        {
            toggleMenuAction.performed += OnToggleMenu;
            toggleMenuAction.Enable();  // Enable only toggle action
        }
    }
    
    public void OpenMenu()
    {
        if (isMenuOpen) return;
        
        menuRootObject.SetActive(true);
        isMenuOpen = true;
        
        // Switch to UI action map
        if (playerInput != null)
        {
            playerInput.SwitchCurrentActionMap("UI");
        }
        
        // Fade in animation...
        menuCanvasGroup.DOFade(1f, fadeInDuration)
            .SetUpdate(true)
            .OnComplete(() => {
                menuCanvasGroup.interactable = true;
            });
        
        Time.timeScale = 0f;
        OnMenuOpened?.Invoke();
    }
    
    public void CloseMenu()
    {
        if (!isMenuOpen) return;
        
        isMenuOpen = false;
        menuCanvasGroup.interactable = false;
        
        // Fade out animation...
        menuCanvasGroup.DOFade(0f, fadeOutDuration)
            .SetUpdate(true)
            .OnComplete(() => {
                menuRootObject.SetActive(false);
            });
        
        // Switch back to Player action map
        if (playerInput != null)
        {
            playerInput.SwitchCurrentActionMap("Player");
        }
        
        Time.timeScale = 1f;
        OnMenuClosed?.Invoke();
    }
    
    private void OnDestroy()
    {
        if (toggleMenuAction != null)
        {
            toggleMenuAction.performed -= OnToggleMenu;
        }
    }
}
```

---

## 🔍 **DEBUGGING**

### **Check 1: Hoeveel PlayerInput Components?**
```csharp
void Start()
{
    var allInputs = FindObjectsOfType<PlayerInput>();
    Debug.Log($"Found {allInputs.Length} PlayerInput components:");
    foreach (var input in allInputs)
    {
        Debug.Log($"  - {input.gameObject.name}: {input.currentActionMap?.name}");
    }
}
```

### **Check 2: Welke Action Map is Active?**
```csharp
void Update()
{
    if (Input.GetKeyDown(KeyCode.F1))
    {
        var allInputs = FindObjectsOfType<PlayerInput>();
        foreach (var input in allInputs)
        {
            Debug.Log($"{input.gameObject.name} - Current Action Map: {input.currentActionMap?.name}");
        }
    }
}
```

### **Check 3: EventSystem Check**
```csharp
void Start()
{
    var eventSystem = FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
    if (eventSystem == null)
    {
        Debug.LogError("No EventSystem found!");
    }
    else
    {
        Debug.Log($"EventSystem found: {eventSystem.gameObject.name}");
    }
}
```

---

## ⚠️ **VEELVOORKOMENDE FOUTEN**

### **1. Beide PlayerInput Enabled**
```
❌ Fout:
  - InGameMenu PlayerInput enabled
  - Player PlayerInput enabled
  - Beide vechten om input

✅ Fix:
  - Disable één van de twee
  - Of gebruik action map switching
```

### **2. Wrong Action Map Active**
```
❌ Fout:
  - Menu open maar Player action map active
  - UI inputs werken niet

✅ Fix:
  - Switch naar UI action map bij OpenMenu()
  - Switch terug naar Player bij CloseMenu()
```

### **3. Input Actions Not Enabled**
```
❌ Fout:
  - Action map bestaat
  - Maar actions zijn disabled

✅ Fix:
  - Call action.Enable() expliciet
  - Of gebruik playerInput.ActivateInput()
```

### **4. Player Spawned After Scene Load**
```
❌ Fout:
  - InGameMenuManager zoekt PlayerInput in Awake()
  - Player spawnt later
  - PlayerInput = null

✅ Fix:
  - Use coroutine met delay
  - Of use event: PlayerSpawned
  - Of use singleton pattern
```

---

## 📋 **QUICK FIX CHECKLIST**

- [ ] Check aantal PlayerInput components (moet 1 zijn)
- [ ] Check welke action map active is
- [ ] Check EventSystem bestaat in scene
- [ ] Remove PlayerInput van InGameMenu
- [ ] Gebruik Player's PlayerInput in InGameMenuManager
- [ ] Add action map switching (OpenMenu/CloseMenu)
- [ ] Test ESC toggle
- [ ] Test button clicks
- [ ] Test hover states

---

**De beste fix: Gebruik 1 PlayerInput (op Player) en switch action maps!** 🎮✨
