using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using System.IO;

namespace Soulcast.Combat.QTE.Editor
{
    public class QTEPrefabGenerator : EditorWindow
    {
        private const string PREFAB_PATH = "Assets/00 Soulcast/Prefabs/Combat/QTE/";
        private const string SPRITE_PATH = "UI/Skin/";

        [MenuItem("Soul Casters/QTE/Generate All QTE Prefabs")]
        public static void GenerateAllPrefabs()
        {
            if (!Directory.Exists(PREFAB_PATH))
            {
                Directory.CreateDirectory(PREFAB_PATH);
                AssetDatabase.Refresh();
            }

            GenerateTappingQTEPrefab();
            GenerateSwipingQTEPrefab();
            GenerateDrawingQTEPrefab();
            GenerateShoutingQTEPrefab();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("✅ All QTE Prefabs generated successfully!");
            EditorUtility.DisplayDialog("QTE Prefabs Generated", 
                "All 4 QTE prefabs have been created in:\n" + PREFAB_PATH, "OK");
        }

        [MenuItem("Soul Casters/QTE/Generate Tapping QTE Prefab")]
        public static void GenerateTappingQTEPrefab()
        {
            GameObject prefab = CreateBasePrefab("TappingQTE");

            GameObject background = CreatePanel(prefab.transform, "Background");
            SetupPanelVisuals(background, new Color(0.1f, 0.1f, 0.15f, 0.95f));

            GameObject title = CreateText(background.transform, "TitleText", "TAP RAPIDLY!", 48, TextAlignmentOptions.Center);
            SetRectTransform(title, 0.5f, 0.8f, 0.5f, 0.8f, 0, 100, 400, 80);
            title.GetComponent<TextMeshProUGUI>().color = Color.yellow;

            GameObject instruction = CreateText(background.transform, "InstructionText", "Press SPACE or Click!", 28, TextAlignmentOptions.Center);
            SetRectTransform(instruction, 0.5f, 0.65f, 0.5f, 0.65f, 0, 0, 500, 60);

            GameObject counterText = CreateText(background.transform, "CounterText", "0 / 10", 72, TextAlignmentOptions.Center);
            SetRectTransform(counterText, 0.5f, 0.45f, 0.5f, 0.45f, 0, 0, 400, 100);
            counterText.GetComponent<TextMeshProUGUI>().color = Color.white;
            counterText.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;

            GameObject progressBar = CreateProgressBar(background.transform, "ProgressBar");
            SetRectTransform(progressBar, 0.5f, 0.15f, 0.5f, 0.15f, 0, 0, 600, 40);

            var controller = prefab.AddComponent<TappingQTEController>();
            controller.instructionText = instruction.GetComponent<TextMeshProUGUI>();
            controller.counterText = counterText.GetComponent<TextMeshProUGUI>();
            controller.progressBar = progressBar.GetComponent<Slider>();

            SavePrefab(prefab, "TappingQTE");
            Debug.Log("✅ Tapping QTE Prefab created!");
        }

        [MenuItem("Soul Casters/QTE/Generate Swiping QTE Prefab")]
        public static void GenerateSwipingQTEPrefab()
        {
            GameObject prefab = CreateBasePrefab("SwipingQTE");

            GameObject background = CreatePanel(prefab.transform, "Background");
            SetupPanelVisuals(background, new Color(0.1f, 0.15f, 0.1f, 0.95f));

            GameObject title = CreateText(background.transform, "TitleText", "SWIPE THE PATTERN!", 48, TextAlignmentOptions.Center);
            SetRectTransform(title, 0.5f, 0.8f, 0.5f, 0.8f, 0, 100, 500, 80);
            title.GetComponent<TextMeshProUGUI>().color = Color.green;

            GameObject instruction = CreateText(background.transform, "InstructionText", "Follow the arrows!", 28, TextAlignmentOptions.Center);
            SetRectTransform(instruction, 0.5f, 0.65f, 0.5f, 0.65f, 0, 0, 500, 60);

            GameObject arrowContainer = new GameObject("ArrowContainer");
            arrowContainer.transform.SetParent(background.transform);
            var containerRect = arrowContainer.AddComponent<RectTransform>();
            SetRectTransform(arrowContainer, 0.5f, 0.45f, 0.5f, 0.45f, 0, 0, 600, 150);

            GameObject currentArrow = CreateImage(arrowContainer.transform, "CurrentArrow", Color.white);
            SetRectTransform(currentArrow, 0.5f, 0.5f, 0.5f, 0.5f, 0, 0, 120, 120);

            GameObject sequenceText = CreateText(background.transform, "SequenceText", "0 / 5", 36, TextAlignmentOptions.Center);
            SetRectTransform(sequenceText, 0.5f, 0.3f, 0.5f, 0.3f, 0, 0, 300, 60);

            GameObject progressBar = CreateProgressBar(background.transform, "ProgressBar");
            SetRectTransform(progressBar, 0.5f, 0.15f, 0.5f, 0.15f, 0, 0, 600, 40);

            var controller = prefab.AddComponent<SwipingQTEController>();
            controller.instructionText = instruction.GetComponent<TextMeshProUGUI>();
            controller.currentArrowImage = currentArrow.GetComponent<Image>();
            controller.sequenceText = sequenceText.GetComponent<TextMeshProUGUI>();
            controller.progressBar = progressBar.GetComponent<Slider>();

            SavePrefab(prefab, "SwipingQTE");
            Debug.Log("✅ Swiping QTE Prefab created!");
        }

