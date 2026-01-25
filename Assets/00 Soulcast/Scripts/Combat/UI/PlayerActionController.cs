using System.Collections.Generic;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using UnityEngine;

namespace Soulcast.Combat.UI
{
    public class PlayerActionController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CombatManager combatManager;
        [SerializeField] private TargetSelector targetSelector;
        [SerializeField] private SkillPanel skillPanel;

        [Header("UI Feedback")]
        [SerializeField] private GameObject selectionPromptUI;

        private CombatantController currentPlayerCombatant;
        private SkillData pendingSkill;
        private bool isWaitingForAction;

        private void Start()
        {
            if (combatManager == null)
            {
                combatManager = FindFirstObjectByType<CombatManager>();
                Debug.LogWarning("PlayerActionController: CombatManager was null, auto-found it");
            }

            if (targetSelector == null)
            {
                targetSelector = FindFirstObjectByType<TargetSelector>();
                Debug.LogWarning("PlayerActionController: TargetSelector was null, auto-found it");
            }

            if (skillPanel == null)
            {
                skillPanel = FindFirstObjectByType<SkillPanel>();
                Debug.LogWarning("PlayerActionController: SkillPanel was null, auto-found it");
            }

            if (targetSelector != null)
            {
                targetSelector.OnTargetsConfirmed += OnTargetsSelected;
                targetSelector.OnSelectionCancelled += OnSelectionCancelled;
            }

            if (skillPanel != null)
            {
                skillPanel.SetActionController(this);
            }

            CombatEvents.OnActionSelectionReady += OnActionSelectionReady;
            CombatEvents.OnTurnEnd += OnTurnEnd;

            Debug.Log($"PlayerActionController initialized - CombatManager: {combatManager != null}, TargetSelector: {targetSelector != null}, SkillPanel: {skillPanel != null}");
        }

        private void OnDestroy()
        {
            if (targetSelector != null)
            {
                targetSelector.OnTargetsConfirmed -= OnTargetsSelected;
                targetSelector.OnSelectionCancelled -= OnSelectionCancelled;
            }

            CombatEvents.OnActionSelectionReady -= OnActionSelectionReady;
            CombatEvents.OnTurnEnd -= OnTurnEnd;
        }

        private void OnActionSelectionReady(CombatantController combatant)
        {
            Debug.Log($"PlayerActionController: OnActionSelectionReady fired - Combatant: {combatant.Name}, Team: {combatant.Team}");

            if (combatant.Team == CombatTeam.Player && combatManager != null && !combatManager.IsAutoPlay)
            {
                currentPlayerCombatant = combatant;
                isWaitingForAction = true;

                if (skillPanel != null)
                {
                    Debug.Log($"PlayerActionController: Showing skill panel for {combatant.Name}");
                    skillPanel.ShowSkillsForCombatant(combatant);
                    skillPanel.gameObject.SetActive(true);
                }
                else
                {
                    Debug.LogError("PlayerActionController: SkillPanel is NULL!");
                }

                Debug.Log($"Speler mag nu actie selecteren: {combatant.Name}");
            }
            else
            {
                currentPlayerCombatant = null;
                isWaitingForAction = false;

                if (skillPanel != null)
                {
                    skillPanel.gameObject.SetActive(false);
                }
            }
        }

        private void OnTurnEnd(CombatantController combatant)
        {
            if (combatant == currentPlayerCombatant)
            {
                isWaitingForAction = false;
                currentPlayerCombatant = null;
            }
        }

        public void OnSkillButtonClicked(SkillData skill)
        {
            if (!isWaitingForAction)
            {
                Debug.LogWarning("Het is niet jouw beurt!");
                return;
            }

            if (currentPlayerCombatant == null)
            {
                Debug.LogWarning("Geen actieve speler combatant!");
                return;
            }

            if (!currentPlayerCombatant.CanUseSkill(skill))
            {
                Debug.LogWarning($"Kan {skill.SkillName} niet gebruiken - niet genoeg energy!");
                return;
            }

            pendingSkill = skill;

            if (skillPanel != null)
            {
                skillPanel.HideAllTooltips();
                skillPanel.gameObject.SetActive(false);
            }

            if (targetSelector != null)
            {
                targetSelector.Initialize(combatManager);
                targetSelector.StartTargetSelection(currentPlayerCombatant, skill);
                
                ShowSelectionPrompt(true);
            }
            else
            {
                Debug.LogError("TargetSelector niet gevonden!");
            }
        }

        private void OnTargetsSelected(List<CombatantController> targets)
        {
            ShowSelectionPrompt(false);

            if (pendingSkill == null || currentPlayerCombatant == null)
            {
                Debug.LogWarning("Geen pending skill of combatant!");
                return;
            }

            if (combatManager != null)
            {
                combatManager.ExecutePlayerAction(pendingSkill, targets);
                
                isWaitingForAction = false;

                if (skillPanel != null)
                {
                    skillPanel.gameObject.SetActive(false);
                }
            }

            pendingSkill = null;
        }

        private void OnSelectionCancelled()
        {
            ShowSelectionPrompt(false);
            pendingSkill = null;

            if (skillPanel != null && isWaitingForAction)
            {
                skillPanel.gameObject.SetActive(true);
            }

            Debug.Log("Selectie geannuleerd - kies een andere skill");
        }

        private void ShowSelectionPrompt(bool show)
        {
            if (selectionPromptUI != null)
            {
                selectionPromptUI.SetActive(show);
            }
        }

        public void SetReferences(CombatManager manager, TargetSelector selector, SkillPanel panel)
        {
            combatManager = manager;
            targetSelector = selector;
            skillPanel = panel;

            if (targetSelector != null)
            {
                targetSelector.OnTargetsConfirmed += OnTargetsSelected;
                targetSelector.OnSelectionCancelled += OnSelectionCancelled;
            }
        }
    }
}
