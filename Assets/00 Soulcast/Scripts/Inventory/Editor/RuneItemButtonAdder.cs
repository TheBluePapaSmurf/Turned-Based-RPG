using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace Soulcast.Inventory.Editor
{
    public class RuneItemButtonAdder : EditorWindow
    {
        [MenuItem("Soulcast/Add Button to RuneItem Prefab")]
        private static void AddButtonToRuneItem()
        {
            string prefabPath = "Assets/00 Soulcast/Prefabs/UI/Inventory/RuneItem.prefab";
            
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError($"RuneItem prefab not found at {prefabPath}");
                return;
            }

            string assetPath = AssetDatabase.GetAssetPath(prefab);
            GameObject prefabContents = PrefabUtility.LoadPrefabContents(assetPath);

            Button button = prefabContents.GetComponent<Button>();
            if (button == null)
            {
                button = prefabContents.AddComponent<Button>();
                
                button.transition = Selectable.Transition.ColorTint;
                ColorBlock colors = button.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
                colors.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
                colors.selectedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
                colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                colors.colorMultiplier = 1f;
                colors.fadeDuration = 0.1f;
                button.colors = colors;

                Image targetGraphic = prefabContents.GetComponentInChildren<Image>();
                if (targetGraphic != null)
                {
                    button.targetGraphic = targetGraphic;
                }

                PrefabUtility.SaveAsPrefabAsset(prefabContents, assetPath);
                PrefabUtility.UnloadPrefabContents(prefabContents);

                Debug.Log("✓ Button component added to RuneItem prefab!");
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            else
            {
                PrefabUtility.UnloadPrefabContents(prefabContents);
                Debug.Log("Button component already exists on RuneItem prefab!");
            }
        }
    }
}
