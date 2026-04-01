using UnityEngine;
using UnityEngine.InputSystem;

namespace Soulcast.Combat.Parry
{
    /// <summary>
    /// Polls the spacebar each frame and forwards a parry attempt to <see cref="ParryManager"/>
    /// when a parry window is active. Uses the new Input System's <c>Keyboard.current</c> directly
    /// so no Input Action rebinding is required.
    /// </summary>
    public class ParryInputHandler : MonoBehaviour
    {
        private void Update()
        {
            if (ParryManager.Instance == null || !ParryManager.Instance.IsWindowActive)
                return;

            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Debug.Log("[ParryInputHandler] Space key pressed during active window!");
                ParryManager.Instance.OnParryInput();
            }
        }
    }
}
