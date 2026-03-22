using UnityEngine;
using PixelCrushers;
using PixelCrushers.QuestMachine;

namespace Soulcast.UI.InGameMenu.Panels
{
    /// <summary>
    /// Creates example quests for testing the quest UI.
    /// Generates one Daily Quest, one Open World Quest, and one Achievement quest
    /// using Quest Machine's QuestBuilder API.
    /// Attach to a GameObject with a QuestJournal or QuestListContainer.
    /// </summary>
    public class ExampleQuestSetup : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Automatically create example quests on Start")]
        [SerializeField] private bool createOnStart = true;

        [Tooltip("The QuestJournal to add quests to. If null, searches for one in the scene.")]
        [SerializeField] private QuestJournal targetJournal;

        [Header("Optional Quest Giver (for Open World quest)")]
        [Tooltip("If set, the Open World quest will require returning to this QuestGiver to complete.")]
        [SerializeField] private QuestGiver worldQuestGiver;

        private void Start()
        {
            if (!createOnStart) return;

            if (targetJournal == null)
            {
                targetJournal = FindFirstObjectByType<QuestJournal>();
            }

            if (targetJournal == null)
            {
                Debug.LogWarning("[ExampleQuestSetup] No QuestJournal found. Cannot create example quests.");
                return;
            }

            CreateDailyQuest();
            CreateOpenWorldQuest();
            CreateAchievementQuest();

            Debug.Log("[ExampleQuestSetup] Example quests created successfully.");
        }

        /// <summary>
        /// Creates a daily quest: "Defeat 3 Enemies".
        /// Group is set to "Daily" so the QuestPanel categorizes it in the Daily tab.
        /// </summary>
        public void CreateDailyQuest()
        {
            var builder = new QuestBuilder("DailyDefeatEnemies", "DailyDefeatEnemies", "Defeat 3 Enemies");

            builder.quest.group = new StringField("Daily");
            builder.quest.isTrackable = true;
            builder.quest.showInTrackHUD = true;
            builder.quest.isAbandonable = false;

            // Set reward tags for UI display
            builder.quest.tagDictionary.SetTag("GoldReward", "150");
            builder.quest.tagDictionary.SetTag("XPReward", "50");

            // Add quest description for Active state
            AddStateContent(builder, QuestState.Active, QuestContentCategory.Journal,
                "Defeat 3 enemies in combat today.");
            AddStateContent(builder, QuestState.Active, QuestContentCategory.HUD,
                "Daily: {#enemies}/3 enemies defeated");
            AddStateContent(builder, QuestState.Successful, QuestContentCategory.Journal,
                "You defeated 3 enemies today. Well done!");

            // Add a counter for enemy defeats
            var counter = builder.AddCounter("enemies", 0, 0, 3, false, QuestCounterUpdateMode.Messages);
            var messageEvent = new QuestCounterMessageEvent(
                null,
                new StringField("Defeated"),
                new StringField("Enemy"),
                QuestCounterMessageEvent.Operation.ModifyByLiteralValue, 1);
            counter.messageEventList.Add(messageEvent);

            // Condition node: defeat 3 enemies
            var conditionNode = builder.AddConditionNode(
                builder.GetStartNode(), "DefeatCondition", "Defeat Enemies", ConditionCountMode.All);
            builder.AddCounterCondition(conditionNode, "enemies", CounterValueConditionMode.AtLeast, 3);

            AddNodeStateContent(builder, conditionNode, QuestNodeState.Active, QuestContentCategory.Journal,
                "Defeat 3 enemies in combat.");
            AddNodeStateContent(builder, conditionNode, QuestNodeState.Active, QuestContentCategory.HUD,
                "{#enemies}/3 enemies defeated");

            // Success node directly after condition (Daily quests auto-complete)
            builder.AddSuccessNode(conditionNode);

            Quest quest = builder.ToQuest();
            targetJournal.AddQuest(quest);
            quest.SetState(QuestState.Active);

            Debug.Log("[ExampleQuestSetup] Daily quest 'Defeat 3 Enemies' created.");
        }

