using System;
using UnityEngine;

namespace Soulcast.DialogueSystem
{
    [Serializable]
    public class DialogueCondition
    {
        public ConditionType conditionType;

        [Header("Dialogue Completion Condition")]
        public string requiredDialogueId;

        [Header("Encounter Count Condition")]
        public string dialogueIdToCheck;
        public ComparisonOperator comparisonOperator;
        public int encounterCountThreshold;

        [Header("Choice Condition")]
        public string choiceDialogueId;
        public int choiceNodeId;
        public int choiceIndexRequired;

        [Header("Custom Flag Condition")]
        public string customFlagName;
        public string expectedFlagValue;

        public bool invertCondition = false;

        public bool Evaluate(DialogueHistoryData historyData)
        {
            bool result = false;

            switch (conditionType)
            {
                case ConditionType.DialogueCompleted:
                    result = historyData.HasCompletedDialogue(requiredDialogueId);
                    break;

                case ConditionType.DialogueNotCompleted:
                    result = !historyData.HasCompletedDialogue(requiredDialogueId);
                    break;

                case ConditionType.EncounterCount:
                    int encounterCount = historyData.GetEncounterCount(dialogueIdToCheck);
                    result = CompareValues(encounterCount, encounterCountThreshold, comparisonOperator);
                    break;

                case ConditionType.ChoiceMade:
                    result = historyData.WasChoiceMade(choiceDialogueId, choiceNodeId, choiceIndexRequired);
                    break;

                case ConditionType.CustomFlag:
                    string flagValue = historyData.GetCustomFlag(customFlagName);
                    result = flagValue == expectedFlagValue;
                    break;

                case ConditionType.FirstEncounter:
                    result = historyData.GetEncounterCount(dialogueIdToCheck) == 0;
                    break;

                case ConditionType.Always:
                    result = true;
                    break;
            }

            return invertCondition ? !result : result;
        }

        private bool CompareValues(int actualValue, int thresholdValue, ComparisonOperator op)
        {
            switch (op)
            {
                case ComparisonOperator.Equals:
                    return actualValue == thresholdValue;
                case ComparisonOperator.NotEquals:
                    return actualValue != thresholdValue;
                case ComparisonOperator.GreaterThan:
                    return actualValue > thresholdValue;
                case ComparisonOperator.LessThan:
                    return actualValue < thresholdValue;
                case ComparisonOperator.GreaterThanOrEqual:
                    return actualValue >= thresholdValue;
                case ComparisonOperator.LessThanOrEqual:
                    return actualValue <= thresholdValue;
                default:
                    return false;
            }
        }
    }

    public enum ConditionType
    {
        Always,
        FirstEncounter,
        DialogueCompleted,
        DialogueNotCompleted,
        EncounterCount,
        ChoiceMade,
        CustomFlag
    }

    public enum ComparisonOperator
    {
        Equals,
        NotEquals,
        GreaterThan,
        LessThan,
        GreaterThanOrEqual,
        LessThanOrEqual
    }
}
