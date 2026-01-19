# QTE System - Implementation Overview

## Architectuur Overzicht

```
┌─────────────────────────────────────────────────────────────┐
│                      Combat Flow                             │
├─────────────────────────────────────────────────────────────┤
│  Player selects skill                                        │
│         ↓                                                    │
│  CombatManager.ExecuteAction()                              │
│         ↓                                                    │
│  Animation plays                                             │
│         ↓                                                    │
│  SkillExecutorWithQTE.ExecuteSkillWithQTE()                 │
│         ↓                                                    │
│  ┌─────────────────────────────────────────┐               │
│  │ Is RequiresQTE = true?                  │               │
│  └─────────────────────────────────────────┘               │
│         ↓ YES                    ↓ NO                        │
│  QTEManager.StartQTE()     Skip QTE (1.0x multipliers)      │
│         ↓                                                    │
│  Instantiate QTE Prefab                                      │
│         ↓                                                    │
│  Player performs QTE                                         │
│         ↓                                                    │
│  Calculate Performance Score                                 │
│         ↓                                                    │
│  QTEConfigData.CalculateOutcome()                           │
│         ↓                                                    │
│  Return QTEOutcome with multipliers                          │
│         ↓                          ↓                         │
│  ────────────────────────────────────                       │
│         ↓                                                    │
│  Apply skill effects with QTE multipliers                    │
│         ↓                                                    │
│  Damage/Heal * multiplier                                    │
│  Buff/Debuff chance * multiplier                             │
│  Energy refund (if timeout)                                  │
│         ↓                                                    │
│  Display results & update combat state                       │
└─────────────────────────────────────────────────────────────┘
```

## Class Diagram

```
┌──────────────────┐
│  QTEManager      │ (Singleton)
├──────────────────┤
│ - config         │────────┐
│ - currentQTE     │        │
│ - qteContainer   │        │
├──────────────────┤        │
│ + StartQTE()     │        │
│ + CancelQTE()    │        │
│ + IsQTEActive    │        │
└──────────────────┘        │
                            │
                            ▼
              ┌───────────────────────┐
              │  QTEConfigData        │ (ScriptableObject)
              ├───────────────────────┤
              │ - qteMappings         │
              │ - multipliers         │
              │ - thresholds          │
              ├───────────────────────┤
              │ + GetQTEPrefab()      │
              │ + CalculateOutcome()  │
              └───────────────────────┘
                     │
                     │ contains
                     ▼
         ┌──────────────────────┐
         │  QTEMapping          │
         ├──────────────────────┤
         │ + qteType            │
         │ + qtePrefab          │───┐
         └──────────────────────┘   │
                                    │
                                    │ references
                                    ▼
              ┌──────────────────────────┐
              │  <<interface>>           │
              │  IQTEPrefab              │
              ├──────────────────────────┤
              │ + OnQTECompleted (event) │
              │ + StartQTE()             │
              │ + OnSuccess()            │
              │ + OnFail()               │
              │ + OnTimeout()            │
              └──────────────────────────┘
                         △
                         │ implements
         ┌───────────────┼───────────────┐
         │               │               │
┌────────────────┐ ┌─────────────────┐  │
│ BaseQTEController│ (Abstract)       │  │
├────────────────┤ ├─────────────────┤  │
│ # difficulty   │ │ # timeLimit     │  │
│ # isActive     │ │ # startTime     │  │
├────────────────┤ ├─────────────────┤  │
│ + StartQTE()   │ │ + OnSuccess()   │  │
│ # OnQTEStart() │ │ # OnQTEEnd()    │  │
└────────────────┘ └─────────────────┘  │
         △                               │
         │ extends                       │
    ┌────┴────┬─────────┬──────────┐   │
    │         │         │          │    │
┌───────┐ ┌──────┐ ┌────────┐ ┌────────┐
│Tapping│ │Swiping│ │Drawing│ │Shouting│
└───────┘ └──────┘ └────────┘ └────────┘

```

## Data Flow Diagram

