using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.Combat.Core;
using Soulcast.Combat.UI;

namespace Soulcast.Editor
{
    public class CombatArenaGenerator : EditorWindow
    {
        private int playerTeamSize = 4;
        private int enemyTeamSize = 4;

        [MenuItem("Soul Casters/Combat/Generate Arena Combat UI")]
        public static void ShowWindow()
        {
            GetWindow<CombatArenaGenerator>("Combat Arena Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Combat Arena UI Generator", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "Genereert arena-style combat UI met floating healthbars en skill panel onderaan (zoals in de screenshot).",
                MessageType.Info
            );

            GUILayout.Space(10);

            playerTeamSize = EditorGUILayout.IntSlider("Player Team Size", playerTeamSize, 1, 6);
            enemyTeamSize = EditorGUILayout.IntSlider("Enemy Team Size", enemyTeamSize, 1, 6);

            GUILayout.Space(20);

            if (GUILayout.Button("Generate Combat UI", GUILayout.Height(40)))
            {
                GenerateCombatUI();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Clear Existing UI", GUILayout.Height(30)))
            {
                ClearExistingUI();
            }
        }

        private void GenerateCombatUI()
        {
            ClearExistingUI();

            CreateFloatingHealthBarPrefab();
            CreateScreenSpaceUI();
            CreateArenaSpawnPoints();

            Debug.Log("<color=green>✓ Combat Arena UI succesvol gegenereerd!</color>");
        }

        private void ClearExistingUI()
        {
            DestroyIfExists("Combat UI Canvas");
            DestroyIfExists("Combat Arena");
            DestroyIfExists("Floating Health Bar Template");
        }

        private void DestroyIfExists(string name)
        {
            GameObject obj = GameObject.Find(name);
            if (obj != null) DestroyImmediate(obj);
        }

        private void CreateFloatingHealthBarPrefab()
        {
            GameObject template = new GameObject("Floating Health Bar Template");
            
            Canvas canvas = template.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            
            RectTransform rt = template.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 50);
            rt.localScale = new Vector3(0.01f, 0.01f, 0.01f);

            template.AddComponent<CanvasScaler>();
            template.AddComponent<GraphicRaycaster>();

            GameObject bg = CreateUIChild("Background", template);
            SetRect(bg, Vector2.zero, Vector2.one, Vector2.zero);
            bg.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.8f);

            GameObject level = CreateUIChild("Level", template);
            SetRect(level, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(40, 60));
            level.GetComponent<RectTransform>().anchoredPosition = new Vector2(30, 0);
            Image levelImg = level.AddComponent<Image>();
            levelImg.color = new Color(0.2f, 0.2f, 0.3f);
            levelImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

            GameObject levelText = CreateTextChild("Text", level, "30", 24);
            SetRect(levelText, Vector2.zero, Vector2.one, Vector2.zero);

            GameObject hpBar = CreateBar(template, "HP Bar", new Vector2(70, 0.5f), new Vector2(190, 24), Color.green);
            GameObject energyBar = CreateBar(template, "Energy Bar", new Vector2(70, 0.5f), new Vector2(190, 12), new Color(0.3f, 0.6f, 1f));
            energyBar.GetComponent<RectTransform>().anchoredPosition += Vector2.down * 18;

            FloatingHealthBar healthBar = template.AddComponent<FloatingHealthBar>();
            
            SerializedObject so = new SerializedObject(healthBar);
            so.FindProperty("hpFillImage").objectReferenceValue = hpBar.transform.Find("Fill").GetComponent<Image>();
            so.FindProperty("energyFillImage").objectReferenceValue = energyBar.transform.Find("Fill").GetComponent<Image>();
            so.FindProperty("levelText").objectReferenceValue = levelText.GetComponent<TextMeshProUGUI>();
            so.FindProperty("canvas").objectReferenceValue = canvas;
            so.ApplyModifiedProperties();

            Debug.Log("✓ Floating Health Bar template aangemaakt");
        }

        private GameObject CreateBar(GameObject parent, string name, Vector2 anchorPos, Vector2 size, Color fillColor)
        {
            GameObject bar = CreateUIChild(name, parent);
            RectTransform rt = bar.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchorPos;
            rt.sizeDelta = size;
            rt.anchoredPosition = Vector2.zero;
            bar.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);

