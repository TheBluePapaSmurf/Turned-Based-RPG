#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Soulcast.DialogueSystem.Editor
{
    public class DialogueNodeView : Node
    {
        public DialogueNode DialogueNode;
        public Port InputPort;
        public Port OutputPort;
        public Action<DialogueNodeView> OnNodeSelected;

        private DialogueGraphView graphView;
        private Button addNodeButton;
        private Button removeNodeButton;

        public DialogueNodeView(DialogueNode node, DialogueGraphView graphView, bool isStartNode)
        {
            this.DialogueNode = node;
            this.graphView = graphView;
            this.title = isStartNode ? "START" : $"Node {node.nodeId}";
            this.viewDataKey = node.nodeId.ToString();

            style.left = node.editorPosition.x;
            style.top = node.editorPosition.y;
            style.minWidth = 250;

            ApplyNodeStyle(isStartNode);
            CreateInputPort();
            CreateNodeContent(isStartNode);
            CreateOutputPort();
            CreateActionButtons();
            RefreshPorts();
        }

        private void ApplyNodeStyle(bool isStartNode)
        {
            if (isStartNode)
            {
                titleContainer.style.backgroundColor = new Color(1f, 0.6f, 0.2f, 1f);
            }
            else if (DialogueNode.isEndNode)
            {
                titleContainer.style.backgroundColor = new Color(0.9f, 0.2f, 0.2f, 1f);
            }
            else
            {
                titleContainer.style.backgroundColor = new Color(0.25f, 0.45f, 0.65f, 1f);
            }
        }

        private void CreateInputPort()
        {
            InputPort = InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(bool));
            InputPort.portName = "";
            inputContainer.Add(InputPort);
        }

        private void CreateOutputPort()
        {
            OutputPort = InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(bool));
            OutputPort.portName = "";
            outputContainer.Add(OutputPort);
        }

        private void CreateNodeContent(bool isStartNode)
        {
            VisualElement contentContainer = new VisualElement();
            contentContainer.style.paddingLeft = 10;
            contentContainer.style.paddingRight = 10;
            contentContainer.style.paddingTop = 5;
            contentContainer.style.paddingBottom = 5;

            if (isStartNode)
            {
                Label startLabel = new Label("⭐ Starting Node");
                startLabel.style.fontSize = 12;
                startLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                startLabel.style.color = new Color(1f, 0.9f, 0.7f, 1f);
                startLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                startLabel.style.marginBottom = 5;
                contentContainer.Add(startLabel);
            }

            Label speakerLabel = new Label($"🗣 {DialogueNode.speakerName}");
            speakerLabel.style.fontSize = 11;
            speakerLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            speakerLabel.style.color = new Color(0.8f, 0.9f, 1f, 1f);
            speakerLabel.style.marginBottom = 3;
            contentContainer.Add(speakerLabel);

            string previewText = DialogueNode.dialogueText;
            if (previewText.Length > 80)
            {
                previewText = previewText.Substring(0, 80) + "...";
            }

            Label dialogueLabel = new Label($"\"{previewText}\"");
            dialogueLabel.style.fontSize = 11;
            dialogueLabel.style.whiteSpace = WhiteSpace.Normal;
            dialogueLabel.style.maxWidth = 230;
            dialogueLabel.style.marginTop = 3;
            dialogueLabel.style.marginBottom = 5;
            dialogueLabel.style.color = new Color(0.9f, 0.9f, 0.9f, 1f);
            contentContainer.Add(dialogueLabel);

            if (DialogueNode.choices != null && DialogueNode.choices.Count > 1)
            {
                Label choicesLabel = new Label($"🔀 {DialogueNode.choices.Count} Choices:");
                choicesLabel.style.fontSize = 10;
                choicesLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                choicesLabel.style.color = new Color(0.7f, 0.8f, 1f, 1f);
                choicesLabel.style.marginTop = 5;
                choicesLabel.style.marginBottom = 3;
                contentContainer.Add(choicesLabel);

                for (int i = 0; i < DialogueNode.choices.Count; i++)
                {
                    string choiceText = DialogueNode.choices[i].choiceText;
                    if (choiceText.Length > 30)
                    {
                        choiceText = choiceText.Substring(0, 30) + "...";
                    }

                    Label choiceLabel = new Label($"  • {choiceText}");
                    choiceLabel.style.fontSize = 10;
                    choiceLabel.style.color = new Color(0.8f, 0.8f, 0.8f, 1f);
                    choiceLabel.style.marginLeft = 5;
                    contentContainer.Add(choiceLabel);
                }
            }

            if (DialogueNode.isEndNode)
            {
                Label endLabel = new Label("🛑 DIALOGUE ENDS HERE");
                endLabel.style.fontSize = 11;
                endLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                endLabel.style.color = new Color(1f, 0.7f, 0.7f, 1f);
                endLabel.style.marginTop = 8;
                endLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                endLabel.style.backgroundColor = new Color(0.5f, 0.1f, 0.1f, 0.3f);
                endLabel.style.paddingTop = 5;
                endLabel.style.paddingBottom = 5;
                endLabel.style.borderTopLeftRadius = 3;
                endLabel.style.borderTopRightRadius = 3;
                endLabel.style.borderBottomLeftRadius = 3;
                endLabel.style.borderBottomRightRadius = 3;
                contentContainer.Add(endLabel);
            }

            mainContainer.Add(contentContainer);
        }

        private void CreateActionButtons()
        {
            VisualElement buttonContainer = new VisualElement();
            buttonContainer.style.flexDirection = FlexDirection.Row;
            buttonContainer.style.justifyContent = Justify.Center;
            buttonContainer.style.paddingLeft = 10;
            buttonContainer.style.paddingRight = 10;
            buttonContainer.style.paddingBottom = 8;
            buttonContainer.style.paddingTop = 5;

            addNodeButton = new Button(OnAddNodeClicked)
            {
                text = "+"
            };
            addNodeButton.style.width = 40;
            addNodeButton.style.height = 30;
            addNodeButton.style.fontSize = 18;
            addNodeButton.style.unityFontStyleAndWeight = FontStyle.Bold;
            addNodeButton.style.backgroundColor = new Color(0.2f, 0.6f, 0.3f, 1f);
            addNodeButton.style.color = Color.white;
            addNodeButton.style.marginRight = 5;
            addNodeButton.tooltip = "Add connected node";

            removeNodeButton = new Button(OnRemoveNodeClicked)
            {
                text = "−"
            };
            removeNodeButton.style.width = 40;
            removeNodeButton.style.height = 30;
            removeNodeButton.style.fontSize = 18;
            removeNodeButton.style.unityFontStyleAndWeight = FontStyle.Bold;
            removeNodeButton.style.backgroundColor = new Color(0.8f, 0.2f, 0.2f, 1f);
            removeNodeButton.style.color = Color.white;
            removeNodeButton.tooltip = "Remove this node";

            buttonContainer.Add(addNodeButton);
            buttonContainer.Add(removeNodeButton);

            mainContainer.Add(buttonContainer);
        }

        private void OnAddNodeClicked()
        {
            Vector2 newNodePosition = new Vector2(
                DialogueNode.editorPosition.x + 350,
                DialogueNode.editorPosition.y
            );

            DialogueNodeView newNode = graphView.CreateNode(newNodePosition, "New Node");
            if (newNode != null)
            {
                graphView.CreateConnectionBetweenNodes(this, newNode);
            }
        }

        private void OnRemoveNodeClicked()
        {
            graphView.DeleteNode(this);
        }

        public void RefreshNodeAppearance(bool isStartNode)
        {
            ApplyNodeStyle(isStartNode);
        }

        public override void SetPosition(Rect newPos)
        {
            base.SetPosition(newPos);

            if (DialogueNode != null)
            {
                DialogueNode.editorPosition = new Vector2(newPos.x, newPos.y);
            }
        }

        public override void OnSelected()
        {
            base.OnSelected();
            OnNodeSelected?.Invoke(this);
        }
    }
}
#endif
