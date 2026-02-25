using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System;

namespace Soulcast.Inventory.UI
{
    public class MonsterDetailsTabs : MonoBehaviour
    {
        public event Action<TabType> OnTabChanged;

        public enum TabType
        {
            Info,
            Skill,
            Awaken,
            Rune
        }

        [Header("Tab Buttons")]
        [SerializeField] private Button infoTabButton;
        [SerializeField] private Button skillTabButton;
        [SerializeField] private Button awakenTabButton;
        [SerializeField] private Button runeTabButton;

        [Header("Tab Panels")]
        [SerializeField] private GameObject infoPanel;
        [SerializeField] private GameObject skillPanel;
        [SerializeField] private GameObject awakenPanel;
        [SerializeField] private GameObject runePanel;

        [Header("Tab Button Highlights")]
        [SerializeField] private GameObject infoHighlight;
        [SerializeField] private GameObject skillHighlight;
        [SerializeField] private GameObject awakenHighlight;
        [SerializeField] private GameObject runeHighlight;

        [Header("Rune Tab Specific Panels")]
        [SerializeField] private GameObject monsterRuneSlots;
        [SerializeField] private GameObject runeInnerPanel;
        [SerializeField] private GameObject leftPanel;

        [Header("Animation Settings")]
        [SerializeField] private float fadeDuration = 0.2f;
        [SerializeField] private Ease fadeEase = Ease.OutCubic;

        private TabType currentTab = TabType.Info;
        private CanvasGroup infoCanvasGroup;
        private CanvasGroup skillCanvasGroup;
        private CanvasGroup awakenCanvasGroup;
        private CanvasGroup runeCanvasGroup;
        private CanvasGroup monsterRuneSlotsCanvasGroup;
        private CanvasGroup runeInnerPanelCanvasGroup;
        private CanvasGroup leftPanelCanvasGroup;

        private void Awake()
        {
            SetupCanvasGroups();
            SetupButtonListeners();
            SwitchToTab(TabType.Info, instant: true);
        }

        private void SetupCanvasGroups()
        {
            infoCanvasGroup = GetOrAddCanvasGroup(infoPanel);
            skillCanvasGroup = GetOrAddCanvasGroup(skillPanel);
            awakenCanvasGroup = GetOrAddCanvasGroup(awakenPanel);
            runeCanvasGroup = GetOrAddCanvasGroup(runePanel);
            monsterRuneSlotsCanvasGroup = GetOrAddCanvasGroup(monsterRuneSlots);
            runeInnerPanelCanvasGroup = GetOrAddCanvasGroup(runeInnerPanel);
            leftPanelCanvasGroup = GetOrAddCanvasGroup(leftPanel);
        }

        private CanvasGroup GetOrAddCanvasGroup(GameObject panel)
        {
            if (panel == null) return null;
            
            CanvasGroup cg = panel.GetComponent<CanvasGroup>();
            if (cg == null)
            {
                cg = panel.AddComponent<CanvasGroup>();
            }
            return cg;
        }

        private void SetupButtonListeners()
        {
            if (infoTabButton != null)
                infoTabButton.onClick.AddListener(() => SwitchToTab(TabType.Info));
            
            if (skillTabButton != null)
                skillTabButton.onClick.AddListener(() => SwitchToTab(TabType.Skill));
            
            if (awakenTabButton != null)
                awakenTabButton.onClick.AddListener(() => SwitchToTab(TabType.Awaken));
            
            if (runeTabButton != null)
                runeTabButton.onClick.AddListener(() => SwitchToTab(TabType.Rune));
        }

        public void SwitchToTab(TabType newTab, bool instant = false)
        {
            if (currentTab == newTab && !instant) return;

            currentTab = newTab;

            UpdateTabHighlights();
            AnimatePanelSwitch(newTab, instant);
            UpdateRuneTabSpecificPanels(newTab, instant);

            OnTabChanged?.Invoke(newTab);
        }

