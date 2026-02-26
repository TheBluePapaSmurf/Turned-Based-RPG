using UnityEngine;
using PixelCrushers.DialogueSystem;
using Soulcast.Player;

namespace Soulcast.Dialogue
{
    /// <summary>
    /// Bridges Pixel Crushers Dialogue System conversation lifecycle to Soulcast player movement.
    /// Attach to the Player GameObject so Pixel Crushers can find it via SendMessage.
    /// </summary>
    [RequireComponent(typeof(PlayerMovementController))]
    public class SoulcastDialogueEventHandler : MonoBehaviour
    {
        [SerializeField] private PlayerMovementController playerMovementController;

        private void Awake()
        {
            if (playerMovementController == null)
            {
                playerMovementController = GetComponent<PlayerMovementController>();
            }
        }

        /// <summary>Called by Pixel Crushers via SendMessage when a conversation starts.</summary>
        private void OnConversationStart(Transform actor)
        {
            playerMovementController?.FreezeMovementInput();
        }

        /// <summary>Called by Pixel Crushers via SendMessage when a conversation ends.</summary>
        private void OnConversationEnd(Transform actor)
        {
            playerMovementController?.UnfreezeMovementInput();
        }
    }
}
