using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.Inventory.UI;

namespace Soulcast.Editor
{
    public class RuneViewportSetup : EditorWindow
    {
        [MenuItem("Soul Casters/Setup/Setup RuneViewport for MonsterRunePanel")]
        public static void SetupRuneViewport()
        {
            GameObject runePanelObj = GameObject.Find("InventoryCanvas/InventoryUI/MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel/ContentArea/RunePanel");
            
            if (runePanelObj == null)
            {
                EditorUtility.DisplayDialog("Error", "RunePanel not found in scene!", "OK");
                return;
            }

            MonsterRunePanel runePanel = runePanelObj.GetComponent<MonsterRunePanel>();
            if (runePanel == null)
            {
                EditorUtility.DisplayDialog("Error", "MonsterRunePanel component not found!", "OK");
                return;
            }

            GameObject runeViewportObj = GameObject.Find("InventoryCanvas/InventoryUI/MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel/ContentArea/RunePanel/RuneViewport");
            
            if (runeViewportObj == null)
            {
                EditorUtility.DisplayDialog("Error", "RuneViewport not found! Please create it first.", "OK");
                return;
            }

            SetupViewportStructure(runeViewportObj);
            
            GameObject runeItemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/00 Soulcast/Prefabs/UI/Inventory/RuneItem.prefab");
            if (runeItemPrefab == null)
            {
                EditorUtility.DisplayDialog("Warning", "RuneItem prefab not found at Assets/00 Soulcast/Prefabs/UI/Inventory/RuneItem.prefab", "OK");
            }

            WireRunePanelReferences(runePanel, runeViewportObj, runeItemPrefab);

            EditorUtility.SetDirty(runePanelObj);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            EditorUtility.DisplayDialog("Success", 
                "RuneViewport setup complete!\n\n" +
                "Structure:\n" +
                "- RuneViewport (ScrollRect)\n" +
                "  - Content (GridLayoutGroup)\n\n" +
                "MonsterRunePanel is now configured to spawn RuneItems in the Content area.",
                "OK");
        }

        private static void SetupViewportStructure(GameObject viewport)
        {
            ScrollRect scrollRect = viewport.GetComponent<ScrollRect>();
            if (scrollRect == null)
            {
                scrollRect = viewport.AddComponent<ScrollRect>();
            }

            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.scrollSensitivity = 20f;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.135f;

            Image viewportImage = viewport.GetComponent<Image>();
            if (viewportImage == null)
            {
                viewportImage = viewport.AddComponent<Image>();
            }
            viewportImage.color = new Color(0.15f, 0.15f, 0.15f, 1f);

            Mask mask = viewport.GetComponent<Mask>();
            if (mask == null)
            {
                mask = viewport.AddComponent<Mask>();
            }
            mask.showMaskGraphic = true;

            Transform contentTransform = viewport.transform.Find("Content");
            GameObject contentObj;
            
            if (contentTransform == null)
            {
                contentObj = new GameObject("Content");
                contentObj.transform.SetParent(viewport.transform, false);
            }
            else
            {
                contentObj = contentTransform.gameObject;
            }

            RectTransform contentRt = contentObj.GetComponent<RectTransform>();
            if (contentRt == null)
            {
                contentRt = contentObj.AddComponent<RectTransform>();
            }

            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(0, 500);

            GridLayoutGroup grid = contentObj.GetComponent<GridLayoutGroup>();
            if (grid == null)
            {
                grid = contentObj.AddComponent<GridLayoutGroup>();
            }

            grid.cellSize = new Vector2(100, 120);
            grid.spacing = new Vector2(10, 10);
            grid.padding = new RectOffset(10, 10, 10, 10);
            grid.constraint = GridLayoutGroup.Constraint.Flexible;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperLeft;

            ContentSizeFitter csf = contentObj.GetComponent<ContentSizeFitter>();
            if (csf == null)
            {
                csf = contentObj.AddComponent<ContentSizeFitter>();
            }
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            scrollRect.viewport = viewport.GetComponent<RectTransform>();
            scrollRect.content = contentRt;

            Debug.Log("RuneViewport structure setup complete!");
        }

        private static void WireRunePanelReferences(MonsterRunePanel runePanel, GameObject viewport, GameObject runeItemPrefab)
        {
            SerializedObject so = new SerializedObject(runePanel);

            Transform content = viewport.transform.Find("Content");
            if (content != null)
            {
                so.FindProperty("runeGridContent").objectReferenceValue = content;
            }

            if (runeItemPrefab != null)
            {
                so.FindProperty("runeItemPrefab").objectReferenceValue = runeItemPrefab;
            }

            ScrollRect scrollRect = viewport.GetComponent<ScrollRect>();
            if (scrollRect != null)
            {
                so.FindProperty("runeGridScrollRect").objectReferenceValue = scrollRect;
            }

            so.ApplyModifiedProperties();

            Debug.Log("MonsterRunePanel references wired successfully!");
        }
    }
}
