using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PixelCrushers;
using PixelCrushers.QuestMachine;

namespace Soulcast.UI.InGameMenu.Panels
{
    /// <summary>
    /// Represents a single quest row in the quest list.
    /// Shows quest name, reward summary, progress, and an optional complete button.
    /// Clicking the row opens the quest detail popup.
    /// </summary>
    public class QuestRowUI : MonoBehaviour
    {
        [Header("Row Elements")]
        [SerializeField] private TextMeshProUGUI questNameText;
        [SerializeField] private TextMeshProUGUI rewardText;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private Image questIcon;
        [SerializeField] private Button rowButton;
        [SerializeField] private Button completeButton;
        [SerializeField] private GameObject completeButtonObject;

        [Header("Visual States")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color normalColor = new Color(0.15f, 0.15f, 0.2f, 0.9f);
        [SerializeField] private Color completableColor = new Color(0.1f, 0.3f, 0.1f, 0.9f);

        private Quest cachedQuest;
        private Action<Quest> onRowClicked;
        private Action<Quest> onCompleteClicked;

        /// <summary>
        /// Sets up the row with quest data and callbacks.
        /// </summary>
        public void Initialize(Quest quest, bool showCompleteButton, bool isCompletable,
            Action<Quest> rowClickCallback, Action<Quest> completeCallback)
        {
            cachedQuest = quest;
            onRowClicked = rowClickCallback;
            onCompleteClicked = completeCallback;

            SetupQuestInfo(quest);
            SetupCompleteButton(showCompleteButton, isCompletable);
            SetupRowButton();
            UpdateVisualState(isCompletable);
        }

        /// <summary>
        /// Populates the row with quest name, icon, rewards, and progress.
        /// </summary>
        private void SetupQuestInfo(Quest quest)
        {
            string questTitle = StringField.GetStringValue(quest.title);

            if (questNameText != null)
            {
                questNameText.text = questTitle;
            }

            if (questIcon != null)
            {
                if (quest.icon != null)
                {
                    questIcon.sprite = quest.icon;
                    questIcon.gameObject.SetActive(true);
                }
                else
                {
                    questIcon.gameObject.SetActive(false);
                }
            }

            if (rewardText != null)
            {
                rewardText.text = BuildRewardSummary(quest);
            }

            if (progressText != null)
            {
                progressText.text = BuildProgressText(quest);
            }
        }

        /// <summary>
        /// Builds a short reward summary from the quest's counter values.
        /// </summary>
        private string BuildRewardSummary(Quest quest)
        {
            // Quest Machine stores rewards in the quest's success state actions.
            // For a simple display, we check for common tag-based reward values.
            var tagDict = quest.tagDictionary;

            string rewardSummary = "";

            string goldReward = tagDict.GetTagValue("GoldReward", "");
            string xpReward = tagDict.GetTagValue("XPReward", "");

            if (!string.IsNullOrEmpty(goldReward))
            {
                rewardSummary += $"{goldReward} Gold";
            }

            if (!string.IsNullOrEmpty(xpReward))
            {
                if (rewardSummary.Length > 0) rewardSummary += " | ";
                rewardSummary += $"{xpReward} XP";
            }

            if (string.IsNullOrEmpty(rewardSummary))
            {
                rewardSummary = "Rewards available";
            }

            return rewardSummary;
        }

        /// <summary>
        /// Builds a progress string from the quest's counter values.
        /// Example: "3/5 Orcs defeated"
        /// </summary>
        private string BuildProgressText(Quest quest)
        {
            if (quest.GetState() == QuestState.Successful)
            {
                return "Complete!";
            }

            // Gather progress from quest counters
            if (quest.counterList != null && quest.counterList.Count > 0)
            {
                var counter = quest.counterList[0];
                int currentValue = counter.currentValue;
                int maxValue = counter.maxValue;
                string counterName = StringField.GetStringValue(counter.name);

                return $"{currentValue}/{maxValue} {counterName}";
            }

            return "In Progress";
        }

        /// <summary>
        /// Configures the complete button visibility and interactability.
        /// </summary>
        private void SetupCompleteButton(bool showCompleteButton, bool isCompletable)
        {
            if (completeButtonObject != null)
            {
                completeButtonObject.SetActive(showCompleteButton);
            }

            if (completeButton != null)
            {
                completeButton.interactable = isCompletable;
                completeButton.onClick.RemoveAllListeners();
                completeButton.onClick.AddListener(() => onCompleteClicked?.Invoke(cachedQuest));
            }
        }

        /// <summary>
        /// Sets up the row button click to open the detail popup.
        /// </summary>
        private void SetupRowButton()
        {
            if (rowButton != null)
            {
                rowButton.onClick.RemoveAllListeners();
                rowButton.onClick.AddListener(() => onRowClicked?.Invoke(cachedQuest));
            }
        }

        /// <summary>
        /// Updates the row's visual appearance based on completability.
        /// </summary>
        private void UpdateVisualState(bool isCompletable)
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = isCompletable ? completableColor : normalColor;
            }
        }

        private void OnDestroy()
        {
            if (rowButton != null) rowButton.onClick.RemoveAllListeners();
            if (completeButton != null) completeButton.onClick.RemoveAllListeners();
        }
    }
}
