using UnityEngine;
using UnityEngine.InputSystem;
using PixelCrushers.DialogueSystem;

namespace Soulcast.Player
{
    /// <summary>
    /// Disables player input and attack during active Pixel Crushers dialogues,
    /// and re-enables them when the dialogue ends.
    /// Subscribes directly to DialogueManager C# events so it works regardless
    /// of which actor or conversant is set in the DialogueSystemTrigger.
    /// Attach this script to the same GameObject as PlayerMovementController.
    /// </summary>
    public class DialoguePlayerController : MonoBehaviour
    {
        [Header("Player Components")]
        [SerializeField] private PlayerMovementController playerMovementController;
        [SerializeField] private PlayerAttackController playerAttackController;
        [SerializeField] private PlayerInput playerInput;

        private void Awake()
        {
            ResolveComponentReferences();
        }

        private void OnEnable()
        {
            // DialogueManager.instance may not yet be ready during the first OnEnable.
            // SubscribeToDialogueEvents is also called in Start to handle that case.
            if (DialogueManager.instance != null)
            {
                SubscribeToDialogueEvents();
            }
        }

        private void Start()
        {
            // Guarantees subscription even if DialogueManager was not ready during OnEnable.
            SubscribeToDialogueEvents();
        }

        private void OnDisable()
        {
            UnsubscribeFromDialogueEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeFromDialogueEvents();
        }

        /// <summary>Subscribes to DialogueManager conversation events if not already subscribed.</summary>
        private void SubscribeToDialogueEvents()
        {
            if (DialogueManager.instance == null) return;

            DialogueManager.instance.conversationStarted -= OnConversationStarted;
            DialogueManager.instance.conversationEnded -= OnConversationEnded;
            DialogueManager.instance.conversationStarted += OnConversationStarted;
            DialogueManager.instance.conversationEnded += OnConversationEnded;
        }

        /// <summary>Unsubscribes from DialogueManager conversation events.</summary>
        private void UnsubscribeFromDialogueEvents()
        {
            if (DialogueManager.instance == null) return;

            DialogueManager.instance.conversationStarted -= OnConversationStarted;
            DialogueManager.instance.conversationEnded -= OnConversationEnded;
        }

        /// <summary>Resolves missing component references from self, parent, or children.</summary>
        private void ResolveComponentReferences()
        {
            if (playerMovementController == null)
            {
                playerMovementController = GetComponent<PlayerMovementController>();
            }

            if (playerAttackController == null)
            {
                playerAttackController = GetComponent<PlayerAttackController>();
            }

            if (playerInput == null)
            {
                playerInput = GetComponent<PlayerInput>();
            }
        }

        /// <summary>Fired by DialogueManager when any conversation starts anywhere in the scene.</summary>
        private void OnConversationStarted(Transform actor)
        {
            FreezePlayerInput();
        }

        /// <summary>Fired by DialogueManager when any conversation ends anywhere in the scene.</summary>
        private void OnConversationEnded(Transform actor)
        {
            RestorePlayerInput();
        }

        /// <summary>Disables movement, attack, and the PlayerInput action map.</summary>
        private void FreezePlayerInput()
        {
            if (playerMovementController != null)
            {
                playerMovementController.FreezeMovementInput();
            }

            if (playerAttackController != null)
            {
                playerAttackController.enabled = false;
            }

            if (playerInput != null)
            {
                playerInput.DeactivateInput();
            }
        }

        /// <summary>Re-enables movement, attack, and the PlayerInput action map.</summary>
        private void RestorePlayerInput()
        {
            if (playerAttackController != null)
            {
                playerAttackController.enabled = true;
            }

            if (playerInput != null)
            {
                playerInput.ActivateInput();
            }

            if (playerMovementController != null)
            {
                playerMovementController.UnfreezeMovementInput();
            }
        }
    }
}
