using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace Soulcast.Inventory.Editor
{
    public class MonsterItemButtonAdder : EditorWindow
    {
        [MenuItem("Soul Casters/UI/Add Button to MonsterItem Prefab")]
        public static void AddButtonToMonsterItem()
        {
            string prefabPath = "Assets/00 Soulcast/Prefabs/UI/Inventory/MonsterItem.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            if (prefab == null)
            {
                EditorUtility.DisplayDialog("Error", 
                    "MonsterItem prefab not found at:\n" + prefabPath, 
                    "OK");
                return;
            }

            GameObject instance = PrefabUtility.LoadPrefabContents(prefabPath);

            Button button = instance.GetComponent<Button>();
            if (button == null)
            {
                button = instance.AddComponent<Button>();
                
                button.transition = Selectable.Transition.ColorTint;
                ColorBlock colors = button.colors;
                colors.normalColor = new Color(1f, 1f, 1f, 1f);
                colors.highlightedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
                colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
                colors.selectedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
                colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                colors.colorMultiplier = 1f;
                colors.fadeDuration = 0.1f;
                button.colors = colors;

                PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
                PrefabUtility.UnloadPrefabContents(instance);

                EditorUtility.DisplayDialog("Success", 
                    "Button component added to MonsterItem prefab!\n\n" +
                    "The button will now call MonsterItem.OnClick() when clicked.", 
                    "OK");
                
                Debug.Log("[MonsterItemButtonAdder] Button component added to MonsterItem prefab.");
            }
            else
            {
                PrefabUtility.UnloadPrefabContents(instance);
                
                EditorUtility.DisplayDialog("Info", 
                    "MonsterItem prefab already has a Button component.", 
                    "OK");
            }
        }
    }
}
