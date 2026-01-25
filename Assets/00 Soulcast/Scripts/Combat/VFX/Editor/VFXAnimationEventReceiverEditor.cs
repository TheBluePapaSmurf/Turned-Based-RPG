using UnityEditor;
using UnityEngine;

namespace Soulcast.Combat.VFX.Editor
{
    [CustomEditor(typeof(VFXAnimationEventReceiver))]
    public class VFXAnimationEventReceiverEditor : UnityEditor.Editor
    {
        private SerializedProperty vfxConfigurationsProp;
        private SerializedProperty currentSkillProp;

        private bool showLocalConfigs = false;

        private void OnEnable()
        {
            vfxConfigurationsProp = serializedObject.FindProperty("vfxConfigurations");
            currentSkillProp = serializedObject.FindProperty("currentSkill");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.Space(5);
            EditorGUILayout.HelpBox(
                "✓ Component actief! VFX spawnen via Animation Events.\n\n" +
                "VFX wordt gezocht in deze volgorde:\n" +
                "1. SkillData VFXConfiguration (aanbevolen)\n" +
                "2. CombatVFXManager Library\n" +
                "3. Lokale VFX Configurations (hieronder)",
                MessageType.Info);

            EditorGUILayout.Space(10);

            EditorGUILayout.LabelField("Lokale VFX Configurations (Optioneel)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Normaal hoef je hier NIETS in te vullen!\n\n" +
                "Gebruik deze lijst alleen voor VFX die niet in SkillData of Library zitten " +
                "(bijv. footstep particles, idle effects, etc.).",
                MessageType.None);

            showLocalConfigs = EditorGUILayout.BeginFoldoutHeaderGroup(showLocalConfigs, 
                $"Lokale Configurations ({vfxConfigurationsProp.arraySize})");

            if (showLocalConfigs)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(vfxConfigurationsProp, true);
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndFoldoutHeaderGroup();

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Runtime Info (Read-Only)", EditorStyles.boldLabel);

            GUI.enabled = false;
            EditorGUILayout.PropertyField(currentSkillProp);
            GUI.enabled = true;

            if (Application.isPlaying)
            {
                EditorGUILayout.Space(5);
                
                VFXAnimationEventReceiver receiver = (VFXAnimationEventReceiver)target;
                
                if (currentSkillProp.objectReferenceValue != null)
                {
                    EditorGUILayout.HelpBox(
                        $"✓ Active Skill: {currentSkillProp.objectReferenceValue.name}",
                        MessageType.None);
                }
                else
                {
                    EditorGUILayout.HelpBox(
                        "⚠ Geen active skill - VFX komt uit Library of Lokale Configurations",
                        MessageType.Warning);
                }
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
