#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.UIElements;

namespace Soulcast.DialogueSystem.Editor
{
    public class DialogueEditorWindow : EditorWindow
    {
        private const string DialogueFolderPath = "Assets/00 Soulcast/Resources/Dialogue";

        private DialogueGraphView graphView;
        private Dialogue currentDialogue;
        private DialogueNodeInspector nodeInspector;
        private VisualElement navigationPanel;
        private ScrollView dialogueListScrollView;
        private Label currentDialogueLabel;
        private TextField searchField;
        private Label statsLabel;

        [MenuItem("Soulcast/Dialogue System/Dialogue Editor")]
        public static void OpenWindow()
        {
            DialogueEditorWindow window = GetWindow<DialogueEditorWindow>();
            window.titleContent = new GUIContent("Dialogue Editor");
            window.minSize = new Vector2(1000, 600);
        }

        [OnOpenAsset(1)]
        public static bool OnOpenAsset(int instanceID, int line)
        {
            Dialogue dialogue = EditorUtility.InstanceIDToObject(instanceID) as Dialogue;
            if (dialogue != null)
            {
                OpenWindow();
                DialogueEditorWindow window = GetWindow<DialogueEditorWindow>();
                window.LoadDialogue(dialogue);
                return true;
            }
            return false;
        }

        private void OnEnable()
        {
            ConstructGraphView();
            CreateToolbar();
            CreateNavigationPanel();
            CreateInspector();

            if (currentDialogue != null)
            {
                LoadDialogue(currentDialogue);
            }

            RefreshDialogueList();
        }

        private void OnDisable()
        {
            if (graphView != null)
            {
                rootVisualElement.Remove(graphView);
            }
        }

        private void ConstructGraphView()
        {
            graphView = new DialogueGraphView(this)
            {
                name = "Dialogue Graph"
            };

            graphView.StretchToParentSize();
            graphView.style.position = Position.Absolute;
            graphView.style.left = 250;
            graphView.style.top = 23;
            graphView.style.right = 300;
            graphView.style.bottom = 0;

            rootVisualElement.Add(graphView);

            graphView.OnNodeSelected = OnNodeSelected;
        }

        private void CreateToolbar()
        {
            VisualElement toolbar = new VisualElement();
            toolbar.style.height = 23;
            toolbar.style.flexDirection = FlexDirection.Row;
            toolbar.style.backgroundColor = new Color(0.27f, 0.27f, 0.27f, 1f);
            toolbar.style.borderBottomWidth = 1;
            toolbar.style.borderBottomColor = new Color(0.1f, 0.1f, 0.1f);

            currentDialogueLabel = new Label("No Dialogue Loaded");
            currentDialogueLabel.name = "current-dialogue-label";
            currentDialogueLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
            currentDialogueLabel.style.flexGrow = 1;
            currentDialogueLabel.style.paddingLeft = 260;
            currentDialogueLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            currentDialogueLabel.style.color = new Color(0.8f, 0.9f, 1f);
            toolbar.Add(currentDialogueLabel);

            statsLabel = new Label("");
            statsLabel.style.unityTextAlign = TextAnchor.MiddleRight;
            statsLabel.style.paddingRight = 310;
            statsLabel.style.fontSize = 11;
            statsLabel.style.color = new Color(0.7f, 0.7f, 0.7f);
            toolbar.Add(statsLabel);

            rootVisualElement.Insert(0, toolbar);
        }

