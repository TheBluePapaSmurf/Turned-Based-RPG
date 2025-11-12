using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.CharacterCustomization.Editor
{
    public class CharacterCustomizationUIBuilder : EditorWindow
    {
        [MenuItem("Soulcast/Character Customization/Create UI Canvas")]
        public static void CreateUI()
        {
            GameObject canvasObj = new GameObject("Character Customization Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject panelObj = new GameObject("Customization Panel");
            panelObj.transform.SetParent(canvasObj.transform, false);
            Image panelImage = panelObj.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

            RectTransform panelRect = panelObj.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.7f, 0.1f);
            panelRect.anchorMax = new Vector2(0.95f, 0.9f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            GameObject titleObj = CreateText("Title", "Character Customization", panelObj.transform, 32);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.9f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(20, -10);
            titleRect.offsetMax = new Vector2(-20, -10);

            float yPos = 0.82f;
            float spacing = 0.11f;

            CreateCustomizationSection(panelObj.transform, "Gender", yPos, out GameObject genderPrevBtn, out GameObject genderNextBtn, out GameObject genderLabel);
            yPos -= spacing;

            CreateCustomizationSection(panelObj.transform, "Body", yPos, out GameObject bodyPrevBtn, out GameObject bodyNextBtn, out GameObject bodyLabel);
            yPos -= spacing;

            CreateCustomizationSection(panelObj.transform, "Head", yPos, out GameObject headPrevBtn, out GameObject headNextBtn, out GameObject headLabel);
            yPos -= spacing;

            CreateCustomizationSection(panelObj.transform, "Hair", yPos, out GameObject hairPrevBtn, out GameObject hairNextBtn, out GameObject hairLabel);
            yPos -= spacing;

            CreateCustomizationSection(panelObj.transform, "Eyes", yPos, out GameObject eyesPrevBtn, out GameObject eyesNextBtn, out GameObject eyesLabel);
            yPos -= spacing;

            CreateCustomizationSection(panelObj.transform, "Mouth", yPos, out GameObject mouthPrevBtn, out GameObject mouthNextBtn, out GameObject mouthLabel);

            GameObject randomBtn = CreateButton("Randomize Button", "Randomize", panelObj.transform);
            RectTransform randomRect = randomBtn.GetComponent<RectTransform>();
            randomRect.anchorMin = new Vector2(0.05f, 0.12f);
            randomRect.anchorMax = new Vector2(0.48f, 0.18f);
            randomRect.offsetMin = Vector2.zero;
            randomRect.offsetMax = Vector2.zero;

            GameObject confirmBtn = CreateButton("Confirm Button", "Confirm", panelObj.transform);
            RectTransform confirmRect = confirmBtn.GetComponent<RectTransform>();
            confirmRect.anchorMin = new Vector2(0.52f, 0.12f);
            confirmRect.anchorMax = new Vector2(0.95f, 0.18f);
            confirmRect.offsetMin = Vector2.zero;
            confirmRect.offsetMax = Vector2.zero;

            GameObject nameInputPanelObj = CreateNameInputPanel(canvasObj.transform);

            CharacterCustomizationUI uiController = canvasObj.AddComponent<CharacterCustomizationUI>();

            SerializedObject serializedUI = new SerializedObject(uiController);

            SetComponentField(serializedUI, "nameInputPanel", nameInputPanelObj);

            SetButtonField(serializedUI, "maleButton", genderPrevBtn);
            SetButtonField(serializedUI, "femaleButton", genderNextBtn);
            SetTextField(serializedUI, "genderLabel", genderLabel);

            SetButtonField(serializedUI, "bodyPreviousButton", bodyPrevBtn);
            SetButtonField(serializedUI, "bodyNextButton", bodyNextBtn);
            SetTextField(serializedUI, "bodyLabel", bodyLabel);

            SetButtonField(serializedUI, "headPreviousButton", headPrevBtn);
            SetButtonField(serializedUI, "headNextButton", headNextBtn);
            SetTextField(serializedUI, "headLabel", headLabel);

            SetButtonField(serializedUI, "hairPreviousButton", hairPrevBtn);
            SetButtonField(serializedUI, "hairNextButton", hairNextBtn);
            SetTextField(serializedUI, "hairLabel", hairLabel);

            SetButtonField(serializedUI, "eyesPreviousButton", eyesPrevBtn);
            SetButtonField(serializedUI, "eyesNextButton", eyesNextBtn);
            SetTextField(serializedUI, "eyesLabel", eyesLabel);

            SetButtonField(serializedUI, "mouthPreviousButton", mouthPrevBtn);
            SetButtonField(serializedUI, "mouthNextButton", mouthNextBtn);
            SetTextField(serializedUI, "mouthLabel", mouthLabel);

            SetButtonField(serializedUI, "randomizeButton", randomBtn);
            SetButtonField(serializedUI, "confirmButton", confirmBtn);

            serializedUI.ApplyModifiedProperties();

            Selection.activeGameObject = canvasObj;
            Debug.Log("Character Customization UI Created successfully!");
            Debug.Log("Name Input Panel created and connected!");
        }

        private static GameObject CreateNameInputPanel(Transform canvasParent)
        {
            GameObject panelRoot = new GameObject("Name Input Panel");
            panelRoot.transform.SetParent(canvasParent, false);

            RectTransform rootRect = panelRoot.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            GameObject background = new GameObject("Background");
            background.transform.SetParent(panelRoot.transform, false);
            Image bgImage = background.AddComponent<Image>();
            bgImage.color = new Color(0, 0, 0, 0.8f);
            RectTransform bgRect = background.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            GameObject panel = new GameObject("Panel");
            panel.transform.SetParent(panelRoot.transform, false);
            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0.15f, 0.15f, 0.15f, 1f);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.3f, 0.35f);
            panelRect.anchorMax = new Vector2(0.7f, 0.65f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            GameObject title = CreateText("Title", "Enter Your Name", panel.transform, 28);
            RectTransform titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.1f, 0.75f);
            titleRect.anchorMax = new Vector2(0.9f, 0.9f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;

            GameObject inputFieldObj = CreateInputField("Name Input Field", "Enter name...", panel.transform);
            RectTransform inputRect = inputFieldObj.GetComponent<RectTransform>();
            inputRect.anchorMin = new Vector2(0.1f, 0.55f);
            inputRect.anchorMax = new Vector2(0.9f, 0.7f);
            inputRect.offsetMin = Vector2.zero;
            inputRect.offsetMax = Vector2.zero;

            GameObject errorText = CreateText("Error Message", "Error message here", panel.transform, 16);
            TextMeshProUGUI errorTMP = errorText.GetComponent<TextMeshProUGUI>();
            errorTMP.color = new Color(1f, 0.3f, 0.3f, 1f);
            RectTransform errorRect = errorText.GetComponent<RectTransform>();
            errorRect.anchorMin = new Vector2(0.1f, 0.45f);
            errorRect.anchorMax = new Vector2(0.9f, 0.55f);
            errorRect.offsetMin = Vector2.zero;
            errorRect.offsetMax = Vector2.zero;
            errorText.SetActive(false);

            GameObject cancelBtn = CreateButton("Cancel Button", "Cancel", panel.transform);
            RectTransform cancelRect = cancelBtn.GetComponent<RectTransform>();
            cancelRect.anchorMin = new Vector2(0.1f, 0.15f);
            cancelRect.anchorMax = new Vector2(0.45f, 0.35f);
            cancelRect.offsetMin = Vector2.zero;
            cancelRect.offsetMax = Vector2.zero;

            GameObject confirmBtn = CreateButton("Confirm Button", "Confirm", panel.transform);
            RectTransform confirmRect = confirmBtn.GetComponent<RectTransform>();
            confirmRect.anchorMin = new Vector2(0.55f, 0.15f);
            confirmRect.anchorMax = new Vector2(0.9f, 0.35f);
            confirmRect.offsetMin = Vector2.zero;
            confirmRect.offsetMax = Vector2.zero;

            Image confirmBtnImage = confirmBtn.GetComponent<Image>();
            confirmBtnImage.color = new Color(0.3f, 0.8f, 0.3f, 1f);

            CharacterNameInputPanel nameInputPanel = panelRoot.AddComponent<CharacterNameInputPanel>();

            SerializedObject serializedPanel = new SerializedObject(nameInputPanel);

            SerializedProperty panelRootProp = serializedPanel.FindProperty("panelRoot");
            if (panelRootProp != null) panelRootProp.objectReferenceValue = panelRoot;

            SerializedProperty inputFieldProp = serializedPanel.FindProperty("nameInputField");
            if (inputFieldProp != null) inputFieldProp.objectReferenceValue = inputFieldObj.GetComponent<TMP_InputField>();

            SerializedProperty confirmBtnProp = serializedPanel.FindProperty("confirmButton");
            if (confirmBtnProp != null) confirmBtnProp.objectReferenceValue = confirmBtn.GetComponent<Button>();

            SerializedProperty cancelBtnProp = serializedPanel.FindProperty("cancelButton");
            if (cancelBtnProp != null) cancelBtnProp.objectReferenceValue = cancelBtn.GetComponent<Button>();

            SerializedProperty errorTextProp = serializedPanel.FindProperty("errorMessageText");
            if (errorTextProp != null) errorTextProp.objectReferenceValue = errorText.GetComponent<TextMeshProUGUI>();

            serializedPanel.ApplyModifiedProperties();

            panelRoot.SetActive(false);

            return panelRoot;
        }

        private static GameObject CreateInputField(string name, string placeholder, Transform parent)
        {
            GameObject inputFieldObj = new GameObject(name);
            inputFieldObj.transform.SetParent(parent, false);

            Image bgImage = inputFieldObj.AddComponent<Image>();
            bgImage.color = new Color(0.25f, 0.25f, 0.25f, 1f);

            TMP_InputField inputField = inputFieldObj.AddComponent<TMP_InputField>();

            GameObject textArea = new GameObject("Text Area");
            textArea.transform.SetParent(inputFieldObj.transform, false);
            RectTransform textAreaRect = textArea.AddComponent<RectTransform>();
            textAreaRect.anchorMin = Vector2.zero;
            textAreaRect.anchorMax = Vector2.one;
            textAreaRect.offsetMin = new Vector2(10, 5);
            textAreaRect.offsetMax = new Vector2(-10, -5);
            textArea.AddComponent<RectMask2D>();

            GameObject placeholderObj = new GameObject("Placeholder");
            placeholderObj.transform.SetParent(textArea.transform, false);
            TextMeshProUGUI placeholderTMP = placeholderObj.AddComponent<TextMeshProUGUI>();
            placeholderTMP.text = placeholder;
            placeholderTMP.fontSize = 20;
            placeholderTMP.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);
            placeholderTMP.fontStyle = FontStyles.Italic;
            RectTransform placeholderRect = placeholderObj.GetComponent<RectTransform>();
            placeholderRect.anchorMin = Vector2.zero;
            placeholderRect.anchorMax = Vector2.one;
            placeholderRect.offsetMin = Vector2.zero;
            placeholderRect.offsetMax = Vector2.zero;

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(textArea.transform, false);
            TextMeshProUGUI textTMP = textObj.AddComponent<TextMeshProUGUI>();
            textTMP.text = "";
            textTMP.fontSize = 20;
            textTMP.color = Color.white;
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            inputField.textViewport = textAreaRect;
            inputField.textComponent = textTMP;
            inputField.placeholder = placeholderTMP;
            inputField.characterLimit = 20;

            return inputFieldObj;
        }

        private static void CreateCustomizationSection(Transform parent, string labelText, float yPosition, out GameObject prevButton, out GameObject nextButton, out GameObject label)
        {
            GameObject sectionLabel = CreateText($"{labelText} Label Text", labelText, parent, 20);
            RectTransform sectionLabelRect = sectionLabel.GetComponent<RectTransform>();
            sectionLabelRect.anchorMin = new Vector2(0.05f, yPosition - 0.02f);
            sectionLabelRect.anchorMax = new Vector2(0.95f, yPosition + 0.03f);
            sectionLabelRect.offsetMin = Vector2.zero;
            sectionLabelRect.offsetMax = Vector2.zero;
            sectionLabel.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Left;

            prevButton = CreateButton($"{labelText} Previous", labelText == "Gender" ? "Male" : "<", parent);
            RectTransform prevRect = prevButton.GetComponent<RectTransform>();
            prevRect.anchorMin = new Vector2(0.05f, yPosition - 0.08f);
            prevRect.anchorMax = new Vector2(0.35f, yPosition - 0.03f);
            prevRect.offsetMin = Vector2.zero;
            prevRect.offsetMax = Vector2.zero;

            label = CreateText($"{labelText} Value", "1", parent, 18);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.37f, yPosition - 0.08f);
            labelRect.anchorMax = new Vector2(0.63f, yPosition - 0.03f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            nextButton = CreateButton($"{labelText} Next", labelText == "Gender" ? "Female" : ">", parent);
            RectTransform nextRect = nextButton.GetComponent<RectTransform>();
            nextRect.anchorMin = new Vector2(0.65f, yPosition - 0.08f);
            nextRect.anchorMax = new Vector2(0.95f, yPosition - 0.03f);
            nextRect.offsetMin = Vector2.zero;
            nextRect.offsetMax = Vector2.zero;
        }

        private static GameObject CreateButton(string name, string text, Transform parent)
        {
            GameObject buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent, false);

            Image image = buttonObj.AddComponent<Image>();
            image.color = new Color(0.3f, 0.6f, 0.9f, 1f);

            Button button = buttonObj.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.4f, 0.7f, 1f, 1f);
            colors.pressedColor = new Color(0.2f, 0.5f, 0.8f, 1f);
            button.colors = colors;

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform, false);

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 18;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return buttonObj;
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

        private static void SetButtonField(SerializedObject obj, string fieldName, GameObject button)
        {
            SerializedProperty prop = obj.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = button.GetComponent<Button>();
            }
        }

        private static void SetTextField(SerializedObject obj, string fieldName, GameObject textObj)
        {
            SerializedProperty prop = obj.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = textObj.GetComponent<TextMeshProUGUI>();
            }
        }

        private static void SetComponentField(SerializedObject obj, string fieldName, GameObject gameObject)
        {
            SerializedProperty prop = obj.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = gameObject.GetComponent<CharacterNameInputPanel>();
            }
        }
    }
}
