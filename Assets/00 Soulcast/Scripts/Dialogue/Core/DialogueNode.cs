using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.DialogueSystem
{
    [Serializable]
    public class DialogueNode
    {
        public int nodeId;

        [TextArea(3, 6)]
        public string dialogueText;

        public string speakerName;

        public AudioClip voiceOverClip;

        public List<DialogueChoice> choices = new List<DialogueChoice>();

        public List<DialogueCondition> nodeConditions = new List<DialogueCondition>();

        public bool isEndNode = false;
        
        [Tooltip("Voor lineaire dialogen: ID van de volgende node als er geen choices zijn. -1 = geen auto-advance")]
        public int nextNodeId = -1;

        [SerializeField, HideInInspector]
        public Vector2 editorPosition;

        public bool AreConditionsMet(DialogueHistoryData historyData)
        {
            if (nodeConditions == null || nodeConditions.Count == 0)
            {
                return true;
            }

            foreach (DialogueCondition condition in nodeConditions)
            {
                if (!condition.Evaluate(historyData))
                {
                    return false;
                }
            }

            return true;
        }

        public List<DialogueChoice> GetAvailableChoices(DialogueHistoryData historyData)
        {
            List<DialogueChoice> availableChoices = new List<DialogueChoice>();

            foreach (DialogueChoice choice in choices)
            {
                if (choice.AreConditionsMet(historyData))
                {
                    availableChoices.Add(choice);
                }
            }

            return availableChoices;
        }
    }
}
