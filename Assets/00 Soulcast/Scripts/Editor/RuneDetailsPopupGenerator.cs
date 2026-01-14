using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.Inventory.UI;

namespace Soulcast.Editor
{
    public class RuneDetailsPopupGenerator : EditorWindow
    {
        [MenuItem("Soul Casters/UI/Generate RuneDetailsPopup")]
        private static void GenerateRuneDetailsPopup()
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Error", "No Canvas found in scene!", "OK");
                return;
            }

            GameObject popup = CreateRuneDetailsPopup(canvas.transform);

            Selection.activeGameObject = popup;
            EditorUtility.DisplayDialog(
                "Success",
                "RuneDetailsPopup created successfully!\n\n" +
                "Please assign:\n" +
                "- RuneRarityDatabase\n" +
                "- RuneIconDatabase\n\n" +
                "in the RuneDetailsPopup component.",
                "OK"
            );
        }

        private static GameObject CreateRuneDetailsPopup(Transform parent)
        {
            GameObject popupRoot = new GameObject("RuneDetailsPopup");
            popupRoot.transform.SetParent(parent, false);

            RectTransform rootRect = popupRoot.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.sizeDelta = Vector2.zero;
            rootRect.anchoredPosition = Vector2.zero;

            CanvasGroup rootCanvasGroup = popupRoot.AddComponent<CanvasGroup>();
            rootCanvasGroup.interactable = true;
            rootCanvasGroup.blocksRaycasts = true;

            GameObject background = CreateBackground(popupRoot.transform);
            GameObject panel = CreatePanel(popupRoot.transform);

            RuneDetailsPopup popupScript = popupRoot.AddComponent<RuneDetailsPopup>();

            SerializedObject so = new SerializedObject(popupScript);
            so.FindProperty("popupPanel").objectReferenceValue = panel;
            so.FindProperty("backgroundButton").objectReferenceValue = background.GetComponent<Button>();

            GameObject closeBtn = panel.transform.Find("Header/CloseButton")?.gameObject;
            if (closeBtn != null)
            {
                so.FindProperty("closeButton").objectReferenceValue = closeBtn.GetComponent<Button>();
            }

            GameObject runeIconObj = panel.transform.Find("Content/RuneDisplay/RuneIcon")?.gameObject;
            if (runeIconObj != null)
            {
                so.FindProperty("runeIcon").objectReferenceValue = runeIconObj.GetComponent<Image>();
            }

            GameObject rarityBg = panel.transform.Find("Content/RuneDisplay/RarityBackground")?.gameObject;
            if (rarityBg != null)
            {
                so.FindProperty("runeRarityBackground").objectReferenceValue = rarityBg.GetComponent<Image>();
            }

            GameObject titleObj = panel.transform.Find("Header/TitleText")?.gameObject;
            if (titleObj != null)
            {
                so.FindProperty("runeTitleText").objectReferenceValue = titleObj.GetComponent<TextMeshProUGUI>();
            }

            GameObject levelObj = panel.transform.Find("Content/RuneDisplay/LevelText")?.gameObject;
            if (levelObj != null)
            {
                so.FindProperty("runeLevelText").objectReferenceValue = levelObj.GetComponent<TextMeshProUGUI>();
            }

            GameObject mainStatObj = panel.transform.Find("Content/Stats/MainStat")?.gameObject;
            if (mainStatObj != null)
            {
                so.FindProperty("runeMainStatText").objectReferenceValue = mainStatObj.GetComponent<TextMeshProUGUI>();
            }

            GameObject rarityTextObj = panel.transform.Find("Content/RuneDisplay/RarityText")?.gameObject;
            if (rarityTextObj != null)
            {
                so.FindProperty("runeRarityText").objectReferenceValue = rarityTextObj.GetComponent<TextMeshProUGUI>();
            }

            GameObject subStatsObj = panel.transform.Find("Content/Stats/SubStats")?.gameObject;
            if (subStatsObj != null)
            {
                so.FindProperty("runeSubStatsText").objectReferenceValue = subStatsObj.GetComponent<TextMeshProUGUI>();
            }

            GameObject setBonusObj = panel.transform.Find("Content/Stats/SetBonus")?.gameObject;
            if (setBonusObj != null)
            {
                so.FindProperty("runeSetBonusText").objectReferenceValue = setBonusObj.GetComponent<TextMeshProUGUI>();
            }

            GameObject engraveBtn = panel.transform.Find("Content/Buttons/EngraveButton")?.gameObject;
            if (engraveBtn != null)
            {
                so.FindProperty("engraveButton").objectReferenceValue = engraveBtn.GetComponent<Button>();
            }

            GameObject powerUpBtn = panel.transform.Find("Content/Buttons/PowerUpButton")?.gameObject;
            if (powerUpBtn != null)
            {
                so.FindProperty("powerUpButton").objectReferenceValue = powerUpBtn.GetComponent<Button>();
            }

            GameObject sellBtn = panel.transform.Find("Content/Buttons/SellButton")?.gameObject;
            if (sellBtn != null)
            {
                so.FindProperty("sellButton").objectReferenceValue = sellBtn.GetComponent<Button>();
            }

            GameObject removeBtn = panel.transform.Find("Content/Buttons/RemoveButton")?.gameObject;
            if (removeBtn != null)
            {
                so.FindProperty("removeButton").objectReferenceValue = removeBtn.GetComponent<Button>();
            }

            so.ApplyModifiedProperties();

            panel.SetActive(false);

            return popupRoot;
        }

        private static GameObject CreateBackground(Transform parent)
        {
            GameObject background = new GameObject("Background");
            background.transform.SetParent(parent, false);

            RectTransform rect = background.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;

            Image img = background.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0.8f);

            Button btn = background.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;

            return background;
        }

        private static GameObject CreatePanel(Transform parent)
        {
            GameObject panel = new GameObject("Panel");
            panel.transform.SetParent(parent, false);

            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(400, 550);
            rect.anchoredPosition = Vector2.zero;

            Image img = panel.AddComponent<Image>();
            img.color = new Color(0.1f, 0.08f, 0.06f, 1f);

            CreateHeader(panel.transform);
            CreateContent(panel.transform);

            return panel;
        }

        private static void CreateHeader(Transform parent)
        {
            GameObject header = new GameObject("Header");
            header.transform.SetParent(parent, false);

            RectTransform rect = header.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0.5f, 1);
            rect.sizeDelta = new Vector2(0, 60);
            rect.anchoredPosition = Vector2.zero;

            GameObject title = new GameObject("TitleText");
            title.transform.SetParent(header.transform, false);
            RectTransform titleRect = title.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.sizeDelta = new Vector2(-80, 0);
            titleRect.anchoredPosition = Vector2.zero;

            TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
            titleText.text = "+12 Violent Rune (1)";
            titleText.fontSize = 20;
            titleText.alignment = TextAlignmentOptions.MidlineLeft;
            titleText.color = new Color(1f, 0.9f, 0.6f);
            titleText.margin = new Vector4(20, 0, 0, 0);

            GameObject closeBtn = CreateButton("CloseButton", header.transform, new Vector2(50, 50));
            RectTransform closeBtnRect = closeBtn.GetComponent<RectTransform>();
            closeBtnRect.anchorMin = new Vector2(1, 0.5f);
            closeBtnRect.anchorMax = new Vector2(1, 0.5f);
            closeBtnRect.anchoredPosition = new Vector2(-10, 0);
            closeBtnRect.pivot = new Vector2(1, 0.5f);

            TextMeshProUGUI closeText = closeBtn.GetComponentInChildren<TextMeshProUGUI>();
            closeText.text = "X";
            closeText.fontSize = 24;
        }

        private static void CreateContent(Transform parent)
        {
            GameObject content = new GameObject("Content");
            content.transform.SetParent(parent, false);

            RectTransform rect = content.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = new Vector2(20, 20);
            rect.offsetMax = new Vector2(-20, -70);

            CreateRuneDisplay(content.transform);
            CreateStatsArea(content.transform);
            CreateButtonsArea(content.transform);
        }

        private static void CreateRuneDisplay(Transform parent)
        {
            GameObject display = new GameObject("RuneDisplay");
            display.transform.SetParent(parent, false);

            RectTransform rect = display.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(100, 100);
            rect.anchoredPosition = new Vector2(0, 0);

            GameObject rarityBg = new GameObject("RarityBackground");
            rarityBg.transform.SetParent(display.transform, false);
            RectTransform rarityRect = rarityBg.AddComponent<RectTransform>();
            rarityRect.anchorMin = Vector2.zero;
            rarityRect.anchorMax = Vector2.one;
            rarityRect.sizeDelta = Vector2.zero;
            Image rarityImg = rarityBg.AddComponent<Image>();
            rarityImg.color = Color.gray;

            GameObject icon = new GameObject("RuneIcon");
            icon.transform.SetParent(display.transform, false);
            RectTransform iconRect = icon.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.1f, 0.1f);
            iconRect.anchorMax = new Vector2(0.9f, 0.9f);
            iconRect.sizeDelta = Vector2.zero;
            Image iconImg = icon.AddComponent<Image>();
            iconImg.color = Color.white;

            GameObject levelText = CreateTextElement("LevelText", display.transform);
            RectTransform levelRect = levelText.GetComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(0, 0);
            levelRect.anchorMax = new Vector2(0, 0);
            levelRect.pivot = new Vector2(0, 0);
            levelRect.sizeDelta = new Vector2(40, 30);
            levelRect.anchoredPosition = new Vector2(5, 5);
            TextMeshProUGUI levelTMP = levelText.GetComponent<TextMeshProUGUI>();
            levelTMP.text = "+12";
            levelTMP.fontSize = 18;
            levelTMP.color = Color.yellow;

            GameObject rarityText = CreateTextElement("RarityText", display.transform);
            RectTransform rarityTextRect = rarityText.GetComponent<RectTransform>();
            rarityTextRect.anchorMin = new Vector2(1, 1);
            rarityTextRect.anchorMax = new Vector2(1, 1);
            rarityTextRect.pivot = new Vector2(1, 1);
            rarityTextRect.sizeDelta = new Vector2(80, 30);
            rarityTextRect.anchoredPosition = new Vector2(-5, -5);
            TextMeshProUGUI rarityTMP = rarityText.GetComponent<TextMeshProUGUI>();
            rarityTMP.text = "Legend";
            rarityTMP.fontSize = 16;
            rarityTMP.alignment = TextAlignmentOptions.TopRight;
            rarityTMP.color = new Color(1f, 0.5f, 0f);
        }

        private static void CreateStatsArea(Transform parent)
        {
            GameObject stats = new GameObject("Stats");
            stats.transform.SetParent(parent, false);

            RectTransform rect = stats.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.4f);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = new Vector2(120, 0);
            rect.offsetMax = new Vector2(0, 0);

            GameObject mainStat = CreateTextElement("MainStat", stats.transform);
            RectTransform mainRect = mainStat.GetComponent<RectTransform>();
            mainRect.anchorMin = new Vector2(0, 1);
            mainRect.anchorMax = new Vector2(1, 1);
            mainRect.pivot = new Vector2(0, 1);
            mainRect.sizeDelta = new Vector2(0, 30);
            mainRect.anchoredPosition = new Vector2(0, 0);
            TextMeshProUGUI mainTMP = mainStat.GetComponent<TextMeshProUGUI>();
            mainTMP.text = "ATK +118";
            mainTMP.fontSize = 20;
            mainTMP.color = Color.white;

            GameObject subStats = CreateTextElement("SubStats", stats.transform);
            RectTransform subRect = subStats.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0, 0.3f);
            subRect.anchorMax = new Vector2(1, 1);
            subRect.offsetMin = new Vector2(0, 0);
            subRect.offsetMax = new Vector2(0, -40);
            TextMeshProUGUI subTMP = subStats.GetComponent<TextMeshProUGUI>();
            subTMP.text = "Resistance +18%\nSPD +5\nCRI Dmg +5%\nCF +9%";
            subTMP.fontSize = 16;
            subTMP.color = new Color(1f, 0.85f, 0.5f);
            subTMP.alignment = TextAlignmentOptions.TopLeft;

            GameObject setBonus = CreateTextElement("SetBonus", stats.transform);
            RectTransform setBonusRect = setBonus.GetComponent<RectTransform>();
            setBonusRect.anchorMin = new Vector2(0, 0);
            setBonusRect.anchorMax = new Vector2(1, 0.3f);
            setBonusRect.sizeDelta = Vector2.zero;
            TextMeshProUGUI setBonusTMP = setBonus.GetComponent<TextMeshProUGUI>();
            setBonusTMP.text = "4 Set : Get Extra Turn +22%";
            setBonusTMP.fontSize = 14;
            setBonusTMP.color = new Color(0.6f, 1f, 0.6f);
            setBonusTMP.alignment = TextAlignmentOptions.BottomLeft;
        }

        private static void CreateButtonsArea(Transform parent)
        {
            GameObject buttons = new GameObject("Buttons");
            buttons.transform.SetParent(parent, false);

            RectTransform rect = buttons.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0);
            rect.anchorMax = new Vector2(1, 0.4f);
            rect.offsetMin = new Vector2(0, 0);
            rect.offsetMax = new Vector2(0, 0);

            VerticalLayoutGroup layout = buttons.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            CreateActionButton("EngraveButton", buttons.transform, "Engrave", new Color(0.6f, 0.4f, 0.2f));
            CreateActionButton("PowerUpButton", buttons.transform, "Power-up", new Color(0.6f, 0.5f, 0.2f));
            CreateActionButton("SellButton", buttons.transform, "Sell", new Color(0.6f, 0.3f, 0.2f));
            CreateActionButton("RemoveButton", buttons.transform, "Remove", new Color(0.5f, 0.3f, 0.3f));
        }

        private static GameObject CreateButton(string name, Transform parent, Vector2 size)
        {
            GameObject btn = new GameObject(name);
            btn.transform.SetParent(parent, false);

            RectTransform rect = btn.AddComponent<RectTransform>();
            rect.sizeDelta = size;

            Image img = btn.AddComponent<Image>();
            img.color = new Color(0.3f, 0.25f, 0.2f);

            Button button = btn.AddComponent<Button>();
            button.targetGraphic = img;

            GameObject text = new GameObject("Text");
            text.transform.SetParent(btn.transform, false);
            RectTransform textRect = text.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            TextMeshProUGUI tmp = text.AddComponent<TextMeshProUGUI>();
            tmp.text = name;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 18;
            tmp.color = Color.white;

            return btn;
        }

        private static GameObject CreateActionButton(string name, Transform parent, string labelText, Color color)
        {
            GameObject btn = new GameObject(name);
            btn.transform.SetParent(parent, false);

            RectTransform rect = btn.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0, 40);

            LayoutElement layoutElement = btn.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 40;

            Image img = btn.AddComponent<Image>();
            img.color = color;

            Button button = btn.AddComponent<Button>();
            button.targetGraphic = img;

            GameObject text = new GameObject("Text");
            text.transform.SetParent(btn.transform, false);
            RectTransform textRect = text.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            TextMeshProUGUI tmp = text.AddComponent<TextMeshProUGUI>();
            tmp.text = labelText;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 18;
            tmp.color = Color.white;

            return btn;
        }

        private static GameObject CreateTextElement(string name, Transform parent)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);

            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100, 30);

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = name;
            tmp.fontSize = 16;
            tmp.color = Color.white;

            return textObj;
        }
    }
}