```
┌──────────────┐
│  SkillData   │ (ScriptableObject)
├──────────────┤
│ RequiresQTE  │──┐
│ QteType      │  │
│ QteDifficulty│  │
│ QteTimeLimit │  │
└──────────────┘  │
                  │ configures
                  ▼
┌─────────────────────────────────────┐
│  SkillExecutorWithQTE               │
├─────────────────────────────────────┤
│  ExecuteSkillWithQTE()              │
│    ├─ Check RequiresQTE             │
│    ├─ Start QTE if needed           │
│    ├─ Wait for QTE completion ────┐ │
│    ├─ Get QTEOutcome              │ │
│    └─ Execute with multipliers    │ │
└───────────────────────────────────┘ │
                  │                    │
                  ▼                    │
         ┌────────────────┐           │
         │  QTEOutcome    │◄──────────┘
         ├────────────────┤
         │ Result         │
         │ DamageMultiplier
         │ HealMultiplier │
         │ BuffChanceMultiplier
         │ DebuffChanceMultiplier
         │ EnergyRefund   │
         │ PerformanceScore
         └────────────────┘
                  │
                  │ modifies
                  ▼
         ┌────────────────┐
         │ Final Effect   │
         ├────────────────┤
         │ Damage × mult  │
         │ Heal × mult    │
         │ Buff% × mult   │
         │ Debuff% × mult │
         │ + Energy refund│
         └────────────────┘
```

## State Machine

```
QTE Lifecycle States:

┌──────────┐
│  IDLE    │
└──────────┘
     │
     │ StartQTE()
     ▼
┌──────────┐
│  ACTIVE  │──────┐
└──────────┘      │
     │            │
     │ Input      │ Timeout
     ▼            │
┌──────────┐      │
│EVALUATING│      │
└──────────┘      │
     │            │
     ├────┬───┬───┼───┐
     │    │   │   │   │
     ▼    ▼   ▼   ▼   ▼
┌───────┐ ┌──┐ ┌──┐ ┌───────┐
│PERFECT│ │GOOD│ │OK│ │TIMEOUT│
└───────┘ └──┘ └──┘ └───────┘
     │     │   │       │
     │     │   │       │
     └─────┴───┴───────┘
           │
           ▼
     ┌──────────┐
     │COMPLETED │
     └──────────┘
           │
           ▼
     ┌──────────┐
     │ CLEANUP  │
     └──────────┘
           │
           ▼
     ┌──────────┐
     │  IDLE    │
     └──────────┘
```

## Sequence Diagram

```
Player    CombatMgr   SkillExec   QTEMgr    QTEController    Config
  │           │           │          │            │             │
  │ Select    │           │          │            │             │
  │  Skill    │           │          │            │             │
  ├──────────►│           │          │            │             │
  │           │           │          │            │             │
  │           │ Exec      │          │            │             │
  │           │ Action    │          │            │             │
  │           ├──────────►│          │            │             │
  │           │           │          │            │             │
  │           │           │ Start    │            │             │
  │           │           │  QTE     │            │             │
  │           │           ├─────────►│            │             │
  │           │           │          │            │             │
  │           │           │          │ Get Prefab │             │
  │           │           │          ├───────────────────────►  │
  │           │           │          │            │             │
  │           │           │          │◄──────────────────────┤  │
  │           │           │          │  Prefab    │             │
  │           │           │          │            │             │
  │           │           │          │ Instantiate│             │
  │           │           │          ├───────────►│             │
  │           │           │          │            │             │
  │           │           │          │  StartQTE()│             │
  │           │           │          ├───────────►│             │
  │           │           │          │            │             │
  │◄──────────────────────────────────────────────┤             │
  │                  Display QTE UI                             │
  │                                                              │
  │  Input   │           │          │            │             │
  ├─────────────────────────────────────────────►│             │
  │          │           │          │            │             │
  │          │           │          │            │ Calculate   │
  │          │           │          │            │ Performance │
  │          │           │          │            │             │
  │          │           │          │◄───────────┤             │
  │          │           │          │  Outcome   │             │
  │          │           │          │            │             │
  │          │           │          │ Calculate  │             │
  │          │           │          │ Multipliers│             │
  │          │           │          ├───────────────────────►  │
  │          │           │          │            │             │
  │          │           │          │◄──────────────────────┤  │
  │          │           │          │  Final     │             │
  │          │           │          │  Outcome   │             │
  │          │           │◄─────────┤            │             │
  │          │           │  Outcome │            │             │
  │          │           │          │            │             │
  │          │           │ Apply    │            │             │
  │          │           │ Effects  │            │             │
  │          │           │ × Mult   │            │             │
  │          │           │          │            │             │
  │          │◄──────────┤          │            │             │
  │          │  Result   │          │            │             │
  │◄─────────┤           │          │            │             │
  │ Show     │           │          │            │             │
  │ Results  │           │          │            │             │
```

