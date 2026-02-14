using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

namespace Soulcast.UI.InGameMenu.Editor
{
    public class InGameMenuSetupWizard : EditorWindow
    {
        private Canvas targetCanvas;
        private GameObject menuButtonPrefab;
        private bool createExamplePanels = true;

        [MenuItem("Soulcast/UI/In-Game Menu Setup Wizard")]
        public static void ShowWindow()
        {
            var window = GetWindow<InGameMenuSetupWizard>("Menu Setup Wizard");
            window.minSize = new Vector2(400, 300);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("In-Game Menu Setup Wizard", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox("This wizard will create the In-Game Menu structure in your scene.", MessageType.Info);
            GUILayout.Space(10);

            targetCanvas = (Canvas)EditorGUILayout.ObjectField("Target Canvas", targetCanvas, typeof(Canvas), true);
            menuButtonPrefab = (GameObject)EditorGUILayout.ObjectField("Menu Button Prefab", menuButtonPrefab, typeof(GameObject), false);
            
            GUILayout.Space(10);
            createExamplePanels = EditorGUILayout.Toggle("Create Example Panels", createExamplePanels);

            GUILayout.Space(20);

            GUI.enabled = targetCanvas != null;
            if (GUILayout.Button("Create In-Game Menu", GUILayout.Height(40)))
            {
                CreateInGameMenu();
            }
            GUI.enabled = true;

            GUILayout.Space(10);
            if (GUILayout.Button("Create Menu Button Prefab", GUILayout.Height(30)))
            {
                CreateMenuButtonPrefab();
            }
        }

        private void CreateInGameMenu()
        {
            GameObject menuRoot = new GameObject("InGameMenu");
            menuRoot.transform.SetParent(targetCanvas.transform, false);

            RectTransform menuRect = menuRoot.AddComponent<RectTransform>();
            menuRect.anchorMin = Vector2.zero;
            menuRect.anchorMax = Vector2.one;
            menuRect.sizeDelta = Vector2.zero;

            CanvasGroup menuCanvasGroup = menuRoot.AddComponent<CanvasGroup>();
            menuCanvasGroup.alpha = 0f;
            menuCanvasGroup.interactable = false;
            menuCanvasGroup.blocksRaycasts = false;

            GameObject background = new GameObject("Background");
            background.transform.SetParent(menuRoot.transform, false);
            RectTransform bgRect = background.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            Image bgImage = background.AddComponent<Image>();
            bgImage.color = new Color(0, 0, 0, 0.8f);

            GameObject menuPanel = new GameObject("MenuPanel");
            menuPanel.transform.SetParent(menuRoot.transform, false);
            RectTransform panelRect = menuPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(800, 600);
            Image panelImage = menuPanel.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

            CreateHeader(menuPanel.transform);
            GameObject buttonContainer = CreateButtonContainer(menuPanel.transform);
            CreateFooter(menuPanel.transform);

            GameObject panelContainer = new GameObject("PanelContainer");
            panelContainer.transform.SetParent(menuRoot.transform, false);
            RectTransform panelContainerRect = panelContainer.AddComponent<RectTransform>();
            panelContainerRect.anchorMin = Vector2.zero;
            panelContainerRect.anchorMax = Vector2.one;
            panelContainerRect.sizeDelta = Vector2.zero;

            InGameMenuManager manager = menuRoot.AddComponent<InGameMenuManager>();
            
            SerializedObject so = new SerializedObject(manager);
            so.FindProperty("menuRootObject").objectReferenceValue = menuRoot;
            so.FindProperty("buttonContainer").objectReferenceValue = buttonContainer.transform;
            so.FindProperty("panelContainer").objectReferenceValue = panelContainer.transform;
            so.FindProperty("menuButtonPrefab").objectReferenceValue = menuButtonPrefab;
            so.FindProperty("menuCanvasGroup").objectReferenceValue = menuCanvasGroup;
            so.ApplyModifiedProperties();

            menuRoot.SetActive(false);

            EditorUtility.SetDirty(menuRoot);
            Selection.activeGameObject = menuRoot;

            Debug.Log("[InGameMenuSetupWizard] In-Game Menu created successfully!");
        }

        private void CreateHeader(Transform parent)
        {
            GameObject header = new GameObject("Header");
            header.transform.SetParent(parent, false);
            RectTransform headerRect = header.AddComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.sizeDelta = new Vector2(0, 80);

            GameObject title = new GameObject("Title");
            title.transform.SetParent(header.transform, false);
            RectTransform titleRect = title.AddComponent<RectTransform>();
            titleRect.anchorMin = Vector2.zero;
            titleRect.anchorMax = Vector2.one;
            titleRect.sizeDelta = Vector2.zero;
            TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
            titleText.text = "MENU";
            titleText.fontSize = 36;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.white;
        }

        private GameObject CreateButtonContainer(Transform parent)
        {
            GameObject container = new GameObject("ButtonContainer");
            container.transform.SetParent(parent, false);
            RectTransform containerRect = container.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0, 0);
            containerRect.anchorMax = new Vector2(1, 1);
            containerRect.offsetMin = new Vector2(20, 100);
            containerRect.offsetMax = new Vector2(-20, -80);

            GridLayoutGroup grid = container.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(150, 150);
            grid.spacing = new Vector2(10, 10);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 4;
            grid.childAlignment = TextAnchor.UpperCenter;

            return container;
        }

