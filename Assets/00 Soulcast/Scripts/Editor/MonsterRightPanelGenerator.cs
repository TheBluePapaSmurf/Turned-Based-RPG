using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.Inventory.UI;

namespace Soulcast.Editor
{
    public class MonsterRightPanelGenerator : EditorWindow
    {
        [MenuItem("Soul Casters/UI/Generate Monster Right Panel")]
        public static void GenerateMonsterRightPanel()
        {
            GameObject selectedObject = Selection.activeGameObject;
            
            if (selectedObject == null)
            {
                EditorUtility.DisplayDialog("No Selection", "Please select the RightPanel GameObject in the scene hierarchy first.", "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog("Generate Monster Right Panel", 
                $"This will generate the complete Monster Right Panel UI structure under:\n\n{selectedObject.name}\n\nContinue?", 
                "Yes", "Cancel"))
            {
                return;
            }

            Undo.RegisterFullObjectHierarchyUndo(selectedObject, "Generate Monster Right Panel");

            ClearExistingChildren(selectedObject);

            GameObject tabsArea = CreateTabsArea(selectedObject.transform);
            GameObject contentArea = CreateContentArea(selectedObject.transform);

            CreateInfoPanel(contentArea.transform);
            CreateSkillPanel(contentArea.transform);
            CreateAwakenPanel(contentArea.transform);
            CreateRunePanel(contentArea.transform);

            AddControllerComponent(selectedObject, tabsArea, contentArea);

            EditorUtility.SetDirty(selectedObject);
            Debug.Log($"Monster Right Panel generated successfully under {selectedObject.name}!");
        }

        private static void ClearExistingChildren(GameObject parent)
        {
            while (parent.transform.childCount > 0)
            {
                Undo.DestroyObjectImmediate(parent.transform.GetChild(0).gameObject);
            }
        }

        private static GameObject CreateTabsArea(Transform parent)
        {
            GameObject tabsArea = CreateUIObject("TabsArea", parent);
            RectTransform rt = tabsArea.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0, 60);

            HorizontalLayoutGroup layout = tabsArea.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 10;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;
            layout.padding = new RectOffset(10, 10, 10, 10);

            CreateTabButton(tabsArea.transform, "InfoTab", "Info");
            CreateTabButton(tabsArea.transform, "SkillTab", "Skill");
            CreateTabButton(tabsArea.transform, "AwakenTab", "Evolutie");
            CreateTabButton(tabsArea.transform, "RuneTab", "Rune");

            return tabsArea;
        }

        private static GameObject CreateTabButton(Transform parent, string name, string label)
        {
            GameObject button = CreateUIObject(name, parent);
            
            Image img = button.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            Button btn = button.AddComponent<Button>();
            
            GameObject highlight = CreateUIObject("Highlight", button.transform);
            RectTransform highlightRt = highlight.GetComponent<RectTransform>();
            highlightRt.anchorMin = new Vector2(0, 0);
            highlightRt.anchorMax = new Vector2(1, 0);
            highlightRt.pivot = new Vector2(0.5f, 0);
            highlightRt.anchoredPosition = Vector2.zero;
            highlightRt.sizeDelta = new Vector2(0, 4);
            
            Image highlightImg = highlight.AddComponent<Image>();
            highlightImg.color = new Color(1f, 0.8f, 0.2f, 1f);
            highlight.SetActive(false);

            GameObject text = CreateUIObject("Text", button.transform);
            RectTransform textRt = text.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.sizeDelta = Vector2.zero;

            TextMeshProUGUI tmp = text.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 18;
            tmp.color = Color.white;

            return button;
        }

        private static GameObject CreateContentArea(Transform parent)
        {
            GameObject contentArea = CreateUIObject("ContentArea", parent);
            RectTransform rt = contentArea.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -60);
            rt.sizeDelta = new Vector2(0, -60);

