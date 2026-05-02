using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Arena.UI
{
    public class ArenaMenuView : MonoBehaviour
    {
        [Serializable]
        private class ArenaTabBinding
        {
            public ArenaMenuTabType TabType;
            public string DisplayName;
            public ArenaTabButton TabButton;
            public GameObject Panel;
        }

        [Header("References")]
        [SerializeField] private GameObject menuRootObject;
        [SerializeField] private Button closeButton;
        [SerializeField] private Image backgroundPanel;
        [SerializeField] private ArenaTeamSelectionView teamSelectionView;

        [Header("Tabs")]
        [SerializeField] private ArenaMenuTabType defaultTab = ArenaMenuTabType.Rivals;
        [SerializeField] private List<ArenaTabBinding> tabs = new List<ArenaTabBinding>();

        [Header("Style")]
        [SerializeField] private Color backgroundColor = new Color(0.071f, 0.043f, 0.180f, 1f);

        public event Action<ArenaMenuTabType> TabOpened;

        public ArenaMenuTabType CurrentTab { get; private set; }

        private void Awake()
        {
            if (menuRootObject == null)
                menuRootObject = gameObject;

            if (closeButton != null)
                closeButton.onClick.AddListener(CloseMenu);

            InitializeTabs();
            ApplyStyle();
        }

        private void OnEnable()
        {
            OpenTab(defaultTab);

            if (teamSelectionView != null)
                teamSelectionView.Close();
        }

        private void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(CloseMenu);
        }

        public void OpenMenu()
        {
            if (menuRootObject != null)
                menuRootObject.SetActive(true);
        }

        public void CloseMenu()
        {
            if (teamSelectionView != null)
                teamSelectionView.Close();

            if (menuRootObject != null)
                menuRootObject.SetActive(false);
        }

        public void OpenTab(ArenaMenuTabType tabType)
        {
            bool foundTab = false;

            foreach (ArenaTabBinding binding in tabs)
            {
                if (binding == null)
                    continue;

                bool isActive = binding.TabType == tabType;

                if (binding.Panel != null)
                    binding.Panel.SetActive(isActive);

                if (binding.TabButton != null)
                    binding.TabButton.SetActiveState(isActive);

                foundTab |= isActive;
            }

            if (!foundTab)
            {
                Debug.LogWarning($"[ArenaMenuView] Tab '{tabType}' is not configured in the Inspector.");
                return;
            }

            CurrentTab = tabType;
            TabOpened?.Invoke(tabType);
        }

        private void InitializeTabs()
        {
            foreach (ArenaTabBinding binding in tabs)
            {
                if (binding == null || binding.TabButton == null)
                    continue;

                binding.TabButton.Initialize(binding.TabType, binding.DisplayName, OpenTab);
            }
        }

        private void ApplyStyle()
        {
            if (backgroundPanel != null)
                backgroundPanel.color = backgroundColor;
        }

        private void OnValidate()
        {
            ApplyStyle();
        }
    }
}
