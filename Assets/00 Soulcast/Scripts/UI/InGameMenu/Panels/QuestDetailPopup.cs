using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using PixelCrushers;
using PixelCrushers.QuestMachine;

namespace Soulcast.UI.InGameMenu.Panels
{
    /// <summary>
    /// Popup that shows detailed information about a selected quest.
    /// Includes quest title, description, objectives, rewards, and quest giver info.
    /// </summary>
    public class QuestDetailPopup : MonoBehaviour
    {
        [Header("Popup Container")]
        [SerializeField] private GameObject popupRoot;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Quest Info")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private Image questIconImage;

        [Header("Objectives")]
        [SerializeField] private Transform objectivesContainer;
        [SerializeField] private GameObject objectiveRowPrefab;

        [Header("Rewards")]
        [SerializeField] private TextMeshProUGUI rewardsText;

        [Header("Quest Giver")]
        [SerializeField] private TextMeshProUGUI questGiverText;

        [Header("Status")]
        [SerializeField] private TextMeshProUGUI statusText;

        [Header("Buttons")]
        [SerializeField] private Button closeButton;
        [SerializeField] private Button trackButton;
        [SerializeField] private Button abandonButton;

        [Header("Animation")]
        [SerializeField] private float fadeInDuration = 0.2f;
        [SerializeField] private float fadeOutDuration = 0.15f;

        private Quest currentQuest;

