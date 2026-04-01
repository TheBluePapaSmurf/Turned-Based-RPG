using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.QTE;
using UnityEngine;

using Soulcast.Combat.Systems;

namespace Soulcast.Combat.Core
{
    public class CombatManager : MonoBehaviour
    {
        [Header("Combat Settings")]
        [SerializeField] private float turnDelay = 0.2f;
        [SerializeField] private float actionDelay = 0.5f;

        private CombatState currentState;
        private TurnController turnController;
        private List<CombatantController> playerTeam;
        private List<CombatantController> enemyTeam;
        private List<CombatantController> allCombatants;
        private Coroutine combatCoroutine;
        private bool isAutoPlay = false;

        public CombatState CurrentState => currentState;
        public CombatantController CurrentCombatant => turnController?.CurrentCombatant;
        public IReadOnlyList<CombatantController> PlayerTeam => playerTeam.AsReadOnly();
        public IReadOnlyList<CombatantController> EnemyTeam => enemyTeam.AsReadOnly();
        public IReadOnlyList<CombatantController> AllCombatants => allCombatants.AsReadOnly();
        public bool IsAutoPlay => isAutoPlay;

        private void Awake()
        {
            turnController = new TurnController();
            playerTeam = new List<CombatantController>();
            enemyTeam = new List<CombatantController>();
            allCombatants = new List<CombatantController>();
            currentState = CombatState.Idle;
        }

        private void OnDestroy()
        {
            CombatEvents.ClearAllEvents();
        }

        public void StartCombat(
            List<MonsterInstance> playerMonsters,
            List<MonsterInstance> enemyMonsters,
            List<GameObject> playerVisuals = null,
            List<GameObject> enemyVisuals = null)
        {
            if (currentState != CombatState.Idle)
            {
                Debug.LogWarning("Combat is al bezig!");
                return;
            }

            InitializeTeams(playerMonsters, enemyMonsters, playerVisuals, enemyVisuals);
            
            if (combatCoroutine != null)
            {
                StopCoroutine(combatCoroutine);
            }
            
            combatCoroutine = StartCoroutine(CombatLoop());
        }

        private void InitializeTeams(
            List<MonsterInstance> playerMonsters,
            List<MonsterInstance> enemyMonsters,
            List<GameObject> playerVisuals,
            List<GameObject> enemyVisuals)
        {
            playerTeam.Clear();
            enemyTeam.Clear();
            allCombatants.Clear();

            for (int i = 0; i < playerMonsters.Count; i++)
            {
                GameObject visual = playerVisuals != null && i < playerVisuals.Count ? playerVisuals[i] : null;
                var combatant = new CombatantController(playerMonsters[i], CombatTeam.Player, visual, i);
                combatant.ResetForNewCombat();
                playerTeam.Add(combatant);
                allCombatants.Add(combatant);
            }

            for (int i = 0; i < enemyMonsters.Count; i++)
            {
                GameObject visual = enemyVisuals != null && i < enemyVisuals.Count ? enemyVisuals[i] : null;
                var combatant = new CombatantController(enemyMonsters[i], CombatTeam.Enemy, visual, i);
                combatant.ResetForNewCombat();
                enemyTeam.Add(combatant);
                allCombatants.Add(combatant);
            }
        }

        private IEnumerator CombatLoop()
        {
            yield return StartCoroutine(InitializeCombat());

            while (currentState != CombatState.Victory && currentState != CombatState.Defeat)
            {
                yield return StartCoroutine(ExecuteTurn());

                if (CheckVictoryConditions())
                {
                    break;
                }
            }

            yield return StartCoroutine(EndCombat());
        }

        private IEnumerator InitializeCombat()
        {
            currentState = CombatState.Initializing;

            turnController.InitializeTurnOrder(allCombatants);

            TriggerPassiveSkills(PassiveTriggerType.OnBattleStart);

            CombatEvents.RaiseCombatStart();

            yield return null;
        }

