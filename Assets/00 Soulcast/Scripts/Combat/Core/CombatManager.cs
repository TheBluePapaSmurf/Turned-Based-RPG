using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    public class CombatManager : MonoBehaviour
    {
        [Header("Combat Settings")]
        [SerializeField] private float turnDelay = 0.5f;
        [SerializeField] private float actionDelay = 1f;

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
                var combatant = new CombatantController(playerMonsters[i], CombatTeam.Player, visual);
                combatant.ResetForNewCombat();
                playerTeam.Add(combatant);
                allCombatants.Add(combatant);
            }

            for (int i = 0; i < enemyMonsters.Count; i++)
            {
                GameObject visual = enemyVisuals != null && i < enemyVisuals.Count ? enemyVisuals[i] : null;
                var combatant = new CombatantController(enemyMonsters[i], CombatTeam.Enemy, visual);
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

                yield return new WaitForSeconds(turnDelay);
            }

            yield return StartCoroutine(EndCombat());
        }

        private IEnumerator InitializeCombat()
        {
            currentState = CombatState.Initializing;

            turnController.InitializeTurnOrder(allCombatants);

            TriggerPassiveSkills(PassiveTriggerType.OnBattleStart);

            CombatEvents.RaiseCombatStart();

            yield return new WaitForSeconds(turnDelay);
        }

        private IEnumerator ExecuteTurn()
        {
            var currentCombatant = CurrentCombatant;
            
            if (currentCombatant == null || !currentCombatant.IsAlive)
            {
                if (!turnController.AdvanceTurn())
                {
                    turnController.StartNewRound(allCombatants);
                    RegenerateEnergyForAllCombatants();
                }
                yield break;
            }

            currentState = CombatState.TurnStart;
            yield return StartCoroutine(ProcessTurnStart(currentCombatant));

            if (!currentCombatant.IsAlive || !currentCombatant.Monster.CanAct())
            {
                if (!turnController.AdvanceTurn())
                {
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
                CombatEvents.RaiseTurnStart(currentCombatant);
                
                yield return new WaitUntil(() => currentState != CombatState.SelectingAction);
            }

            currentState = CombatState.TurnEnd;
            yield return StartCoroutine(ProcessTurnEnd(currentCombatant));

            if (!turnController.AdvanceTurn())
            {
                turnController.StartNewRound(allCombatants);
                RegenerateEnergyForAllCombatants();
            }
        }

        private IEnumerator ProcessTurnStart(CombatantController combatant)
        {
            combatant.StartTurn();
            
            TriggerPassiveSkills(PassiveTriggerType.OnTurnStart, combatant);
            
            yield return new WaitForSeconds(turnDelay);
        }

        private IEnumerator ProcessTurnEnd(CombatantController combatant)
        {
            combatant.EndTurn();
            
            TriggerPassiveSkills(PassiveTriggerType.OnTurnEnd, combatant);
            
            yield return new WaitForSeconds(turnDelay);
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
            yield return new WaitForSeconds(actionDelay * 0.5f);

            var usableSkills = combatant.GetUsableSkills();
            
            SkillData selectedSkill = null;
            if (usableSkills.Count > 0)
            {
                selectedSkill = usableSkills[Random.Range(0, usableSkills.Count)];
            }
            else
            {
                selectedSkill = combatant.GetBasicAttack();
            }

            if (selectedSkill == null)
            {
                Debug.LogWarning($"{combatant.Name} heeft geen geldige skill om te gebruiken!");
                yield break;
            }

            var targets = SelectTargetsForAI(combatant, selectedSkill);
            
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

            var result = SkillExecutor.ExecuteSkill(caster, skill, targets);

            yield return new WaitForSeconds(actionDelay);

            if (!result.WasSuccess)
            {
                Debug.Log($"Skill uitvoering mislukt: {result.FailReason}");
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
                TargetType.AllEnemies => GetEnemyTargets(caster),
                TargetType.Self => new List<CombatantController> { caster },
                TargetType.Team => GetAllyTargets(caster),
                TargetType.AllAllies => GetAllyTargets(caster),
                TargetType.Everyone => allCombatants.Where(c => c.IsAlive).ToList(),
                _ => new List<CombatantController>()
            };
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

        public List<CombatantController> GetTurnQueue()
        {
            return turnController?.GetTurnOrder(10) ?? new List<CombatantController>();
        }

        private bool CheckVictoryConditions()
        {
            bool playerDefeated = playerTeam.All(c => !c.IsAlive);
            bool enemyDefeated = enemyTeam.All(c => !c.IsAlive);

            if (enemyDefeated)
            {
                currentState = CombatState.Victory;
                CombatEvents.RaiseVictory(CombatTeam.Player);
                return true;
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
            foreach (var combatant in allCombatants)
            {
                if (combatant.IsAlive)
                {
                    combatant.RegenerateEnergy();
                }
            }
        }

        private void TriggerPassiveSkills(PassiveTriggerType triggerType, CombatantController triggeringCombatant = null)
        {
            foreach (var combatant in allCombatants)
            {
                if (!combatant.IsAlive) continue;

                var allSkills = combatant.Monster.MonsterData.GetAllSkills();
                foreach (var skill in allSkills)
                {
                    if (skill == null || skill.SkillType != SkillType.Passive) continue;
                    
                    if (skill.PassiveTrigger == triggerType)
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
