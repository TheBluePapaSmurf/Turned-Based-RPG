using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PixelCrushers;
using PixelCrushers.QuestMachine;

namespace Soulcast.UI.InGameMenu.Panels
{
    /// <summary>
    /// Main quest panel with three tabs: Daily Quests, Quests, and Achievements.
    /// Extends TabbedMenuPanel to reuse the existing tab system.
    /// </summary>
    public class QuestPanel : TabbedMenuPanel
    {
        public enum QuestTabType
        {
            DailyQuests,
            Quests,
            Achievements
        }

        /// <summary>
        /// Quest Machine group names used to categorize quests into tabs.
        /// Must match the "Group" field set on Quest assets in Quest Machine.
        /// </summary>
        private const string DAILY_QUEST_GROUP = "Daily";
        private const string ACHIEVEMENT_GROUP = "Achievement";

        [Header("Quest Panel References")]
        [SerializeField] private QuestJournal questJournal;

        [Header("Quest Row Prefab")]
        [SerializeField] private GameObject questRowPrefab;

        [Header("Tab Content Containers")]
        [SerializeField] private Transform dailyQuestContainer;
        [SerializeField] private Transform questContainer;
        [SerializeField] private Transform achievementContainer;

        [Header("Empty State Messages")]
        [SerializeField] private GameObject dailyEmptyMessage;
        [SerializeField] private GameObject questEmptyMessage;
        [SerializeField] private GameObject achievementEmptyMessage;

        [Header("Quest Detail Popup")]
        [SerializeField] private QuestDetailPopup questDetailPopup;

        private readonly List<QuestRowUI> activeRows = new List<QuestRowUI>();

        protected override void OnOpen()
        {
            base.OnOpen();
            FindQuestJournal();
            RefreshAllTabs();
        }

        protected override void OnTabSelected(int tabIndex)
        {
            base.OnTabSelected(tabIndex);
            RefreshAllTabs();
        }

        protected override void OnRefresh()
        {
            base.OnRefresh();
            RefreshAllTabs();
        }

        /// <summary>
        /// Finds the QuestJournal on the player if not assigned in the Inspector.
        /// </summary>
        private void FindQuestJournal()
        {
            if (questJournal != null) return;

            questJournal = FindFirstObjectByType<QuestJournal>();

            if (questJournal == null)
            {
                Debug.LogWarning("[QuestPanel] QuestJournal not found in scene.");
            }
        }

        /// <summary>
        /// Refreshes all three tab contents with current quest data.
        /// </summary>
        private void RefreshAllTabs()
        {
            if (questJournal == null)
            {
                FindQuestJournal();
                if (questJournal == null) return;
            }

            List<Quest> allQuests = questJournal.questList;

            var dailyQuests = new List<Quest>();
            var worldQuests = new List<Quest>();
            var achievements = new List<Quest>();

            foreach (Quest quest in allQuests)
            {
                if (quest == null) continue;

                QuestState state = quest.GetState();

                // Only show active or successful (completable) quests
                if (state != QuestState.Active && state != QuestState.Successful) continue;

                string groupName = StringField.GetStringValue(quest.group);

                if (string.Equals(groupName, DAILY_QUEST_GROUP, System.StringComparison.OrdinalIgnoreCase))
                {
                    dailyQuests.Add(quest);
                }
                else if (string.Equals(groupName, ACHIEVEMENT_GROUP, System.StringComparison.OrdinalIgnoreCase))
                {
                    achievements.Add(quest);
                }
                else
                {
                    worldQuests.Add(quest);
                }
            }

            PopulateTab(dailyQuestContainer, dailyQuests, QuestTabType.DailyQuests);
            PopulateTab(questContainer, worldQuests, QuestTabType.Quests);
            PopulateTab(achievementContainer, achievements, QuestTabType.Achievements);

            SetEmptyMessageVisibility(dailyEmptyMessage, dailyQuests.Count == 0);
            SetEmptyMessageVisibility(questEmptyMessage, worldQuests.Count == 0);
            SetEmptyMessageVisibility(achievementEmptyMessage, achievements.Count == 0);
        }

        /// <summary>
        /// Populates a tab container with quest row instances.
        /// </summary>
        private void PopulateTab(Transform container, List<Quest> quests, QuestTabType tabType)
        {
            if (container == null) return;

            ClearContainer(container);

            foreach (Quest quest in quests)
            {
                GameObject rowObject = Instantiate(questRowPrefab, container);
                QuestRowUI row = rowObject.GetComponent<QuestRowUI>();

                if (row != null)
                {
                    bool showCompleteButton = tabType != QuestTabType.Quests;
                    bool isCompletable = quest.GetState() == QuestState.Successful;

                    row.Initialize(quest, showCompleteButton, isCompletable, OnQuestRowClicked, OnCompleteClicked);
                    activeRows.Add(row);
                }
            }
        }

        /// <summary>
        /// Clears all child objects from a container.
        /// </summary>
        private void ClearContainer(Transform container)
        {
            for (int i = container.childCount - 1; i >= 0; i--)
            {
                Destroy(container.GetChild(i).gameObject);
            }

            activeRows.Clear();
        }

        /// <summary>
        /// Shows or hides the empty state message.
        /// </summary>
        private void SetEmptyMessageVisibility(GameObject emptyMessage, bool visible)
        {
            if (emptyMessage != null)
            {
                emptyMessage.SetActive(visible);
            }
        }

        /// <summary>
        /// Called when a quest row is clicked. Opens the detail popup.
        /// </summary>
        private void OnQuestRowClicked(Quest quest)
        {
            if (questDetailPopup != null && quest != null)
            {
                questDetailPopup.Show(quest);
            }
        }

        /// <summary>
        /// Called when the complete button on a quest row is clicked.
        /// Sets the quest state to Successful completion.
        /// </summary>
        private void OnCompleteClicked(Quest quest)
        {
            if (quest == null) return;

            if (quest.GetState() == QuestState.Successful)
            {
                quest.SetState(QuestState.Successful);
                Debug.Log($"[QuestPanel] Quest '{StringField.GetStringValue(quest.title)}' completed.");
                RefreshAllTabs();
            }
            else
            {
                Debug.Log($"[QuestPanel] Quest '{StringField.GetStringValue(quest.title)}' is not yet completable.");
            }
        }
    }
}
