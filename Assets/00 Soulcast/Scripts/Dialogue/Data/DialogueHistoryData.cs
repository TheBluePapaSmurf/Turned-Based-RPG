using System;
using System.Collections.Generic;

namespace Soulcast.DialogueSystem
{
    [Serializable]
    public class DialogueHistoryData
    {
        public List<string> completedDialogueIds = new List<string>();
        public List<DialogueChoiceRecord> choiceHistory = new List<DialogueChoiceRecord>();
        public Dictionary<string, int> dialogueEncounterCount = new Dictionary<string, int>();
        public Dictionary<string, string> customDialogueFlags = new Dictionary<string, string>();

        public bool HasCompletedDialogue(string dialogueId)
        {
            return completedDialogueIds.Contains(dialogueId);
        }

        public void MarkDialogueAsCompleted(string dialogueId)
        {
            if (!completedDialogueIds.Contains(dialogueId))
            {
                completedDialogueIds.Add(dialogueId);
            }

            if (dialogueEncounterCount.ContainsKey(dialogueId))
            {
                dialogueEncounterCount[dialogueId]++;
            }
            else
            {
                dialogueEncounterCount[dialogueId] = 1;
            }
        }

        public void RecordChoice(string dialogueId, int nodeId, int choiceIndex, string choiceText)
        {
            DialogueChoiceRecord record = new DialogueChoiceRecord
            {
                dialogueId = dialogueId,
                nodeId = nodeId,
                choiceIndex = choiceIndex,
                choiceText = choiceText,
                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            choiceHistory.Add(record);
        }

        public int GetEncounterCount(string dialogueId)
        {
            if (dialogueEncounterCount.ContainsKey(dialogueId))
            {
                return dialogueEncounterCount[dialogueId];
            }
            return 0;
        }

        public bool WasChoiceMade(string dialogueId, int nodeId, int choiceIndex)
        {
            return choiceHistory.Exists(record =>
                record.dialogueId == dialogueId &&
                record.nodeId == nodeId &&
                record.choiceIndex == choiceIndex
            );
        }

        public void SetCustomFlag(string flagName, string value)
        {
            customDialogueFlags[flagName] = value;
        }

        public string GetCustomFlag(string flagName, string defaultValue = "")
        {
            if (customDialogueFlags.ContainsKey(flagName))
            {
                return customDialogueFlags[flagName];
            }
            return defaultValue;
        }

        public bool HasCustomFlag(string flagName)
        {
            return customDialogueFlags.ContainsKey(flagName);
        }
    }

    [Serializable]
    public class DialogueChoiceRecord
    {
        public string dialogueId;
        public int nodeId;
        public int choiceIndex;
        public string choiceText;
        public string timestamp;
    }
}