        [MenuItem("Soul Casters/QTE/Generate Drawing QTE Prefab")]
        public static void GenerateDrawingQTEPrefab()
        {
            GameObject prefab = CreateBasePrefab("DrawingQTE");

            GameObject background = CreatePanel(prefab.transform, "Background");
            SetupPanelVisuals(background, new Color(0.15f, 0.1f, 0.15f, 0.95f));

            GameObject title = CreateText(background.transform, "TitleText", "DRAW THE SHAPE!", 48, TextAlignmentOptions.Center);
            SetRectTransform(title, 0.5f, 0.85f, 0.5f, 0.85f, 0, 100, 500, 80);
            title.GetComponent<TextMeshProUGUI>().color = Color.magenta;

            GameObject instruction = CreateText(background.transform, "InstructionText", "Click and drag to draw", 28, TextAlignmentOptions.Center);
            SetRectTransform(instruction, 0.5f, 0.72f, 0.5f, 0.72f, 0, 0, 500, 60);

            GameObject drawingArea = CreatePanel(background.transform, "DrawingArea");
            SetRectTransform(drawingArea, 0.5f, 0.45f, 0.5f, 0.45f, 0, 0, 500, 400);
            drawingArea.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.05f, 0.8f);

            GameObject shapeTemplate = CreateImage(drawingArea.transform, "ShapeTemplate", new Color(0.5f, 0.5f, 0.5f, 0.3f));
            SetRectTransform(shapeTemplate, 0.5f, 0.5f, 0.5f, 0.5f, 0, 0, 250, 250);

            GameObject drawingLine = new GameObject("DrawingLine");
            drawingLine.transform.SetParent(drawingArea.transform);
            var lineRenderer = drawingLine.AddComponent<LineRenderer>();
            lineRenderer.startWidth = 0.05f;
            lineRenderer.endWidth = 0.05f;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startColor = Color.cyan;
            lineRenderer.endColor = Color.cyan;
            lineRenderer.positionCount = 0;
            lineRenderer.useWorldSpace = false;

            GameObject feedbackText = CreateText(background.transform, "FeedbackText", "Accuracy: 0%", 32, TextAlignmentOptions.Center);
            SetRectTransform(feedbackText, 0.5f, 0.18f, 0.5f, 0.18f, 0, 0, 400, 60);
            feedbackText.GetComponent<TextMeshProUGUI>().color = Color.cyan;

            GameObject progressBar = CreateProgressBar(background.transform, "ProgressBar");
            SetRectTransform(progressBar, 0.5f, 0.08f, 0.5f, 0.08f, 0, 0, 600, 40);

            var controller = prefab.AddComponent<DrawingQTEController>();
            controller.instructionText = instruction.GetComponent<TextMeshProUGUI>();
            controller.shapeTemplateImage = shapeTemplate.GetComponent<Image>();
            controller.feedbackText = feedbackText.GetComponent<TextMeshProUGUI>();
            controller.progressBar = progressBar.GetComponent<Slider>();
            controller.drawingLineRenderer = lineRenderer;

            SavePrefab(prefab, "DrawingQTE");
            Debug.Log("✅ Drawing QTE Prefab created!");
        }

