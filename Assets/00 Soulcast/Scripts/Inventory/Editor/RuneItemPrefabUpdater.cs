using UnityEngine;
using UnityEditor;
using Soulcast.Inventory.UI;

namespace Soulcast.Inventory.Editor
{
    public class RuneItemPrefabUpdater : EditorWindow
    {
        private GameObject runeItemPrefab;
        private RunePopup runePopup;

        [MenuItem("Soulcast/Update RuneItem Prefab")]
        public static void ShowWindow()
        {
            GetWindow<RuneItemPrefabUpdater>("RuneItem Prefab Updater");
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "This tool will update the RuneItem prefab with:\n" +
                "• Reference to RunePopup component\n" +
                "• Reference to RuneRarityDatabase",
                MessageType.Info
            );

            EditorGUILayout.Space();

            runeItemPrefab = (GameObject)EditorGUILayout.ObjectField(
                "RuneItem Prefab",
                runeItemPrefab,
                typeof(GameObject),
                false
            );

            runePopup = (RunePopup)EditorGUILayout.ObjectField(
                "Rune Popup (in scene)",
                runePopup,
                typeof(RunePopup),
                true
            );

            EditorGUILayout.Space();

            GUI.enabled = runeItemPrefab != null && runePopup != null;
            
            if (GUILayout.Button("Update RuneItem Prefab", GUILayout.Height(40)))
            {
                UpdateRuneItemPrefab();
            }

            GUI.enabled = true;

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "Steps:\n" +
                "1. Drag the RuneItem prefab to the 'RuneItem Prefab' field\n" +
                "2. Select the RunePopupPanel in the scene hierarchy\n" +
                "3. The RunePopup component will auto-fill\n" +
                "4. Click 'Update RuneItem Prefab'",
                MessageType.Info
            );
        }

        private void UpdateRuneItemPrefab()
        {
            if (runeItemPrefab == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign a RuneItem prefab!", "OK");
                return;
            }

            if (runePopup == null)
            {
                EditorUtility.DisplayDialog("Error", "Please select the RunePopup component in the scene!", "OK");
                return;
            }

            string prefabPath = AssetDatabase.GetAssetPath(runeItemPrefab);
            GameObject prefabContents = PrefabUtility.LoadPrefabContents(prefabPath);

            RuneItem runeItem = prefabContents.GetComponent<RuneItem>();
            if (runeItem == null)
            {
                PrefabUtility.UnloadPrefabContents(prefabContents);
                EditorUtility.DisplayDialog("Error", "RuneItem component not found on prefab!", "OK");
                return;
            }

            SerializedObject so = new SerializedObject(runeItem);
            so.FindProperty("runePopup").objectReferenceValue = runePopup;
            
            Object rarityDatabase = AssetDatabase.LoadAssetAtPath<Object>("Assets/00 Soulcast/Data/RuneRarityDatabase.asset");
            if (rarityDatabase != null)
            {
                so.FindProperty("rarityDatabase").objectReferenceValue = rarityDatabase;
            }

            so.ApplyModifiedProperties();

            PrefabUtility.SaveAsPrefabAsset(prefabContents, prefabPath);
            PrefabUtility.UnloadPrefabContents(prefabContents);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("✓ RuneItem prefab updated successfully!");
            EditorUtility.DisplayDialog("Success", "RuneItem prefab has been updated with RunePopup reference!", "OK");
        }
    }
}
