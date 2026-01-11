using UnityEditor;
using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.Editor
{
    [CustomEditor(typeof(SkillData))]
    public class SkillDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SkillData skillData = (SkillData)target;

            DrawBasicInfo();
            EditorGUILayout.Space(10);

            DrawSkillConfiguration();
            EditorGUILayout.Space(10);

            DrawEffects();
            EditorGUILayout.Space(10);

            DrawQTESettings();
            EditorGUILayout.Space(10);

            DrawVisualAndAudio();
            EditorGUILayout.Space(10);

            DrawPassiveSettings();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawBasicInfo()
        {
            EditorGUILayout.LabelField("Basic Information", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField(serializedObject.FindProperty("skillId"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("skillName"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("skillType"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("description"));

            EditorGUI.indentLevel--;
        }

        private void DrawSkillConfiguration()
        {
            EditorGUILayout.LabelField("Skill Configuration", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField(serializedObject.FindProperty("targetType"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("numberOfTargets"));
            
            SerializedProperty skillTypeProp = serializedObject.FindProperty("skillType");
            SkillType skillType = (SkillType)skillTypeProp.enumValueIndex;
            
            if (skillType != SkillType.Passive)
            {
                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField("Combat Animation", EditorStyles.miniBoldLabel);
                SerializedProperty rangeTypeProp = serializedObject.FindProperty("rangeType");
                EditorGUILayout.PropertyField(rangeTypeProp, new GUIContent("Range Type"));
                
                SkillRangeType rangeType = (SkillRangeType)rangeTypeProp.enumValueIndex;
                EditorGUILayout.HelpBox(
                    rangeType == SkillRangeType.Ranged 
                        ? "Ranged: Monster blijft op positie staan tijdens attack" 
                        : "Melee: Monster loopt naar target, valt aan en keert terug naar spawn positie",
                    MessageType.Info);
                EditorGUILayout.Space(5);
            }

            if (skillType != SkillType.Passive)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("energyCost"));
            }

            EditorGUILayout.PropertyField(serializedObject.FindProperty("energyRegenPerTurn"));

            EditorGUI.indentLevel--;
        }

        private void DrawEffects()
        {
            EditorGUILayout.LabelField("Effects", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            SerializedProperty effectsProp = serializedObject.FindProperty("effects");
            EditorGUILayout.PropertyField(effectsProp, true);

            EditorGUI.indentLevel--;
        }

        private void DrawQTESettings()
        {
            EditorGUILayout.LabelField("QTE Settings", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            SerializedProperty requiresQTEProp = serializedObject.FindProperty("requiresQTE");
            EditorGUILayout.PropertyField(requiresQTEProp);

            if (requiresQTEProp.boolValue)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("qteType"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("qteDifficulty"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("qteTimeLimit"));
                EditorGUI.indentLevel--;
            }

            EditorGUI.indentLevel--;
        }

        private void DrawVisualAndAudio()
        {
            EditorGUILayout.LabelField("Visual & Audio", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField(serializedObject.FindProperty("icon"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("skillEffectPrefab"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("castSound"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("impactSound"));

            EditorGUI.indentLevel--;
        }

        private void DrawPassiveSettings()
        {
            SerializedProperty skillTypeProp = serializedObject.FindProperty("skillType");
            SkillType skillType = (SkillType)skillTypeProp.enumValueIndex;

            if (skillType == SkillType.Passive)
            {
                EditorGUILayout.LabelField("Passive Settings", EditorStyles.boldLabel);
                EditorGUI.indentLevel++;

                SerializedProperty passiveTriggerProp = serializedObject.FindProperty("passiveTrigger");
                EditorGUILayout.PropertyField(passiveTriggerProp);

                PassiveTriggerType trigger = (PassiveTriggerType)passiveTriggerProp.enumValueIndex;

                if (trigger == PassiveTriggerType.WhenHPHigh || trigger == PassiveTriggerType.WhenHPLow)
                {
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("hpThresholdPercent"));
                }

                EditorGUI.indentLevel--;
            }
        }
    }
}