        /// <summary>
        /// Creates an open world quest: "Gather 5 Soul Fragments".
        /// Group is left empty so the QuestPanel categorizes it in the Quests tab.
        /// Requires returning to the quest giver to complete.
        /// </summary>
        public void CreateOpenWorldQuest()
        {
            var builder = new QuestBuilder("GatherSoulFragments", "GatherSoulFragments", "Gather Soul Fragments");

            // No group = world quest (default Quests tab)
            builder.quest.isTrackable = true;
            builder.quest.showInTrackHUD = true;
            builder.quest.isAbandonable = true;

            builder.quest.tagDictionary.SetTag("GoldReward", "500");
            builder.quest.tagDictionary.SetTag("XPReward", "200");
            builder.quest.tagDictionary.SetTag("ItemReward", "Mystic Rune x1");

            AddStateContent(builder, QuestState.Active, QuestContentCategory.Journal,
                "A mysterious sage needs soul fragments for a ritual. Gather 5 from defeated monsters.");
            AddStateContent(builder, QuestState.Active, QuestContentCategory.HUD,
                "Soul Fragments: {#fragments}/5");
            AddStateContent(builder, QuestState.Successful, QuestContentCategory.Journal,
                "You gathered the soul fragments and returned them to the sage.");

            // Counter for soul fragments
            var counter = builder.AddCounter("fragments", 0, 0, 5, false, QuestCounterUpdateMode.Messages);
            var messageEvent = new QuestCounterMessageEvent(
                null,
                new StringField("Collected"),
                new StringField("SoulFragment"),
                QuestCounterMessageEvent.Operation.ModifyByLiteralValue, 1);
            counter.messageEventList.Add(messageEvent);

            // Condition node: gather 5 fragments
            var conditionNode = builder.AddConditionNode(
                builder.GetStartNode(), "GatherCondition", "Gather Fragments", ConditionCountMode.All);
            builder.AddCounterCondition(conditionNode, "fragments", CounterValueConditionMode.AtLeast, 5);

            AddNodeStateContent(builder, conditionNode, QuestNodeState.Active, QuestContentCategory.Journal,
                "Gather 5 Soul Fragments from defeated monsters.");
            AddNodeStateContent(builder, conditionNode, QuestNodeState.Active, QuestContentCategory.HUD,
                "{#fragments}/5 Soul Fragments");

            // Return-to-quest-giver node (requires player to walk back to the NPC)
            if (worldQuestGiver != null)
            {
                var returnNode = builder.AddDiscussQuestNode(
                    conditionNode, QuestMessageParticipant.QuestGiver, worldQuestGiver.id);

                AddNodeStateContent(builder, returnNode, QuestNodeState.Active, QuestContentCategory.Journal,
                    "Return to the Sage to deliver the Soul Fragments.");
                AddNodeStateContent(builder, returnNode, QuestNodeState.Active, QuestContentCategory.HUD,
                    "Return to Sage");
                AddNodeStateContent(builder, returnNode, QuestNodeState.True, QuestContentCategory.Journal,
                    "You delivered the Soul Fragments. The sage rewards you handsomely.");

                // Set quest indicator on quest giver
                var indicatorAction = builder.CreateSetIndicatorAction(
                    builder.quest.id, worldQuestGiver.id, QuestIndicatorState.Talk);
                returnNode.GetStateInfo(QuestNodeState.Active).actionList.Add(indicatorAction);

                var clearIndicator = builder.CreateSetIndicatorAction(
                    builder.quest.id, worldQuestGiver.id, QuestIndicatorState.None);
                returnNode.GetStateInfo(QuestNodeState.True).actionList.Add(clearIndicator);

                builder.AddSuccessNode(returnNode);
            }
            else
            {
                // Fallback: no quest giver assigned, auto-complete after gathering
                Debug.LogWarning("[ExampleQuestSetup] No QuestGiver assigned for world quest. Quest will auto-complete.");
                builder.AddSuccessNode(conditionNode);
            }

            Quest quest = builder.ToQuest();
            targetJournal.AddQuest(quest);
            quest.SetState(QuestState.Active);

            Debug.Log("[ExampleQuestSetup] World quest 'Gather Soul Fragments' created.");
        }

        /// <summary>
        /// Creates an achievement quest: "Win Your First Battle".
        /// Group is set to "Achievement" so the QuestPanel categorizes it in the Achievements tab.
        /// </summary>
        public void CreateAchievementQuest()
        {
            var builder = new QuestBuilder("FirstVictory", "FirstVictory", "First Victory");

            builder.quest.group = new StringField("Achievement");
            builder.quest.isTrackable = false;
            builder.quest.showInTrackHUD = false;
            builder.quest.isAbandonable = false;

            builder.quest.tagDictionary.SetTag("GoldReward", "100");
            builder.quest.tagDictionary.SetTag("XPReward", "25");

            AddStateContent(builder, QuestState.Active, QuestContentCategory.Journal,
                "Win your first combat battle to prove your worth.");
            AddStateContent(builder, QuestState.Successful, QuestContentCategory.Journal,
                "You won your first battle! A true Soul Caster in the making.");

            // Counter for battle wins
            var counter = builder.AddCounter("wins", 0, 0, 1, false, QuestCounterUpdateMode.Messages);
            var messageEvent = new QuestCounterMessageEvent(
                null,
                new StringField("Won"),
                new StringField("Battle"),
                QuestCounterMessageEvent.Operation.ModifyByLiteralValue, 1);
            counter.messageEventList.Add(messageEvent);

            // Condition node: win 1 battle
            var conditionNode = builder.AddConditionNode(
                builder.GetStartNode(), "WinCondition", "Win Battle", ConditionCountMode.All);
            builder.AddCounterCondition(conditionNode, "wins", CounterValueConditionMode.AtLeast, 1);

            AddNodeStateContent(builder, conditionNode, QuestNodeState.Active, QuestContentCategory.Journal,
                "Win a combat battle.");
            AddNodeStateContent(builder, conditionNode, QuestNodeState.Active, QuestContentCategory.HUD,
                "Win 1 battle");

            // Achievement auto-completes (no return to NPC needed)
            builder.AddSuccessNode(conditionNode);

            Quest quest = builder.ToQuest();
            targetJournal.AddQuest(quest);
            quest.SetState(QuestState.Active);

            Debug.Log("[ExampleQuestSetup] Achievement 'First Victory' created.");
        }

        /// <summary>
        /// Helper to add content to a quest state.
        /// </summary>
        private void AddStateContent(QuestBuilder builder, QuestState state,
            QuestContentCategory category, string text)
        {
            var contentList = builder.quest.GetStateInfo(state).GetContentList(category);
            builder.AddContents(contentList, builder.CreateBodyContent(text));
        }

        /// <summary>
        /// Helper to add content to a quest node state.
        /// </summary>
        private void AddNodeStateContent(QuestBuilder builder, QuestNode node,
            QuestNodeState nodeState, QuestContentCategory category, string text)
        {
            var contentList = node.GetStateInfo(nodeState).GetContentList(category);
            builder.AddContents(contentList, builder.CreateBodyContent(text));
        }
    }
}
