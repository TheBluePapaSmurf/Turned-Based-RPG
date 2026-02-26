using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using PixelCrushers.DialogueSystem;
using Soulcast.Inventory;
using Soulcast.Inventory.UI;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Managers;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Orchestrates all tutorial conversations across scenes.
    /// Lives on the same DontDestroyOnLoad GameObject as TutorialProgressTracker,
    /// so it survives the Cave 01 → CombatTestScene → Cave 01 transition without
    /// requiring any tutorial scripts inside CombatTestScene.
    /// </summary>
    [RequireComponent(typeof(TutorialProgressTracker))]
    public class TutorialConversationController : MonoBehaviour
    {
        [Header("Cave 01 — Conversation Titles")]
        [SerializeField] private string awakeningTitle         = "Tutorial/Awakening";
        [SerializeField] private string teachSummonTitle       = "Tutorial/TeachSummon";
        [SerializeField] private string summonSuccessTitle     = "Tutorial/SummonSuccess";
        [SerializeField] private string teachTeamAssignTitle   = "Tutorial/TeachTeamAssignment";
        [SerializeField] private string teamAssignSuccessTitle = "Tutorial/TeamAssignmentSuccess";
        [SerializeField] private string summonGateTitle        = "Tutorial/SummonGate";
        [SerializeField] private string escapedTitle           = "Tutorial/Escaped";

        [Header("CombatTestScene — Conversation Titles")]
        [SerializeField] private string teachCombatTitle = "Tutorial/TeachCombat";
        [SerializeField] private string teachRunesTitle  = "Tutorial/TeachRunes";

        [Header("Scene Setup")]
        [Tooltip("Exact name of the combat scene as it appears in Build Settings.")]
        [SerializeField] private string combatSceneName = "CombatTestScene";

        [Header("Scene References")]
        [SerializeField] private Transform fairyQueenTransform;

        [Header("Tutorial Summon Setup")]
        [Tooltip("MonsterData asset for the Fairy Queen — guaranteed first summon.")]
        [SerializeField] private MonsterData fairyQueenMonsterData;

        private TutorialProgressTracker progressTracker;
        private Transform playerTransform;

        private bool isWaitingForFirstSummon;
        private bool isWaitingForTeamAssignment;
        private bool isWaitingForFirstCombatVictory;
        private bool isWaitingForGateSummon;

        private void Awake()
        {
            progressTracker = GetComponent<TutorialProgressTracker>();
        }

        private void Start()
        {
            playerTransform = GameObject.FindWithTag("Player")?.transform;
        }

        private void OnEnable()
        {
            progressTracker.onAwakeningStarted.AddListener(OnAwakeningStarted);
            progressTracker.onFirstSummonCompleted.AddListener(OnFirstSummonCompleted);
            progressTracker.onTeamAssigned.AddListener(OnTeamAssigned);
            progressTracker.onSummonGateReached.AddListener(OnSummonGateReached);
            progressTracker.onEscaped.AddListener(OnEscaped);

            SummonAnimationController.OnSummonSequenceComplete += HandleSummonSequenceComplete;
            PlayerTeamManager.OnTeamChanged += HandleTeamChanged;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            progressTracker.onAwakeningStarted.RemoveListener(OnAwakeningStarted);
            progressTracker.onFirstSummonCompleted.RemoveListener(OnFirstSummonCompleted);
            progressTracker.onTeamAssigned.RemoveListener(OnTeamAssigned);
            progressTracker.onSummonGateReached.RemoveListener(OnSummonGateReached);
            progressTracker.onEscaped.RemoveListener(OnEscaped);

            SummonAnimationController.OnSummonSequenceComplete -= HandleSummonSequenceComplete;
            PlayerTeamManager.OnTeamChanged -= HandleTeamChanged;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            CombatEvents.OnVictory -= HandleCombatVictory;

            if (DialogueManager.instance != null)
                DialogueManager.instance.conversationEnded -= OnConversationEnded;
        }

        // ── Scene transition ──────────────────────────────────────────────────

        /// <summary>
        /// Fires whenever any scene finishes loading. When CombatTestScene loads during the
        /// TeamAssignment tutorial phase, arms combat detection and starts TeachCombat.
        /// </summary>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != combatSceneName)
                return;

            if (progressTracker.CurrentPhase != TutorialProgressTracker.TutorialPhase.TeamAssignment)
                return;

            Debug.Log("[TutorialConversationController] CombatTestScene loaded during tutorial — starting TeachCombat.");

            isWaitingForFirstCombatVictory = true;
            CombatEvents.OnVictory += HandleCombatVictory;

            // Re-resolve: player is a different instance in this scene.
            playerTransform = null;

            // One frame delay: let CombatSceneController.Start() finish before dialogue opens.
            StartCoroutine(StartTeachCombatNextFrame());
        }

        // ── Phase event handlers ──────────────────────────────────────────────

        /// <summary>Fires at scene start via TutorialProgressTracker.</summary>
        private void OnAwakeningStarted()
        {
            if (DialogueManager.instance != null)
                DialogueManager.instance.conversationEnded += OnConversationEnded;

            SetGuaranteedFairyQueenSummon();
            StartTutorialConversation(awakeningTitle);
        }

        /// <summary>Fires after the summon animation sequence completes.</summary>
        private void OnFirstSummonCompleted()
        {
            StartTutorialConversation(summonSuccessTitle);
        }

        /// <summary>
        /// Fires after the player assigns a monster to the team.
        /// TeamAssignmentSuccess instructs the player to go start a combat.
        /// </summary>
        private void OnTeamAssigned()
        {
            StartTutorialConversation(teamAssignSuccessTitle);
        }

        /// <summary>Fires when the player enters the exit gate trigger zone.</summary>
        private void OnSummonGateReached()
        {
            isWaitingForGateSummon = true;
            StartTutorialConversation(summonGateTitle);
        }

        /// <summary>Fires after the gate summon — plays the final conversation.</summary>
        private void OnEscaped()
        {
            StartTutorialConversation(escapedTitle);
        }

        // ── Conversation chaining ─────────────────────────────────────────────

        /// <summary>
        /// Pixel Crushers callback — fires after every conversation ends.
        /// Uses DialogueManager.lastConversationEnded which always holds the exact database title.
        /// </summary>
        private void OnConversationEnded(Transform actor)
        {
            string endedTitle = DialogueManager.lastConversationEnded;
            Debug.Log($"[TutorialConversationController] Conversation ended: '{endedTitle}'");

            if (endedTitle == awakeningTitle)
            {
                isWaitingForFirstSummon = true;
                StartTutorialConversation(teachSummonTitle);
            }
            else if (endedTitle == summonSuccessTitle)
            {
                isWaitingForTeamAssignment = true;
                StartTutorialConversation(teachTeamAssignTitle);
            }
        }

        // ── External system hooks ─────────────────────────────────────────────

        /// <summary>
        /// Fires when SummonAnimationController finishes Phase 7 — after the player
        /// taps through Phase 6. Advances tutorial only during phases that expect a summon.
        /// </summary>
        private void HandleSummonSequenceComplete()
        {
            if (isWaitingForFirstSummon)
            {
                isWaitingForFirstSummon = false;
                progressTracker.NotifyFairyQueenSummoned();
            }
            else if (isWaitingForGateSummon)
            {
                isWaitingForGateSummon = false;
                progressTracker.NotifyEscaped();
            }
        }

        /// <summary>
        /// Fires on PlayerTeamManager.OnTeamChanged (static).
        /// The isWaitingForTeamAssignment guard prevents false positives from
        /// auto-initialization that fires at scene start.
        /// </summary>
        private void HandleTeamChanged(List<MonsterInstance> team)
        {
            if (!isWaitingForTeamAssignment)
                return;

            if (team == null || team.Count == 0)
                return;

            isWaitingForTeamAssignment = false;
            progressTracker.NotifyTeamAssigned();
        }

        /// <summary>
        /// Fires on CombatEvents.OnVictory when inside CombatTestScene during tutorial.
        /// Advances FirstCombat and RuneCollection phases, then plays TeachRunes.
        /// </summary>
        private void HandleCombatVictory(CombatTeam winningTeam)
        {
            if (!isWaitingForFirstCombatVictory)
                return;

            isWaitingForFirstCombatVictory = false;
            CombatEvents.OnVictory -= HandleCombatVictory;

            progressTracker.NotifyCombatCompleted();
            progressTracker.NotifyRuneCollected();

            StartCoroutine(StartTeachRunesAfterDelay());
        }

        // ── Coroutines ────────────────────────────────────────────────────────

        /// <summary>
        /// Waits one frame for CombatSceneController to finish initialization,
        /// then starts the TeachCombat dialogue.
        /// </summary>
        private IEnumerator StartTeachCombatNextFrame()
        {
            yield return null;
            StartTutorialConversation(teachCombatTitle);
        }

        /// <summary>
        /// Waits briefly for the combat victory screen to finish animating
        /// before opening the TeachRunes dialogue.
        /// </summary>
        private IEnumerator StartTeachRunesAfterDelay()
        {
            yield return new WaitForSeconds(1.5f);
            StartTutorialConversation(teachRunesTitle);
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        /// <summary>Sets the Fairy Queen as the guaranteed result of the player's next summon.</summary>
        private void SetGuaranteedFairyQueenSummon()
        {
            if (fairyQueenMonsterData != null && SummonSystem.Instance != null)
            {
                SummonSystem.Instance.SetGuaranteedNextSummon(fairyQueenMonsterData);
                Debug.Log("[TutorialConversationController] Fairy Queen set as guaranteed next summon.");
            }
            else
            {
                Debug.LogWarning("[TutorialConversationController] fairyQueenMonsterData or SummonSystem.Instance is null.");
            }
        }

        /// <summary>
        /// Starts a Pixel Crushers conversation. Guards against overlapping conversations.
        /// fairyQueenTransform is used as actor when available (Cave 01 only).
        /// </summary>
        private void StartTutorialConversation(string conversationTitle)
        {
            if (DialogueManager.IsConversationActive)
            {
                Debug.LogWarning($"[TutorialConversationController] Tried to start '{conversationTitle}' while a conversation is active.");
                return;
            }

            if (playerTransform == null)
                playerTransform = GameObject.FindWithTag("Player")?.transform;

            DialogueManager.StartConversation(conversationTitle, fairyQueenTransform, playerTransform);
            Debug.Log($"[TutorialConversationController] Started: {conversationTitle}");
        }
    }
}