        private void Awake()
        {
            if (canvasGroup == null && popupRoot != null)
            {
                canvasGroup = popupRoot.GetComponent<CanvasGroup>();
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
            }

            if (trackButton != null)
            {
                trackButton.onClick.AddListener(ToggleTracking);
            }

            if (abandonButton != null)
            {
                abandonButton.onClick.AddListener(AbandonQuest);
            }

            if (popupRoot != null)
            {
                popupRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Shows the popup with detailed quest information.
        /// </summary>
        public void Show(Quest quest)
        {
            if (quest == null) return;

            currentQuest = quest;
            PopulateQuestDetails(quest);

            popupRoot.SetActive(true);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = true;

                canvasGroup.DOFade(1f, fadeInDuration)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
                    .OnComplete(() =>
                    {
                        canvasGroup.interactable = true;
                    });
            }
        }

        /// <summary>
        /// Hides the popup with a fade-out animation.
        /// </summary>
        public void Hide()
        {
            if (canvasGroup != null)
            {
                canvasGroup.interactable = false;

                canvasGroup.DOFade(0f, fadeOutDuration)
                    .SetEase(Ease.InQuad)
                    .SetUpdate(true)
                    .OnComplete(() =>
                    {
                        popupRoot.SetActive(false);
                    });
            }
            else
            {
                popupRoot.SetActive(false);
            }

            currentQuest = null;
        }

        /// <summary>
        /// Fills all UI fields with quest data.
        /// </summary>
        private void PopulateQuestDetails(Quest quest)
        {
            string questTitle = StringField.GetStringValue(quest.title);

            if (titleText != null)
            {
                titleText.text = questTitle;
            }

            if (descriptionText != null)
            {
                descriptionText.text = GetQuestDescription(quest);
            }

            if (questIconImage != null)
            {
                if (quest.icon != null)
                {
                    questIconImage.sprite = quest.icon;
                    questIconImage.gameObject.SetActive(true);
                }
                else
                {
                    questIconImage.gameObject.SetActive(false);
                }
            }

            PopulateObjectives(quest);
            PopulateRewards(quest);
            PopulateQuestGiver(quest);
            PopulateStatus(quest);
            UpdateButtonStates(quest);
        }

        /// <summary>
        /// Extracts the description from the quest's active state content.
        /// </summary>
        private string GetQuestDescription(Quest quest)
        {
            QuestState state = quest.GetState();
            int stateIndex = (int)state;

            if (quest.stateInfoList != null && stateIndex < quest.stateInfoList.Count)
            {
                QuestStateInfo stateInfo = quest.stateInfoList[stateIndex];

                if (stateInfo != null)
                {
                    List<QuestContent> journalContent = stateInfo.GetContentList(QuestContentCategory.Journal);

                    if (journalContent != null)
                    {
                        string description = "";

                        foreach (var content in journalContent)
                        {
                            string contentText = content.runtimeText;
                            if (!string.IsNullOrEmpty(contentText))
                            {
                                if (description.Length > 0) description += "\n";
                                description += contentText;
                            }
                        }

                        if (!string.IsNullOrEmpty(description))
                        {
                            return description;
                        }
                    }
                }
            }

            return "No description available.";
        }

        /// <summary>
        /// Populates the objectives list from quest nodes.
        /// </summary>
        private void PopulateObjectives(Quest quest)
        {
            if (objectivesContainer == null) return;

            // Clear existing objectives
            for (int i = objectivesContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(objectivesContainer.GetChild(i).gameObject);
            }

            if (quest.nodeList == null) return;

            foreach (QuestNode node in quest.nodeList)
            {
                if (node == null) continue;

                QuestNodeState nodeState = node.GetState();

                // Only show active or completed objectives (skip start/end nodes)
                if (nodeState == QuestNodeState.Inactive) continue;

                string nodeName = StringField.GetStringValue(node.id);
                if (string.IsNullOrEmpty(nodeName) || nodeName == "Start" || nodeName == "Success"
                    || nodeName == "Failure") continue;

                if (objectiveRowPrefab != null)
                {
                    GameObject objectiveRow = Instantiate(objectiveRowPrefab, objectivesContainer);
                    QuestObjectiveRowUI objectiveUI = objectiveRow.GetComponent<QuestObjectiveRowUI>();

                    if (objectiveUI != null)
                    {
                        string objectiveText = GetNodeDescription(node);
                        bool isComplete = nodeState == QuestNodeState.True;
                        objectiveUI.Initialize(objectiveText, isComplete);
                    }
                }
            }
        }

        /// <summary>
        /// Gets a readable description from a quest node's active state content.
        /// </summary>
        private string GetNodeDescription(QuestNode node)
        {
            QuestNodeState state = node.GetState();
            int stateIndex = (int)state;

            if (node.stateInfoList != null && stateIndex < node.stateInfoList.Count)
            {
                var stateInfo = node.stateInfoList[stateIndex];

                if (stateInfo != null)
                {
                    List<QuestContent> journalContent = stateInfo.GetContentList(QuestContentCategory.Journal);

                    if (journalContent != null)
                    {
                        foreach (var content in journalContent)
                        {
                            string text = content.runtimeText;
                            if (!string.IsNullOrEmpty(text)) return text;
                        }
                    }
                }
            }

            return StringField.GetStringValue(node.id);
        }

        /// <summary>
        /// Populates reward text from quest tag dictionary.
        /// </summary>
        private void PopulateRewards(Quest quest)
        {
            if (rewardsText == null) return;

            var tagDict = quest.tagDictionary;
            List<string> rewards = new List<string>();

            string goldReward = tagDict.GetTagValue("GoldReward", "");
            string xpReward = tagDict.GetTagValue("XPReward", "");
            string itemReward = tagDict.GetTagValue("ItemReward", "");

            if (!string.IsNullOrEmpty(goldReward)) rewards.Add($"{goldReward} Gold");
            if (!string.IsNullOrEmpty(xpReward)) rewards.Add($"{xpReward} XP");
            if (!string.IsNullOrEmpty(itemReward)) rewards.Add(itemReward);

            rewardsText.text = rewards.Count > 0
                ? string.Join("\n", rewards)
                : "No rewards specified.";
        }

        /// <summary>
        /// Shows who gave this quest.
        /// </summary>
        private void PopulateQuestGiver(Quest quest)
        {
            if (questGiverText == null) return;

            string giverId = StringField.GetStringValue(quest.questGiverID);

            questGiverText.text = !string.IsNullOrEmpty(giverId)
                ? $"Quest Giver: {giverId}"
                : "Quest Giver: Unknown";
        }

        /// <summary>
        /// Shows the current quest status.
        /// </summary>
        private void PopulateStatus(Quest quest)
        {
            if (statusText == null) return;

            QuestState state = quest.GetState();

            statusText.text = state switch
            {
                QuestState.Active => "In Progress",
                QuestState.Successful => "Ready to Complete",
                QuestState.Failed => "Failed",
                QuestState.Abandoned => "Abandoned",
                QuestState.WaitingToStart => "Not Started",
                _ => state.ToString()
            };
        }

        /// <summary>
        /// Configures button visibility based on quest properties.
        /// </summary>
        private void UpdateButtonStates(Quest quest)
        {
            if (trackButton != null)
            {
                trackButton.gameObject.SetActive(quest.isTrackable);
            }

            if (abandonButton != null)
            {
                abandonButton.gameObject.SetActive(quest.isAbandonable);
            }
        }

        /// <summary>
        /// Toggles quest tracking in the HUD.
        /// </summary>
        private void ToggleTracking()
        {
            if (currentQuest == null) return;

            currentQuest.showInTrackHUD = !currentQuest.showInTrackHUD;
            Debug.Log($"[QuestDetailPopup] Tracking '{StringField.GetStringValue(currentQuest.title)}': {currentQuest.showInTrackHUD}");
        }

        /// <summary>
        /// Abandons the current quest.
        /// </summary>
        private void AbandonQuest()
        {
            if (currentQuest == null || !currentQuest.isAbandonable) return;

            currentQuest.SetState(QuestState.Abandoned);
            Debug.Log($"[QuestDetailPopup] Quest '{StringField.GetStringValue(currentQuest.title)}' abandoned.");
            Hide();
        }

        private void OnDestroy()
        {
            if (closeButton != null) closeButton.onClick.RemoveAllListeners();
            if (trackButton != null) trackButton.onClick.RemoveAllListeners();
            if (abandonButton != null) abandonButton.onClick.RemoveAllListeners();
            if (canvasGroup != null) canvasGroup.DOKill();
        }
    }
}
