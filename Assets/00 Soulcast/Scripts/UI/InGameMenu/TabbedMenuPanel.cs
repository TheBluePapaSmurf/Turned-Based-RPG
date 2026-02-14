using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.UI.InGameMenu
{
    public class TabbedMenuPanel : MenuPanel
    {
        [System.Serializable]
        public class Tab
        {
            public string tabName;
            public GameObject tabContent;
            public Button tabButton;
            public TextMeshProUGUI tabButtonText;
            public Image tabButtonBackground;
        }

        [Header("Tabbed Panel Settings")]
        [SerializeField] protected List<Tab> tabs = new List<Tab>();
        [SerializeField] protected Color activeTabColor = new Color(0.3f, 0.6f, 1f);
        [SerializeField] protected Color inactiveTabColor = new Color(0.2f, 0.2f, 0.2f);
        [SerializeField] protected Color activeTextColor = Color.white;
        [SerializeField] protected Color inactiveTextColor = new Color(0.7f, 0.7f, 0.7f);

        private int currentTabIndex = 0;

        protected override void Awake()
        {
            base.Awake();

            for (int i = 0; i < tabs.Count; i++)
            {
                int index = i;
                if (tabs[i].tabButton != null)
                {
                    tabs[i].tabButton.onClick.AddListener(() => SelectTab(index));
                }
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            foreach (var tab in tabs)
            {
                if (tab.tabButton != null)
                {
                    tab.tabButton.onClick.RemoveAllListeners();
                }
            }
        }

        protected override void OnOpen()
        {
            base.OnOpen();
            SelectTab(0);
        }

        public void SelectTab(int index)
        {
            if (index < 0 || index >= tabs.Count)
                return;

            currentTabIndex = index;

            for (int i = 0; i < tabs.Count; i++)
            {
                bool isActive = i == index;
                
                if (tabs[i].tabContent != null)
                {
                    tabs[i].tabContent.SetActive(isActive);
                }

                if (tabs[i].tabButtonBackground != null)
                {
                    tabs[i].tabButtonBackground.color = isActive ? activeTabColor : inactiveTabColor;
                }

                if (tabs[i].tabButtonText != null)
                {
                    tabs[i].tabButtonText.color = isActive ? activeTextColor : inactiveTextColor;
                }
            }

            OnTabSelected(index);
        }

        public void SelectTab(string tabName)
        {
            int index = tabs.FindIndex(t => t.tabName == tabName);
            if (index >= 0)
            {
                SelectTab(index);
            }
        }

        protected virtual void OnTabSelected(int tabIndex)
        {
        }

        public int CurrentTabIndex => currentTabIndex;
        
        public string CurrentTabName => currentTabIndex >= 0 && currentTabIndex < tabs.Count 
            ? tabs[currentTabIndex].tabName 
            : "";
    }
}