        private IEnumerator ExecuteTurn()
        {
            var currentCombatant = CurrentCombatant;
            
            if (currentCombatant == null || !currentCombatant.IsAlive)
            {
                Debug.Log($"ExecuteTurn: Huidig combatant is null of niet levend. Advance turn.");
                if (!turnController.AdvanceTurn())
                {
                    Debug.Log("ExecuteTurn: Einde van turn queue bereikt, start nieuwe ronde");
                    turnController.StartNewRound(allCombatants);
                    RegenerateEnergyForAllCombatants();
                }
                yield break;
            }

            Debug.Log($"=== {currentCombatant.Name} ({currentCombatant.Team}) is aan de beurt (SPD: {currentCombatant.GetSpeed()}) ===");

            currentState = CombatState.TurnStart;
            yield return StartCoroutine(ProcessTurnStart(currentCombatant));

            if (!currentCombatant.IsAlive || !currentCombatant.Monster.CanAct())
            {
                bool canAct = currentCombatant.Monster.CanAct();
                Debug.Log($"[TURN SKIP] {currentCombatant.Name} kan niet handelen (Alive: {currentCombatant.IsAlive}, CanAct: {canAct})");
                
                if (!currentCombatant.IsAlive)
                {
                    if (currentCombatant.AnimationController != null && !currentCombatant.AnimationController.IsDead)
                    {
                        Debug.Log($"[TURN SKIP] {currentCombatant.Name} is dood, speel death animation af");
                        yield return StartCoroutine(currentCombatant.AnimationController.PlayDeathAnimation());
                    }
                    
                    currentCombatant.Monster.ClearAllStatusEffects();
                    turnController.RemoveDefeatedCombatants();
                    Debug.Log($"[TURN SKIP] {currentCombatant.Name} verwijderd uit turn queue en status effecten gewist");
                }
                else if (!canAct)
                {
                    Debug.Log($"[TURN SKIP] {currentCombatant.Name} wordt verhinderd door status effecten - verminderen crowd control durations");
                    currentCombatant.Monster.ProcessCrowdControlEffects();
                    
                    if (currentCombatant.AnimationController != null)
                    {
                        currentCombatant.AnimationController.UpdateStatusEffectAnimations();
                    }
                }
                
                if (!turnController.AdvanceTurn())
                {
                    Debug.Log("ExecuteTurn: Einde van turn queue bereikt na onbruikbare turn, start nieuwe ronde");
                    turnController.StartNewRound(allCombatants);
                    RegenerateEnergyForAllCombatants();
                }
                yield break;
            }

            currentState = CombatState.SelectingAction;
            
            if (currentCombatant.Team == CombatTeam.Enemy || isAutoPlay)
            {
                yield return StartCoroutine(ExecuteAIAction(currentCombatant));
            }
            else
            {
                CombatEvents.RaiseActionSelectionReady(currentCombatant);
                Debug.Log($"Wachten op actie van {currentCombatant.Name}...");
                yield return new WaitUntil(() => currentState == CombatState.TurnEnd);
                Debug.Log($"Actie van {currentCombatant.Name} voltooid, ProcessTurnEnd start");
            }
            yield return StartCoroutine(ProcessTurnEnd(currentCombatant));

            // Focus Burst: Grant extra action if Threshold 3 is met
            if (currentCombatant.Team == CombatTeam.Player && MomentumManager.Instance != null && MomentumManager.Instance.HasFocusBurst)
            {
                Debug.Log($"[CombatManager] Focus Burst Triggered! {currentCombatant.Name} gets an extra action.");
                
                // Keep the same currentCombatant and reset state to SelectingAction
                currentState = CombatState.SelectingAction;
                
                if (isAutoPlay)
                {
                    yield return StartCoroutine(ExecuteAIAction(currentCombatant));
                }
                else
                {
                    // Update turn UI to reflect that it's still this combatant's turn
                    CombatEvents.RaiseActionSelectionReady(currentCombatant);
                    yield return new WaitUntil(() => currentState == CombatState.TurnEnd);
                }
                
                yield return StartCoroutine(ProcessTurnEnd(currentCombatant));

                // Reset the bar ONLY after the extra turn is finished
                MomentumManager.Instance.ConsumeFocusBurst();
            }

            if (currentCombatant.IsAlive && !turnController.AdvanceTurn())
            {
                Debug.Log("ExecuteTurn: Einde van turn queue bereikt na normale turn, start nieuwe ronde");
                turnController.StartNewRound(allCombatants);
                RegenerateEnergyForAllCombatants();
            }
        }

