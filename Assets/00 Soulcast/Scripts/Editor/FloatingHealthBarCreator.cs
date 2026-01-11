using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.UI;

namespace Soulcast.Editor
{
    public class FloatingHealthBarCreator : EditorWindow
    {
        private Vector2 barSize = new Vector2(100f, 10f);
        private float barSpacing = 5f;
        private Color hpColor = Color.green;
        private Color hpBackgroundColor = new Color(0.3f, 0.3f, 0.3f, 0.8f);
        private Color energyColor = Color.cyan;
        private Color energyBackgroundColor = new Color(0.3f, 0.3f, 0.3f, 0.8f);
        private bool includeLevel = true;
        private bool includeHPText = false;
        private bool includeEnergyText = true;

        [MenuItem("Soul Casters/Combat/Create Floating Health Bar")]
        public static void ShowWindow()
        {
            GetWindow<FloatingHealthBarCreator>("Health Bar Creator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Floating Health Bar Creator", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            barSize = EditorGUILayout.Vector2Field("Bar Size", barSize);
            barSpacing = EditorGUILayout.FloatField("Bar Spacing", barSpacing);
            
            EditorGUILayout.Space();
            GUILayout.Label("HP Bar Colors", EditorStyles.boldLabel);
            hpColor = EditorGUILayout.ColorField("Fill Color", hpColor);
            hpBackgroundColor = EditorGUILayout.ColorField("Background Color", hpBackgroundColor);
            
            EditorGUILayout.Space();
            GUILayout.Label("Energy Bar Colors", EditorStyles.boldLabel);
            energyColor = EditorGUILayout.ColorField("Fill Color", energyColor);
            energyBackgroundColor = EditorGUILayout.ColorField("Background Color", energyBackgroundColor);
            
            EditorGUILayout.Space();
            includeLevel = EditorGUILayout.Toggle("Include Level Text", includeLevel);
            includeHPText = EditorGUILayout.Toggle("Include HP Text", includeHPText);
            includeEnergyText = EditorGUILayout.Toggle("Include Energy Text", includeEnergyText);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Floating Health Bar", GUILayout.Height(30)))
            {
                CreateHealthBar();
            }

            EditorGUILayout.HelpBox(
                "Dit creëert een World Space Canvas met HP en Energy sliders.\n\n" +
                "Sleep het resultaat naar je Prefabs folder en gebruik het in CombatantSpawner.",
                MessageType.Info
            );
        }

        private void CreateHealthBar()
        {
            GameObject healthBarRoot = new GameObject("FloatingHealthBar");
            
            Canvas canvas = healthBarRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            
            CanvasScaler scaler = healthBarRoot.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 10;
            
            GraphicRaycaster raycaster = healthBarRoot.AddComponent<GraphicRaycaster>();
            
            RectTransform canvasRect = healthBarRoot.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(barSize.x, (barSize.y * 2) + barSpacing + 20);
            canvasRect.localScale = new Vector3(0.01f, 0.01f, 0.01f);
            
            GameObject container = new GameObject("Container");
            container.transform.SetParent(healthBarRoot.transform, false);
            RectTransform containerRect = container.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            containerRect.sizeDelta = canvasRect.sizeDelta;
            
            float yPos = barSize.y / 2 + barSpacing / 2;
            
            GameObject hpSlider = CreateSlider("HP Slider", container.transform, new Vector2(0, yPos), 
                barSize, hpColor, hpBackgroundColor);
            
            GameObject energySlider = CreateSlider("Energy Slider", container.transform, new Vector2(0, -yPos), 
                barSize, energyColor, energyBackgroundColor);
            
            GameObject levelTextObj = null;
            GameObject hpTextObj = null;
            GameObject energyTextObj = null;
            
            if (includeLevel)
            {
                levelTextObj = new GameObject("Level Text");
                levelTextObj.transform.SetParent(container.transform, false);
                
                RectTransform levelRect = levelTextObj.AddComponent<RectTransform>();
                levelRect.anchorMin = new Vector2(0.5f, 0.5f);
                levelRect.anchorMax = new Vector2(0.5f, 0.5f);
                levelRect.pivot = new Vector2(0.5f, 0.5f);
                levelRect.anchoredPosition = new Vector2(0, yPos + barSize.y + 5);
                levelRect.sizeDelta = new Vector2(30, 20);
                
                TextMeshProUGUI levelText = levelTextObj.AddComponent<TextMeshProUGUI>();
                levelText.text = "1";
                levelText.fontSize = 14;
                levelText.alignment = TextAlignmentOptions.Center;
                levelText.color = Color.white;
                levelText.fontStyle = FontStyles.Bold;
            }

            if (includeHPText)
            {
                hpTextObj = new GameObject("HP Text");
                hpTextObj.transform.SetParent(container.transform, false);
                
                RectTransform hpTextRect = hpTextObj.AddComponent<RectTransform>();
                hpTextRect.anchorMin = new Vector2(0.5f, 0.5f);
                hpTextRect.anchorMax = new Vector2(0.5f, 0.5f);
                hpTextRect.pivot = new Vector2(0.5f, 0.5f);
                hpTextRect.anchoredPosition = new Vector2(0, yPos - barSize.y - 2);
                hpTextRect.sizeDelta = new Vector2(80, 15);
                
                TextMeshProUGUI hpText = hpTextObj.AddComponent<TextMeshProUGUI>();
                hpText.text = "100/100";
                hpText.fontSize = 9;
                hpText.alignment = TextAlignmentOptions.Center;
                hpText.color = Color.white;
                hpText.fontStyle = FontStyles.Normal;
            }

            if (includeEnergyText)
            {
                energyTextObj = new GameObject("Energy Text");
                energyTextObj.transform.SetParent(container.transform, false);
                
                RectTransform energyTextRect = energyTextObj.AddComponent<RectTransform>();
                energyTextRect.anchorMin = new Vector2(0.5f, 0.5f);
                energyTextRect.anchorMax = new Vector2(0.5f, 0.5f);
                energyTextRect.pivot = new Vector2(0.5f, 0.5f);
                energyTextRect.anchoredPosition = new Vector2(0, -yPos - barSize.y - 2);
                energyTextRect.sizeDelta = new Vector2(80, 15);
                
                TextMeshProUGUI energyText = energyTextObj.AddComponent<TextMeshProUGUI>();
                energyText.text = "100/100";
                energyText.fontSize = 9;
                energyText.alignment = TextAlignmentOptions.Center;
                energyText.color = Color.cyan;
                energyText.fontStyle = FontStyles.Normal;
            }
            
            FloatingHealthBar healthBarComponent = healthBarRoot.AddComponent<FloatingHealthBar>();
            
            SerializedObject serializedHealthBar = new SerializedObject(healthBarComponent);
            serializedHealthBar.FindProperty("hpSlider").objectReferenceValue = hpSlider.GetComponent<Slider>();
            serializedHealthBar.FindProperty("energySlider").objectReferenceValue = energySlider.GetComponent<Slider>();
            serializedHealthBar.FindProperty("canvas").objectReferenceValue = canvas;
            
            if (levelTextObj != null)
            {
                serializedHealthBar.FindProperty("levelText").objectReferenceValue = levelTextObj.GetComponent<TextMeshProUGUI>();
            }

            if (hpTextObj != null)
            {
                serializedHealthBar.FindProperty("hpText").objectReferenceValue = hpTextObj.GetComponent<TextMeshProUGUI>();
            }

            if (energyTextObj != null)
            {
                serializedHealthBar.FindProperty("energyText").objectReferenceValue = energyTextObj.GetComponent<TextMeshProUGUI>();
            }
            
            serializedHealthBar.ApplyModifiedProperties();
            
            Selection.activeGameObject = healthBarRoot;
            
            Debug.Log("Floating Health Bar created! Maak er een prefab van en sleep het naar CombatantSpawner.");
        }

        private GameObject CreateSlider(string name, Transform parent, Vector2 position, Vector2 size, 
            Color fillColor, Color backgroundColor)
        {
            GameObject sliderObj = new GameObject(name);
            sliderObj.transform.SetParent(parent, false);
            
            RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
            sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
            sliderRect.pivot = new Vector2(0.5f, 0.5f);
            sliderRect.anchoredPosition = position;
            sliderRect.sizeDelta = size;
            
            Slider slider = sliderObj.AddComponent<Slider>();
            slider.transition = Selectable.Transition.None;
            slider.interactable = false;
            
            GameObject background = new GameObject("Background");
            background.transform.SetParent(sliderObj.transform, false);
            RectTransform bgRect = background.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            
            Image bgImage = background.AddComponent<Image>();
            bgImage.color = backgroundColor;
            
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = Vector2.zero;
            
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = fillColor;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            
            slider.fillRect = fillRect;
            slider.targetGraphic = fillImage;
            
            return sliderObj;
        }
    }
}