        private void CreateNavigationPanel()
        {
            navigationPanel = new VisualElement();
            navigationPanel.name = "navigation-panel";
            navigationPanel.style.position = Position.Absolute;
            navigationPanel.style.left = 0;
            navigationPanel.style.top = 23;
            navigationPanel.style.width = 250;
            navigationPanel.style.height = Length.Percent(100);
            navigationPanel.style.backgroundColor = new Color(0.22f, 0.22f, 0.22f, 1f);
            navigationPanel.style.borderRightWidth = 2;
            navigationPanel.style.borderRightColor = new Color(0.1f, 0.1f, 0.1f);

            Label titleLabel = new Label("Dialogue Manager");
            titleLabel.style.fontSize = 16;
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            titleLabel.style.paddingTop = 15;
            titleLabel.style.paddingBottom = 15;
            titleLabel.style.paddingLeft = 10;
            titleLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            titleLabel.style.backgroundColor = new Color(0.18f, 0.18f, 0.18f, 1f);
            navigationPanel.Add(titleLabel);

            VisualElement buttonContainer = new VisualElement();
            buttonContainer.style.paddingLeft = 10;
            buttonContainer.style.paddingRight = 10;
            buttonContainer.style.paddingTop = 10;
            buttonContainer.style.paddingBottom = 10;

            Button createNewButton = CreateMenuButton("➕ Create New", CreateNewDialogue);
            createNewButton.style.backgroundColor = new Color(0.2f, 0.5f, 0.7f, 1f);
            buttonContainer.Add(createNewButton);

            Button duplicateButton = CreateMenuButton("📋 Duplicate", DuplicateCurrentDialogue);
            duplicateButton.style.backgroundColor = new Color(0.4f, 0.5f, 0.6f, 1f);
            buttonContainer.Add(duplicateButton);

            Button validateButton = CreateMenuButton("✓ Validate", ValidateCurrentDialogue);
            validateButton.style.backgroundColor = new Color(0.5f, 0.5f, 0.2f, 1f);
            buttonContainer.Add(validateButton);

            Button saveButton = CreateMenuButton("💾 Save", SaveDialogue);
            saveButton.style.backgroundColor = new Color(0.2f, 0.6f, 0.3f, 1f);
            buttonContainer.Add(saveButton);

            Button deleteButton = CreateMenuButton("🗑 Delete", DeleteCurrentDialogue);
            deleteButton.style.backgroundColor = new Color(0.8f, 0.2f, 0.2f, 1f);
            buttonContainer.Add(deleteButton);

            navigationPanel.Add(buttonContainer);

            VisualElement searchContainer = new VisualElement();
            searchContainer.style.paddingLeft = 10;
            searchContainer.style.paddingRight = 10;
            searchContainer.style.paddingBottom = 10;

            Label searchLabel = new Label("🔍 Search Dialogues");
            searchLabel.style.fontSize = 11;
            searchLabel.style.paddingBottom = 3;
            searchContainer.Add(searchLabel);

            searchField = new TextField();
            searchField.style.height = 25;
            searchField.RegisterValueChangedCallback(evt => RefreshDialogueList());
            searchContainer.Add(searchField);

            navigationPanel.Add(searchContainer);

            Label dialoguesLabel = new Label("Available Dialogues");
            dialoguesLabel.style.fontSize = 13;
            dialoguesLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            dialoguesLabel.style.paddingTop = 5;
            dialoguesLabel.style.paddingBottom = 5;
            dialoguesLabel.style.paddingLeft = 10;
            navigationPanel.Add(dialoguesLabel);

            dialogueListScrollView = new ScrollView();
            dialogueListScrollView.style.flexGrow = 1;
            dialogueListScrollView.style.paddingLeft = 5;
            dialogueListScrollView.style.paddingRight = 5;
            navigationPanel.Add(dialogueListScrollView);

            rootVisualElement.Add(navigationPanel);
        }

        private Button CreateMenuButton(string text, System.Action onClick)
        {
            Button button = new Button(onClick)
            {
                text = text
            };
            button.style.height = 30;
            button.style.marginBottom = 5;
            button.style.fontSize = 12;
            button.style.unityTextAlign = TextAnchor.MiddleCenter;
            return button;
        }

        private void CreateInspector()
        {
            nodeInspector = new DialogueNodeInspector(this);
            nodeInspector.style.position = Position.Absolute;
            nodeInspector.style.right = 0;
            nodeInspector.style.top = 23;
            nodeInspector.style.width = 300;
            nodeInspector.style.height = Length.Percent(100);
            nodeInspector.style.borderLeftWidth = 2;
            nodeInspector.style.borderLeftColor = new Color(0.1f, 0.1f, 0.1f);
            nodeInspector.style.backgroundColor = new Color(0.25f, 0.25f, 0.25f, 0.95f);

            nodeInspector.SetVisible(false);
            rootVisualElement.Add(nodeInspector);
        }

        private void RefreshDialogueList()
        {
            dialogueListScrollView.Clear();

            EnsureDialogueFolderExists();

            string[] guids = AssetDatabase.FindAssets("t:Dialogue", new[] { DialogueFolderPath });
            List<Dialogue> dialogues = new List<Dialogue>();

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Dialogue dialogue = AssetDatabase.LoadAssetAtPath<Dialogue>(path);
                if (dialogue != null)
                {
                    dialogues.Add(dialogue);
                }
            }

            dialogues = dialogues.OrderBy(d => d.name).ToList();

