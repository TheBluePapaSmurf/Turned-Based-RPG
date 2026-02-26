using System.Collections;
using UnityEngine;
using PixelCrushers.DialogueSystem;
using Soulcast.Combat.Core;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Placed in CombatTestScene. Detects whether the player is in the tutorial phase
    /// that requires combat instruction, starts TeachCombat dialogue when the scene loads,
    /// and advances the tutorial after the first combat victory.
    /// </summary>
    public class TutorialCombatIntroController : MonoBehaviour
    {
        [Header("Conversation Titles — must match exactly with Dialogue Editor")]
        [SerializeField] private string teachCombatTitle = "Tutorial/TeachCombat";
        [SerializeField] private string teachRunesTitle  = "Tutorial/TeachRunes";

        private bool isFirstCombatSession;
        private bool isWaitingForCombatVictory;

        private void Start()
        {
            var tracker = TutorialProgressTracker.Instance;
            if (tracker == null)
                return;

            if (tracker.CurrentPhase != TutorialProgressTracker.TutorialPhase.TeamAssignment)
                return;

            // This is the first time the player enters combat during the tutorial.
            isFirstCombatSession = true;
            isWaitingForCombatVictory = true;

            CombatEvents.OnVictory += HandleCombatVictory;

            // Wait one frame so CombatSceneController.Start() finishes before the dialogue opens.
            StartCoroutine(StartTeachCombatNextFrame());
        }

        private void OnDestroy()
        {
            CombatEvents.OnVictory -= HandleCombatVictory;

            if (DialogueManager.instance != null)
                DialogueManager.instance.conversationEnded -= OnConversationEnded;
        }

        /// <summary>Delays dialogue start by one frame to allow scene systems to initialize.</summary>
        private IEnumerator StartTeachCombatNextFrame()
        {
            yield return null;

            if (DialogueManager.instance != null)
                DialogueManager.instance.conversationEnded += OnConversationEnded;

            StartTutorialConversation(teachCombatTitle);
        }

        /// <summary>
        /// Fires when a conversation ends. Used to chain TeachRunes after combat victory.
        /// TeachRunes is queued after NotifyCombatCompleted raises its event and the rune
        /// reward is visible to the player.
        /// </summary>
        private void OnConversationEnded(Transform actor)
        {
            // No chaining needed from TeachCombat — player starts combat on their own.
        }

        /// <summary>
        /// Fires on CombatEvents.OnVictory. Advances both FirstCombat and RuneCollection
        /// phases, then immediately starts the TeachRunes dialogue so the player understands
        /// what the rune reward is before returning to Cave 01.
        /// </summary>
        private void HandleCombatVictory(CombatTeam winningTeam)
        {
            if (!isWaitingForCombatVictory)
                return;

            isWaitingForCombatVictory = false;
            CombatEvents.OnVictory -= HandleCombatVictory;

            var tracker = TutorialProgressTracker.Instance;
            if (tracker == null)
                return;

            tracker.NotifyCombatCompleted();
            tracker.NotifyRuneCollected();

            StartCoroutine(StartTeachRunesAfterDelay());
        }

        /// <summary>
        /// Brief delay lets the combat victory screen finish animating before the dialogue opens.
        /// </summary>
        private IEnumerator StartTeachRunesAfterDelay()
        {
            yield return new WaitForSeconds(1.5f);
            StartTutorialConversation(teachRunesTitle);
        }

        /// <summary>Starts a conversation. Guards against overlapping conversations.</summary>
        private void StartTutorialConversation(string conversationTitle)
        {
            if (DialogueManager.IsConversationActive)
            {
                Debug.LogWarning($"[TutorialCombatIntroController] Tried to start '{conversationTitle}' while a conversation is active.");
                return;
            }

            DialogueManager.StartConversation(conversationTitle);
            Debug.Log($"[TutorialCombatIntroController] Started: {conversationTitle}");
        }
    }
}
