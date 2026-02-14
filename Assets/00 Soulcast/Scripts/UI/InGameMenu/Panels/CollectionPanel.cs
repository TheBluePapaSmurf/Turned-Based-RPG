using UnityEngine;
using TMPro;

namespace Soulcast.UI.InGameMenu.Panels
{
    public class CollectionPanel : TabbedMenuPanel
    {
        [Header("Collection Panel References")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI collectionCountText;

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
            LoadCollection();
        }

        protected override void OnRefresh()
        {
            base.OnRefresh();
            LoadCollection();
        }

        protected override void OnTabSelected(int tabIndex)
        {
            base.OnTabSelected(tabIndex);
            Debug.Log($"[CollectionPanel] Selected tab: {CurrentTabName}");
            LoadTabData(tabIndex);
        }

        private void LoadCollection()
        {
            Debug.Log("[CollectionPanel] Loading collection...");
            UpdateCollectionCount();
        }

        private void LoadTabData(int tabIndex)
        {
            Debug.Log($"[CollectionPanel] Loading data for tab {tabIndex}");
        }

        private void UpdateCollectionCount()
        {
            if (collectionCountText != null)
            {
                collectionCountText.text = "Collection: 0/100";
            }
        }
    }
}
