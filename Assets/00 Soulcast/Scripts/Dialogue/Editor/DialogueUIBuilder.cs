#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.DialogueSystem.Editor
{
    public class DialogueUIBuilder : EditorWindow
    {
        [MenuItem("Soulcast/Dialogue System/Create UI Canvas")]
        public static void CreateDialogueUI()
        {
            GameObject canvasObj = new GameObject("Dialogue Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject dialoguePanelObj = CreateDialoguePanel(canvasObj.transform);
            GameObject choiceButtonPrefab = CreateChoiceButtonPrefab();
            GameObject selectionIndicator = CreateSelectionIndicator(canvasObj.transform);

            DialogueUI dialogueUI = canvasObj.AddComponent<DialogueUI>();

            SerializedObject serializedUI = new SerializedObject(dialogueUI);

            SerializedProperty dialoguePanelProp = serializedUI.FindProperty("dialoguePanel");
            if (dialoguePanelProp != null)
            {
                dialoguePanelProp.objectReferenceValue = dialoguePanelObj;
            }

            Transform dialogueContent = dialoguePanelObj.transform.Find("Content");
            if (dialogueContent != null)
            {
                SerializedProperty npcNameProp = serializedUI.FindProperty("npcNameText");
                if (npcNameProp != null)
                {
                    GameObject npcNameObj = dialogueContent.Find("NPC Name")?.gameObject;
                    if (npcNameObj != null)
                    {
                        npcNameProp.objectReferenceValue = npcNameObj.GetComponent<TextMeshProUGUI>();
                    }
                }

                SerializedProperty dialogueTextProp = serializedUI.FindProperty("dialogueText");
                if (dialogueTextProp != null)
                {
                    GameObject dialogueTextObj = dialogueContent.Find("Dialogue Text")?.gameObject;
                    if (dialogueTextObj != null)
                    {
                        dialogueTextProp.objectReferenceValue = dialogueTextObj.GetComponent<TextMeshProUGUI>();
                    }
                }

                SerializedProperty typewriterProp = serializedUI.FindProperty("typewriterEffect");
                if (typewriterProp != null)
                {
                    GameObject dialogueTextObj = dialogueContent.Find("Dialogue Text")?.gameObject;
                    if (dialogueTextObj != null)
                    {
                        typewriterProp.objectReferenceValue = dialogueTextObj.GetComponent<TypewriterEffect>();
                    }
                }

                SerializedProperty choicesContainerProp = serializedUI.FindProperty("choicesContainer");
                if (choicesContainerProp != null)
                {
                    GameObject choicesObj = dialogueContent.Find("Choices Container")?.gameObject;
                    if (choicesObj != null)
                    {
                        choicesContainerProp.objectReferenceValue = choicesObj.transform;
                    }
                }
            }

            SerializedProperty choiceButtonPrefabProp = serializedUI.FindProperty("choiceButtonPrefab");
            if (choiceButtonPrefabProp != null)
            {
                choiceButtonPrefabProp.objectReferenceValue = choiceButtonPrefab;
            }

            SerializedProperty selectionIndicatorProp = serializedUI.FindProperty("selectionIndicator");
            if (selectionIndicatorProp != null)
            {
                selectionIndicatorProp.objectReferenceValue = selectionIndicator;
            }

            SerializedProperty hideUIWhenInactiveProp = serializedUI.FindProperty("hideUIWhenInactive");
            if (hideUIWhenInactiveProp != null)
            {
                hideUIWhenInactiveProp.boolValue = true;
            }

            SerializedProperty enableKeyboardNavigationProp = serializedUI.FindProperty("enableKeyboardNavigation");
            if (enableKeyboardNavigationProp != null)
            {
                enableKeyboardNavigationProp.boolValue = true;
            }

            serializedUI.ApplyModifiedProperties();

            Selection.activeGameObject = canvasObj;
            Debug.Log("Dialogue UI Canvas created successfully!");
            Debug.Log($"Choice Button Prefab created at: {AssetDatabase.GetAssetPath(choiceButtonPrefab)}");
            Debug.Log("Selection Indicator created for keyboard navigation!");
        }

        private static GameObject CreateDialoguePanel(Transform canvasParent)
        {
            GameObject panelObj = new GameObject("Dialogue Panel");
            panelObj.transform.SetParent(canvasParent, false);

            Image panelImage = panelObj.AddComponent<Image>();
            panelImage.color = new Color(0.05f, 0.05f, 0.05f, 0.95f);

            RectTransform panelRect = panelObj.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.1f, 0.05f);
            panelRect.anchorMax = new Vector2(0.9f, 0.35f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            GameObject contentObj = new GameObject("Content");
            contentObj.transform.SetParent(panelObj.transform, false);

            RectTransform contentRect = contentObj.AddComponent<RectTransform>();
            contentRect.anchorMin = Vector2.zero;
            contentRect.anchorMax = Vector2.one;
            contentRect.offsetMin = new Vector2(20, 20);
            contentRect.offsetMax = new Vector2(-20, -20);

            GameObject npcNameObj = CreateText("NPC Name", "NPC Name", contentObj.transform, 28);
            TextMeshProUGUI npcNameTMP = npcNameObj.GetComponent<TextMeshProUGUI>();
            npcNameTMP.fontStyle = FontStyles.Bold;
            npcNameTMP.alignment = TextAlignmentOptions.TopLeft;

            RectTransform npcNameRect = npcNameObj.GetComponent<RectTransform>();
            npcNameRect.anchorMin = new Vector2(0, 0.8f);
            npcNameRect.anchorMax = new Vector2(1, 1);
            npcNameRect.offsetMin = Vector2.zero;
            npcNameRect.offsetMax = Vector2.zero;

            GameObject dialogueTextObj = CreateText("Dialogue Text", "Dialogue text will appear here...", contentObj.transform, 22);
            TextMeshProUGUI dialogueTMP = dialogueTextObj.GetComponent<TextMeshProUGUI>();
            dialogueTMP.alignment = TextAlignmentOptions.TopLeft;
            dialogueTMP.textWrappingMode = TextWrappingModes.Normal;

            RectTransform dialogueTextRect = dialogueTextObj.GetComponent<RectTransform>();
            dialogueTextRect.anchorMin = new Vector2(0, 0.45f);
            dialogueTextRect.anchorMax = new Vector2(1, 0.78f);
            dialogueTextRect.offsetMin = Vector2.zero;
            dialogueTextRect.offsetMax = Vector2.zero;

            TypewriterEffect typewriter = dialogueTextObj.AddComponent<TypewriterEffect>();
            SerializedObject serializedTypewriter = new SerializedObject(typewriter);
            SerializedProperty textComponentProp = serializedTypewriter.FindProperty("textComponent");
            if (textComponentProp != null)
            {
                textComponentProp.objectReferenceValue = dialogueTMP;
            }
            SerializedProperty charactersPerSecondProp = serializedTypewriter.FindProperty("charactersPerSecond");
            if (charactersPerSecondProp != null)
            {
                charactersPerSecondProp.floatValue = 30f;
            }
            SerializedProperty skipOnAnyKeyProp = serializedTypewriter.FindProperty("skipOnAnyKey");
            if (skipOnAnyKeyProp != null)
            {
                skipOnAnyKeyProp.boolValue = true;
            }
            serializedTypewriter.ApplyModifiedProperties();

            GameObject choicesContainerObj = new GameObject("Choices Container");
            choicesContainerObj.transform.SetParent(contentObj.transform, false);

            RectTransform choicesRect = choicesContainerObj.AddComponent<RectTransform>();
            choicesRect.anchorMin = new Vector2(0, 0);
            choicesRect.anchorMax = new Vector2(1, 0.4f);
            choicesRect.offsetMin = Vector2.zero;
            choicesRect.offsetMax = Vector2.zero;

            VerticalLayoutGroup layoutGroup = choicesContainerObj.AddComponent<VerticalLayoutGroup>();
            layoutGroup.spacing = 10;
            layoutGroup.childAlignment = TextAnchor.LowerLeft;
            layoutGroup.childControlWidth = true;
            layoutGroup.childControlHeight = false;
            layoutGroup.childForceExpandWidth = true;
            layoutGroup.childForceExpandHeight = false;

            ContentSizeFitter sizeFitter = choicesContainerObj.AddComponent<ContentSizeFitter>();
            sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            return panelObj;
        }

        private static GameObject CreateSelectionIndicator(Transform canvasParent)
        {
            GameObject indicatorObj = new GameObject("Selection Indicator");
            indicatorObj.transform.SetParent(canvasParent, false);

            Image indicatorImage = indicatorObj.AddComponent<Image>();
            indicatorImage.color = new Color(1f, 0.9f, 0.4f, 1f);

            RectTransform indicatorRect = indicatorObj.GetComponent<RectTransform>();
            indicatorRect.sizeDelta = new Vector2(40, 40);
            indicatorRect.anchorMin = new Vector2(0, 0.5f);
            indicatorRect.anchorMax = new Vector2(0, 0.5f);
            indicatorRect.pivot = new Vector2(1f, 0.5f);

            GameObject iconTextObj = new GameObject("Icon");
            iconTextObj.transform.SetParent(indicatorObj.transform, false);

            TextMeshProUGUI iconTMP = iconTextObj.AddComponent<TextMeshProUGUI>();
            iconTMP.text = "▶";
            iconTMP.fontSize = 32;
            iconTMP.color = new Color(1f, 0.9f, 0.4f, 1f);
            iconTMP.alignment = TextAlignmentOptions.Center;
            iconTMP.fontStyle = FontStyles.Bold;

            RectTransform iconRect = iconTextObj.GetComponent<RectTransform>();
            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;

            Shadow shadow = iconTextObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.8f);
            shadow.effectDistance = new Vector2(2, -2);

            indicatorObj.SetActive(false);

            return indicatorObj;
        }

        private static GameObject CreateChoiceButtonPrefab()
        {
            GameObject choiceButtonObj = new GameObject("Choice Button");

            Image buttonImage = choiceButtonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.4f, 0.7f, 1f);

            Button button = choiceButtonObj.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.2f, 0.4f, 0.7f, 1f);
            colors.highlightedColor = new Color(0.3f, 0.5f, 0.85f, 1f);
            colors.pressedColor = new Color(0.15f, 0.35f, 0.6f, 1f);
            colors.selectedColor = new Color(0.25f, 0.45f, 0.75f, 1f);
            button.colors = colors;

            RectTransform buttonRect = choiceButtonObj.GetComponent<RectTransform>();
            buttonRect.sizeDelta = new Vector2(0, 60);

            LayoutElement layoutElement = choiceButtonObj.AddComponent<LayoutElement>();
            layoutElement.minHeight = 60;
            layoutElement.preferredHeight = 60;

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(choiceButtonObj.transform, false);

            TextMeshProUGUI textTMP = textObj.AddComponent<TextMeshProUGUI>();
            textTMP.text = "Choice Text";
            textTMP.fontSize = 20;
            textTMP.color = Color.white;
            textTMP.alignment = TextAlignmentOptions.Left;
            textTMP.textWrappingMode = TextWrappingModes.Normal;

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(50, 5);
            textRect.offsetMax = new Vector2(-15, -5);

            string prefabPath = "Assets/00 Soulcast/Prefabs/UI/DialogueChoiceButton.prefab";
            string directory = System.IO.Path.GetDirectoryName(prefabPath);

            if (!AssetDatabase.IsValidFolder(directory))
            {
                string[] folders = directory.Split('/');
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
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(choiceButtonObj, prefabPath);
            Object.DestroyImmediate(choiceButtonObj);

            return prefab;
        }

        private static GameObject CreateText(string name, string text, Transform parent, int fontSize = 24)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;

            return textObj;
        }

        [MenuItem("Soulcast/Dialogue System/Create Choice Button Prefab Only")]
        public static void CreateChoiceButtonPrefabOnly()
        {
            GameObject prefab = CreateChoiceButtonPrefab();
            Selection.activeObject = prefab;
            Debug.Log($"Choice Button Prefab created at: {AssetDatabase.GetAssetPath(prefab)}");
        }
    }
}
#endif