            return contentArea;
        }

        private static void CreateInfoPanel(Transform parent)
        {
            GameObject panel = CreateUIObject("InfoPanel", parent);
            StretchRectTransform(panel.GetComponent<RectTransform>());

            CanvasGroup cg = panel.AddComponent<CanvasGroup>();
            cg.alpha = 1;

            VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.spacing = 10;
            layout.padding = new RectOffset(20, 20, 20, 20);
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;

            CreateInfoSection(panel.transform, "Identity", new[] { "MonsterName", "Role", "ElementIcon" });
            CreateInfoSection(panel.transform, "Level", new[] { "LevelText", "ExpSlider", "ExpText" });
            CreateInfoSection(panel.transform, "Energy", new[] { "MaxEnergy" });
            CreateInfoSection(panel.transform, "BaseStats", new[] { "HP", "Attack", "Defense", "Speed" });
            CreateInfoSection(panel.transform, "AdvancedStats", new[] { "CritRate", "CritDmg", "Resistance", "Accuracy" });
            CreateInfoSection(panel.transform, "BonusStats", new[] { "BonusText" });

            panel.AddComponent<MonsterInfoPanel>();
        }

        private static void CreateInfoSection(Transform parent, string sectionName, string[] fields)
        {
            GameObject section = CreateUIObject(sectionName + "Section", parent);
            RectTransform rt = section.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 80);

            VerticalLayoutGroup layout = section.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5;
            layout.childControlWidth = true;
            layout.childControlHeight = false;

            GameObject header = CreateUIObject("Header", section.transform);
            TextMeshProUGUI headerText = header.AddComponent<TextMeshProUGUI>();
            headerText.text = sectionName;
            headerText.fontSize = 16;
            headerText.fontStyle = FontStyles.Bold;
            headerText.color = new Color(1f, 0.8f, 0.2f);

            foreach (string field in fields)
            {
                CreateTextField(section.transform, field);
            }
        }

        private static void CreateTextField(Transform parent, string fieldName)
        {
            GameObject field = CreateUIObject(fieldName, parent);
            RectTransform rt = field.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 25);

            TextMeshProUGUI text = field.AddComponent<TextMeshProUGUI>();
            text.text = fieldName + ": --";
            text.fontSize = 14;
            text.color = Color.white;
        }

        private static void CreateSkillPanel(Transform parent)
        {
            GameObject panel = CreateUIObject("SkillPanel", parent);
            StretchRectTransform(panel.GetComponent<RectTransform>());

            CanvasGroup cg = panel.AddComponent<CanvasGroup>();
            cg.alpha = 0;

            VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.spacing = 15;
            layout.padding = new RectOffset(20, 20, 20, 20);
            layout.childControlWidth = true;
            layout.childControlHeight = false;

            GameObject header = CreateUIObject("Header", panel.transform);
            TextMeshProUGUI headerText = header.AddComponent<TextMeshProUGUI>();
            headerText.text = "Monster Skills";
            headerText.fontSize = 20;
            headerText.fontStyle = FontStyles.Bold;
            headerText.alignment = TextAlignmentOptions.Center;

            GameObject skillsContainer = CreateUIObject("SkillsContainer", panel.transform);
            RectTransform skillsRt = skillsContainer.GetComponent<RectTransform>();
            skillsRt.sizeDelta = new Vector2(0, 400);

            VerticalLayoutGroup skillsLayout = skillsContainer.AddComponent<VerticalLayoutGroup>();
            skillsLayout.spacing = 10;
            skillsLayout.childControlWidth = true;
            skillsLayout.childControlHeight = false;

            CreateSkillSlot(skillsContainer.transform, "PassiveSkillSlot", "Passive");
            CreateSkillSlot(skillsContainer.transform, "BasicSkillSlot", "Basic");
            CreateSkillSlot(skillsContainer.transform, "NormalSkillSlot", "Normal");
            CreateSkillSlot(skillsContainer.transform, "SpecialSkillSlot", "Special");

            GameObject tooltip = CreateSkillTooltip(panel.transform);
            tooltip.SetActive(false);

            panel.AddComponent<MonsterSkillPanel>();
        }

        private static void CreateSkillSlot(Transform parent, string name, string slotLabel)
        {
            GameObject slot = CreateUIObject(name, parent);
            RectTransform rt = slot.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 80);

            Image bg = slot.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);

            HorizontalLayoutGroup layout = slot.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = 15;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = true;

            GameObject icon = CreateUIObject("Icon", slot.transform);
            RectTransform iconRt = icon.GetComponent<RectTransform>();
            iconRt.sizeDelta = new Vector2(60, 60);
            Image iconImg = icon.AddComponent<Image>();
            iconImg.color = new Color(0.3f, 0.3f, 0.3f);

            GameObject nameText = CreateUIObject("SkillName", slot.transform);
            TextMeshProUGUI tmp = nameText.AddComponent<TextMeshProUGUI>();
            tmp.text = slotLabel + " Skill";
            tmp.fontSize = 16;
            tmp.color = Color.white;

            GameObject emptyState = CreateUIObject("EmptyState", slot.transform);
            TextMeshProUGUI emptyText = emptyState.AddComponent<TextMeshProUGUI>();
            emptyText.text = "Empty Slot";
            emptyText.fontSize = 14;
            emptyText.color = new Color(0.5f, 0.5f, 0.5f);

            slot.AddComponent<MonsterSkillSlot>();
        }

        private static GameObject CreateSkillTooltip(Transform parent)
        {
            GameObject tooltip = CreateUIObject("SkillTooltip", parent);
            RectTransform rt = tooltip.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0, 0.5f);
            rt.sizeDelta = new Vector2(300, 200);

            Image bg = tooltip.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

            VerticalLayoutGroup layout = tooltip.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(15, 15, 15, 15);
            layout.spacing = 8;
            layout.childControlWidth = true;
            layout.childControlHeight = false;

            CreateTextField(tooltip.transform, "SkillName");
            CreateTextField(tooltip.transform, "SkillType");
            CreateTextField(tooltip.transform, "Description");
            CreateTextField(tooltip.transform, "Cooldown");
            CreateTextField(tooltip.transform, "EnergyCost");
            CreateTextField(tooltip.transform, "Effects");

            tooltip.AddComponent<SkillTooltipUI>();

            return tooltip;
        }

        private static void CreateAwakenPanel(Transform parent)
        {
            GameObject panel = CreateUIObject("AwakenPanel", parent);
            StretchRectTransform(panel.GetComponent<RectTransform>());

            CanvasGroup cg = panel.AddComponent<CanvasGroup>();
            cg.alpha = 0;

            GameObject text = CreateUIObject("PlaceholderText", panel.transform);
            RectTransform textRt = text.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.sizeDelta = Vector2.zero;

            TextMeshProUGUI tmp = text.AddComponent<TextMeshProUGUI>();
            tmp.text = "Evolutie (Awaken) Tab\n\nComing Soon...";
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 24;
            tmp.color = new Color(0.7f, 0.7f, 0.7f);
        }

        private static void CreateRunePanel(Transform parent)
        {
            GameObject panel = CreateUIObject("RunePanel", parent);
            StretchRectTransform(panel.GetComponent<RectTransform>());

            CanvasGroup cg = panel.AddComponent<CanvasGroup>();
            cg.alpha = 0;

            VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.spacing = 20;
            layout.padding = new RectOffset(20, 20, 20, 20);

            GameObject header = CreateUIObject("Header", panel.transform);
            TextMeshProUGUI headerText = header.AddComponent<TextMeshProUGUI>();
            headerText.text = "Equipped Runes";
            headerText.fontSize = 20;
            headerText.fontStyle = FontStyles.Bold;
            headerText.alignment = TextAlignmentOptions.Center;

            GameObject runeGrid = CreateRuneGrid(panel.transform);

            GameObject setBonusSection = CreateUIObject("SetBonusSection", panel.transform);
            RectTransform setBonusRt = setBonusSection.GetComponent<RectTransform>();
            setBonusRt.sizeDelta = new Vector2(0, 150);

            VerticalLayoutGroup setBonusLayout = setBonusSection.AddComponent<VerticalLayoutGroup>();
            setBonusLayout.spacing = 5;
            setBonusLayout.childControlWidth = true;
            setBonusLayout.childControlHeight = false;

            GameObject setBonusHeader = CreateUIObject("SetBonusHeader", setBonusSection.transform);
            TextMeshProUGUI setBonusHeaderText = setBonusHeader.AddComponent<TextMeshProUGUI>();
            setBonusHeaderText.text = "Set Bonuses";
            setBonusHeaderText.fontSize = 18;
            setBonusHeaderText.fontStyle = FontStyles.Bold;
            setBonusHeaderText.color = new Color(1f, 0.8f, 0.2f);

            GameObject setBonusText = CreateUIObject("SetBonusText", setBonusSection.transform);
            TextMeshProUGUI setBonusTmp = setBonusText.AddComponent<TextMeshProUGUI>();
            setBonusTmp.text = "No set bonuses active";
            setBonusTmp.fontSize = 14;
            setBonusTmp.color = Color.white;

            panel.AddComponent<MonsterRunePanel>();
        }

        private static GameObject CreateRuneGrid(Transform parent)
        {
            GameObject grid = CreateUIObject("RuneGrid", parent);
            RectTransform rt = grid.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 300);

            GridLayoutGroup gridLayout = grid.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(140, 140);
            gridLayout.spacing = new Vector2(15, 15);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 3;
            gridLayout.childAlignment = TextAnchor.UpperCenter;

            for (int i = 1; i <= 6; i++)
            {
                CreateRuneSlot(grid.transform, i);
            }

            return grid;
        }

        private static void CreateRuneSlot(Transform parent, int slotNumber)
        {
            GameObject slot = CreateUIObject($"RuneSlot{slotNumber}", parent);

            Image bg = slot.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);

            GameObject slotNumObj = CreateUIObject("SlotNumber", slot.transform);
            RectTransform slotNumRt = slotNumObj.GetComponent<RectTransform>();
            slotNumRt.anchorMin = new Vector2(0, 1);
            slotNumRt.anchorMax = new Vector2(0, 1);
            slotNumRt.pivot = new Vector2(0, 1);
            slotNumRt.anchoredPosition = new Vector2(5, -5);
            slotNumRt.sizeDelta = new Vector2(30, 30);

            TextMeshProUGUI slotNumText = slotNumObj.AddComponent<TextMeshProUGUI>();
            slotNumText.text = slotNumber.ToString();
            slotNumText.fontSize = 16;
            slotNumText.fontStyle = FontStyles.Bold;
            slotNumText.alignment = TextAlignmentOptions.Center;

            GameObject icon = CreateUIObject("RuneIcon", slot.transform);
            RectTransform iconRt = icon.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 0.5f);
            iconRt.anchorMax = new Vector2(0.5f, 0.5f);
            iconRt.pivot = new Vector2(0.5f, 0.5f);
            iconRt.anchoredPosition = new Vector2(0, 10);
            iconRt.sizeDelta = new Vector2(60, 60);

            Image iconImg = icon.AddComponent<Image>();
            iconImg.color = new Color(0.3f, 0.3f, 0.3f);
            iconImg.enabled = false;

            GameObject mainStat = CreateUIObject("MainStat", slot.transform);
            RectTransform mainStatRt = mainStat.GetComponent<RectTransform>();
            mainStatRt.anchorMin = new Vector2(0, 0);
            mainStatRt.anchorMax = new Vector2(1, 0);
            mainStatRt.pivot = new Vector2(0.5f, 0);
            mainStatRt.anchoredPosition = new Vector2(0, 5);
            mainStatRt.sizeDelta = new Vector2(-10, 30);

            TextMeshProUGUI mainStatText = mainStat.AddComponent<TextMeshProUGUI>();
            mainStatText.text = "";
            mainStatText.fontSize = 12;
            mainStatText.alignment = TextAlignmentOptions.Center;
            mainStatText.color = Color.white;

            GameObject emptyState = CreateUIObject("EmptyState", slot.transform);
            RectTransform emptyRt = emptyState.GetComponent<RectTransform>();
            emptyRt.anchorMin = Vector2.zero;
            emptyRt.anchorMax = Vector2.one;
            emptyRt.sizeDelta = Vector2.zero;

            TextMeshProUGUI emptyText = emptyState.AddComponent<TextMeshProUGUI>();
            emptyText.text = "Empty";
            emptyText.fontSize = 14;
            emptyText.alignment = TextAlignmentOptions.Center;
            emptyText.color = new Color(0.5f, 0.5f, 0.5f);

            slot.AddComponent<MonsterRuneSlot>();
        }

        private static void AddControllerComponent(GameObject parent, GameObject tabsArea, GameObject contentArea)
        {
            MonsterRightPanelController controller = parent.AddComponent<MonsterRightPanelController>();

            SerializedObject so = new SerializedObject(controller);

            GameObject infoTab = tabsArea.transform.Find("InfoTab").gameObject;
            GameObject skillTab = tabsArea.transform.Find("SkillTab").gameObject;
            GameObject awakenTab = tabsArea.transform.Find("AwakenTab").gameObject;
            GameObject runeTab = tabsArea.transform.Find("RuneTab").gameObject;

            GameObject infoPanel = contentArea.transform.Find("InfoPanel").gameObject;
            GameObject skillPanel = contentArea.transform.Find("SkillPanel").gameObject;
            GameObject awakenPanel = contentArea.transform.Find("AwakenPanel").gameObject;
            GameObject runePanel = contentArea.transform.Find("RunePanel").gameObject;

            MonsterDetailsTabs tabsController = parent.AddComponent<MonsterDetailsTabs>();
            SerializedObject tabsSo = new SerializedObject(tabsController);

            tabsSo.FindProperty("infoTabButton").objectReferenceValue = infoTab.GetComponent<Button>();
            tabsSo.FindProperty("skillTabButton").objectReferenceValue = skillTab.GetComponent<Button>();
            tabsSo.FindProperty("awakenTabButton").objectReferenceValue = awakenTab.GetComponent<Button>();
            tabsSo.FindProperty("runeTabButton").objectReferenceValue = runeTab.GetComponent<Button>();

            tabsSo.FindProperty("infoHighlight").objectReferenceValue = infoTab.transform.Find("Highlight").gameObject;
            tabsSo.FindProperty("skillHighlight").objectReferenceValue = skillTab.transform.Find("Highlight").gameObject;
            tabsSo.FindProperty("awakenHighlight").objectReferenceValue = awakenTab.transform.Find("Highlight").gameObject;
            tabsSo.FindProperty("runeHighlight").objectReferenceValue = runeTab.transform.Find("Highlight").gameObject;

            tabsSo.FindProperty("infoPanel").objectReferenceValue = infoPanel;
            tabsSo.FindProperty("skillPanel").objectReferenceValue = skillPanel;
            tabsSo.FindProperty("awakenPanel").objectReferenceValue = awakenPanel;
            tabsSo.FindProperty("runePanel").objectReferenceValue = runePanel;

            tabsSo.ApplyModifiedProperties();

            so.FindProperty("tabsController").objectReferenceValue = tabsController;
            so.FindProperty("infoPanel").objectReferenceValue = infoPanel.GetComponent<MonsterInfoPanel>();
            so.FindProperty("skillPanel").objectReferenceValue = skillPanel.GetComponent<MonsterSkillPanel>();
            so.FindProperty("runePanel").objectReferenceValue = runePanel.GetComponent<MonsterRunePanel>();

            so.ApplyModifiedProperties();

            Debug.Log("MonsterRightPanelController and MonsterDetailsTabs configured successfully!");
        }

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            return obj;
        }

        private static void StretchRectTransform(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;
        }
    }
}
