using UnityEngine;
using TMPro;

namespace Soulcast.UI.InGameMenu.Panels
{
    public class InventoryPanel : MenuPanel
    {
        [Header("Inventory Panel References")]
        [SerializeField] private TextMeshProUGUI titleText;

        protected override void OnInitialize()
        {
            base.OnInitialize();
            
            if (titleText != null && PanelData != null)
            {
                titleText.text = PanelData.displayName;
            }
        }

        protected override void OnOpen()
        {
            base.OnOpen();
            LoadInventory();
        }

        protected override void OnRefresh()
        {
            base.OnRefresh();
            LoadInventory();
        }

        private void LoadInventory()
        {
            Debug.Log("[InventoryPanel] Loading inventory...");
        }
    }
}
