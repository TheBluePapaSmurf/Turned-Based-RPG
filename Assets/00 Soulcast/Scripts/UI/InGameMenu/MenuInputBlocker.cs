using UnityEngine;
using UnityEngine.InputSystem;

namespace Soulcast.UI.InGameMenu
{
    public class MenuInputBlocker : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool blockPlayerInputWhenMenuOpen = true;
        [SerializeField] private bool blockCameraInputWhenMenuOpen = true;

        private PlayerInput playerInput;
        private InputActionMap playerActionMap;
        private InputActionMap cameraActionMap;

        private void Awake()
        {
            playerInput = FindObjectOfType<PlayerInput>();
            
            if (playerInput != null)
            {
                playerActionMap = playerInput.actions.FindActionMap("Player");
                cameraActionMap = playerInput.actions.FindActionMap("Camera");
            }
        }

        private void OnEnable()
        {
            if (InGameMenuManager.Instance != null)
            {
                SubscribeToMenuEvents();
            }
        }

        private void OnDisable()
        {
            if (InGameMenuManager.Instance != null)
            {
                UnsubscribeFromMenuEvents();
            }
        }

        private void SubscribeToMenuEvents()
        {
        }

        private void UnsubscribeFromMenuEvents()
        {
        }

        public void OnMenuOpened()
        {
            if (blockPlayerInputWhenMenuOpen && playerActionMap != null)
            {
                playerActionMap.Disable();
            }

            if (blockCameraInputWhenMenuOpen && cameraActionMap != null)
            {
                cameraActionMap.Disable();
            }
        }

        public void OnMenuClosed()
        {
            if (blockPlayerInputWhenMenuOpen && playerActionMap != null)
            {
                playerActionMap.Enable();
            }

            if (blockCameraInputWhenMenuOpen && cameraActionMap != null)
            {
                cameraActionMap.Enable();
            }
        }
    }
}