        private IEnumerator ProcessTurnStart(CombatantController combatant)
        {
            combatant.StartTurn();
            
            TriggerPassiveSkills(PassiveTriggerType.OnTurnStart, combatant);
            
            yield return null;
        }

        private IEnumerator ProcessTurnEnd(CombatantController combatant)
        {
            combatant.EndTurn();
            
            TriggerPassiveSkills(PassiveTriggerType.OnTurnEnd, combatant);
            
            yield return null;
        }

        public void ExecutePlayerAction(SkillData skill, List<CombatantController> targets)
        {
            if (currentState != CombatState.SelectingAction)
            {
                Debug.LogWarning("Kan geen actie uitvoeren in huidige staat: " + currentState);
                return;
            }

            if (CurrentCombatant == null || CurrentCombatant.Team != CombatTeam.Player)
            {
                Debug.LogWarning("Het is niet de beurt van de speler!");
                return;
            }

            StartCoroutine(ExecuteAction(CurrentCombatant, skill, targets));
        }

        private IEnumerator ExecuteAIAction(CombatantController combatant)
        {
            SkillData selectedSkill = null;
            List<CombatantController> targets = null;

            if (combatant.Monster.HasStatusEffect(StatusEffectType.Provoke))
            {
                Debug.Log($"{combatant.Name} is provoked! Forcing basic attack on provoker.");
                
                selectedSkill = combatant.GetBasicAttack();
                
                MonsterInstance provoker = combatant.Monster.GetProvoker();
                if (provoker != null)
                {
                    CombatantController provokerCombatant = FindCombatantByMonsterInstance(provoker);
                    if (provokerCombatant != null && provokerCombatant.IsAlive)
                    {
                        targets = new List<CombatantController> { provokerCombatant };
                        Debug.Log($"{combatant.Name} will attack provoker: {provokerCombatant.Name}");
                    }
                    else
                    {
                        Debug.LogWarning($"Provoker not found or dead, using normal AI logic");
                    }
                }
            }

            if (selectedSkill == null)
            {
                var usableSkills = combatant.GetUsableSkills();
                
                if (usableSkills.Count > 0)
                {
                    selectedSkill = usableSkills[Random.Range(0, usableSkills.Count)];
                }
                else
                {
                    selectedSkill = combatant.GetBasicAttack();
                }
            }

            if (selectedSkill == null)
            {
                Debug.LogWarning($"{combatant.Name} heeft geen geldige skill om te gebruiken!");
                yield break;
            }

            if (targets == null)
            {
                targets = SelectTargetsForAI(combatant, selectedSkill);
            }
            
            if (targets.Count > 0)
            {
                yield return StartCoroutine(ExecuteAction(combatant, selectedSkill, targets));
            }
        }

