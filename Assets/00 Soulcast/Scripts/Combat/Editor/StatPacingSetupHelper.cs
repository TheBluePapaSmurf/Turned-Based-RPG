using UnityEngine;
using UnityEditor;
using Soulcast.Combat.Data;
using System.IO;

namespace Soulcast.Combat.Editor
{
    public class StatPacingSetupHelper : EditorWindow
    {
        [MenuItem("Soul Casters/Tools/Setup Stat Pacing Profiles")]
        public static void ShowWindow()
        {
            GetWindow<StatPacingSetupHelper>("Stat Pacing Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Stat Pacing System Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "This will create default LevelScalingProfile and EnemyPacingProfile assets in the Resources folder.\n\n" +
                "These profiles control:\n" +
                "• Level scaling curves (early boost, late flatten)\n" +
                "• Enemy pacing per chapter (early game fast, late game slower)",
                MessageType.Info);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Default Profiles", GUILayout.Height(40)))
            {
                CreateDefaultProfiles();
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("Open Integration Guide", GUILayout.Height(30)))
            {
                string guidePath = "Assets/00 Soulcast/Scripts/Combat/STAT_PACING_INTEGRATION_GUIDE.txt";
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(guidePath);
                if (asset != null)
                {
                    Selection.activeObject = asset;
                    EditorGUIUtility.PingObject(asset);
                }
                else
                {
                    EditorUtility.DisplayDialog("Guide Not Found",
                        "Integration guide not found at:\n" + guidePath,
                        "OK");
                }
            }
        }

        private void CreateDefaultProfiles()
        {
            string resourcesPath = "Assets/00 Soulcast/Resources";
            
            if (!Directory.Exists(resourcesPath))
            {
                Directory.CreateDirectory(resourcesPath);
                AssetDatabase.Refresh();
            }

            CreateLevelScalingProfile(resourcesPath);
            CreateEnemyPacingProfile(resourcesPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Success",
                "Default profiles created successfully!\n\n" +
                "Files created:\n" +
                "• DefaultLevelScaling.asset\n" +
                "• DefaultEnemyPacing.asset\n\n" +
                "Location: " + resourcesPath,
                "OK");
        }

        private void CreateLevelScalingProfile(string path)
        {
            string assetPath = Path.Combine(path, "DefaultLevelScaling.asset");
            
            if (File.Exists(assetPath))
            {
                if (!EditorUtility.DisplayDialog("Overwrite?",
                    "DefaultLevelScaling.asset already exists. Overwrite?",
                    "Yes", "No"))
                {
                    return;
                }
            }

            LevelScalingProfile profile = ScriptableObject.CreateInstance<LevelScalingProfile>();
            
            AssetDatabase.CreateAsset(profile, assetPath);
            
            Debug.Log($"Created LevelScalingProfile at {assetPath}");
        }

        private void CreateEnemyPacingProfile(string path)
        {
            string assetPath = Path.Combine(path, "DefaultEnemyPacing.asset");
            
            if (File.Exists(assetPath))
            {
                if (!EditorUtility.DisplayDialog("Overwrite?",
                    "DefaultEnemyPacing.asset already exists. Overwrite?",
                    "Yes", "No"))
                {
                    return;
                }
            }

            EnemyPacingProfile profile = ScriptableObject.CreateInstance<EnemyPacingProfile>();
            
            AssetDatabase.CreateAsset(profile, assetPath);
            
            Debug.Log($"Created EnemyPacingProfile at {assetPath}");
        }
    }
}