            GameObject fill = CreateUIChild("Fill", bar);
            SetRect(fill, Vector2.zero, Vector2.one, new Vector2(-4, -4));
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = fillColor;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;

            return bar;
        }

        private void CreateScreenSpaceUI()
        {
            GameObject canvas = new GameObject("Combat UI Canvas");
            Canvas c = canvas.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 100;

            CanvasScaler scaler = canvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            canvas.AddComponent<GraphicRaycaster>();

            GameObject skillPanel = CreateSkillPanel(canvas);
            CreateBottomLeftButtons(canvas);

            Debug.Log("✓ Screen Space UI aangemaakt");
        }

        private GameObject CreateSkillPanel(GameObject parent)
        {
            GameObject panel = CreateUIChild("Skill Panel", parent);
            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(1, 0);
            rt.anchoredPosition = new Vector2(-20, 20);
            rt.sizeDelta = new Vector2(450, 120);

            HorizontalLayoutGroup layout = panel.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 15;
            layout.padding = new RectOffset(10, 10, 10, 10);

            SkillButton[] buttons = new SkillButton[3];
            for (int i = 0; i < 3; i++)
            {
                buttons[i] = CreateSkillButton(panel, $"Skill {i + 1}");
            }

            SkillPanel skillPanelComp = panel.AddComponent<SkillPanel>();
            SerializedObject so = new SerializedObject(skillPanelComp);
            so.FindProperty("skillButton1").objectReferenceValue = buttons[0];
            so.FindProperty("skillButton2").objectReferenceValue = buttons[1];
            so.FindProperty("skillButton3").objectReferenceValue = buttons[2];
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.ApplyModifiedProperties();

            return panel;
        }

        private SkillButton CreateSkillButton(GameObject parent, string name)
        {
            GameObject btn = CreateUIChild(name, parent);
            btn.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 100);

            Image bg = btn.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f);
            bg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            bg.type = Image.Type.Sliced;

            Button button = btn.AddComponent<Button>();

            GameObject icon = CreateUIChild("Icon", btn);
            SetRect(icon, Vector2.zero, Vector2.one, new Vector2(-10, -10));
            Image iconImage = icon.AddComponent<Image>();
            iconImage.color = new Color(0.5f, 0.7f, 1f, 0.5f);

            GameObject nameTextObj = CreateUIChild("Name Text", btn);
            RectTransform nameRt = nameTextObj.GetComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0, 0);
            nameRt.anchorMax = new Vector2(1, 0);
            nameRt.anchoredPosition = new Vector2(0, 10);
            nameRt.sizeDelta = new Vector2(-10, 20);
            TextMeshProUGUI nameText = nameTextObj.AddComponent<TextMeshProUGUI>();
            nameText.fontSize = 12;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.color = Color.white;

            GameObject costTextObj = CreateUIChild("Cost Text", btn);
            RectTransform costRt = costTextObj.GetComponent<RectTransform>();
            costRt.anchorMin = new Vector2(1, 1);
            costRt.anchorMax = new Vector2(1, 1);
            costRt.pivot = new Vector2(1, 1);
            costRt.anchoredPosition = new Vector2(-5, -5);
            costRt.sizeDelta = new Vector2(30, 30);
            TextMeshProUGUI costText = costTextObj.AddComponent<TextMeshProUGUI>();
            costText.fontSize = 14;
            costText.fontStyle = FontStyles.Bold;
            costText.alignment = TextAlignmentOptions.Center;
            costText.color = new Color(0.3f, 0.8f, 1f);

            SkillButton skillButton = btn.AddComponent<SkillButton>();
            
            SerializedObject so = new SerializedObject(skillButton);
            so.FindProperty("button").objectReferenceValue = button;
            so.FindProperty("iconImage").objectReferenceValue = iconImage;
            so.FindProperty("skillNameText").objectReferenceValue = nameText;
            so.FindProperty("energyCostText").objectReferenceValue = costText;
            so.ApplyModifiedProperties();

            return skillButton;
        }

        private void CreateBottomLeftButtons(GameObject parent)
        {
            GameObject buttons = CreateUIChild("Bottom Buttons", parent);
            RectTransform rt = buttons.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.anchoredPosition = new Vector2(20, 20);
            rt.sizeDelta = new Vector2(250, 70);

            HorizontalLayoutGroup layout = buttons.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;

            CreateIconButton(buttons, "⚙", 70);
            CreateIconButton(buttons, "x3", 70);
            CreateIconButton(buttons, "▶", 70);
        }

        private void CreateIconButton(GameObject parent, string label, float size)
        {
            GameObject btn = CreateUIChild(label, parent);
            btn.GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);

            Image bg = btn.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.25f);
            bg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

            btn.AddComponent<Button>();

            GameObject text = CreateTextChild("Text", btn, label, label == "⚙" ? 32 : 24);
            SetRect(text, Vector2.zero, Vector2.one, Vector2.zero);
        }

        private void CreateArenaSpawnPoints()
        {
            GameObject arena = new GameObject("Combat Arena");

            GameObject playerSpawns = new GameObject("Player Spawns");
            playerSpawns.transform.SetParent(arena.transform);
            CreateSpawns(playerSpawns, playerTeamSize, new Vector3(0, 0, -3));

            GameObject enemySpawns = new GameObject("Enemy Spawns");
            enemySpawns.transform.SetParent(arena.transform);
            CreateSpawns(enemySpawns, enemyTeamSize, new Vector3(0, 0, 3));

            GameObject combatSystemsObj = new GameObject("Combat Systems");
            combatSystemsObj.transform.SetParent(arena.transform);

            CombatManager combatManager = combatSystemsObj.AddComponent<CombatManager>();
            MonsterSpawner spawner = combatSystemsObj.AddComponent<MonsterSpawner>();
            TargetSelector targetSelector = combatSystemsObj.AddComponent<TargetSelector>();
            PlayerActionController actionController = combatSystemsObj.AddComponent<PlayerActionController>();
            CombatSceneController sceneController = combatSystemsObj.AddComponent<CombatSceneController>();

            SerializedObject spawnerSO = new SerializedObject(spawner);
            spawnerSO.FindProperty("playerSpawnParent").objectReferenceValue = playerSpawns.transform;
            spawnerSO.FindProperty("enemySpawnParent").objectReferenceValue = enemySpawns.transform;
            spawnerSO.ApplyModifiedProperties();

            SkillPanel skillPanel = GameObject.Find("Skill Panel")?.GetComponent<SkillPanel>();
            
            if (skillPanel != null)
            {
                SerializedObject actionSO = new SerializedObject(actionController);
                actionSO.FindProperty("combatManager").objectReferenceValue = combatManager;
                actionSO.FindProperty("targetSelector").objectReferenceValue = targetSelector;
                actionSO.FindProperty("skillPanel").objectReferenceValue = skillPanel;
                actionSO.ApplyModifiedProperties();

                SerializedObject sceneSO = new SerializedObject(sceneController);
                sceneSO.FindProperty("combatManager").objectReferenceValue = combatManager;
                sceneSO.FindProperty("monsterSpawner").objectReferenceValue = spawner;
                sceneSO.FindProperty("targetSelector").objectReferenceValue = targetSelector;
                sceneSO.FindProperty("playerActionController").objectReferenceValue = actionController;
                sceneSO.FindProperty("skillPanel").objectReferenceValue = skillPanel;
                sceneSO.ApplyModifiedProperties();
            }

            Debug.Log("✓ Arena spawn points en combat systems aangemaakt");
        }

        private void CreateSpawns(GameObject parent, int count, Vector3 basePos)
        {
            float spacing = 2f;
            float start = -(count - 1) * spacing / 2f;

            for (int i = 0; i < count; i++)
            {
                GameObject spawn = new GameObject($"Spawn_{i + 1}");
                spawn.transform.SetParent(parent.transform);
                spawn.transform.position = basePos + new Vector3(start + i * spacing, 0, 0);
            }
        }

        private GameObject CreateUIChild(string name, GameObject parent)
        {
            GameObject obj = new GameObject(name);
            obj.AddComponent<RectTransform>();
            obj.transform.SetParent(parent.transform, false);
            return obj;
        }

        private GameObject CreateTextChild(string name, GameObject parent, string text, int fontSize)
        {
            GameObject obj = CreateUIChild(name, parent);
            TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
            return obj;
        }

        private void SetRect(GameObject obj, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetFromEdge)
        {
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetFromEdge;
            rt.offsetMax = -offsetFromEdge;
        }
    }
}