            string searchText = searchField?.value?.ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                dialogues = dialogues.Where(d => d.name.ToLower().Contains(searchText) ||
                                                 d.dialogueId.ToLower().Contains(searchText) ||
                                                 d.dialogueDescription.ToLower().Contains(searchText)).ToList();
            }

            if (dialogues.Count == 0)
            {
                Label noDialoguesLabel = new Label(string.IsNullOrEmpty(searchText) ?
                    "No dialogues found.\nCreate a new one!" :
                    $"No dialogues match:\n\"{searchText}\"");
                noDialoguesLabel.style.paddingTop = 20;
                noDialoguesLabel.style.paddingLeft = 10;
                noDialoguesLabel.style.paddingRight = 10;
                noDialoguesLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
                noDialoguesLabel.style.color = new Color(0.6f, 0.6f, 0.6f);
                noDialoguesLabel.style.fontSize = 11;
                dialogueListScrollView.Add(noDialoguesLabel);
                return;
            }

            foreach (Dialogue dialogue in dialogues)
            {
                CreateDialogueListItem(dialogue);
            }
        }

        private void CreateDialogueListItem(Dialogue dialogue)
        {
            VisualElement itemContainer = new VisualElement();
            itemContainer.style.flexDirection = FlexDirection.Row;
            itemContainer.style.paddingLeft = 5;
            itemContainer.style.paddingRight = 5;
            itemContainer.style.paddingTop = 3;
            itemContainer.style.paddingBottom = 3;
            itemContainer.style.marginBottom = 2;
            itemContainer.style.backgroundColor = new Color(0.27f, 0.27f, 0.27f, 1f);
            itemContainer.style.borderTopLeftRadius = 3;
            itemContainer.style.borderTopRightRadius = 3;
            itemContainer.style.borderBottomLeftRadius = 3;
            itemContainer.style.borderBottomRightRadius = 3;

            if (currentDialogue == dialogue)
            {
                itemContainer.style.backgroundColor = new Color(0.3f, 0.5f, 0.7f, 1f);
            }

            Button loadButton = new Button(() => LoadDialogue(dialogue))
            {
                text = dialogue.name
            };
            loadButton.style.flexGrow = 1;
            loadButton.style.height = 30;
            loadButton.style.unityTextAlign = TextAnchor.MiddleLeft;
            loadButton.style.paddingLeft = 10;
            loadButton.style.backgroundColor = Color.clear;
            loadButton.style.borderTopWidth = 0;
            loadButton.style.borderBottomWidth = 0;
            loadButton.style.borderLeftWidth = 0;
            loadButton.style.borderRightWidth = 0;

            itemContainer.Add(loadButton);

            Button renameButton = new Button(() => ShowRenameDialog(dialogue))
            {
                text = "✎"
            };
            renameButton.style.width = 30;
            renameButton.style.height = 30;
            renameButton.style.backgroundColor = new Color(0.4f, 0.5f, 0.6f, 1f);
            renameButton.style.fontSize = 16;
            renameButton.tooltip = "Rename dialogue";
            itemContainer.Add(renameButton);

            dialogueListScrollView.Add(itemContainer);
        }

        private void ShowRenameDialog(Dialogue dialogue)
        {
            if (dialogue == null)
            {
                return;
            }

            RenameDialogueWindow.ShowWindow(dialogue, this);
        }

        private void CreateNewDialogue()
        {
            EnsureDialogueFolderExists();

            string dialogueName = "NewDialogue";
            int counter = 1;
            string path = $"{DialogueFolderPath}/{dialogueName}.asset";

            while (File.Exists(path))
            {
                dialogueName = $"NewDialogue_{counter}";
                path = $"{DialogueFolderPath}/{dialogueName}.asset";
                counter++;
            }

            Dialogue newDialogue = ScriptableObject.CreateInstance<Dialogue>();
            newDialogue.dialogueId = dialogueName;
            newDialogue.dialogueDescription = "Enter description here...";
            newDialogue.nodes = new List<DialogueNode>();
            newDialogue.startNodeId = 0;

            DialogueNode startNode = new DialogueNode
            {
                nodeId = 0,
                speakerName = "Speaker",
                dialogueText = "This is the start of the dialogue.",
                choices = new List<DialogueChoice>
                {
                    new DialogueChoice
                    {
                        choiceText = "Continue",
                        targetNodeId = 1,
                        conditions = new List<DialogueCondition>(),
                        customActionFlags = new List<string>()
                    }
                },
                editorPosition = new Vector2(100, 200)
            };

            DialogueNode endNode = new DialogueNode
            {
                nodeId = 1,
                speakerName = "End",
                dialogueText = "[Dialogue ends here]",
                isEndNode = true,
                choices = new List<DialogueChoice>(),
                editorPosition = new Vector2(400, 200)
            };

            newDialogue.nodes.Add(startNode);
            newDialogue.nodes.Add(endNode);

            AssetDatabase.CreateAsset(newDialogue, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            LoadDialogue(newDialogue);
            RefreshDialogueList();

            Debug.Log($"Created new Dialogue: {path}");
        }

        private void DuplicateCurrentDialogue()
        {
            if (currentDialogue == null)
            {
                EditorUtility.DisplayDialog("No Dialogue Selected",
                    "Please load a dialogue before trying to duplicate it.",
                    "OK");
                return;
            }

            EnsureDialogueFolderExists();

            string baseName = currentDialogue.name;
            string dialogueName = $"{baseName}_Copy";
            int counter = 1;
            string path = $"{DialogueFolderPath}/{dialogueName}.asset";

            while (File.Exists(path))
            {
                dialogueName = $"{baseName}_Copy_{counter}";
                path = $"{DialogueFolderPath}/{dialogueName}.asset";
                counter++;
            }

            Dialogue duplicatedDialogue = ScriptableObject.Instantiate(currentDialogue);
            duplicatedDialogue.dialogueId = dialogueName;
            duplicatedDialogue.name = dialogueName;

            AssetDatabase.CreateAsset(duplicatedDialogue, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            LoadDialogue(duplicatedDialogue);
            RefreshDialogueList();

            Debug.Log($"Duplicated dialogue: {baseName} → {dialogueName}");
        }

        private void ValidateCurrentDialogue()
        {
            if (currentDialogue == null)
            {
                EditorUtility.DisplayDialog("No Dialogue Selected",
                    "Please load a dialogue before trying to validate it.",
                    "OK");
                return;
            }

            List<string> issues = new List<string>();

            if (currentDialogue.nodes == null || currentDialogue.nodes.Count == 0)
            {
                issues.Add("⚠ Dialogue has no nodes.");
            }
            else
            {
                HashSet<int> nodeIds = new HashSet<int>();
                HashSet<int> duplicateIds = new HashSet<int>();

                foreach (var node in currentDialogue.nodes)
                {
                    if (nodeIds.Contains(node.nodeId))
                    {
                        duplicateIds.Add(node.nodeId);
                    }
                    nodeIds.Add(node.nodeId);
                }

                foreach (int duplicateId in duplicateIds)
                {
                    issues.Add($"⚠ Duplicate node ID: {duplicateId}");
                }

                DialogueNode startNode = currentDialogue.GetStartNode();
                if (startNode == null)
                {
                    issues.Add($"⚠ Start node (ID: {currentDialogue.startNodeId}) not found.");
                }

                foreach (var node in currentDialogue.nodes)
                {
                    if (string.IsNullOrEmpty(node.dialogueText))
                    {
                        issues.Add($"⚠ Node {node.nodeId} has empty dialogue text.");
                    }

                    if (!node.isEndNode && (node.choices == null || node.choices.Count == 0))
                    {
                        issues.Add($"⚠ Node {node.nodeId} has no choices and is not marked as end node (will auto-close).");
                    }

                    if (node.choices != null)
                    {
                        foreach (var choice in node.choices)
                        {
                            if (choice.targetNodeId != -1 && !nodeIds.Contains(choice.targetNodeId))
                            {
                                issues.Add($"⚠ Node {node.nodeId}: Choice \"{choice.choiceText}\" points to missing node {choice.targetNodeId}.");
                            }
                        }
                    }
                }

                HashSet<int> reachableNodes = new HashSet<int>();
                if (startNode != null)
                {
                    FindReachableNodes(startNode, reachableNodes, currentDialogue);
                }

                foreach (var node in currentDialogue.nodes)
                {
                    if (!reachableNodes.Contains(node.nodeId))
                    {
                        issues.Add($"⚠ Node {node.nodeId} is unreachable from start node.");
                    }
                }
            }

            if (issues.Count == 0)
            {
                EditorUtility.DisplayDialog("Validation Passed",
                    $"✓ Dialogue '{currentDialogue.name}' is valid!\n\nNodes: {currentDialogue.nodes.Count}",
                    "OK");
            }
            else
            {
                string issuesText = string.Join("\n", issues);
                EditorUtility.DisplayDialog("Validation Issues",
                    $"Found {issues.Count} issue(s) in '{currentDialogue.name}':\n\n{issuesText}",
                    "OK");
            }
        }


        private void FindReachableNodes(DialogueNode node, HashSet<int> reachable, Dialogue dialogue)
        {
            if (node == null || reachable.Contains(node.nodeId))
            {
                return;
            }

            reachable.Add(node.nodeId);

            if (node.choices != null)
            {
                foreach (var choice in node.choices)
                {
                    if (choice.targetNodeId != -1)
                    {
                        DialogueNode nextNode = dialogue.GetNodeById(choice.targetNodeId);
                        FindReachableNodes(nextNode, reachable, dialogue);
                    }
                }
            }
        }

        private void DeleteCurrentDialogue()
        {
            if (currentDialogue == null)
            {
                EditorUtility.DisplayDialog("No Dialogue Selected",
                    "Please load a dialogue before trying to delete it.",
                    "OK");
                return;
            }

            bool confirm = EditorUtility.DisplayDialog(
                "Delete Dialogue",
                $"Are you sure you want to delete '{currentDialogue.name}'?\n\nThis action cannot be undone!",
                "Delete",
                "Cancel"
            );

            if (confirm)
            {
                string path = AssetDatabase.GetAssetPath(currentDialogue);
                string dialogueName = currentDialogue.name;

                currentDialogue = null;
                LoadDialogue(null);

                AssetDatabase.DeleteAsset(path);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                RefreshDialogueList();

                Debug.Log($"Deleted dialogue: {dialogueName}");
            }
        }

        public void LoadDialogue(Dialogue dialogue)
        {
            currentDialogue = dialogue;

            if (graphView != null)
            {
                graphView.PopulateView(dialogue);
            }

            if (currentDialogueLabel != null)
            {
                if (dialogue != null)
                {
                    currentDialogueLabel.text = $"Editing: {dialogue.name}";
                    UpdateStats();
                }
                else
                {
                    currentDialogueLabel.text = "No Dialogue Loaded";
                    statsLabel.text = "";
                }
            }

            nodeInspector?.SetVisible(false);
            RefreshDialogueList();
        }

        private void UpdateStats()
        {
            if (currentDialogue == null)
            {
                statsLabel.text = "";
                return;
            }

            int nodeCount = currentDialogue.nodes?.Count ?? 0;
            int endNodeCount = currentDialogue.nodes?.Count(n => n.isEndNode) ?? 0;
            int autoAdvanceCount = currentDialogue.nodes?.Count(n => !n.isEndNode && n.choices?.Count == 1) ?? 0;

            statsLabel.text = $"Nodes: {nodeCount} | Ends: {endNodeCount} | Auto: {autoAdvanceCount}";
        }

        private void SaveDialogue()
        {
            if (currentDialogue != null)
            {
                EditorUtility.SetDirty(currentDialogue);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log($"Dialogue '{currentDialogue.name}' saved successfully!");
            }
            else
            {
                EditorUtility.DisplayDialog("No Dialogue Loaded",
                    "Please load or create a dialogue before trying to save.",
                    "OK");
            }
        }

        private void OnNodeSelected(DialogueNodeView nodeView)
        {
            if (nodeView != null)
            {
                nodeInspector.LoadNode(nodeView);
                nodeInspector.SetVisible(true);
            }
        }

        public void RefreshNodeView(DialogueNodeView nodeView)
        {
            if (graphView != null && nodeView != null)
            {
                graphView.UpdateNodeView(nodeView);
                EditorUtility.SetDirty(currentDialogue);
                UpdateStats();
            }
        }

        private void EnsureDialogueFolderExists()
        {
            if (!AssetDatabase.IsValidFolder(DialogueFolderPath))
            {
                string[] folders = DialogueFolderPath.Split('/');
                string currentPath = folders[0];

                for (int i = 1; i < folders.Length; i++)
                {
                    string newPath = currentPath + "/" + folders[i];
                    if (!AssetDatabase.IsValidFolder(newPath))
                    {
                        AssetDatabase.CreateFolder(currentPath, folders[i]);
                    }
                    currentPath = newPath;
                }

                AssetDatabase.Refresh();
                Debug.Log($"Created dialogue folder: {DialogueFolderPath}");
            }
        }
    }
}
#endif
