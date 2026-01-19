using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace Soulcast.Combat.QTE.Editor
{
    [CustomEditor(typeof(QTEConfigData))]
    public class QTEConfigEditor : UnityEditor.Editor
    {
        private SerializedProperty qteMappingsProp;
        private SerializedProperty defaultTimeLimitProp;
        private SerializedProperty defaultDifficultyProp;
        private SerializedProperty perfectThresholdProp;
        private SerializedProperty goodThresholdProp;
        private SerializedProperty okThresholdProp;
        
        private bool showPerfectMultipliers = true;
        private bool showGoodMultipliers = true;
        private bool showOkMultipliers = true;
        private bool showFailureMultipliers = true;
        private bool showTimeoutSettings = true;

        [MenuItem("Soul Casters/QTE/Create Main QTE Config")]
        public static void CreateMainQTEConfig()
        {
            string path = "Assets/00 Soulcast/Data/QTE/MainQTEConfig.asset";
            
            QTEConfigData existingConfig = AssetDatabase.LoadAssetAtPath<QTEConfigData>(path);
            if (existingConfig != null)
            {
                Selection.activeObject = existingConfig;
                EditorGUIUtility.PingObject(existingConfig);
                Debug.Log("Main QTE Config already exists! Selected in Project view.");
                return;
            }

            string directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            QTEConfigData config = ScriptableObject.CreateInstance<QTEConfigData>();
            
            SerializedObject so = new SerializedObject(config);
            SerializedProperty mappingsProp = so.FindProperty("qteMappings");
            
            var allQTETypes = System.Enum.GetValues(typeof(QTEType))
                .Cast<QTEType>()
                .Where(t => t != QTEType.None)
                .ToList();

            foreach (var qteType in allQTETypes)
            {
                int index = mappingsProp.arraySize;
                mappingsProp.InsertArrayElementAtIndex(index);
                SerializedProperty mapping = mappingsProp.GetArrayElementAtIndex(index);
                mapping.FindPropertyRelative("qteType").enumValueIndex = (int)qteType;
                mapping.FindPropertyRelative("qtePrefab").objectReferenceValue = null;
            }
            
            so.ApplyModifiedPropertiesWithoutUndo();
            
            AssetDatabase.CreateAsset(config, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            Selection.activeObject = config;
            EditorGUIUtility.PingObject(config);
            
            Debug.Log($"Created Main QTE Config at: {path}\n\n" +
                     "Next steps:\n" +
                     "1. Generate QTE prefabs: Soul Casters → QTE → Generate All QTE Prefabs\n" +
                     "2. Click 'Auto-Link Generated Prefabs' button in the inspector\n" +
                     "3. Assign this config to QTEManager in your scene");
        }

        private void OnEnable()
        {
            qteMappingsProp = serializedObject.FindProperty("qteMappings");
            defaultTimeLimitProp = serializedObject.FindProperty("defaultTimeLimit");
            defaultDifficultyProp = serializedObject.FindProperty("defaultDifficulty");
            perfectThresholdProp = serializedObject.FindProperty("perfectThreshold");
            goodThresholdProp = serializedObject.FindProperty("goodThreshold");
            okThresholdProp = serializedObject.FindProperty("okThreshold");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("QTE Configuration", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            DrawQTEMappings();
            
            EditorGUILayout.Space(10);
            DrawDefaultSettings();
            
            EditorGUILayout.Space(10);
            DrawThresholds();
            
            EditorGUILayout.Space(10);
            DrawMultiplierSections();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawQTEMappings()
        {
            EditorGUILayout.LabelField("QTE Type → Prefab Mapping", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Link each QTE Type to its corresponding prefab. Make sure all types are mapped!", MessageType.Info);
            
            EditorGUILayout.Space(5);

            var allQTETypes = System.Enum.GetValues(typeof(QTEType)).Cast<QTEType>().Where(t => t != QTEType.None).ToList();
            var mappedTypes = new HashSet<QTEType>();

            for (int i = 0; i < qteMappingsProp.arraySize; i++)
            {
                SerializedProperty mappingProp = qteMappingsProp.GetArrayElementAtIndex(i);
                SerializedProperty typeProp = mappingProp.FindPropertyRelative("qteType");
                SerializedProperty prefabProp = mappingProp.FindPropertyRelative("qtePrefab");

                QTEType currentType = (QTEType)typeProp.enumValueIndex;
                mappedTypes.Add(currentType);

                if (currentType == QTEType.None)
                {
                    continue;
                }

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();

                GUI.enabled = false;
                EditorGUILayout.PropertyField(typeProp, GUIContent.none, GUILayout.Width(100));
                GUI.enabled = true;

                EditorGUILayout.PropertyField(prefabProp, GUIContent.none);

                if (prefabProp.objectReferenceValue == null)
                {
                    EditorGUILayout.LabelField("⚠", GUILayout.Width(20));
                }
                else
                {
                    EditorGUILayout.LabelField("✓", GUILayout.Width(20));
                }

                if (GUILayout.Button("Remove", GUILayout.Width(60)))
                {
                    qteMappingsProp.DeleteArrayElementAtIndex(i);
                    serializedObject.ApplyModifiedProperties();
                    return;
                }

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.Space(5);

            var missingTypes = allQTETypes.Where(t => !mappedTypes.Contains(t)).ToList();
            
            if (missingTypes.Count > 0)
            {
                EditorGUILayout.HelpBox($"Missing QTE types: {string.Join(", ", missingTypes)}", MessageType.Warning);
                
                if (GUILayout.Button("Add All Missing QTE Types"))
                {
                    foreach (var missingType in missingTypes)
                    {
                        int newIndex = qteMappingsProp.arraySize;
                        qteMappingsProp.InsertArrayElementAtIndex(newIndex);
                        SerializedProperty newMapping = qteMappingsProp.GetArrayElementAtIndex(newIndex);
                        newMapping.FindPropertyRelative("qteType").enumValueIndex = (int)missingType;
                        newMapping.FindPropertyRelative("qtePrefab").objectReferenceValue = null;
                    }
                    serializedObject.ApplyModifiedProperties();
                }
            }
            else
            {
                EditorGUILayout.HelpBox("✓ All QTE types are mapped!", MessageType.Info);
            }

            EditorGUILayout.Space(5);

            if (GUILayout.Button("Auto-Link Generated Prefabs", GUILayout.Height(30)))
            {
                AutoLinkPrefabs();
            }

            EditorGUILayout.Space(3);
            EditorGUILayout.LabelField("Auto-Link will search for prefabs in:", EditorStyles.miniLabel);
            EditorGUILayout.LabelField("  /Assets/00 Soulcast/Prefabs/Combat/QTE/", EditorStyles.miniLabel);
        }

        private void DrawDefaultSettings()
        {
            EditorGUILayout.LabelField("Default Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(defaultTimeLimitProp);
            EditorGUILayout.PropertyField(defaultDifficultyProp);
        }

        private void DrawThresholds()
        {
            EditorGUILayout.LabelField("Success Thresholds", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Performance thresholds determine which multipliers are applied based on player performance.", MessageType.Info);
            
            EditorGUILayout.PropertyField(perfectThresholdProp, new GUIContent("Perfect (95%+)"));
            EditorGUILayout.PropertyField(goodThresholdProp, new GUIContent("Good (75%+)"));
            EditorGUILayout.PropertyField(okThresholdProp, new GUIContent("OK (50%+)"));
            
            EditorGUILayout.Space(3);
            EditorGUILayout.LabelField("Below OK threshold = Normal (1.0x)", EditorStyles.miniLabel);
        }

        private void DrawMultiplierSections()
        {
            showPerfectMultipliers = EditorGUILayout.BeginFoldoutHeaderGroup(showPerfectMultipliers, "Perfect Multipliers (95%+)");
            if (showPerfectMultipliers)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("perfectDamageMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("perfectHealMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("perfectBuffChanceMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("perfectDebuffChanceMultiplier"));
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            EditorGUILayout.Space(5);
            showGoodMultipliers = EditorGUILayout.BeginFoldoutHeaderGroup(showGoodMultipliers, "Good Multipliers (75-94%)");
            if (showGoodMultipliers)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("goodDamageMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("goodHealMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("goodBuffChanceMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("goodDebuffChanceMultiplier"));
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            EditorGUILayout.Space(5);
            showOkMultipliers = EditorGUILayout.BeginFoldoutHeaderGroup(showOkMultipliers, "OK Multipliers (50-74%)");
            if (showOkMultipliers)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("okDamageMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("okHealMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("okBuffChanceMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("okDebuffChanceMultiplier"));
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            EditorGUILayout.Space(5);
            showFailureMultipliers = EditorGUILayout.BeginFoldoutHeaderGroup(showFailureMultipliers, "Failure Penalties");
            if (showFailureMultipliers)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("failureDamageMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("failureHealMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("failureBuffChanceMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("failureDebuffChanceMultiplier"));
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            EditorGUILayout.Space(5);
            showTimeoutSettings = EditorGUILayout.BeginFoldoutHeaderGroup(showTimeoutSettings, "Timeout Settings");
            if (showTimeoutSettings)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("timeoutDamageMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("timeoutHealMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("timeoutBuffChanceMultiplier"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("timeoutDebuffChanceMultiplier"));
                EditorGUILayout.Space(5);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("refundEnergyOnTimeout"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("energyRefundPercentage"));
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
        }

        private void AutoLinkPrefabs()
        {
            string basePath = "Assets/00 Soulcast/Prefabs/Combat/QTE";
            
            var prefabMappings = new Dictionary<QTEType, string>
            {
                { QTEType.Tapping, "TappingQTE.prefab" },
                { QTEType.Swiping, "SwipingQTE.prefab" },
                { QTEType.Drawing, "DrawingQTE.prefab" },
                { QTEType.Shouting, "ShoutingQTE.prefab" }
            };

            int linkedCount = 0;
            List<string> notFound = new List<string>();

            for (int i = 0; i < qteMappingsProp.arraySize; i++)
            {
                SerializedProperty mappingProp = qteMappingsProp.GetArrayElementAtIndex(i);
                SerializedProperty typeProp = mappingProp.FindPropertyRelative("qteType");
                SerializedProperty prefabProp = mappingProp.FindPropertyRelative("qtePrefab");

                QTEType qteType = (QTEType)typeProp.enumValueIndex;

                if (qteType == QTEType.None)
                    continue;

                if (prefabMappings.TryGetValue(qteType, out string prefabName))
                {
                    string fullPath = $"{basePath}/{prefabName}";
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(fullPath);

                    if (prefab != null)
                    {
                        prefabProp.objectReferenceValue = prefab;
                        linkedCount++;
                    }
                    else
                    {
                        notFound.Add($"{qteType} → {fullPath}");
                    }
                }
            }

            serializedObject.ApplyModifiedProperties();

            if (linkedCount > 0)
            {
                EditorUtility.DisplayDialog(
                    "Auto-Link Complete",
                    $"Successfully linked {linkedCount} QTE prefab(s)!\n\n" +
                    (notFound.Count > 0 ? $"Not found:\n{string.Join("\n", notFound)}" : "All prefabs linked successfully!"),
                    "OK"
                );
            }
            else
            {
                EditorUtility.DisplayDialog(
                    "No Prefabs Found",
                    $"Could not find any QTE prefabs at:\n{basePath}\n\n" +
                    "Generate prefabs first using:\nTop Menu → Soul Casters → QTE → Generate All QTE Prefabs",
                    "OK"
                );
            }
        }
    }
}