## File Dependencies

```
CombatManager.cs
    ↓ uses
SkillExecutorWithQTE.cs
    ↓ uses
QTEManager.cs
    ↓ uses
QTEConfigData.cs (ScriptableObject)
    ↓ references
BaseQTEController.cs
    ↑ extends
    │
    ├── TappingQTEController.cs
    ├── SwipingQTEController.cs
    ├── DrawingQTEController.cs
    └── ShoutingQTEController.cs

All use:
    ├── IQTEPrefab.cs
    ├── QTEType.cs
    └── QTEOutcome.cs
```

## Integration Points

### 1. Skill Configuration (SkillData)
```csharp
[Header("QTE Configuration")]
[SerializeField] private bool requiresQTE = false;
[SerializeField] private string qteType = "None";
[Range(1, 5)] [SerializeField] private int qteDifficulty = 1;
[SerializeField] private float qteTimeLimit = 2f;
```

### 2. Combat Execution (CombatManager)
```csharp
// Old:
var result = SkillExecutor.ExecuteSkill(caster, skill, targets);

// New:
SkillExecutionResult result = null;
yield return StartCoroutine(SkillExecutorWithQTE.ExecuteSkillWithQTE(
    caster, skill, targets, 
    (executionResult) => { result = executionResult; }
));
```

### 3. Effect Calculation (SkillExecutorWithQTE)
```csharp
// Damage met QTE multiplier
baseDamage *= qteOutcome.DamageMultiplier;

// Healing met QTE multiplier
baseHealing *= qteOutcome.HealMultiplier;

// Buff chance met multiplier
modifiedChance = baseChance * qteOutcome.BuffChanceMultiplier;

// Debuff chance met multiplier (in accuracy check)
modifiedBaseChance = effect.baseChance * qteOutcome.DebuffChanceMultiplier;

// Energy refund bij timeout
if (qteOutcome.EnergyRefund > 0)
{
    caster.AddEnergy(qteOutcome.EnergyRefund);
}
```

## Performance Calculations

### Tapping QTE
```csharp
float timeUsed = GetElapsedTime();
float timeScore = 1f - (timeUsed / timeLimit);
performanceScore = Mathf.Clamp01(timeScore);
```

### Swiping QTE
```csharp
float timeUsed = GetElapsedTime();
float timeScore = 1f - (timeUsed / timeLimit);
performanceScore = Mathf.Clamp01(timeScore);
```

### Drawing QTE
```csharp
float accuracy = CalculateShapeAccuracy();
performanceScore = accuracy; // 0.0 - 1.0
```

### Shouting QTE
```csharp
float timeScore = 1f - (timeUsed / timeLimit);
float volumeScore = Mathf.Clamp01(currentVolume / volumeThreshold);
performanceScore = (timeScore + volumeScore) * 0.5f;
```

## Multiplier Lookup Table

| Score Range | Performance | Damage | Heal | Buff/Debuff |
|-------------|-------------|--------|------|-------------|
| ≥95%        | Perfect     | 2.0x   | 1.5x | 1.5x        |
| 75-94%      | Good        | 1.5x   | 1.3x | 1.3x        |
| 50-74%      | OK          | 1.2x   | 1.1x | 1.1x        |
| <50%        | Weak        | 1.0x   | 1.0x | 1.0x        |
| Fail        | Failed      | 0.5x   | 0.5x | 0.5x        |
| Timeout     | Timeout     | 0.7x   | 0.7x | 0.7x        |

## Error Handling

### QTE Manager Missing
```csharp
if (QTEManager.Instance == null)
{
    // Fallback: Execute without QTE
    qteOutcome = new QTEOutcome(QTEResult.Success, 1f, 1f, 1f, 1f, 0, 1f);
}
```

