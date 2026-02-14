# 🎬 Summon Panel - Animation Guide

Alle DOTween animaties uitgelegd!

---

## 🎭 ANIMATION 1: BANNER SWITCH

**Trigger:** Wanneer speler een ander summon type selecteert

**Duration:** 0.5 seconden totaal

### Timeline:
```
0.00s - 0.25s: Fade Out
  ├─ CanvasGroup.alpha: 1.0 → 0.0
  └─ Ease: InOutQuad

0.25s: Content Swap (instant)
  ├─ Banner image changes
  ├─ Title text changes
  ├─ Description changes
  └─ Soul stone icon changes

0.25s - 0.50s: Fade In
  ├─ CanvasGroup.alpha: 0.0 → 1.0
  └─ Ease: InOutQuad
```

### Code Implementation:
```csharp
private void AnimateBannerSwitch(int typeIndex)
{
    centerDisplayGroup.DOKill(); // Stop any running animations
    
    Sequence switchSequence = DOTween.Sequence();
    
    // Fade out
    switchSequence.Append(
        centerDisplayGroup.DOFade(0f, bannerSwitchDuration * 0.5f)
    );
    
    // Swap content (callback between animations)
    switchSequence.AppendCallback(() => {
        UpdateBannerImage(typeIndex);
        UpdateAllText(typeIndex);
    });
    
    // Fade in
    switchSequence.Append(
        centerDisplayGroup.DOFade(1f, bannerSwitchDuration * 0.5f)
    );
    
    // Polish
    switchSequence.SetEase(Ease.InOutQuad);
    switchSequence.SetUpdate(true); // Works during pause
}
```

### Visual Effect:
```
[BEFORE]                [DURING]               [AFTER]
┌─────────────┐        ┌─────────────┐       ┌─────────────┐
│             │        │             │       │             │
│   Common    │  fade  │ (invisible) │ fade  │  Mythical   │
│   Banner    │  out   │   [swap]    │  in   │   Banner    │
│             │        │             │       │             │
└─────────────┘        └─────────────┘       └─────────────┘
  Alpha: 1.0            Alpha: 0.0            Alpha: 1.0
```

---

## 🎭 ANIMATION 2: SUMMON RITUAL

**Trigger:** Wanneer speler op Summon button klikt

**Duration:** 1.5 seconden totaal

### Timeline:
```
0.00s - 0.45s: Power Up
  ├─ Scale: 1.0 → 1.2 (grow larger)
  ├─ Rotate: 0° → 360° (full spin)
  └─ Ease: OutQuad

0.45s: Summon Execute (callback)
  ├─ SummonSystem.SummonMonster() called
  ├─ Soul stones consumed
  └─ Monster instance created

0.45s - 1.50s: Return to Normal
  ├─ Scale: 1.2 → 1.0 (shrink back)
  ├─ Rotation: 360° → 0° (snap to original)
  └─ Ease: OutBack (bounce effect)
```

### Code Implementation:
```csharp
private void PlaySummonAnimation(System.Action onComplete)
{
    var originalScale = centerBannerImage.transform.localScale;
    var originalRotation = centerBannerImage.transform.localRotation;

    Sequence summonSequence = DOTween.Sequence();
    
    // Phase 1: Power up (scale + rotate)
    summonSequence.Append(
        centerBannerImage.transform.DOScale(
            originalScale * 1.2f, 
            summonAnimationDuration * 0.3f
        )
    );
    summonSequence.Join(
        centerBannerImage.transform.DORotate(
            new Vector3(0, 0, 360), 
            summonAnimationDuration * 0.6f, 
            RotateMode.FastBeyond360
        )
    );
    
    // Phase 2: Execute summon
    summonSequence.AppendCallback(() => onComplete?.Invoke());
    
    // Phase 3: Return to normal
    summonSequence.Append(
        centerBannerImage.transform.DOScale(
            originalScale, 
            summonAnimationDuration * 0.3f
        )
    );
    summonSequence.Join(
        centerBannerImage.transform.DORotate(
            Vector3.zero, 
            summonAnimationDuration * 0.1f
        )
    );
    
    summonSequence.SetEase(Ease.OutBack);
    summonSequence.SetUpdate(true);
}
```

### Visual Effect:
```
Phase 1: Power Up          Phase 2: Execute         Phase 3: Return
     ↗↑↖                      ⭐SUMMON⭐                 ↙↓↘
    ↗ ↑ ↖                   Monster Created!            Normal
   ↗  ↑  ↖                                            
  →  🎴  ←                   callback()                  🎴
   ↖  ↓  ↗                                            
    ↖ ↓ ↗                                             
     ↖↓↗                                              

Scale: 1.0→1.2            Execute Code              Scale: 1.2→1.0
Rotate: 0°→360°                                     Rotate: 0°
```

---

## 🎭 ANIMATION 3: RESULT POPUP

**Trigger:** Na succesvolle summon

**Duration:** 0.5 seconden

### Timeline:
```
0.00s: Initial State
  ├─ Panel Active: true
  ├─ Alpha: 0.0 (invisible)
  └─ Scale: 0.0 (tiny)

0.00s - 0.50s: Appear
  ├─ Alpha: 0.0 → 1.0 (fade in)
  ├─ Scale: 0.0 → 1.0 (grow from center)
  └─ Ease: OutBack (overshoot then settle)
```