        [MenuItem("Soul Casters/QTE/Generate Shouting QTE Prefab")]
        public static void GenerateShoutingQTEPrefab()
        {
            GameObject prefab = CreateBasePrefab("ShoutingQTE");

            GameObject background = CreatePanel(prefab.transform, "Background");
            SetupPanelVisuals(background, new Color(0.15f, 0.1f, 0.1f, 0.95f));

            GameObject title = CreateText(background.transform, "TitleText", "SHOUT!", 56, TextAlignmentOptions.Center);
            SetRectTransform(title, 0.5f, 0.8f, 0.5f, 0.8f, 0, 100, 400, 100);
            title.GetComponent<TextMeshProUGUI>().color = Color.red;
            title.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;

            GameObject instruction = CreateText(background.transform, "InstructionText", "Hold SPACE or use microphone!", 28, TextAlignmentOptions.Center);
            SetRectTransform(instruction, 0.5f, 0.65f, 0.5f, 0.65f, 0, 0, 550, 60);

            GameObject volumeLabel = CreateText(background.transform, "VolumeLabel", "VOLUME:", 24, TextAlignmentOptions.Center);
            SetRectTransform(volumeLabel, 0.5f, 0.52f, 0.5f, 0.52f, 0, 0, 300, 40);

            GameObject volumeBar = CreateProgressBar(background.transform, "VolumeBar", new Color(1f, 0.3f, 0.3f));
            SetRectTransform(volumeBar, 0.5f, 0.45f, 0.5f, 0.45f, 0, 0, 600, 50);

            GameObject feedbackText = CreateText(background.transform, "FeedbackText", "Keep going...", 36, TextAlignmentOptions.Center);
            SetRectTransform(feedbackText, 0.5f, 0.32f, 0.5f, 0.32f, 0, 0, 500, 70);
            feedbackText.GetComponent<TextMeshProUGUI>().color = Color.yellow;
            feedbackText.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;

            GameObject durationLabel = CreateText(background.transform, "DurationLabel", "TIME:", 24, TextAlignmentOptions.Center);
            SetRectTransform(durationLabel, 0.5f, 0.22f, 0.5f, 0.22f, 0, 0, 300, 40);

            GameObject progressBar = CreateProgressBar(background.transform, "ProgressBar");
            SetRectTransform(progressBar, 0.5f, 0.15f, 0.5f, 0.15f, 0, 0, 600, 40);

            var controller = prefab.AddComponent<ShoutingQTEController>();
            controller.instructionText = instruction.GetComponent<TextMeshProUGUI>();
            controller.volumeBar = volumeBar.GetComponent<Slider>();
            controller.feedbackText = feedbackText.GetComponent<TextMeshProUGUI>();
            controller.progressBar = progressBar.GetComponent<Slider>();

            SavePrefab(prefab, "ShoutingQTE");
            Debug.Log("✅ Shouting QTE Prefab created!");
        }

        private static GameObject CreateBasePrefab(string name)
        {
            GameObject prefab = new GameObject(name);

            var canvas = prefab.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var canvasScaler = prefab.AddComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = new Vector2(1920, 1080);
            canvasScaler.matchWidthOrHeight = 0.5f;

            prefab.AddComponent<GraphicRaycaster>();

            return prefab;
        }

        private static GameObject CreatePanel(Transform parent, string name)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);

            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;

            var image = panel.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);

            return panel;
        }

        private static void SetupPanelVisuals(GameObject panel, Color color)
        {
            var image = panel.GetComponent<Image>();
            if (image != null)
            {
                image.color = color;
            }

            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.3f, 0.25f);
            rect.anchorMax = new Vector2(0.7f, 0.75f);
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
        }

        private static GameObject CreateText(Transform parent, string name, string text, int fontSize, TextAlignmentOptions alignment)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);

            var rectTransform = textObj.AddComponent<RectTransform>();
            
            var textComponent = textObj.AddComponent<TextMeshProUGUI>();
            textComponent.text = text;
            textComponent.fontSize = fontSize;
            textComponent.alignment = alignment;
            textComponent.color = Color.white;
            textComponent.enableAutoSizing = false;

            return textObj;
        }

        private static GameObject CreateImage(Transform parent, string name, Color color)
        {
            GameObject imageObj = new GameObject(name);
            imageObj.transform.SetParent(parent);

            var rectTransform = imageObj.AddComponent<RectTransform>();
            
            var image = imageObj.AddComponent<Image>();
            image.color = color;

            return imageObj;
        }

        private static GameObject CreateProgressBar(Transform parent, string name, Color? fillColor = null)
        {
            GameObject sliderObj = new GameObject(name);
            sliderObj.transform.SetParent(parent);

            var rectTransform = sliderObj.AddComponent<RectTransform>();
            
            var slider = sliderObj.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;

            GameObject background = new GameObject("Background");
            background.transform.SetParent(sliderObj.transform);
            var bgRect = background.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            var bgImage = background.AddComponent<Image>();
            bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform);
            var fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = new Vector2(-10, -10);

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform);
            var fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = fillColor ?? new Color(0.3f, 0.8f, 0.3f, 1f);

            slider.fillRect = fillRect;
            slider.targetGraphic = fillImage;

            return sliderObj;
        }

        private static void SetRectTransform(GameObject obj, float anchorX, float anchorY, float pivotX, float pivotY, 
            float offsetX, float offsetY, float width, float height)
        {
            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(anchorX, anchorY);
            rect.anchorMax = new Vector2(anchorX, anchorY);
            rect.pivot = new Vector2(pivotX, pivotY);
            rect.anchoredPosition = new Vector2(offsetX, offsetY);
            rect.sizeDelta = new Vector2(width, height);
        }

        private static void SavePrefab(GameObject obj, string name)
        {
            string path = PREFAB_PATH + name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(obj, path);
            DestroyImmediate(obj);
        }
    }
}
