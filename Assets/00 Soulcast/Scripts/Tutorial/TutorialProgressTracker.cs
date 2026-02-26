using UnityEngine;
using UnityEngine.Events;
using PixelCrushers.DialogueSystem;
using PixelCrushers.QuestMachine;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Singleton that tracks the player's progress through the tutorial phases.
    /// Drives Pixel Crushers Quest Machine quest entries and Dialogue System Lua variables.
    /// </summary>
    public class TutorialProgressTracker : MonoBehaviour
    {
        public static TutorialProgressTracker Instance { get; private set; }

        public enum TutorialPhase
        {
            NotStarted,
            Awakening,
            FirstSummon,
            TeamAssignment,
            FirstCombat,
            RuneCollection,
            SummonGate,
            Escaped
        }

        [Header("Quest Settings")]
        [Tooltip("Title of the tutorial quest as defined in Quest Machine.")]
        [SerializeField] private string tutorialQuestId = "Tutorial_Escape";

        [Header("Phase Events")]
        public UnityEvent onAwakeningStarted;
        public UnityEvent onFirstSummonCompleted;
        public UnityEvent onTeamAssigned;
        public UnityEvent onFirstCombatCompleted;
        public UnityEvent onRuneCollected;
        public UnityEvent onSummonGateReached;
        public UnityEvent onEscaped;

        private TutorialPhase currentPhase = TutorialPhase.NotStarted;

        public TutorialPhase CurrentPhase => currentPhase;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            AdvanceToPhase(TutorialPhase.Awakening);
        }

        /// <summary>Advances the tutorial to a specific phase, updating Quest Machine and Lua variables.</summary>
        public void AdvanceToPhase(TutorialPhase phase)
        {
            if (phase <= currentPhase)
                return;

            currentPhase = phase;

            SyncToQuestMachine(phase);
            SyncToLua(phase);
            FirePhaseEvent(phase);

            Debug.Log($"[TutorialProgressTracker] Advanced to phase: {phase}");
        }

        /// <summary>
        /// Marks the corresponding Quest Machine quest entry as succeeded.
        /// Fails silently when the quest does not exist yet — the rest of the tutorial flow is unaffected.
        /// </summary>
        private void SyncToQuestMachine(TutorialPhase phase)
        {
            if (string.IsNullOrEmpty(tutorialQuestId))
                return;

            try
            {
                int entryIndex = (int)phase;
                QuestMachine.SetQuestNodeState(tutorialQuestId, entryIndex.ToString(), QuestNodeState.True);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[TutorialProgressTracker] Quest Machine sync skipped for phase '{phase}' " +
                                 $"(quest '{tutorialQuestId}' may not exist yet): {ex.Message}");
            }
        }

        /// <summary>Sets Pixel Crushers Lua variables to reflect the current tutorial state.</summary>
        private void SyncToLua(TutorialPhase phase)
        {
            DialogueLua.SetVariable("TutorialPhase", (int)phase);

            switch (phase)
            {
                case TutorialPhase.FirstSummon:
                    DialogueLua.SetVariable("FairyQueenSummoned", true);
                    break;
                case TutorialPhase.Escaped:
                    DialogueLua.SetVariable("TutorialCompleted", true);
                    break;
            }
        }

        /// <summary>Fires the Unity event corresponding to the newly entered phase.</summary>
        private void FirePhaseEvent(TutorialPhase phase)
        {
            switch (phase)
            {
                case TutorialPhase.Awakening:          onAwakeningStarted?.Invoke();       break;
                case TutorialPhase.FirstSummon:        onFirstSummonCompleted?.Invoke();   break;
                case TutorialPhase.TeamAssignment:     onTeamAssigned?.Invoke();           break;
                case TutorialPhase.FirstCombat:        onFirstCombatCompleted?.Invoke();   break;
                case TutorialPhase.RuneCollection:     onRuneCollected?.Invoke();          break;
                case TutorialPhase.SummonGate:         onSummonGateReached?.Invoke();      break;
                case TutorialPhase.Escaped:            onEscaped?.Invoke();                break;
            }
        }

        // ── Public entry points called by other tutorial systems ──────────────────

        /// <summary>Called by TutorialConversationController after Fairy Queen is summoned.</summary>
        public void NotifyFairyQueenSummoned() => AdvanceToPhase(TutorialPhase.FirstSummon);

        /// <summary>Called by TutorialConversationController after player assigns summoned monster to team.</summary>
        public void NotifyTeamAssigned() => AdvanceToPhase(TutorialPhase.TeamAssignment);

        /// <summary>Called by combat system or TutorialCombatOverlay after guard is defeated.</summary>
        public void NotifyCombatCompleted() => AdvanceToPhase(TutorialPhase.FirstCombat);

        /// <summary>Called by TutorialConversationController after first combat victory (rune awarded by enemies).</summary>
        public void NotifyRuneCollected() => AdvanceToPhase(TutorialPhase.RuneCollection);

        /// <summary>Called when the player reaches the summon gate trigger zone.</summary>
        public void NotifySummonGateReached() => AdvanceToPhase(TutorialPhase.SummonGate);

        /// <summary>Called after the tutorial summon at the gate completes.</summary>
        public void NotifyEscaped() => AdvanceToPhase(TutorialPhase.Escaped);
    }
}
