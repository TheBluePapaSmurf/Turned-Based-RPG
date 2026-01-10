using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.DialogueSystem
{
    [CreateAssetMenu(fileName = "New Dialogue", menuName = "Soul Casters/Dialogue System/Dialogue", order = 1)]
    public class Dialogue : ScriptableObject
    {
        public string dialogueId;

        [TextArea(2, 4)]
        public string dialogueDescription;

        public List<DialogueNode> nodes = new List<DialogueNode>();

        public int startNodeId = 0;

        public DialogueNode GetNodeById(int nodeId)
        {
            foreach (DialogueNode node in nodes)
            {
                if (node.nodeId == nodeId)
                {
                    return node;
                }
            }

            Debug.LogWarning($"Node with ID {nodeId} not found in dialogue '{dialogueId}'");
            return null;
        }

        public DialogueNode GetStartNode()
        {
            return GetNodeById(startNodeId);
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(dialogueId))
            {
                dialogueId = name;
            }

            HashSet<int> nodeIds = new HashSet<int>();
            foreach (DialogueNode node in nodes)
            {
                if (nodeIds.Contains(node.nodeId))
                {
                    Debug.LogWarning($"Duplicate node ID {node.nodeId} found in dialogue '{dialogueId}'");
                }
                nodeIds.Add(node.nodeId);
            }
        }
    }
}
