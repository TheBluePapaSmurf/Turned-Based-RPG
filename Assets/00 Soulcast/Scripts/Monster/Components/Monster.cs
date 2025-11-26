using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using Soulcast.MonsterSystem;

public class Monster : MonoBehaviour
{
    [Header("Monster Configuration")]
    public CombatEntityData combatEntityData;

    [Header("3D Model")]
    public ModelController modelController;

    [Header("Current Stats")]
    public int currentHP;
    public int currentATK;
    public int currentDEF;
    public int currentSPD;
    public int currentEnergy;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float meleeAttackDistance = DEFAULT_MELEE_DISTANCE;
    public Vector3 originalPosition;
    public Quaternion originalRotation;

    [Header("Combat State")]
    public bool isPlayerControlled = true;
    public bool isAlive = true;
    public bool hasTakenTurn = false;

    [Header("Wave Information")]
    public int waveIndex = 0;

    [Header("Action Cooldowns")]
    public Dictionary<MonsterAction, int> actionCooldowns = new Dictionary<MonsterAction, int>();

    [Header("Active Buff/Debuff Effects")]
    public List<ActiveBuffDebuffEffect> activeBuffDebuffEffects = new List<ActiveBuffDebuffEffect>();

    [Header("Performance Settings")]
    public bool useFixedTimeStep = true;
    public float movementTimeStep = 0.02f;

    private const int ENERGY_REGEN_PER_TURN = 25;
    private const float DEFAULT_MELEE_DISTANCE = 1.5f;
    private const float ACTION_WINDUP_TIME = 0.5f;
    private const float MELEE_HIT_DELAY = 0.3f;
    private const float RANGED_PROJECTILE_TIME = 0.8f;
    private const float POST_ACTION_DELAY = 0.2f;
    private const float EXTRA_RANGED_DELAY = 0.5f;
    private const float MOVEMENT_MULTI_TARGET_DISTANCE = 2f;
    private const float ROTATION_SPEED_MULTIPLIER = 3f;
    private const float FINAL_ROTATION_TIME = 0.5f;

    public CombatEntityData EntityData => combatEntityData;

    public MonsterData monsterData
    {
        get => combatEntityData as MonsterData;
        set => combatEntityData = value;
    }

