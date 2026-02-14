using UnityEngine;
using TMPro;

namespace Soulcast.UI.InGameMenu.Panels
{
    public class ShopPanel : MenuPanel
    {
        [Header("Shop Panel References")]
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
            LoadShopItems();
        }

        protected override void OnRefresh()
        {
            base.OnRefresh();
            LoadShopItems();
        }

        private void LoadShopItems()
        {
            Debug.Log("[ShopPanel] Loading shop items...");
        }
    }
}
