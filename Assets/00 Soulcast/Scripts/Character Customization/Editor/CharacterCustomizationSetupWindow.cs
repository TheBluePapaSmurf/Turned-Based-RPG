using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace Soulcast.CharacterCustomization.Editor
{
    public class CharacterCustomizationSetupWindow : EditorWindow
    {
        private string assetPath = "Assets/00 Soulcast/Resources/CharacterCustomizationData.asset";

        [MenuItem("Soulcast/Character Customization/Setup Wizard")]
        public static void ShowWindow()
        {
            GetWindow<CharacterCustomizationSetupWindow>("Character Setup Wizard");
        }

        private void OnGUI()
        {
            GUILayout.Label("Character Customization Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            GUILayout.Label("Step 1: Create Customization Data", EditorStyles.label);
            assetPath = EditorGUILayout.TextField("Asset Path:", assetPath);

            if (GUILayout.Button("Create Customization Data Asset"))
            {
                CreateCustomizationDataAsset();
            }

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("This will create a ScriptableObject with all head parts from RPG Tiny Hero Wave PBR automatically populated.", MessageType.Info);
        }

        private void CreateCustomizationDataAsset()
        {
            string directory = System.IO.Path.GetDirectoryName(assetPath);
            if (!AssetDatabase.IsValidFolder(directory))
            {
                string[] folders = directory.Split('/');
                string currentPath = folders[0];
                for (int i = 1; i < folders.Length; i++)
                {
                    string newPath = currentPath + "/" + folders[i];
                    if (!AssetDatabase.IsValidFolder(newPath))
                    {
                        AssetDatabase.CreateFolder(currentPath, folders[i]);
                    }
                    currentPath = newPath;
                }
            }

            CharacterCustomizationData data = ScriptableObject.CreateInstance<CharacterCustomizationData>();

            List<GameObject> maleHeads = new List<GameObject>();
            List<GameObject> femaleHeads = new List<GameObject>();
            List<GameObject> hairs = new List<GameObject>();
            List<GameObject> eyes = new List<GameObject>();
            List<GameObject> mouths = new List<GameObject>();
            List<GameObject> eyebrows = new List<GameObject>();

            string prefabBasePath = "Assets/RPGTinyHeroWavePBR/Prefab/HeadParts";

            maleHeads.Add(LoadPrefab($"{prefabBasePath}/Head01_Male.prefab"));
            femaleHeads.Add(LoadPrefab($"{prefabBasePath}/Head02_Female.prefab"));

            for (int i = 1; i <= 13; i++)
            {
                GameObject hair = LoadPrefab($"{prefabBasePath}/Hair{i:D2}.prefab");
                if (hair != null) hairs.Add(hair);
            }

            for (int i = 1; i <= 12; i++)
            {
                GameObject eye = LoadPrefab($"{prefabBasePath}/Eye{i:D2}.prefab");
                if (eye != null) eyes.Add(eye);
            }

            for (int i = 1; i <= 12; i++)
            {
                GameObject mouth = LoadPrefab($"{prefabBasePath}/Mouth{i:D2}.prefab");
                if (mouth != null) mouths.Add(mouth);
            }

            for (int i = 1; i <= 2; i++)
            {
                GameObject eyebrow = LoadPrefab($"{prefabBasePath}/Eyebrow{i:D2}.prefab");
                if (eyebrow != null) eyebrows.Add(eyebrow);
            }

            data.maleHeadPrefabs = maleHeads.ToArray();
            data.femaleHeadPrefabs = femaleHeads.ToArray();
            data.hairPrefabs = hairs.ToArray();
            data.eyePrefabs = eyes.ToArray();
            data.mouthPrefabs = mouths.ToArray();
            data.eyebrowPrefabs = eyebrows.ToArray();

            AssetDatabase.CreateAsset(data, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = data;

            Debug.Log($"Character Customization Data created at: {assetPath}");
            Debug.Log($"Male Heads: {maleHeads.Count}, Female Heads: {femaleHeads.Count}");
            Debug.Log($"Hairs: {hairs.Count}, Eyes: {eyes.Count}, Mouths: {mouths.Count}, Eyebrows: {eyebrows.Count}");
        }

        private GameObject LoadPrefab(string path)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
    }
}