        private IEnumerator ExecuteAction(
            CombatantController caster,
            SkillData skill,
            List<CombatantController> targets)
        {
            currentState = CombatState.ExecutingAction;

            Vector3? targetPosition = null;
            if (targets.Count > 0)
            {
                targetPosition = targets[0].GetPosition();
            }

            if (caster.AnimationController != null)
            {
                if (skill.RangeType == SkillRangeType.Melee && targetPosition.HasValue)
                {
                    Debug.Log($"[ExecuteAction] Starting move to target: {targetPosition.Value}");
                    yield return StartCoroutine(caster.AnimationController.MoveToTargetCoroutine(targetPosition.Value));
                    Debug.Log($"[ExecuteAction] Move to target complete");
                }
                else if (skill.RangeType == SkillRangeType.Ranged && targetPosition.HasValue)
                {
                    Debug.Log($"[ExecuteAction] Rotating towards target: {targetPosition.Value}");
                    yield return StartCoroutine(caster.AnimationController.RotateTowardsTargetCoroutine(targetPosition.Value));
                }

                if (targetPosition.HasValue)
                {
                    caster.AnimationController.SetTargetPosition(targetPosition.Value);
                }
            }

            Debug.Log($"[ExecuteAction] About to call ExecuteSkillWithQTE for skill: {skill.SkillName}, RequiresQTE: {skill.RequiresQTE}");
            SkillExecutionResult result = null;
            yield return StartCoroutine(SkillExecutorWithQTE.ExecuteSkillWithQTE(
                caster, 
                skill, 
                targets, 
                (executionResult) => { result = executionResult; }
            ));
            Debug.Log($"[ExecuteAction] ExecuteSkillWithQTE complete");

            List<Coroutine> deathCoroutines = new List<Coroutine>();
            foreach (var target in targets)
            {
                if (!target.IsAlive && target.AnimationController != null && !target.AnimationController.IsDead)
                {
                    deathCoroutines.Add(StartCoroutine(target.AnimationController.PlayDeathAnimation()));
                }
            }

            if (caster.AnimationController != null)
            {
                if (skill.RangeType == SkillRangeType.Melee)
                {
                    Debug.Log($"[ExecuteAction] About to return to spawn position. Current timeScale: {Time.timeScale:F3}");
                    Debug.Log($"[ExecuteAction] Starting ReturnToSpawnPositionCoroutine...");
                    yield return StartCoroutine(caster.AnimationController.ReturnToSpawnPositionCoroutine());
                    Debug.Log($"[ExecuteAction] ReturnToSpawnPositionCoroutine complete!");
                }
                else if (skill.RangeType == SkillRangeType.Ranged)
                {
                    yield return StartCoroutine(caster.AnimationController.RotateBackToSpawnRotationCoroutine());
                }
            }

            foreach (var coroutine in deathCoroutines)
            {
                yield return coroutine;
            }

            foreach (var target in targets)
            {
                if (!target.IsAlive)
                {
                    target.Monster.ClearAllStatusEffects();
                    Debug.Log($"[ExecuteAction] Status effecten gewist voor dode target: {target.Name}");
                }
            }

            if (result != null && !result.WasSuccess)
            {
                Debug.Log($"Skill uitvoering mislukt: {result.FailReason}\")");
            }
            
            currentState = CombatState.TurnEnd;
        }

        private List<CombatantController> SelectTargetsForAI(CombatantController caster, SkillData skill)
        {
            var targets = new List<CombatantController>();
            var potentialTargets = GetPotentialTargets(caster, skill.TargetType);

            if (potentialTargets.Count == 0)
                return targets;

            int targetCount = Mathf.Min(skill.NumberOfTargets, potentialTargets.Count);

            for (int i = 0; i < targetCount; i++)
            {
                if (potentialTargets.Count > 0)
                {
                    int randomIndex = Random.Range(0, potentialTargets.Count);
                    targets.Add(potentialTargets[randomIndex]);
                    potentialTargets.RemoveAt(randomIndex);
                }
            }

            return targets;
        }

        public List<CombatantController> GetPotentialTargets(CombatantController caster, TargetType targetType)
        {
            return targetType switch
            {
                TargetType.Enemy => GetEnemyTargets(caster),
                TargetType.Random => GetEnemyTargets(caster),
                TargetType.AllEnemies => GetEnemyTargets(caster),
                TargetType.Self => new List<CombatantController> { caster },
                TargetType.Team => GetAllyTargets(caster),
                TargetType.AllAllies => GetAllyTargets(caster),
                TargetType.Everyone => allCombatants.Where(c => c.IsAlive).ToList(),
                TargetType.LowestHPAlly => GetLowestHPAlly(caster),
                TargetType.HighestHPAlly => GetHighestHPAlly(caster),
                _ => new List<CombatantController>()
            };
        }

        private List<CombatantController> GetLowestHPAlly(CombatantController caster)
        {
            var allies = GetAllyTargets(caster);
            if (allies.Count == 0) return new List<CombatantController>();
            
            var lowestHPAlly = allies.OrderBy(a => a.Monster.Stats.CurrentHP).First();
            return new List<CombatantController> { lowestHPAlly };
        }

        private List<CombatantController> GetHighestHPAlly(CombatantController caster)
        {
            var allies = GetAllyTargets(caster);
            if (allies.Count == 0) return new List<CombatantController>();
            
            var highestHPAlly = allies.OrderByDescending(a => a.Monster.Stats.CurrentHP).First();
            return new List<CombatantController> { highestHPAlly };
        }

