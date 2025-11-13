#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Soulcast.DialogueSystem.Editor
{
    public class DialogueSearchWindow : ScriptableObject, ISearchWindowProvider
    {
        private DialogueGraphView graphView;
        private EditorWindow window;

        public void Initialize(DialogueGraphView graphView, EditorWindow window)
        {
            this.graphView = graphView;
            this.window = window;
        }

        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext context)
        {
            List<SearchTreeEntry> tree = new List<SearchTreeEntry>
            {
                new SearchTreeGroupEntry(new GUIContent("Create Node"), 0),
                new SearchTreeEntry(new GUIContent("Dialogue Node"))
                {
                    level = 1,
                    userData = "dialogue_node"
                },
                new SearchTreeEntry(new GUIContent("Start Node"))
                {
                    level = 1,
                    userData = "start_node"
                },
                new SearchTreeEntry(new GUIContent("End Node"))
                {
                    level = 1,
                    userData = "end_node"
                }
            };

            return tree;
        }

        public bool OnSelectEntry(SearchTreeEntry searchTreeEntry, SearchWindowContext context)
        {
            Vector2 worldMousePosition = window.rootVisualElement.ChangeCoordinatesTo(
                window.rootVisualElement.parent,
                context.screenMousePosition - window.position.position
            );

            Vector2 localMousePosition = graphView.contentViewContainer.WorldToLocal(worldMousePosition);

            string nodeType = searchTreeEntry.userData as string;

            DialogueNodeView newNodeView = graphView.CreateNode(localMousePosition, searchTreeEntry.name);

            if (newNodeView == null)
            {
                return false;
            }

            if (nodeType == "start_node")
            {
                newNodeView.DialogueNode.speakerName = "Narrator";
                newNodeView.DialogueNode.dialogueText = "This is the start of the dialogue.";
                newNodeView.title = "START";

                if (graphView.TargetDialogue != null)
                {
                    graphView.TargetDialogue.startNodeId = newNodeView.DialogueNode.nodeId;
                    EditorUtility.SetDirty(graphView.TargetDialogue);
                }
            }
            else if (nodeType == "end_node")
            {
                newNodeView.DialogueNode.isEndNode = true;
                newNodeView.DialogueNode.speakerName = "End";
                newNodeView.DialogueNode.dialogueText = "[Dialogue ends here]";
                newNodeView.title = "END";
                EditorUtility.SetDirty(graphView.TargetDialogue);
            }

            graphView.UpdateNodeView(newNodeView);

            return true;
        }
    }
}
#endif