    public void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        InitializeMonster();
    }

    public void InitializeMonster()
    {
        if (combatEntityData != null)
        {
            currentHP = combatEntityData.baseHP;
            currentATK = combatEntityData.baseATK;
            currentDEF = combatEntityData.baseDEF;
            currentSPD = combatEntityData.baseSPD;
            currentEnergy = combatEntityData.baseEnergy;
            isAlive = true;
            hasTakenTurn = false;

            actionCooldowns.Clear();
            var actions = combatEntityData.GetAvailableActions();
            foreach (var action in actions)
            {
                actionCooldowns[action] = 0;
            }

            Debug.Log($"Initialized {combatEntityData.entityName} ({combatEntityData.GetCurrentElement()} element)");
        }
        else
        {
            Debug.LogError($"Monster {gameObject.name} has no CombatEntityData assigned!");
        }

        modelController = GetComponentInChildren<ModelController>();
        if (modelController != null)
        {
            Debug.Log($"Model controller found for {combatEntityData.entityName}");
        }

        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }

    public bool UseAction(MonsterAction action)
    {
        if (action == null)
        {
            Debug.LogError($"{combatEntityData?.entityName ?? gameObject.name}: Cannot use null action!");
            return false;
        }

        if (!isAlive)
        {
            Debug.LogError($"{combatEntityData.entityName} is dead and cannot perform actions!");
            return false;
        }

        if (hasTakenTurn)
        {
            Debug.LogWarning($"{gameObject.name} has already taken their turn!");
            return false;
        }

        if (IsPreventedFromActing())
        {
            Debug.LogWarning($"{gameObject.name} is prevented from acting by an effect!");
            return false;
        }

        if (currentEnergy < action.energyCost)
        {
            Debug.LogWarning($"{gameObject.name} doesn't have enough energy for {action.actionName}! Has {currentEnergy}, needs {action.energyCost}");
            return false;
        }

        if (actionCooldowns.ContainsKey(action) && actionCooldowns[action] > 0)
        {
            Debug.LogWarning($"{gameObject.name}: {action.actionName} is on cooldown for {actionCooldowns[action]} more turns!");
            return false;
        }

        return true;
    }

    public void UseAction(MonsterAction action, Monster target)
    {
        if (action == null)
        {
            Debug.LogError($"{gameObject.name}: Cannot use null action!");
            return;
        }

        if (!UseAction(action))
        {
            Debug.Log($"{combatEntityData.entityName} cannot use {action.actionName}!");
            return;
        }

        if (action.IsMeleeAttack && target != null)
        {
            StartCoroutine(PerformMeleeAttackWithMovement(action, target));
        }
        else
        {
            StartCoroutine(PerformActionInPlace(action, target));
        }
    }

    private IEnumerator PerformMeleeAttackWithMovement(MonsterAction action, Monster target)
    {
        Debug.Log($"{combatEntityData.entityName} starting melee attack movement");

        yield return StartCoroutine(MoveToTarget(target));
        yield return StartCoroutine(ExecuteActionSequence(action, target));
        yield return StartCoroutine(ReturnToOriginalPosition());

        CompleteTurn();
    }

    private IEnumerator PerformActionInPlace(MonsterAction action, Monster target)
    {
        if (action.requiresTarget && (target == null || !target.isAlive))
        {
            Debug.LogWarning($"{combatEntityData.entityName} tried to use {action.actionName} but target is invalid");
            CompleteTurn();
            yield break;
        }

        yield return StartCoroutine(ExecuteActionSequence(action, target));

        if (action.IsRangedAttack)
        {
            yield return new WaitForSeconds(ACTION_WINDUP_TIME);
        }

        CompleteTurn();
    }

    private void NotifyBuffDebuffChanged()
    {
        var healthBar = GetComponentInChildren<FloatingHealthBar>();
        if (healthBar != null)
        {
            healthBar.OnBuffDebuffChanged();
        }
    }

    private void CompleteTurn()
    {
        hasTakenTurn = true;
        Debug.Log($"{combatEntityData.entityName} completed their turn");
    }

    private IEnumerator MoveToTarget(Monster target)
    {
        if (target == null) yield break;

        Vector3 targetPosition = target.transform.position;
        Vector3 direction = (targetPosition - transform.position).normalized;
        Vector3 meleePosition = targetPosition - direction * meleeAttackDistance;

        float moveDistance = Vector3.Distance(transform.position, meleePosition);
        float moveTime = moveDistance / moveSpeed;
        float elapsedTime = 0f;

        Vector3 startPosition = transform.position;

        WaitForSeconds fixedWait = useFixedTimeStep ? new WaitForSeconds(movementTimeStep) : null;

        while (elapsedTime < moveTime)
        {
            float t = elapsedTime / moveTime;
            transform.position = Vector3.Lerp(startPosition, meleePosition, t);

            transform.LookAt(new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z));

            elapsedTime += useFixedTimeStep ? movementTimeStep : Time.deltaTime;

            if (useFixedTimeStep)
                yield return fixedWait;
            else
                yield return null;
        }

        transform.position = meleePosition;
        Debug.Log($"{combatEntityData.entityName} moved to melee range of {target.combatEntityData.entityName}");
    }

    private IEnumerator ReturnToOriginalPosition()
    {
        if (modelController != null)
        {
            modelController.TriggerMovementAnimation(true);
        }

        float returnDistance = Vector3.Distance(transform.position, originalPosition);
        float returnTime = returnDistance / moveSpeed;
        float elapsedTime = 0f;

        Vector3 startPosition = transform.position;

        Vector3 directionToOriginal = (originalPosition - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(directionToOriginal);

        while (elapsedTime < returnTime)
        {
            float t = elapsedTime / returnTime;

            transform.position = Vector3.Lerp(startPosition, originalPosition, t);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, t * 3f);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPosition;

        yield return StartCoroutine(RotateToOriginalFacing());

        if (modelController != null)
        {
            modelController.TriggerMovementAnimation(false);
        }

        Debug.Log($"{combatEntityData.entityName} returned to original position and rotation");
    }

    private IEnumerator RotateToOriginalFacing()
    {
        float rotationTime = FINAL_ROTATION_TIME;
        float elapsedTime = 0f;
        Quaternion startRotation = transform.rotation;

        while (elapsedTime < rotationTime)
        {
            float t = elapsedTime / rotationTime;
            transform.rotation = Quaternion.Lerp(startRotation, originalRotation, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.rotation = originalRotation;
    }

    private IEnumerator ExecuteActionSequence(MonsterAction action, Monster target)
    {
        if (target == null || !target.isAlive)
        {
            Debug.LogWarning($"{combatEntityData.entityName} attack target is invalid");
            yield break;
        }

        if (modelController != null)
        {
            modelController.TriggerAttackAnimation(action, target);
        }

        yield return new WaitForSeconds(EXTRA_RANGED_DELAY);

        currentEnergy -= action.energyCost;

        if (action.cooldownTurns > 0)
        {
            actionCooldowns[action] = action.cooldownTurns;
        }

        if (action.IsRangedAttack && target != null)
        {
            float projectileTime = RANGED_PROJECTILE_TIME;
            yield return new WaitForSeconds(projectileTime);
        }
        else if (action.IsMeleeAttack && target != null)
        {
            yield return new WaitForSeconds(MELEE_HIT_DELAY);
        }

        switch (action.type)
        {
            case ActionType.Attack:
                ExecuteAttackAction(action, target);
                break;
            case ActionType.Buff:
                ExecuteBuffAction(action, target);
                break;
            case ActionType.Debuff:
                ExecuteDebuffAction(action, target);
                break;
            case ActionType.Heal:
                ExecuteHealAction(action, target);
                break;
        }

        ApplyBuffDebuffEffects(action, target);

        if (action.healsUser)
        {
            Heal(action.healAmount);
        }

        yield return new WaitForSeconds(POST_ACTION_DELAY);

        Debug.Log($"{combatEntityData.entityName} used {action.actionName}!");
    }

    private void ExecuteAttackAction(MonsterAction action, Monster target)
    {
        if (target == null) return;

        StartCoroutine(ExecuteMultiHitAttack(action, target));
    }

    private IEnumerator ExecuteMultiHitAttack(MonsterAction action, Monster target)
    {
        int totalHits = action.hitCount;

        for (int hitIndex = 0; hitIndex < totalHits; hitIndex++)
        {
            if (target == null || !target.isAlive)
            {
                Debug.Log($"Target defeated after {hitIndex} hits!");
                yield break;
            }

            int hitDamage = CalculateHitDamage(action, target, hitIndex, totalHits);

            bool isCritical = Random.Range(0f, 1f) < action.criticalChance;
            if (isCritical)
            {
                hitDamage = Mathf.RoundToInt(hitDamage * action.criticalMultiplier);
                Debug.Log($"Critical Hit! (Hit {hitIndex + 1}/{totalHits})");
            }

            target.TakeDamage(hitDamage, isCritical);

            Debug.Log($"{combatEntityData.entityName} hit {target.combatEntityData.entityName} for {hitDamage} damage! (Hit {hitIndex + 1}/{totalHits})");

            if (hitIndex < totalHits - 1)
            {
                yield return new WaitForSeconds(action.timeBetweenHits);
            }
        }

        string advantageText = ElementalSystem.GetElementAdvantageText(
            combatEntityData.GetCurrentElement(),
            target.combatEntityData.GetCurrentElement()
        );
        if (!string.IsNullOrEmpty(advantageText))
        {
            Debug.Log(advantageText);
        }
    }

    public IEnumerator MoveToTargetForTimingAttack(Monster target)
    {
        if (target == null) yield break;

        Vector3 targetPosition = target.transform.position;
        Vector3 direction = (targetPosition - transform.position).normalized;
        Vector3 meleePosition = targetPosition - direction * meleeAttackDistance;

        if (modelController != null)
        {
            modelController.TriggerMovementAnimation(true);
        }

        float moveDistance = Vector3.Distance(transform.position, meleePosition);
        float moveTime = moveDistance / moveSpeed;
        float elapsedTime = 0f;

        Vector3 startPosition = transform.position;

        while (elapsedTime < moveTime)
        {
            float t = elapsedTime / moveTime;
            transform.position = Vector3.Lerp(startPosition, meleePosition, t);

            transform.LookAt(new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z));

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = meleePosition;

        if (modelController != null)
        {
            modelController.TriggerMovementAnimation(false);
        }

        Debug.Log($"{combatEntityData.entityName} moved to melee range after timing challenge");
    }

    public IEnumerator MoveToMultiTargetPositionForTiming(List<Monster> targets)
    {
        if (targets.Count == 0) yield break;

        Vector3 centerPosition = Vector3.zero;
        int validTargets = 0;

        foreach (Monster target in targets)
        {
            if (target != null && target.isAlive)
            {
                centerPosition += target.transform.position;
                validTargets++;
            }
        }

        if (validTargets == 0) yield break;

        centerPosition /= validTargets;
        Vector3 direction = (centerPosition - transform.position).normalized;
        Vector3 attackPosition = centerPosition - direction * MOVEMENT_MULTI_TARGET_DISTANCE;

        if (modelController != null)
        {
            modelController.TriggerMovementAnimation(true);
        }

        float moveDistance = Vector3.Distance(transform.position, attackPosition);
        float moveTime = moveDistance / moveSpeed;
        float elapsedTime = 0f;

        Vector3 startPosition = transform.position;

        while (elapsedTime < moveTime)
        {
            float t = elapsedTime / moveTime;
            transform.position = Vector3.Lerp(startPosition, attackPosition, t);
            transform.LookAt(new Vector3(centerPosition.x, transform.position.y, centerPosition.z));

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = attackPosition;

        if (modelController != null)
        {
            modelController.TriggerMovementAnimation(false);
        }

        Debug.Log($"{combatEntityData.entityName} moved to multi-target position after timing challenge");
    }

    public IEnumerator ReturnToOriginalPositionAfterTiming()
    {
        if (modelController != null)
        {
            modelController.TriggerMovementAnimation(true);
        }

        float moveDistance = Vector3.Distance(transform.position, originalPosition);
        float moveTime = moveDistance / moveSpeed;
        float elapsedTime = 0f;

        Vector3 startPosition = transform.position;

        Vector3 directionToOriginal = (originalPosition - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(directionToOriginal);

        while (elapsedTime < moveTime)
        {
            float t = elapsedTime / moveTime;

            transform.position = Vector3.Lerp(startPosition, originalPosition, t);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, t * ROTATION_SPEED_MULTIPLIER);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPosition;

        yield return StartCoroutine(RotateToOriginalFacing());

        if (modelController != null)
        {
            modelController.TriggerMovementAnimation(false);
        }

        Debug.Log($"{combatEntityData.entityName} returned to original position after timing attack with correct rotation");
    }

    private int CalculateHitDamage(MonsterAction action, Monster target, int hitIndex, int totalHits)
    {
        int baseDamage = action.basePower;
        if (action.usesAttackStat)
        {
            baseDamage += currentATK;
        }

        if (action.divideDamagePerHit && totalHits > 1)
        {
            baseDamage = Mathf.RoundToInt((float)baseDamage / totalHits);
            baseDamage = Mathf.Max(1, baseDamage);
        }

        float elementalMultiplier = ElementalSystem.GetElementalAdvantage(
            combatEntityData.GetCurrentElement(),
            target.combatEntityData.GetCurrentElement()
        );
        int finalDamage = Mathf.RoundToInt(baseDamage * elementalMultiplier);

        if (!action.ignoresDefense)
        {
            finalDamage = Mathf.Max(1, finalDamage - target.currentDEF);
        }

        return finalDamage;
    }

    private void ExecuteHealAction(MonsterAction action, Monster target)
    {
        if (target == null) target = this;

        int healAmount = action.basePower;

        if (action.usesAttackStat)
        {
            healAmount += currentATK;
            Debug.Log($"💚 {combatEntityData.entityName} heals for {healAmount} (base: {action.basePower} + ATK: {currentATK})");
        }
        else
        {
            Debug.Log($"💚 {combatEntityData.entityName} heals for {healAmount} (fixed amount)");
        }

        target.Heal(healAmount);
    }

    private void ExecuteBuffAction(MonsterAction action, Monster target)
    {
        if (target == null) target = this;

        ApplyBuffDebuffEffects(action, target);
    }

    private void ExecuteDebuffAction(MonsterAction action, Monster target)
    {
        if (target == null) return;

        ApplyBuffDebuffEffects(action, target);
    }

    private void ApplyBuffDebuffEffects(MonsterAction action, Monster target)
    {
        foreach (var effect in action.buffDebuffEffects)
        {
            Monster effectTarget = action.applySelfEffects ? this : target;

            if (effectTarget != null)
            {
                effect.ApplyTo(effectTarget);
            }
        }
    }

    public void AddBuffDebuffEffect(BuffDebuffEffect effect)
    {
        if (effect == null)
        {
            Debug.LogWarning($"{combatEntityData?.entityName ?? gameObject.name} tried to add null buff/debuff effect");
            return;
        }

        if (!isAlive)
        {
            Debug.LogWarning($"{combatEntityData.entityName} is dead and cannot receive buff/debuff effects");
            return;
        }

        if (!effect.canStack)
        {
            RemoveBuffDebuffEffect(effect);
        }
        else
        {
            int currentStacks = activeBuffDebuffEffects.Count(e => e.effect == effect);
            if (currentStacks >= effect.maxStacks)
            {
                Debug.Log($"Maximum stacks ({effect.maxStacks}) reached for {effect.effectName}");
                return;
            }
        }

        ActiveBuffDebuffEffect activeEffect = new ActiveBuffDebuffEffect
        {
            effect = effect,
            remainingTurns = effect.isPermanent ? -1 : effect.duration
        };

        activeBuffDebuffEffects.Add(activeEffect);
        ApplyBuffDebuffModifiers(effect);

        NotifyBuffDebuffChanged();
    }

    public void RemoveBuffDebuffEffect(BuffDebuffEffect effect)
    {
        var effectsToRemove = activeBuffDebuffEffects.Where(e => e.effect == effect).ToList();

        foreach (var activeEffect in effectsToRemove)
        {
            activeBuffDebuffEffects.Remove(activeEffect);

            ReverseBuffDebuffModifiers(effect);
        }

        NotifyBuffDebuffChanged();
    }

    private void ApplyBuffDebuffModifiers(BuffDebuffEffect effect)
    {
        foreach (var modifier in effect.statModifiers)
        {
            int actualModifierValue = modifier.CalculateModifierValue(GetBaseStat(modifier.statType));

            switch (modifier.statType)
            {
                case StatType.Attack:
                    currentATK += actualModifierValue;
                    break;
                case StatType.Defense:
                    currentDEF += actualModifierValue;
                    break;
                case StatType.Speed:
                    currentSPD += actualModifierValue;
                    break;
                case StatType.HP:
                    if (actualModifierValue > 0)
                        Heal(actualModifierValue);
                    else
                        TakeDamage(-actualModifierValue);
                    break;
                case StatType.Energy:
                    currentEnergy = Mathf.Max(0, currentEnergy + actualModifierValue);
                    break;
            }

            Debug.Log($"📊 {combatEntityData.entityName} {modifier.GetDisplayText()} applied");
        }
    }

    private void ReverseBuffDebuffModifiers(BuffDebuffEffect effect)
    {
        foreach (var modifier in effect.statModifiers)
        {
            int actualModifierValue = modifier.CalculateModifierValue(GetBaseStat(modifier.statType));

            switch (modifier.statType)
            {
                case StatType.Attack:
                    currentATK -= actualModifierValue;
                    break;
                case StatType.Defense:
                    currentDEF -= actualModifierValue;
                    break;
                case StatType.Speed:
                    currentSPD -= actualModifierValue;
                    break;
            }
        }
    }

    private int GetBaseStat(StatType statType)
    {
        return statType switch
        {
            StatType.Attack => combatEntityData.baseATK,
            StatType.Defense => combatEntityData.baseDEF,
            StatType.Speed => combatEntityData.baseSPD,
            StatType.HP => combatEntityData.baseHP,
            StatType.Energy => combatEntityData.baseEnergy,
            _ => 0
        };
    }

    public bool HasEffect(BuffDebuffEffect effect)
    {
        return activeBuffDebuffEffects.Any(e => e.effect == effect);
    }

    public bool IsPreventedFromActing()
    {
        return activeBuffDebuffEffects.Any(e => e.effect.preventsAction);
    }

    public void TakeDamage(int damage, bool isCritical = false)
    {
        currentHP = Mathf.Max(0, currentHP - damage);

        if (combatEntityData != null)
        {
            Debug.Log($"{combatEntityData.entityName} takes {damage} damage! HP: {currentHP}/{combatEntityData.baseHP}");
        }

        var effectsToClear = activeBuffDebuffEffects.Where(e => e.effect.clearsOnDamage).ToList();
        foreach (var effect in effectsToClear)
        {
            RemoveBuffDebuffEffect(effect.effect);
        }

        if (modelController != null)
        {
            modelController.TriggerHitAnimation();
            modelController.OnMonsterHealthChanged();

            modelController.ShowParticleDamageNumber(damage, isCritical);
        }

        if (currentHP <= 0)
        {
            Die();
        }

        if (!isAlive)
        {
            Debug.LogWarning($"{combatEntityData?.entityName ?? gameObject.name} is already dead");
            return;
        }
    }

    public void Heal(int healAmount)
    {
        if (!isAlive)
        {
            Debug.LogWarning($"{combatEntityData?.entityName ?? gameObject.name} is dead and cannot be healed");
            return;
        }

        if (combatEntityData == null)
        {
            Debug.LogError($"{gameObject.name} has no CombatEntityData assigned, cannot heal");
            return;
        }

        currentHP = Mathf.Min(combatEntityData.baseHP, currentHP + healAmount);

        Debug.Log($"{combatEntityData.entityName} heals for {healAmount}! HP: {currentHP}/{combatEntityData.baseHP}");

        if (modelController != null)
        {
            modelController.ShowHealNumber(healAmount);
            modelController.OnMonsterHealthChanged();
        }
    }

    private void Die()
    {
        isAlive = false;

        activeBuffDebuffEffects.Clear();

        if (modelController != null)
        {
            modelController.TriggerDeathAnimation();
        }

        if (combatEntityData != null)
        {
            Debug.Log($"{combatEntityData.entityName} has been defeated!");
        }
    }

    public void StartNewTurn()
    {
        hasTakenTurn = false;

        if (combatEntityData != null)
        {
            currentEnergy = Mathf.Min(combatEntityData.baseEnergy, currentEnergy + ENERGY_REGEN_PER_TURN);
        }

        var actions = actionCooldowns.Keys.ToList();
        foreach (var action in actions)
        {
            if (actionCooldowns[action] > 0)
            {
                actionCooldowns[action]--;
            }
        }

        ProcessBuffDebuffEffects();
    }

    private void ProcessBuffDebuffEffects()
    {
        var effectsToRemove = new List<ActiveBuffDebuffEffect>();

        foreach (var activeEffect in activeBuffDebuffEffects)
        {
            var effect = activeEffect.effect;

            if (effect.damagePerTurnPercent > 0)
            {
                int percentageDamage = Mathf.RoundToInt(combatEntityData.baseHP * (effect.damagePerTurnPercent / 100f));
                TakeDamage(percentageDamage);
                Debug.Log($"{combatEntityData.entityName} takes {percentageDamage} damage ({effect.damagePerTurnPercent:F1}% of max HP) from {effect.effectName}");
            }
            else if (effect.damagePerTurnFlat > 0)
            {
                TakeDamage(effect.damagePerTurnFlat);
                Debug.Log($"{combatEntityData.entityName} takes {effect.damagePerTurnFlat} flat damage from {effect.effectName}");
            }

            if (effect.healPerTurnPercent > 0)
            {
                int percentageHealing = Mathf.RoundToInt(combatEntityData.baseHP * (effect.healPerTurnPercent / 100f));
                Heal(percentageHealing);
                Debug.Log($"{combatEntityData.entityName} heals {percentageHealing} HP ({effect.healPerTurnPercent:F1}% of max HP) from {effect.effectName}");
            }
            else if (effect.healPerTurnFlat > 0)
            {
                Heal(effect.healPerTurnFlat);
                Debug.Log($"{combatEntityData.entityName} heals {effect.healPerTurnFlat} flat HP from {effect.effectName}");
            }

            if (activeEffect.remainingTurns > 0)
            {
                activeEffect.remainingTurns--;
                if (activeEffect.remainingTurns <= 0)
                {
                    effectsToRemove.Add(activeEffect);
                }
            }
        }

        foreach (var effect in effectsToRemove)
        {
            RemoveBuffDebuffEffect(effect.effect);
        }
    }

    public List<MonsterAction> GetUsableActions()
    {
        var actions = combatEntityData.GetAvailableActions();
        return actions.Where(action => UseAction(action)).ToList();
    }

    public void SetActiveVisual(bool isActive)
    {
        if (modelController != null)
        {
            modelController.SetActiveIndicator(isActive);
        }
    }
}

[System.Serializable]
public class ActiveBuffDebuffEffect
{
    public BuffDebuffEffect effect;
    public int remainingTurns;
}
