using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace Soulcast.Combat.VFX.Editor
{
    [CustomEditor(typeof(VFXConfigurationLibrary))]
    public class VFXConfigurationLibraryEditor : UnityEditor.Editor
    {
        private SerializedProperty vfxConfigurationsProperty;
        private VFXConfigurationLibrary library;

        private void OnEnable()
        {
            library = (VFXConfigurationLibrary)target;
            vfxConfigurationsProperty = serializedObject.FindProperty("vfxConfigurations");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("VFX Configuration Library", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Centrale library met alle VFX configurations. Sleep VFX Configuration Data assets in de lijst hieronder.", MessageType.Info);
            EditorGUILayout.Space(5);

            DrawVFXConfigurationsList();

            EditorGUILayout.Space(10);
            DrawLibraryStats();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawVFXConfigurationsList()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            EditorGUILayout.LabelField($"VFX Configurations ({vfxConfigurationsProperty.arraySize})", EditorStyles.boldLabel);
            
            EditorGUILayout.Space(5);

            for (int i = 0; i < vfxConfigurationsProperty.arraySize; i++)
            {
                EditorGUILayout.BeginHorizontal();
                
                SerializedProperty element = vfxConfigurationsProperty.GetArrayElementAtIndex(i);
                
                EditorGUI.BeginChangeCheck();
                EditorGUILayout.PropertyField(element, new GUIContent($"[{i}]"), true);
                if (EditorGUI.EndChangeCheck())
                {
                    serializedObject.ApplyModifiedProperties();
                }

                if (GUILayout.Button("X", GUILayout.Width(25)))
                {
                    RemoveConfigurationAt(i);
                    break;
                }
                
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space(5);

            EditorGUILayout.BeginHorizontal();
            
            if (GUILayout.Button("+ Add VFX Configuration", GUILayout.Height(25)))
            {
                AddNewConfiguration();
            }

            if (vfxConfigurationsProperty.arraySize > 0)
            {
                if (GUILayout.Button("Clear All", GUILayout.Width(100), GUILayout.Height(25)))
                {
                    if (EditorUtility.DisplayDialog("Clear Library", 
                        "Weet je zeker dat je alle VFX configurations wilt verwijderen uit deze library?", 
                        "Ja", "Nee"))
                    {
                        ClearAllConfigurations();
                    }
                }
            }
            
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.EndVertical();
        }

        private void DrawLibraryStats()
        {
            if (vfxConfigurationsProperty.arraySize == 0)
                return;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Library Statistics", EditorStyles.boldLabel);
            
            Dictionary<string, int> typeCount = new Dictionary<string, int>();
            HashSet<string> duplicateIds = new HashSet<string>();
            HashSet<string> seenIds = new HashSet<string>();
            int nullCount = 0;

            for (int i = 0; i < vfxConfigurationsProperty.arraySize; i++)
            {
                SerializedProperty element = vfxConfigurationsProperty.GetArrayElementAtIndex(i);
                VFXConfigurationData configData = element.objectReferenceValue as VFXConfigurationData;
                
                if (configData == null)
                {
                    nullCount++;
                    continue;
                }

                VFXConfiguration config = configData.Configuration;
                if (config == null)
                    continue;

                string vfxType = config.vfxType.ToString();
                if (!typeCount.ContainsKey(vfxType))
                    typeCount[vfxType] = 0;
                typeCount[vfxType]++;

                string vfxId = config.vfxId;
                if (!string.IsNullOrEmpty(vfxId))
                {
                    if (seenIds.Contains(vfxId))
                        duplicateIds.Add(vfxId);
                    else
                        seenIds.Add(vfxId);
                }
            }

            EditorGUILayout.LabelField($"Total Configurations: {vfxConfigurationsProperty.arraySize}");
            
            if (nullCount > 0)
            {
                EditorGUILayout.HelpBox($"{nullCount} lege slots gevonden!", MessageType.Warning);
                if (GUILayout.Button("Remove Empty Slots"))
                {
                    RemoveNullEntries();
                }
            }

            if (typeCount.Count > 0)
            {
                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField("VFX Types:", EditorStyles.boldLabel);
                foreach (var kvp in typeCount)
                {
                    EditorGUILayout.LabelField($"  {kvp.Key}: {kvp.Value}");
                }
            }

            if (duplicateIds.Count > 0)
            {
                EditorGUILayout.Space(5);
                EditorGUILayout.HelpBox($"Duplicate IDs gevonden: {string.Join(", ", duplicateIds)}", MessageType.Error);
            }

            EditorGUILayout.EndVertical();
        }

        private void AddNewConfiguration()
        {
            vfxConfigurationsProperty.arraySize++;
            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);
        }

        private void RemoveConfigurationAt(int index)
        {
            vfxConfigurationsProperty.DeleteArrayElementAtIndex(index);
            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);
        }

        private void ClearAllConfigurations()
        {
            vfxConfigurationsProperty.ClearArray();
            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);
        }

        private void RemoveNullEntries()
        {
            for (int i = vfxConfigurationsProperty.arraySize - 1; i >= 0; i--)
            {
                SerializedProperty element = vfxConfigurationsProperty.GetArrayElementAtIndex(i);
                if (element.objectReferenceValue == null)
                {
                    vfxConfigurationsProperty.DeleteArrayElementAtIndex(i);
                }
            }
            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);
        }
    }
}
