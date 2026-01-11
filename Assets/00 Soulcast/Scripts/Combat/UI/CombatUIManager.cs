using System.Collections.Generic;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using UnityEngine;

namespace Soulcast.Combat.UI
{
    public class CombatUIManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform playerTeamContainer;
        [SerializeField] private Transform enemyTeamContainer;
        [SerializeField] private TurnOrderDisplay turnOrderDisplay;
        [SerializeField] private DamageNumberSpawner damageNumberSpawner;
        [SerializeField] private CombatLogPanel combatLogPanel;

        [Header("Prefabs")]
        [SerializeField] private GameObject combatantDisplayPrefab;

        [Header("Settings")]
        [SerializeField] private bool enableCombatLog = true;

        private Dictionary<CombatantController, CombatantDisplay> combatantDisplays = 
            new Dictionary<CombatantController, CombatantDisplay>();

        private CombatManager combatManager;
        private bool isInitialized = false;

        public void Initialize(CombatManager manager)
        {
            if (isInitialized)
            {
                Debug.LogWarning("CombatUIManager already initialized");
                return;
            }

            combatManager = manager;
            SubscribeToEvents();
            isInitialized = true;

            Debug.Log("CombatUIManager initialized");
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }

        private void SubscribeToEvents()
        {
            CombatEvents.OnCombatStart += HandleCombatStart;
            CombatEvents.OnCombatEnd += HandleCombatEnd;
            CombatEvents.OnTurnStart += HandleTurnStart;
            CombatEvents.OnDamageTaken += HandleDamageTaken;
            CombatEvents.OnHealingReceived += HandleHealingReceived;
            CombatEvents.OnSkillExecuted += HandleSkillExecuted;
        }

        private void UnsubscribeFromEvents()
        {
            CombatEvents.OnCombatStart -= HandleCombatStart;
            CombatEvents.OnCombatEnd -= HandleCombatEnd;
            CombatEvents.OnTurnStart -= HandleTurnStart;
            CombatEvents.OnDamageTaken -= HandleDamageTaken;
            CombatEvents.OnHealingReceived -= HandleHealingReceived;
            CombatEvents.OnSkillExecuted -= HandleSkillExecuted;
        }

        private void HandleCombatStart()
        {
            CreateCombatantDisplays();
            UpdateAllDisplays();

            if (turnOrderDisplay != null)
            {
                turnOrderDisplay.Initialize(combatManager);
            }

            if (enableCombatLog && combatLogPanel != null)
            {
                combatLogPanel.AddEntry("Combat Started!", Color.yellow);
            }
        }

        private void HandleCombatEnd(CombatTeam winner)
        {
            bool playerVictory = winner == CombatTeam.Player;

            if (enableCombatLog && combatLogPanel != null)
            {
                string message = playerVictory ? "Victory!" : "Defeat!";
                Color color = playerVictory ? Color.green : Color.red;
                combatLogPanel.AddEntry(message, color);
            }
        }

        private void HandleTurnStart(CombatantController combatant)
        {
            UpdateAllDisplays();

            if (turnOrderDisplay != null)
            {
                turnOrderDisplay.UpdateTurnOrder();
            }

            if (enableCombatLog && combatLogPanel != null)
            {
                combatLogPanel.AddEntry($"{combatant.Monster.MonsterName}'s turn", Color.white);
            }
        }

        private void HandleDamageTaken(CombatantController target, int damage)
        {
            bool isCritical = false;

            if (damageNumberSpawner != null && combatantDisplays.ContainsKey(target))
            {
                var display = combatantDisplays[target];
                damageNumberSpawner.SpawnDamageNumber(
                    display.transform.position,
                    damage,
                    DamageNumberType.Damage,
                    isCritical
                );
            }

            UpdateCombatantDisplay(target);

            if (enableCombatLog && combatLogPanel != null)
            {
                string critText = isCritical ? " (CRITICAL!)" : "";
                combatLogPanel.AddEntry(
                    $"{target.Monster.MonsterName} took {damage} damage{critText}",
                    Color.red
                );
            }
        }

        private void HandleHealingReceived(CombatantController target, int healing)
        {
            if (damageNumberSpawner != null && combatantDisplays.ContainsKey(target))
            {
                var display = combatantDisplays[target];
                damageNumberSpawner.SpawnDamageNumber(
                    display.transform.position,
                    healing,
                    DamageNumberType.Healing,
                    false
                );
            }

            UpdateCombatantDisplay(target);

            if (enableCombatLog && combatLogPanel != null)
            {
                combatLogPanel.AddEntry(
                    $"{target.Monster.MonsterName} healed {healing} HP",
                    Color.green
                );
            }
        }

        private void HandleSkillExecuted(CombatantController caster, SkillExecutionResult result)
        {
            if (enableCombatLog && combatLogPanel != null && result.Skill != null)
            {
                combatLogPanel.AddEntry(
                    $"{caster.Monster.MonsterName} used {result.Skill.SkillName}",
                    Color.cyan
                );
            }
        }

        private void CreateCombatantDisplays()
        {
            ClearCombatantDisplays();

            if (combatManager == null)
            {
                Debug.LogError("CombatManager is null!");
                return;
            }

            foreach (var combatant in combatManager.PlayerTeam)
            {
                CreateCombatantDisplay(combatant, playerTeamContainer, true);
            }

            foreach (var combatant in combatManager.EnemyTeam)
            {
                CreateCombatantDisplay(combatant, enemyTeamContainer, false);
            }
        }

        private void CreateCombatantDisplay(
            CombatantController combatant,
            Transform container,
            bool isPlayerTeam)
        {
            if (combatantDisplayPrefab == null)
            {
                Debug.LogError("CombatantDisplayPrefab is not assigned!");
                return;
            }

            var displayGO = Instantiate(combatantDisplayPrefab, container);
            var display = displayGO.GetComponent<CombatantDisplay>();

            if (display != null)
            {
                display.Initialize(combatant, isPlayerTeam);
                combatantDisplays[combatant] = display;
            }
            else
            {
                Debug.LogError("CombatantDisplay component not found on prefab!");
            }
        }

        private void ClearCombatantDisplays()
        {
            foreach (var display in combatantDisplays.Values)
            {
                if (display != null)
                {
                    Destroy(display.gameObject);
                }
            }

            combatantDisplays.Clear();
        }

        private void UpdateAllDisplays()
        {
            foreach (var display in combatantDisplays.Values)
            {
                if (display != null)
                {
                    display.UpdateDisplay();
                }
            }
        }

        private void UpdateCombatantDisplay(CombatantController combatant)
        {
            if (combatantDisplays.ContainsKey(combatant))
            {
                combatantDisplays[combatant].UpdateDisplay();
            }
        }

        public void ShowSkillSelection(CombatantController combatant)
        {
            if (combatantDisplays.ContainsKey(combatant))
            {
                combatantDisplays[combatant].ShowSkillButtons();
            }
        }

        public void HideSkillSelection(CombatantController combatant)
        {
            if (combatantDisplays.ContainsKey(combatant))
            {
                combatantDisplays[combatant].HideSkillButtons();
            }
        }
    }
}
