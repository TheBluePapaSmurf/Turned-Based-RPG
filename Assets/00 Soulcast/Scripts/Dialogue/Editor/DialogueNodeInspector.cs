#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Soulcast.DialogueSystem.Editor
{
    public class DialogueNodeInspector : VisualElement
    {
        private DialogueNodeView currentNodeView;
        private DialogueEditorWindow editorWindow;
        private ScrollView scrollView;

        public DialogueNodeInspector(DialogueEditorWindow editorWindow)
        {
            this.editorWindow = editorWindow;

            Label titleLabel = new Label("Node Inspector");
            titleLabel.style.fontSize = 16;
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            titleLabel.style.paddingTop = 10;
            titleLabel.style.paddingBottom = 10;
            titleLabel.style.paddingLeft = 10;
            titleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            Add(titleLabel);

            scrollView = new ScrollView();
            scrollView.style.flexGrow = 1;
            Add(scrollView);
        }

        public void LoadNode(DialogueNodeView nodeView)
        {
            currentNodeView = nodeView;
            scrollView.Clear();

            if (nodeView == null || nodeView.DialogueNode == null)
            {
                return;
            }

            DialogueNode node = nodeView.DialogueNode;

            VisualElement container = new VisualElement();
            container.style.paddingLeft = 10;
            container.style.paddingRight = 10;
            container.style.paddingTop = 5;
            container.style.paddingBottom = 5;

            AddLabel(container, $"Node ID: {node.nodeId}");

            AddTextField(container, "Speaker Name", node.speakerName, value =>
            {
                Undo.RecordObject(editorWindow, "Change Speaker Name");
                node.speakerName = value;
                EditorUtility.SetDirty(editorWindow);
                editorWindow.RefreshNodeView(nodeView);
            });

            AddTextArea(container, "Dialogue Text", node.dialogueText, value =>
            {
                Undo.RecordObject(editorWindow, "Change Dialogue Text");
                node.dialogueText = value;
                EditorUtility.SetDirty(editorWindow);
                editorWindow.RefreshNodeView(nodeView);
            });

            AddToggle(container, "Is End Node", node.isEndNode, value =>
            {
                Undo.RecordObject(editorWindow, "Toggle End Node");
                node.isEndNode = value;
                EditorUtility.SetDirty(editorWindow);
                editorWindow.RefreshNodeView(nodeView);
            });

            AddSpace(container, 10);
            AddLabel(container, "Choices", true);

            if (node.choices == null || node.choices.Count == 0)
            {
                VisualElement hintBox = new VisualElement();
                hintBox.style.backgroundColor = new Color(0.3f, 0.4f, 0.5f, 0.3f);
                hintBox.style.paddingTop = 10;
                hintBox.style.paddingBottom = 10;
                hintBox.style.paddingLeft = 10;
                hintBox.style.paddingRight = 10;
                hintBox.style.marginTop = 5;
                hintBox.style.marginBottom = 5;
                hintBox.style.borderTopLeftRadius = 3;
                hintBox.style.borderTopRightRadius = 3;
                hintBox.style.borderBottomLeftRadius = 3;
                hintBox.style.borderBottomRightRadius = 3;

                Label hintLabel = new Label("💡 Add choices to connect this node to other nodes!");
                hintLabel.style.fontSize = 11;
                hintLabel.style.color = new Color(0.8f, 0.9f, 1f);
                hintLabel.style.whiteSpace = WhiteSpace.Normal;
                hintBox.Add(hintLabel);

                container.Add(hintBox);
            }

            else
            {
                for (int choiceIndex = 0; choiceIndex < node.choices.Count; choiceIndex++)
                {
                    int capturedIndex = choiceIndex;
                    DialogueChoice choice = node.choices[capturedIndex];

                    VisualElement choiceContainer = new VisualElement();
                    choiceContainer.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);
                    choiceContainer.style.marginTop = 5;
                    choiceContainer.style.marginBottom = 5;
                    choiceContainer.style.paddingTop = 5;
                    choiceContainer.style.paddingBottom = 5;
                    choiceContainer.style.paddingLeft = 5;
                    choiceContainer.style.paddingRight = 5;
                    choiceContainer.style.borderTopLeftRadius = 3;
                    choiceContainer.style.borderTopRightRadius = 3;
                    choiceContainer.style.borderBottomLeftRadius = 3;
                    choiceContainer.style.borderBottomRightRadius = 3;

                    AddLabel(choiceContainer, $"Choice {capturedIndex}", true, 12);

                    AddTextField(choiceContainer, "Text", choice.choiceText, value =>
                    {
                        Undo.RecordObject(editorWindow, "Change Choice Text");
                        choice.choiceText = value;
                        EditorUtility.SetDirty(editorWindow);
                        editorWindow.RefreshNodeView(nodeView);
                    });

                    AddToggle(choiceContainer, "Ends Dialogue", choice.endsDialogue, value =>
                    {
                        Undo.RecordObject(editorWindow, "Toggle Ends Dialogue");
                        choice.endsDialogue = value;
                        EditorUtility.SetDirty(editorWindow);
                    });

                    Button removeButton = new Button(() =>
                    {
                        Undo.RecordObject(editorWindow, "Remove Choice");
                        node.choices.RemoveAt(capturedIndex);
                        EditorUtility.SetDirty(editorWindow);
                        LoadNode(nodeView);
                        editorWindow.RefreshNodeView(nodeView);
                    })
                    {
                        text = "Remove Choice"
                    };
                    removeButton.style.marginTop = 5;
                    choiceContainer.Add(removeButton);

                    container.Add(choiceContainer);
                }
            }

            Button addChoiceButton = new Button(() =>
            {
                Undo.RecordObject(editorWindow, "Add Choice");
                if (node.choices == null)
                {
                    node.choices = new System.Collections.Generic.List<DialogueChoice>();
                }
                node.choices.Add(new DialogueChoice
                {
                    choiceText = "New choice",
                    targetNodeId = -1
                });
                EditorUtility.SetDirty(editorWindow);
                LoadNode(nodeView);
                editorWindow.RefreshNodeView(nodeView);
            })
            {
                text = "Add Choice"
            };
            addChoiceButton.style.marginTop = 5;
            container.Add(addChoiceButton);

            scrollView.Add(container);
        }

        private void AddLabel(VisualElement parent, string text, bool bold = false, int fontSize = 12)
        {
            Label label = new Label(text);
            label.style.fontSize = fontSize;
            if (bold)
            {
                label.style.unityFontStyleAndWeight = FontStyle.Bold;
            }
            label.style.marginTop = 3;
            label.style.marginBottom = 3;
            parent.Add(label);
        }

        private void AddTextField(VisualElement parent, string label, string value, System.Action<string> onValueChanged)
        {
            TextField textField = new TextField(label);
            textField.value = value;
            textField.style.marginTop = 3;
            textField.style.marginBottom = 3;
            textField.RegisterValueChangedCallback(evt => onValueChanged?.Invoke(evt.newValue));
            parent.Add(textField);
        }

        private void AddTextArea(VisualElement parent, string label, string value, System.Action<string> onValueChanged)
        {
            TextField textArea = new TextField(label);
            textArea.value = value;
            textArea.multiline = true;
            textArea.style.marginTop = 3;
            textArea.style.marginBottom = 3;
            textArea.style.minHeight = 80;
            textArea.RegisterValueChangedCallback(evt => onValueChanged?.Invoke(evt.newValue));
            parent.Add(textArea);
        }

        private void AddToggle(VisualElement parent, string label, bool value, System.Action<bool> onValueChanged)
        {
            Toggle toggle = new Toggle(label);
            toggle.value = value;
            toggle.style.marginTop = 3;
            toggle.style.marginBottom = 3;
            toggle.RegisterValueChangedCallback(evt => onValueChanged?.Invoke(evt.newValue));
            parent.Add(toggle);
        }

        private void AddSpace(VisualElement parent, int height)
        {
            VisualElement space = new VisualElement();
            space.style.height = height;
            parent.Add(space);
        }

        public void SetVisible(bool visible)
        {
            style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
#endif