        private void CreateFooter(Transform parent)
        {
            GameObject footer = new GameObject("Footer");
            footer.transform.SetParent(parent, false);
            RectTransform footerRect = footer.AddComponent<RectTransform>();
            footerRect.anchorMin = new Vector2(0, 0);
            footerRect.anchorMax = new Vector2(1, 0);
            footerRect.pivot = new Vector2(0.5f, 0);
            footerRect.sizeDelta = new Vector2(0, 60);

            GameObject hint = new GameObject("CloseHint");
            hint.transform.SetParent(footer.transform, false);
            RectTransform hintRect = hint.AddComponent<RectTransform>();
            hintRect.anchorMin = Vector2.zero;
            hintRect.anchorMax = Vector2.one;
            hintRect.sizeDelta = Vector2.zero;
            TextMeshProUGUI hintText = hint.AddComponent<TextMeshProUGUI>();
            hintText.text = "Press ESC to close";
            hintText.fontSize = 18;
            hintText.alignment = TextAlignmentOptions.Center;
            hintText.color = new Color(0.7f, 0.7f, 0.7f);
        }

        private void CreateMenuButtonPrefab()
        {
            GameObject buttonObj = new GameObject("MenuButton");
            
            RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
            buttonRect.sizeDelta = new Vector2(150, 150);

            Image buttonImage = buttonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            Button button = buttonObj.AddComponent<Button>();
            button.targetGraphic = buttonImage;

            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
            colors.highlightedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
            colors.pressedColor = new Color(0.15f, 0.15f, 0.15f, 1f);
            colors.selectedColor = new Color(0.25f, 0.25f, 0.25f, 1f);
            button.colors = colors;

            GameObject icon = new GameObject("Icon");
            icon.transform.SetParent(buttonObj.transform, false);
            RectTransform iconRect = icon.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.anchoredPosition = new Vector2(0, 15);
            iconRect.sizeDelta = new Vector2(60, 60);
            Image iconImage = icon.AddComponent<Image>();
            iconImage.color = Color.white;

            GameObject nameObj = new GameObject("NameText");
            nameObj.transform.SetParent(buttonObj.transform, false);
            RectTransform nameRect = nameObj.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0);
            nameRect.anchorMax = new Vector2(1, 0);
            nameRect.anchoredPosition = new Vector2(0, 25);
            nameRect.sizeDelta = new Vector2(-10, 40);
            TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
            nameText.text = "Button";
            nameText.fontSize = 16;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.color = Color.white;

            GameObject shortcutIndicator = new GameObject("ShortcutIndicator");
            shortcutIndicator.transform.SetParent(buttonObj.transform, false);
            RectTransform shortcutRect = shortcutIndicator.AddComponent<RectTransform>();
            shortcutRect.anchorMin = new Vector2(1, 1);
            shortcutRect.anchorMax = new Vector2(1, 1);
            shortcutRect.anchoredPosition = new Vector2(-10, -10);
            shortcutRect.sizeDelta = new Vector2(30, 30);
            Image shortcutBg = shortcutIndicator.AddComponent<Image>();
            shortcutBg.color = new Color(0.3f, 0.3f, 0.3f, 0.8f);

            GameObject shortcutTextObj = new GameObject("ShortcutText");
            shortcutTextObj.transform.SetParent(shortcutIndicator.transform, false);
            RectTransform shortcutTextRect = shortcutTextObj.AddComponent<RectTransform>();
            shortcutTextRect.anchorMin = Vector2.zero;
            shortcutTextRect.anchorMax = Vector2.one;
            shortcutTextRect.sizeDelta = Vector2.zero;
            TextMeshProUGUI shortcutText = shortcutTextObj.AddComponent<TextMeshProUGUI>();
            shortcutText.text = "I";
            shortcutText.fontSize = 14;
            shortcutText.alignment = TextAlignmentOptions.Center;
            shortcutText.color = Color.yellow;

            MenuButton menuButton = buttonObj.AddComponent<MenuButton>();
            SerializedObject so = new SerializedObject(menuButton);
            so.FindProperty("button").objectReferenceValue = button;
            so.FindProperty("iconImage").objectReferenceValue = iconImage;
            so.FindProperty("nameText").objectReferenceValue = nameText;
            so.FindProperty("shortcutText").objectReferenceValue = shortcutText;
            so.FindProperty("shortcutIndicator").objectReferenceValue = shortcutIndicator;
            so.ApplyModifiedProperties();

            string path = "Assets/00 Soulcast/Prefabs/UI/MenuButton.prefab";
            string directory = System.IO.Path.GetDirectoryName(path);
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(buttonObj, path);
            DestroyImmediate(buttonObj);

            menuButtonPrefab = prefab;
            
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = prefab;

            Debug.Log($"[InGameMenuSetupWizard] Menu button prefab created at: {path}");
        }
    }
}
