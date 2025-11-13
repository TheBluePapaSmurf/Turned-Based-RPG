#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Soulcast.DialogueSystem.Editor
{
    public class DialogueGraphView : GraphView
    {
        public readonly Vector2 DefaultNodeSize = new Vector2(250, 150);
        public Dialogue TargetDialogue;
        public Action<DialogueNodeView> OnNodeSelected;

        private DialogueSearchWindow searchWindow;
        private DialogueEditorWindow editorWindow;

        public DialogueGraphView(DialogueEditorWindow editorWindow)
        {
            this.editorWindow = editorWindow;

            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            this.AddManipulator(new ClickSelector());

            GridBackground grid = new GridBackground();
            Insert(0, grid);
            grid.StretchToParentSize();

            searchWindow = ScriptableObject.CreateInstance<DialogueSearchWindow>();
            searchWindow.Initialize(this, editorWindow);
            nodeCreationRequest = context =>
            {
                SearchWindow.Open(new SearchWindowContext(context.screenMousePosition), searchWindow);
            };

            graphViewChanged += OnGraphViewChanged;

            this.RegisterCallback<KeyDownEvent>(OnKeyDown);
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Delete && selection.Count > 0)
            {
                DeleteSelection();
                evt.StopPropagation();
            }
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            List<Port> compatiblePorts = new List<Port>();

            ports.ForEach(port =>
            {
                if (startPort != port && startPort.node != port.node && startPort.direction != port.direction)
                {
                    compatiblePorts.Add(port);
                }
            });

            return compatiblePorts;
        }

        private GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange)
        {
            if (graphViewChange.elementsToRemove != null)
            {
                foreach (GraphElement element in graphViewChange.elementsToRemove)
                {
                    if (element is DialogueNodeView nodeView)
                    {
                        RemoveDialogueNode(nodeView);
                    }
                    else if (element is Edge edge)
                    {
                        RemoveConnection(edge);
                    }
                }
            }

            if (graphViewChange.edgesToCreate != null)
            {
                foreach (Edge edge in graphViewChange.edgesToCreate)
                {
                    CreateConnection(edge);
                }
            }

            return graphViewChange;
        }

        public void PopulateView(Dialogue dialogue)
        {
            TargetDialogue = dialogue;

            graphViewChanged -= OnGraphViewChanged;

            DeleteElements(graphElements.ToList());

            graphViewChanged += OnGraphViewChanged;

            if (dialogue == null || dialogue.nodes == null)
            {
                return;
            }

            foreach (DialogueNode node in dialogue.nodes)
            {
                bool isStartNode = (node.nodeId == dialogue.startNodeId);
                CreateNodeView(node, isStartNode);
            }

            List<Edge> createdEdges = new List<Edge>();

            foreach (DialogueNode node in dialogue.nodes)
            {
                DialogueNodeView sourceNodeView = FindNodeView(node.nodeId);
                if (sourceNodeView != null && node.choices != null)
                {
                    foreach (DialogueChoice choice in node.choices)
                    {
                        if (choice.targetNodeId != -1)
                        {
                            DialogueNodeView targetNodeView = FindNodeView(choice.targetNodeId);
                            if (targetNodeView != null)
                            {
                                Edge edge = sourceNodeView.OutputPort.ConnectTo(targetNodeView.InputPort);
                                AddElement(edge);
                                createdEdges.Add(edge);
                            }
                        }
                    }
                }
            }

            schedule.Execute(() =>
            {
                foreach (Edge edge in createdEdges)
                {
                    StyleEdge(edge);
                }
            }).ExecuteLater(10);
        }

        private void StyleEdge(Edge edge)
        {
            edge.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                UpdateEdgeControl(edge);
            });

            schedule.Execute(() =>
            {
                UpdateEdgeControl(edge);
            }).ExecuteLater(10);
        }

        private void UpdateEdgeControl(Edge edge)
        {
            if (edge?.edgeControl == null)
            {
                return;
            }

            edge.edgeControl.UpdateLayout();
            edge.edgeControl.MarkDirtyRepaint();
        }

        public DialogueNodeView CreateNode(Vector2 position, string nodeName = "New Node")
        {
            if (TargetDialogue == null)
            {
                EditorUtility.DisplayDialog("No Dialogue Loaded",
                    "Please load or create a Dialogue asset before adding nodes.",
                    "OK");
                return null;
            }

            DialogueNode newNode = new DialogueNode
            {
                nodeId = GetNextNodeId(),
                dialogueText = "Enter dialogue text here...",
                speakerName = "Speaker",
                editorPosition = position,
                choices = new List<DialogueChoice>(),
                isEndNode = false
            };

            Undo.RecordObject(TargetDialogue, "Create Dialogue Node");

            if (TargetDialogue.nodes == null)
            {
                TargetDialogue.nodes = new List<DialogueNode>();
            }

            TargetDialogue.nodes.Add(newNode);
            EditorUtility.SetDirty(TargetDialogue);
            AssetDatabase.SaveAssets();

            bool isStartNode = (newNode.nodeId == TargetDialogue.startNodeId);
            DialogueNodeView nodeView = CreateNodeView(newNode, isStartNode);

            if (editorWindow != null)
            {
                editorWindow.LoadDialogue(TargetDialogue);
            }

            return nodeView;
        }

        private DialogueNodeView CreateNodeView(DialogueNode node, bool isStartNode)
        {
            DialogueNodeView nodeView = new DialogueNodeView(node, this, isStartNode);
            nodeView.OnNodeSelected = OnNodeSelected;
            AddElement(nodeView);
            return nodeView;
        }

        public void CreateConnectionBetweenNodes(DialogueNodeView sourceNode, DialogueNodeView targetNode)
        {
            if (sourceNode == null || targetNode == null || TargetDialogue == null)
            {
                return;
            }

            Undo.RecordObject(TargetDialogue, "Connect Nodes");

            if (sourceNode.DialogueNode.choices == null)
            {
                sourceNode.DialogueNode.choices = new List<DialogueChoice>();
            }

            DialogueChoice newChoice = new DialogueChoice
            {
                choiceText = sourceNode.DialogueNode.choices.Count > 0 ? $"Choice {sourceNode.DialogueNode.choices.Count + 1}" : "Continue",
                targetNodeId = targetNode.DialogueNode.nodeId,
                conditions = new List<DialogueCondition>(),
                customActionFlags = new List<string>()
            };

            sourceNode.DialogueNode.choices.Add(newChoice);

            Edge edge = sourceNode.OutputPort.ConnectTo(targetNode.InputPort);
            AddElement(edge);

            schedule.Execute(() =>
            {
                StyleEdge(edge);
            }).ExecuteLater(10);

            EditorUtility.SetDirty(TargetDialogue);
            AssetDatabase.SaveAssets();

            PopulateView(TargetDialogue);
        }

        private void CreateConnection(Edge edge)
        {
            if (edge.output.node is DialogueNodeView sourceNodeView && edge.input.node is DialogueNodeView targetNodeView)
            {
                Undo.RecordObject(TargetDialogue, "Create Connection");

                if (sourceNodeView.DialogueNode.choices == null)
                {
                    sourceNodeView.DialogueNode.choices = new List<DialogueChoice>();
                }

                bool alreadyConnected = sourceNodeView.DialogueNode.choices.Any(c => c.targetNodeId == targetNodeView.DialogueNode.nodeId);

                if (!alreadyConnected)
                {
                    DialogueChoice newChoice = new DialogueChoice
                    {
                        choiceText = sourceNodeView.DialogueNode.choices.Count > 0 ? $"Choice {sourceNodeView.DialogueNode.choices.Count + 1}" : "Continue",
                        targetNodeId = targetNodeView.DialogueNode.nodeId,
                        conditions = new List<DialogueCondition>(),
                        customActionFlags = new List<string>()
                    };

                    sourceNodeView.DialogueNode.choices.Add(newChoice);
                    EditorUtility.SetDirty(TargetDialogue);
                    AssetDatabase.SaveAssets();
                }

                schedule.Execute(() =>
                {
                    UpdateEdgeControl(edge);
                }).ExecuteLater(10);
            }
        }



        private void RemoveConnection(Edge edge)
        {
            if (edge.output.node is DialogueNodeView sourceNodeView && edge.input.node is DialogueNodeView targetNodeView)
            {
                Undo.RecordObject(TargetDialogue, "Remove Connection");

                if (sourceNodeView.DialogueNode.choices != null)
                {
                    sourceNodeView.DialogueNode.choices.RemoveAll(c => c.targetNodeId == targetNodeView.DialogueNode.nodeId);

                    if (sourceNodeView.DialogueNode.choices.Count == 0 && !sourceNodeView.DialogueNode.isEndNode)
                    {
                        sourceNodeView.DialogueNode.isEndNode = true;
                    }
                }

                EditorUtility.SetDirty(TargetDialogue);
                AssetDatabase.SaveAssets();

                PopulateView(TargetDialogue);
            }
        }

        private void RemoveDialogueNode(DialogueNodeView nodeView)
        {
            if (TargetDialogue != null && nodeView.DialogueNode != null)
            {
                if (nodeView.DialogueNode.nodeId == TargetDialogue.startNodeId)
                {
                    EditorUtility.DisplayDialog("Cannot Delete Start Node",
                        "You cannot delete the start node. Please set another node as the start node first.",
                        "OK");
                    return;
                }

                Undo.RecordObject(TargetDialogue, "Delete Dialogue Node");

                int nodeId = nodeView.DialogueNode.nodeId;

                foreach (DialogueNode node in TargetDialogue.nodes)
                {
                    if (node.choices != null)
                    {
                        node.choices.RemoveAll(c => c.targetNodeId == nodeId);
                    }
                }

                TargetDialogue.nodes.Remove(nodeView.DialogueNode);
                EditorUtility.SetDirty(TargetDialogue);
                AssetDatabase.SaveAssets();
            }
        }

        public void DeleteNode(DialogueNodeView nodeView)
        {
            if (nodeView != null)
            {
                RemoveDialogueNode(nodeView);
                RemoveElement(nodeView);
            }
        }

        public DialogueNodeView FindNodeView(int nodeId)
        {
            return GetNodeByGuid(nodeId.ToString()) as DialogueNodeView;
        }

        private int GetNextNodeId()
        {
            if (TargetDialogue == null || TargetDialogue.nodes == null || TargetDialogue.nodes.Count == 0)
            {
                return 0;
            }
            return TargetDialogue.nodes.Max(n => n.nodeId) + 1;
        }

        public void UpdateNodeView(DialogueNodeView nodeView)
        {
            if (nodeView != null)
            {
                bool isStartNode = (nodeView.DialogueNode.nodeId == TargetDialogue.startNodeId);
                nodeView.RefreshNodeAppearance(isStartNode);
                nodeView.RefreshPorts();
                nodeView.RefreshExpandedState();
            }
        }
    }
}
#endif
