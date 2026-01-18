using UnityEngine;
using UnityEngine.InputSystem;
using Soulcast.Audio;

namespace Soulcast.Inventory.UI
{
    public class InventoryInputHandler : MonoBehaviour
    {
        [SerializeField] private GameObject inventoryUI;
        [SerializeField] private bool startClosed = true;

        private PlayerInputActions inputActions;
        private bool isInventoryOpen;

        private void Awake()
        {
            inputActions = new PlayerInputActions();
            
            if (startClosed && inventoryUI != null)
            {
                inventoryUI.SetActive(false);
                isInventoryOpen = false;
            }
            else
            {
                isInventoryOpen = inventoryUI != null && inventoryUI.activeSelf;
            }
        }

        private void OnEnable()
        {
            inputActions.Player.OpenInventory.Enable();
            inputActions.Player.OpenInventory.performed += OnToggleInventory;
        }

        private void OnDisable()
        {
            inputActions.Player.OpenInventory.performed -= OnToggleInventory;
            inputActions.Player.OpenInventory.Disable();
        }

        private void OnToggleInventory(InputAction.CallbackContext context)
        {
            ToggleInventory();
        }

        public void ToggleInventory()
        {
            if (inventoryUI == null) return;

            isInventoryOpen = !isInventoryOpen;
            inventoryUI.SetActive(isInventoryOpen);

            if (isInventoryOpen)
            {
                OnInventoryOpened();
            }
            else
            {
                OnInventoryClosed();
            }
        }

        public void OpenInventory()
        {
            if (inventoryUI == null || isInventoryOpen) return;

            isInventoryOpen = true;
            inventoryUI.SetActive(true);
            OnInventoryOpened();
        }

        public void CloseInventory()
        {
            if (inventoryUI == null || !isInventoryOpen) return;

            isInventoryOpen = false;
            inventoryUI.SetActive(false);
            OnInventoryClosed();
        }

        private void OnInventoryOpened()
        {
            Time.timeScale = 0f;

            if (UIInventorySound.Instance != null)
            {
                UIInventorySound.Instance.PlayInventoryOpen();
            }
            
            if (InventoryUI.Instance != null)
            {
                InventoryUI.Instance.OnInventoryOpened();
            }
        }

        private void OnInventoryClosed()
        {
            Time.timeScale = 1f;

            if (UIInventorySound.Instance != null)
            {
                UIInventorySound.Instance.PlayInventoryClose();
            }
        }

        public bool IsInventoryOpen => isInventoryOpen;
    }
}