        private void UpdateTabHighlights()
        {
            if (infoHighlight != null) infoHighlight.SetActive(currentTab == TabType.Info);
            if (skillHighlight != null) skillHighlight.SetActive(currentTab == TabType.Skill);
            if (awakenHighlight != null) awakenHighlight.SetActive(currentTab == TabType.Awaken);
            if (runeHighlight != null) runeHighlight.SetActive(currentTab == TabType.Rune);
        }

        private void AnimatePanelSwitch(TabType targetTab, bool instant)
        {
            HidePanel(infoCanvasGroup, infoPanel, currentTab != TabType.Info, instant);
            HidePanel(skillCanvasGroup, skillPanel, currentTab != TabType.Skill, instant);
            HidePanel(awakenCanvasGroup, awakenPanel, currentTab != TabType.Awaken, instant);
            HidePanel(runeCanvasGroup, runePanel, currentTab != TabType.Rune, instant);

            switch (targetTab)
            {
                case TabType.Info:
                    ShowPanel(infoCanvasGroup, infoPanel, instant);
                    break;
                case TabType.Skill:
                    ShowPanel(skillCanvasGroup, skillPanel, instant);
                    break;
                case TabType.Awaken:
                    ShowPanel(awakenCanvasGroup, awakenPanel, instant);
                    break;
                case TabType.Rune:
                    ShowPanel(runeCanvasGroup, runePanel, instant);
                    break;
            }
        }

        private void ShowPanel(CanvasGroup canvasGroup, GameObject panel, bool instant)
        {
            if (panel == null || canvasGroup == null) return;

            panel.SetActive(true);
            canvasGroup.DOKill();

            if (instant)
            {
                canvasGroup.alpha = 1f;
            }
            else
            {
                canvasGroup.alpha = 0f;
                canvasGroup.DOFade(1f, fadeDuration).SetEase(fadeEase).SetUpdate(true);
            }
        }

        private void HidePanel(CanvasGroup canvasGroup, GameObject panel, bool shouldHide, bool instant)
        {
            if (panel == null || canvasGroup == null || !shouldHide) return;

            canvasGroup.DOKill();

            if (instant)
            {
                canvasGroup.alpha = 0f;
                panel.SetActive(false);
            }
            else
            {
                canvasGroup.DOFade(0f, fadeDuration)
                    .SetEase(fadeEase)
                    .SetUpdate(true)
                    .OnComplete(() => panel.SetActive(false));
            }
        }

        private void UpdateRuneTabSpecificPanels(TabType newTab, bool instant)
        {
            bool isRuneTab = newTab == TabType.Rune;

            if (isRuneTab)
            {
                ShowPanel(monsterRuneSlotsCanvasGroup, monsterRuneSlots, instant);
                ShowPanel(runeInnerPanelCanvasGroup, runeInnerPanel, instant);
                HidePanel(leftPanelCanvasGroup, leftPanel, true, instant);
            }
            else
            {
                HidePanel(monsterRuneSlotsCanvasGroup, monsterRuneSlots, true, instant);
                HidePanel(runeInnerPanelCanvasGroup, runeInnerPanel, true, instant);
                ShowPanel(leftPanelCanvasGroup, leftPanel, instant);
            }
        }

        public TabType GetCurrentTab()
        {
            return currentTab;
        }

        public void ResetToDefaultTab()
        {
            SwitchToTab(TabType.Info, instant: true);
        }

        private void OnDestroy()
        {
            if (infoCanvasGroup != null) infoCanvasGroup.DOKill();
            if (skillCanvasGroup != null) skillCanvasGroup.DOKill();
            if (awakenCanvasGroup != null) awakenCanvasGroup.DOKill();
            if (runeCanvasGroup != null) runeCanvasGroup.DOKill();
            if (monsterRuneSlotsCanvasGroup != null) monsterRuneSlotsCanvasGroup.DOKill();
            if (runeInnerPanelCanvasGroup != null) runeInnerPanelCanvasGroup.DOKill();
            if (leftPanelCanvasGroup != null) leftPanelCanvasGroup.DOKill();
        }
    }
}