### Prefab Not Found
```csharp
GameObject prefab = config.GetQTEPrefab(qteType);
if (prefab == null)
{
    Debug.LogWarning($"No prefab for {qteType}");
    // Execute skill normally
    onComplete?.Invoke(new QTEOutcome(...));
    return;
}
```

### Invalid QTE Controller
```csharp
IQTEPrefab controller = instance.GetComponent<IQTEPrefab>();
if (controller == null)
{
    Debug.LogError("Prefab missing IQTEPrefab!");
    Destroy(instance);
    // Execute skill normally
    onComplete?.Invoke(new QTEOutcome(...));
    return;
}
```

## Memory Management

### QTE Lifecycle
1. **Instantiate:** QTE prefab when needed
2. **Execute:** QTE interaction
3. **Complete:** Trigger callback
4. **Cleanup:** Destroy GameObject immediately
5. **Null:** Clear all references

### Coroutine Cleanup
```csharp
if (timeoutCoroutine != null)
{
    StopCoroutine(timeoutCoroutine);
    timeoutCoroutine = null;
}
```

### Input Action Disposal
```csharp
private void OnDestroy()
{
    if (inputAction != null)
    {
        inputAction.Disable();
        inputAction.Dispose();
    }
}
```

## Extension Examples

### Custom Multiplier Calculation
```csharp
// In QTEConfigData
public QTEOutcome CalculateCustomOutcome(
    QTEResult result, 
    float performanceScore,
    SkillData skill)
{
    float damageBonus = skill.SkillType == SkillType.Special 
        ? 2.5f  // Extra bonus voor specials
        : perfectDamageMultiplier;
    
    return new QTEOutcome(...);
}
```

### Combo System
```csharp
// In BaseQTEController
protected int consecutiveSuccesses = 0;

public virtual void OnSuccess(float performanceScore)
{
    consecutiveSuccesses++;
    float comboBonus = 1f + (consecutiveSuccesses * 0.1f);
    performanceScore *= comboBonus;
    
    OnQTECompleted?.Invoke(QTEOutcome.Success(performanceScore));
}
```

### Dynamic Difficulty
```csharp
// In QTEManager
private void AdjustDifficulty(QTEResult lastResult)
{
    if (lastResult == QTEResult.Success)
        currentDifficulty = Mathf.Min(5, currentDifficulty + 1);
    else if (lastResult == QTEResult.Fail)
        currentDifficulty = Mathf.Max(1, currentDifficulty - 1);
}
```

## Testing Scenarios

### Unit Tests (Conceptual)
1. **QTE Outcome Calculation**
   - Perfect threshold → 2.0x damage
   - Good threshold → 1.5x damage
   - Fail → 0.5x damage

2. **Energy Refund**
   - Timeout + 50% refund = correct energy return
   - Success = no refund

3. **Multiplier Application**
   - Damage × multiplier = correct final damage
   - Buff chance × multiplier = correct probability

### Integration Tests
1. **Full Combat Flow**
   - Start combat
   - Use QTE skill
   - Complete QTE
   - Verify damage applied correctly

2. **Error Scenarios**
   - Missing QTE Manager → Skill executes normally
   - Missing prefab → Fallback to normal execution
   - Timeout → Energy refunded

### Manual Testing Checklist
- [ ] All 4 QTE types display correctly
- [ ] Input works for each type
- [ ] Success shows correct multipliers
- [ ] Fail reduces damage appropriately
- [ ] Timeout refunds energy
- [ ] UI feedback clear and responsive
- [ ] No memory leaks after multiple QTEs
- [ ] Coroutines cleanup properly

## Performance Considerations

### Optimization Tips
1. **Object Pooling:** Voor QTE prefabs (toekomstige verbetering)
2. **Minimal Update:** Alleen actieve QTE update logic
3. **Immediate Cleanup:** Destroy na completion
4. **Input Caching:** Cache InputAction references

### Profiling Targets
- QTE instantiation: <5ms
- Input processing: <1ms per frame
- Performance calculation: <1ms
- Total QTE overhead: <10ms

---

**Laatste Update:** Implementation voltooid  
**Status:** ✅ Volledig functioneel  
**Volgende Stap:** Testing & balancing
