using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class RunePopupManager : MonoBehaviour
    {
        public static RunePopupManager Instance { get; private set; }

        [Header("Popup Settings")]
        [SerializeField] private GameObject runePopupPrefab;
        [SerializeField] private Transform popupParent;

        private RunePopup currentPopup;
        private GameObject currentPopupInstance;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void ShowRunePopup(RuneData runeData, string instanceId)
        {
            if (runePopupPrefab == null)
            {
                Debug.LogError("[RunePopupManager] Rune Popup Prefab is not assigned!");
                return;
            }

            if (currentPopupInstance != null)
            {
                ClosePopup();
            }

            Transform parent = popupParent != null ? popupParent : transform;

            currentPopupInstance = Instantiate(runePopupPrefab, parent);
            currentPopup = currentPopupInstance.GetComponent<RunePopup>();

            if (currentPopup == null)
            {
                Debug.LogError("[RunePopupManager] RunePopup component not found on prefab!");
                Destroy(currentPopupInstance);
                return;
            }

            currentPopup.ShowPopup(runeData, instanceId);
            currentPopup.OnPopupClosed += HandlePopupClosed;

            Debug.Log($"[RunePopupManager] Opened popup for {runeData.RuneId}");
        }

        public void ClosePopup()
        {
            if (currentPopup != null)
            {
                currentPopup.OnPopupClosed -= HandlePopupClosed;
            }

            if (currentPopupInstance != null)
            {
                Destroy(currentPopupInstance);
                currentPopupInstance = null;
                currentPopup = null;
            }
        }

        private void HandlePopupClosed()
        {
            ClosePopup();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