### Code Implementation:
```csharp
private void ShowResultPanel(MonsterInstance monster)
{
    summonResultPanel.SetActive(true);
    resultPanelGroup.alpha = 0f;
    resultPanelGroup.transform.localScale = Vector3.zero;

    // Update content
    UpdateResultContent(monster);

    // Animate in
    Sequence resultSequence = DOTween.Sequence();
    
    resultSequence.Append(
        resultPanelGroup.DOFade(1f, resultFadeInDuration)
    );
    resultSequence.Join(
        resultPanelGroup.transform.DOScale(
            Vector3.one, 
            resultFadeInDuration
        )
    );
    
    resultSequence.SetEase(Ease.OutBack);
    resultSequence.SetUpdate(true);
}
```

### Visual Effect:
```
Frame 0:                  Frame 15:                Frame 30:
  [invisible]            ┌─────────┐              ┌──────────┐
                         │  tiny   │              │          │
                         │  fade   │    →→→      │ Monster! │
                         │   in    │              │   ★★★    │
                         └─────────┘              └──────────┘
Scale: 0.0               Scale: 0.5               Scale: 1.0
Alpha: 0.0               Alpha: 0.5               Alpha: 1.0
```

---

## 🎭 ANIMATION 4: BUTTON HIGHLIGHT

**Trigger:** Type button wordt geselecteerd

**Duration:** 0.2 seconden

### Code Implementation:
```csharp
private void UpdateButtonVisuals(int selectedIndex)
{
    for (int i = 0; i < summonTypes.Length; i++)
    {
        var buttonImage = summonTypes[i].typeButton.GetComponent<Image>();
        
        buttonImage.DOKill(); // Stop current animation
        
        Color targetColor = (i == selectedIndex) 
            ? selectedButtonColor  // Gold
            : normalButtonColor;   // Grey
        
        buttonImage.DOColor(targetColor, 0.2f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true);
    }
}
```

---

## 🎯 ANIMATION PARAMETERS

### Recommended Settings:
```csharp
[Header("Animation Settings")]
[SerializeField] private float bannerSwitchDuration = 0.5f;      // Type switch
[SerializeField] private float summonAnimationDuration = 1.5f;   // Summon ritual
[SerializeField] private float resultFadeInDuration = 0.5f;      // Result popup
```

### Ease Curves Guide:
```
InOutQuad:   Smooth start and end (banner switch)
OutQuad:     Fast start, slow end (general fades)
OutBack:     Overshoot then settle (popup, bounce)
Linear:      Constant speed (rotations)
```

---

## 🔧 CUSTOMIZATION OPTIONS

### Make Animations Faster/Slower:
```csharp
// Quick snappy feel:
bannerSwitchDuration = 0.3f;
summonAnimationDuration = 1.0f;
resultFadeInDuration = 0.3f;

// Slow dramatic feel:
bannerSwitchDuration = 0.8f;
summonAnimationDuration = 2.5f;
resultFadeInDuration = 0.8f;
```

### Add More Juice:
```csharp
// Shake on summon:
centerBannerImage.transform.DOShakePosition(0.5f, strength: 10f);

// Punch scale on result:
resultPanelGroup.transform.DOPunchScale(Vector3.one * 0.2f, 0.5f);

// Flash color on summon:
centerBannerImage.DOColor(Color.white, 0.1f).SetLoops(2, LoopType.Yoyo);
```

---

## ⚙️ DOTWEEN BEST PRACTICES

### Always Kill Previous Animations:
```csharp
// Before starting new animation:
centerDisplayGroup.DOKill();

// Or kill specific tweens:
DOTween.Kill(centerBannerImage.transform);
```

### Use SetUpdate(true) for UI:
```csharp
// Works during Time.timeScale = 0:
centerDisplayGroup.DOFade(1f, 0.5f)
    .SetUpdate(true);
```

### Chain with Sequences:
```csharp
Sequence seq = DOTween.Sequence();
seq.Append(anim1);      // Play first
seq.Join(anim2);        // Play at same time as anim1
seq.Append(anim3);      // Play after anim1 finishes
seq.AppendCallback(() => DoSomething());
```

### Cleanup on Destroy:
```csharp
private void OnDestroy()
{
    // Kill all tweens on this GameObject:
    DOTween.Kill(gameObject);
    
    // Or kill specific targets:
    centerDisplayGroup.DOKill();
}
```

---

## 🎨 ANIMATION TIMELINE OVERVIEW

```
┌──────────────────────────────────────────────────────┐
│ COMPLETE SUMMON FLOW                                 │
├──────────────────────────────────────────────────────┤
│                                                      │
│ 1. Select Type (0.5s)                               │
│    └─ Banner fade out → swap → fade in             │
│                                                      │
│ 2. Click Summon (1.5s)                              │
│    ├─ Power up: scale + rotate (0.45s)             │
│    ├─ Execute summon                                │
│    └─ Return to normal (1.05s)                      │
│                                                      │
│ 3. Show Result (0.5s)                               │
│    └─ Popup scale + fade in                         │
│                                                      │
│ Total Time: ~2.5 seconds                            │
│                                                      │
└──────────────────────────────────────────────────────┘
```

---

## 📊 PERFORMANCE NOTES

- ✅ DOTween is highly optimized
- ✅ All animations use `SetUpdate(true)` for pause compatibility
- ✅ Animations are killed before starting new ones
- ✅ No Update() loops needed!

---

**Alle animaties zijn geïmplementeerd en ready to use! 🎬✨**