        private List<CombatantController> GetEnemyTargets(CombatantController caster)
        {
            var enemyList = caster.Team == CombatTeam.Player ? enemyTeam : playerTeam;
            return enemyList.Where(c => c.IsAlive).ToList();
        }

        private List<CombatantController> GetAllyTargets(CombatantController caster)
        {
            var allyList = caster.Team == CombatTeam.Player ? playerTeam : enemyTeam;
            return allyList.Where(c => c.IsAlive).ToList();
        }

        private CombatantController FindCombatantByMonsterInstance(MonsterInstance monsterInstance)
        {
            if (monsterInstance == null) return null;

            foreach (var combatant in allCombatants)
            {
                if (combatant.Monster == monsterInstance)
                {
                    return combatant;
                }
            }

            return null;
        }

        public List<CombatantController> GetTurnQueue()
        {
            return turnController?.GetTurnOrder(10) ?? new List<CombatantController>();
        }

        private bool isBossBattle = false;
        private int bossEnemyIndex = -1;

        public bool IsBossBattle => isBossBattle;

        /// <summary>Stel de boss battle configuratie in voordat combat start</summary>
        public void SetBossBattleConfig(bool bossBattle, int bossIndex)
        {
            isBossBattle = bossBattle;
            bossEnemyIndex = bossBattle ? bossIndex : -1;
        }

        private bool CheckVictoryConditions()
        {
            bool playerDefeated = playerTeam.All(c => !c.IsAlive);

            // Bij een boss battle: victory zodra de boss dood is, ongeacht de minions
            if (isBossBattle && bossEnemyIndex >= 0 && bossEnemyIndex < enemyTeam.Count)
            {
                CombatantController bossController = enemyTeam[bossEnemyIndex];

                if (!bossController.IsAlive)
                {
                    currentState = CombatState.Victory;
                    CombatEvents.RaiseVictory(CombatTeam.Player);
                    Debug.Log($"[CombatManager] Boss '{bossController.Name}' verslagen - Victory!");
                    return true;
                }
            }
            else
            {
                bool enemyDefeated = enemyTeam.All(c => !c.IsAlive);

                if (enemyDefeated)
                {
                    currentState = CombatState.Victory;
                    CombatEvents.RaiseVictory(CombatTeam.Player);
                    return true;
                }
            }

            if (playerDefeated)
            {
                currentState = CombatState.Defeat;
                CombatEvents.RaiseDefeat(CombatTeam.Player);
                return true;
            }

            return false;
        }

        private IEnumerator EndCombat()
        {
            CombatTeam winner = currentState == CombatState.Victory ? CombatTeam.Player : CombatTeam.Enemy;
            
            CombatEvents.RaiseCombatEnd(winner);

            yield return new WaitForSeconds(turnDelay);

            currentState = CombatState.Idle;
        }

        private void RegenerateEnergyForAllCombatants()
        {
            // Energy system removed — no-op kept for call-site compatibility.
        }

        private void TriggerPassiveSkills(PassiveTriggerType triggerType, CombatantController triggeringCombatant = null)
        {
            foreach (var combatant in allCombatants)
            {
                if (!combatant.IsAlive) continue;

                ElementType combatantElement = combatant.Monster.Element;
                var allSkills = combatant.Monster.MonsterData.GetAllSkills();

                foreach (var skill in allSkills)
                {
                    if (skill == null || skill.SkillType != SkillType.Passive) continue;

                    if (skill.GetPassiveTrigger(combatantElement) == triggerType)
                    {
                    }
                }
            }
        }

        public void SetAutoPlay(bool enabled)
        {
            isAutoPlay = enabled;
            Debug.Log($"CombatManager: Auto Play {(isAutoPlay ? "ingeschakeld" : "uitgeschakeld")}");
        }

        public void ForceEndCombat()
        {
            if (combatCoroutine != null)
            {
                StopCoroutine(combatCoroutine);
                combatCoroutine = null;
            }

            currentState = CombatState.Idle;
            CombatEvents.ClearAllEvents();
        }
    }
}
