#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Soulcast.DialogueSystem.Editor
{
    public class RenameDialogueWindow : EditorWindow
    {
        private Dialogue targetDialogue;
        private DialogueEditorWindow parentWindow;
        private TextField nameField;

        public static void ShowWindow(Dialogue dialogue, DialogueEditorWindow parent)
        {
            RenameDialogueWindow window = GetWindow<RenameDialogueWindow>(true, "Rename Dialogue", true);
            window.targetDialogue = dialogue;
            window.parentWindow = parent;
            window.minSize = new Vector2(400, 120);
            window.maxSize = new Vector2(400, 120);
            window.ShowModal();
        }

        private void OnEnable()
        {
            CreateUI();
        }

        private void CreateUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingTop = 15;
            root.style.paddingBottom = 15;
            root.style.paddingLeft = 15;
            root.style.paddingRight = 15;

            Label titleLabel = new Label("Enter new dialogue name:");
            titleLabel.style.marginBottom = 10;
            titleLabel.style.fontSize = 13;
            root.Add(titleLabel);

            nameField = new TextField();
            if (targetDialogue != null)
            {
                nameField.value = targetDialogue.name;
            }
            nameField.style.marginBottom = 15;
            nameField.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    RenameAndClose();
                }
                else if (evt.keyCode == KeyCode.Escape)
                {
                    Close();
                }
            });
            root.Add(nameField);

            nameField.Focus();
            nameField.SelectAll();

            VisualElement buttonContainer = new VisualElement();
            buttonContainer.style.flexDirection = FlexDirection.Row;
            buttonContainer.style.justifyContent = Justify.FlexEnd;

            Button cancelButton = new Button(() => Close())
            {
                text = "Cancel"
            };
            cancelButton.style.width = 80;
            cancelButton.style.marginRight = 5;
            buttonContainer.Add(cancelButton);

            Button renameButton = new Button(RenameAndClose)
            {
                text = "Rename"
            };
            renameButton.style.width = 80;
            renameButton.style.backgroundColor = new Color(0.2f, 0.6f, 0.3f, 1f);
            buttonContainer.Add(renameButton);

            root.Add(buttonContainer);
        }

        private void RenameAndClose()
        {
            if (targetDialogue == null)
            {
                Close();
                return;
            }

            string newName = nameField.value.Trim();
            string oldName = targetDialogue.name;

            if (string.IsNullOrWhiteSpace(newName))
            {
                EditorUtility.DisplayDialog("Invalid Name",
                    "The name cannot be empty.",
                    "OK");
                return;
            }

            if (newName == oldName)
            {
                Close();
                return;
            }

            if (newName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                EditorUtility.DisplayDialog("Invalid Name",
                    "The name contains invalid characters.",
                    "OK");
                return;
            }

            string oldPath = AssetDatabase.GetAssetPath(targetDialogue);
            string directoryPath = Path.GetDirectoryName(oldPath);
            string newPath = Path.Combine(directoryPath, newName + ".asset");

            if (File.Exists(newPath))
            {
                EditorUtility.DisplayDialog("Name Already Exists",
                    $"A dialogue named '{newName}' already exists. Please choose a different name.",
                    "OK");
                return;
            }

            string assetRenameError = AssetDatabase.RenameAsset(oldPath, newName);
            if (!string.IsNullOrEmpty(assetRenameError))
            {
                EditorUtility.DisplayDialog("Rename Failed",
                    $"Failed to rename dialogue: {assetRenameError}",
                    "OK");
                return;
            }

            targetDialogue.dialogueId = newName;
            EditorUtility.SetDirty(targetDialogue);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (parentWindow != null)
            {
                parentWindow.LoadDialogue(targetDialogue);
            }

            Debug.Log($"Renamed dialogue from '{oldName}' to '{newName}'");

            Close();
        }
    }
}
#endif
