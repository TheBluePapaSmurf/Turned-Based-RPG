# Inventory UI Generator - Quick Start

## 🚀 Genereer Inventory UI in 3 Stappen

### Stap 1: Genereer Item Prefabs

1. Open **Soul Casters → UI → Generate Inventory Item Prefabs**
2. Klik **Generate All Item Prefabs**
3. ✓ Prefabs worden aangemaakt in `/Assets/00 Soulcast/Prefabs/UI/Inventory/`

### Stap 2: Genereer UI in Scene

1. Open je scene (bijv. `Cave 01`)
2. Open **Soul Casters → UI → Generate Inventory UI**
3. Klik **Generate Inventory UI**
4. ✓ Complete UI wordt automatisch aangemaakt!

### Stap 3: Assign Item Prefabs

1. Selecteer het **InventoryUI** GameObject in de hierarchy
2. In de Inspector, assign de prefabs:
   - **Monster Item Prefab**: `MonsterItem.prefab`
   - **Skill Item Prefab**: `SkillItem.prefab`
   - **Rune Item Prefab**: `RuneItem.prefab`  
   - **Material Item Prefab**: `MaterialItem.prefab`
3. ✓ Klaar!

## 🎮 Gebruik

### Inventory Openen/Sluiten
- **Druk op "I"** om de inventory te openen
- **Druk nogmaals op "I"** om te sluiten
- De tijd stopt automatisch wanneer inventory open is

### In Play Mode
1. Start Play Mode
2. Druk **I** om inventory te openen
3. De UI wordt getoond met 4 tabs
4. Gebruik **Debug Window** om items toe te voegen:
   - Open **Soul Casters → Inventory → Debug Window**
   - Voeg currency, monsters, skills, runes, materials toe
   - Zie de UI automatisch updaten!

### Tab Switching

- Klik **Monsters** tab → Toont monster collectie
- Klik **Skills** tab → Toont verzamelde skills
- Klik **Runes** tab → Toont rune inventory
- Klik **Materials** tab → Toont materialen

### Monster Details

- Klik op een monster in de lijst
- Monster details verschijnen in het rechter panel
- Toont: Icon, Naam, Level, Stars

## ⌨️ Input System

### Inventory Open/Close

De inventory gebruikt het **New Input System** met de "I" toets:
- `InventoryInputHandler` component is automatisch toegevoegd aan de Canvas
- Leest van `PlayerInputActions` → `Player` → `Open Inventory` actie
- Time.timeScale wordt 0 wanneer inventory open is (pauzeert game)
- Time.timeScale wordt 1 wanneer inventory sluit

### Custom Key Binding

Om de key binding te wijzigen:
1. Open `PlayerInputActions.inputactions`
2. Selecteer **Player → Open Inventory**
3. Wijzig de binding van **Keyboard/I** naar een andere toets
4. Save asset

## ⚙️ Customization

### Kleuren Aanpassen

Open `InventoryUIGenerator.cs` en pas de static kleuren aan:

```csharp
private static Color backgroundColor = new Color(0.2f, 0.2f, 0.25f);
private static Color panelColor = new Color(0.15f, 0.15f, 0.2f);
private static Color buttonColor = new Color(0.3f, 0.4f, 0.6f);
```

### Layout Aanpassen

Na generatie kun je in de scene:
- Resize panels
- Verplaats elementen
- Pas font sizes aan
- Voeg extra UI elementen toe

### Item Prefabs Customizen

1. Open een item prefab (bijv. `MonsterItem.prefab`)
2. Pas layout, kleuren, fonts aan
3. Voeg extra elementen toe (element icon, tags, etc.)
4. Save prefab
5. ✓ Alle instances updaten automatisch!

## 🔧 Advanced Features

### Toggle UI On/Off (Via Code)

```csharp
InventoryInputHandler handler = FindFirstObjectByType<InventoryInputHandler>();
handler.OpenInventory();  // Open programmatisch
handler.CloseInventory();  // Sluit programmatisch
handler.ToggleInventory(); // Toggle staat
bool isOpen = handler.IsInventoryOpen;
```

### Disable Time Pause

Als je niet wilt dat de game pauzeert:

Wijzig `InventoryInputHandler.cs`:
```csharp
private void OnInventoryOpened()
{
    // Time.timeScale = 0f; // Commenteer uit
}

private void OnInventoryClosed()
{
    // Time.timeScale = 1f; // Commenteer uit
}
```

### Custom Item Display

Wijzig `InventoryUI.cs` om custom data te tonen:

```csharp
private void CreateMonsterListItem(MonsterInstance monster)
{
    // ... existing code ...
    
    // Voeg element indicator toe
    var elementText = item.transform.Find("ElementText")?.GetComponent<TextMeshProUGUI>();
    if (elementText != null)
        elementText.text = monster.Element.ToString();
}
```

### Filter/Sort Monsters

```csharp
public void FilterByElement(ElementType element)
{
    var filtered = InventoryManager.Instance.GetMonstersByElement(element);
    RefreshMonsterListWithFiltered(filtered);
}

public void SortByLevel()
{
    var sorted = InventoryManager.Instance.GetAllMonsters()
        .OrderByDescending(m => m.CurrentLevel)
        .ToList();
    RefreshMonsterListWithFiltered(sorted);
}
```

## 📝 Tips & Tricks

### Performance

- Item prefabs instantiëren kan CPU-intensief zijn
- Voor grote collecties (100+ items), overweeg object pooling
- Update alleen de zichtbare items bij scroll

### UI Animation

Voeg animaties toe aan tabs en panels:

```csharp
using DG.Tweening; // DOTween package

private void ShowMonstersTab()
{
    monstersPanel.transform.localScale = Vector3.zero;
    monstersPanel.SetActive(true);
    monstersPanel.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
    
    runesPanel.SetActive(false);
    materialsPanel.SetActive(false);
}
```

### Search Functionality

```csharp
public void SearchMonsters(string searchTerm)
{
    var results = InventoryManager.Instance.GetAllMonsters()
        .Where(m => m.MonsterName.ToLower().Contains(searchTerm.ToLower()))
        .ToList();
    RefreshMonsterListWithFiltered(results);
}
```

## 🐛 Troubleshooting

**Problem**: UI elementen niet zichtbaar
- **Solution**: Check Canvas → Render Mode = Screen Space Overlay

**Problem**: Buttons werken niet
- **Solution**: Zorg dat EventSystem in scene bestaat

**Problem**: TextMeshPro errors
- **Solution**: Import TextMeshPro Essentials (Window → TextMeshPro → Import TMP Essential Resources)

**Problem**: Prefabs niet assigned
- **Solution**: Selecteer InventoryUI, drag prefabs naar de slots in Inspector

**Problem**: Scroll view werkt niet
- **Solution**: Check ScrollRect component settings, viewport en content moeten correct gelinkt zijn

## 🎨 Design Patterns

De generator gebruikt deze patterns:
- **Singleton Pattern**: InventoryManager
- **Observer Pattern**: Events voor UI updates
- **Object Pool Pattern**: Voor item prefab hergebruik (custom implementatie nodig)
- **MVC Pattern**: InventoryManager (Model), InventoryUI (View/Controller)

## 📚 See Also

- **Inventory System Docs**: `/Assets/00 Soulcast/Documentation/InventorySystem.md`
- **Inventory Quick Start**: `/Assets/00 Soulcast/Documentation/InventorySystem-QuickStart.md`
- **Combat UI Generator**: Voor vergelijkbare UI generatie patronen
