using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.DialogueSystem
{
    [Serializable]
    public class DialogueChoice
    {
        public string choiceText;
        public int targetNodeId = -1;
        public List<DialogueCondition> conditions = new List<DialogueCondition>();

        public bool endsDialogue = false;

        [Header("Optional Custom Actions")]
        public List<string> customActionFlags = new List<string>();

        public bool AreConditionsMet(DialogueHistoryData historyData)
        {
            if (conditions == null || conditions.Count == 0)
            {
                return true;
            }

            foreach (DialogueCondition condition in conditions)
            {
                if (!condition.Evaluate(historyData))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
