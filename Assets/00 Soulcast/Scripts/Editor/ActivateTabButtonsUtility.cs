using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using Soulcast.Inventory.UI;

namespace Soulcast.Editor
{
    public class ActivateTabButtonsUtility : EditorWindow
    {
        [MenuItem("Soul Casters/UI/Activate All Tab Buttons")]
        public static void ActivateAllTabButtons()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            
            if (!activeScene.isLoaded)
            {
                EditorUtility.DisplayDialog("Error", 
                    "No scene is currently loaded.", 
                    "OK");
                return;
            }

            GameObject[] rootObjects = activeScene.GetRootGameObjects();
            GameObject inventoryCanvas = FindGameObjectByPath(rootObjects, "InventoryCanvas");
            
            if (inventoryCanvas == null)
            {
                EditorUtility.DisplayDialog("Error", 
                    "Could not find InventoryCanvas in the current scene.", 
                    "OK");
                return;
            }

            Transform tabsArea = inventoryCanvas.transform.Find(
                "InventoryUI/MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel/TabsArea");
            
            if (tabsArea == null)
            {
                EditorUtility.DisplayDialog("Error", 
                    "Could not find TabsArea in the scene hierarchy.", 
                    "OK");
                return;
            }

            int activatedCount = 0;
            string statusReport = "";
            string[] tabNames = { "InfoTab", "SkillTab", "AwakenTab", "RuneTab" };
            
            foreach (string tabName in tabNames)
            {
                Transform tab = tabsArea.Find(tabName);
                if (tab != null)
                {
                    bool wasActive = tab.gameObject.activeSelf;
                    statusReport += $"{tabName}: {(wasActive ? "✓ Already active" : "✗ Was inactive → Activated")}\n";
                    
                    if (!wasActive)
                    {
                        tab.gameObject.SetActive(true);
                        activatedCount++;
                        Debug.Log($"[ActivateTabButtons] Activated {tabName}");
                    }
                }
                else
                {
                    statusReport += $"{tabName}: ✗ NOT FOUND!\n";
                }
            }

            if (activatedCount > 0)
            {
                EditorUtility.SetDirty(tabsArea.gameObject);
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(activeScene);
            }
            
            EditorUtility.DisplayDialog(
                activatedCount > 0 ? "Tab Buttons Activated" : "Tab Buttons Status", 
                statusReport + $"\n{activatedCount} button(s) activated.", 
                "OK");
        }

        [MenuItem("Soul Casters/UI/Check Tab Button References")]
        public static void CheckTabButtonReferences()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            
            if (!activeScene.isLoaded)
            {
                EditorUtility.DisplayDialog("Error", 
                    "No scene is currently loaded.", 
                    "OK");
                return;
            }

            GameObject[] rootObjects = activeScene.GetRootGameObjects();
            GameObject inventoryCanvas = FindGameObjectByPath(rootObjects, "InventoryCanvas");
            
            if (inventoryCanvas == null)
            {
                EditorUtility.DisplayDialog("Error", 
                    "Could not find InventoryCanvas in the current scene.", 
                    "OK");
                return;
            }

            Transform monsterDetailsPanel = inventoryCanvas.transform.Find(
                "InventoryUI/MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel");
            
            if (monsterDetailsPanel == null)
            {
                EditorUtility.DisplayDialog("Error", 
                    "Could not find MonsterDetailsPanel in the scene hierarchy.", 
                    "OK");
                return;
            }

            MonsterDetailsTabs tabsController = monsterDetailsPanel.GetComponent<MonsterDetailsTabs>();
            
            if (tabsController == null)
            {
                EditorUtility.DisplayDialog("Error", 
                    "MonsterDetailsTabs component not found on MonsterDetailsPanel.", 
                    "OK");
                return;
            }

            SerializedObject so = new SerializedObject(tabsController);
            
            string report = "MonsterDetailsTabs Component Status:\n\n";
            report += "Tab Buttons:\n";
            report += $"  Info: {(so.FindProperty("infoTabButton").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Skill: {(so.FindProperty("skillTabButton").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Awaken: {(so.FindProperty("awakenTabButton").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Rune: {(so.FindProperty("runeTabButton").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n\n";
            
            report += "Tab Panels:\n";
            report += $"  Info: {(so.FindProperty("infoPanel").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Skill: {(so.FindProperty("skillPanel").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Awaken: {(so.FindProperty("awakenPanel").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Rune: {(so.FindProperty("runePanel").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n\n";
            
            report += "Highlights:\n";
            report += $"  Info: {(so.FindProperty("infoHighlight").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Skill: {(so.FindProperty("skillHighlight").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Awaken: {(so.FindProperty("awakenHighlight").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            report += $"  Rune: {(so.FindProperty("runeHighlight").objectReferenceValue != null ? "✓ Linked" : "✗ Missing")}\n";
            
            EditorUtility.DisplayDialog("Tab Button References", report, "OK");
            Debug.Log("[CheckTabButtonReferences]\n" + report);
        }

        private static GameObject FindGameObjectByPath(GameObject[] rootObjects, string name)
        {
            foreach (GameObject root in rootObjects)
            {
                if (root.name == name)
                    return root;
            }
            return null;
        }
    }
}
