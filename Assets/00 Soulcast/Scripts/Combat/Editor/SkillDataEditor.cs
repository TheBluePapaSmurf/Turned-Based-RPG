using UnityEditor;
using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.Editor
{
    [CustomEditor(typeof(SkillData))]
    public class SkillDataEditor : UnityEditor.Editor
    {
        private SerializedProperty skillIdProp;
        private SerializedProperty skillTypeProp;
        private SerializedProperty passiveTriggerProp;
        private SerializedProperty hpThresholdPercentProp;

        private void OnEnable()
        {
            skillIdProp = serializedObject.FindProperty("skillId");
            skillTypeProp = serializedObject.FindProperty("skillType");
            passiveTriggerProp = serializedObject.FindProperty("passiveTrigger");
            hpThresholdPercentProp = serializedObject.FindProperty("hpThresholdPercent");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawSkillIdSection();
            DrawDefaultInspector();
            DrawPassiveTriggerHelp();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawSkillIdSection()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Skill ID", EditorStyles.boldLabel);
            
            EditorGUILayout.BeginHorizontal();
            GUI.enabled = false;
            EditorGUILayout.TextField(skillIdProp.stringValue);
            GUI.enabled = true;
            
            if (GUILayout.Button("Copy", GUILayout.Width(60)))
            {
                EditorGUIUtility.systemCopyBuffer = skillIdProp.stringValue;
                Debug.Log($"Copied Skill ID: {skillIdProp.stringValue}");
            }
            EditorGUILayout.EndHorizontal();

            if (string.IsNullOrEmpty(skillIdProp.stringValue))
            {
                EditorGUILayout.HelpBox("Skill ID will be generated automatically when you save this asset.", MessageType.Info);
            }

            EditorGUILayout.Space();
        }

        private void DrawPassiveTriggerHelp()
        {
            SkillType skillType = (SkillType)skillTypeProp.enumValueIndex;
            
            if (skillType != SkillType.Passive)
                return;

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Passive Trigger Info", EditorStyles.boldLabel);

            PassiveTriggerType trigger = (PassiveTriggerType)passiveTriggerProp.enumValueIndex;
            SkillData skillData = (SkillData)target;

            EditorGUILayout.HelpBox($"Trigger: {skillData.TriggerCondition}", MessageType.Info);

            DrawTriggerGuidance(trigger);
        }

        private void DrawTriggerGuidance(PassiveTriggerType trigger)
        {
            string guidance = trigger switch
            {
                PassiveTriggerType.AlwaysActive => 
                    "✓ Permanent buff/aura\n" +
                    "✓ Use turnDuration = 0\n" +
                    "✓ Applied at battle start and stays active\n" +
                    "Example: +5% team resistance",

                PassiveTriggerType.WhenHPHigh => 
                    "✓ Conditional buff when HP above threshold\n" +
                    "✓ Checked every turn\n" +
                    "✓ Automatically removed when condition not met\n" +
                    "Example: +10% DEF when HP > 50%",

                PassiveTriggerType.WhenHPLow => 
                    "✓ Conditional buff when HP below threshold\n" +
                    "✓ Checked every turn\n" +
                    "✓ Automatically removed when condition not met\n" +
                    "Example: +20% ATK when HP < 30%",

                PassiveTriggerType.WhenAttacked => 
                    "✓ Reactive trigger on being hit\n" +
                    "✓ Use baseChance for proc rate\n" +
                    "✓ Effect targets the attacker or self\n" +
                    "Example: 30% chance to Burn attacker",

                PassiveTriggerType.WhenAttacking => 
                    "✓ Reactive trigger on dealing damage\n" +
                    "✓ Use baseChance for proc rate\n" +
                    "✓ Effect targets the defender or self\n" +
                    "Example: 20% chance to apply Bleed",

                PassiveTriggerType.OnBattleStart => 
                    "✓ Triggers once at battle start\n" +
                    "✓ Good for setup buffs\n" +
                    "Example: Grant Shield for 3 turns",

                PassiveTriggerType.OnTurnStart => 
                    "✓ Triggers at the start of this monster's turn\n" +
                    "Example: Heal 5% HP each turn",

                PassiveTriggerType.OnTurnEnd => 
                    "✓ Triggers at the end of this monster's turn\n" +
                    "Example: Gain energy",

                PassiveTriggerType.OnKill => 
                    "✓ Triggers when this monster kills an enemy\n" +
                    "Example: Gain ATK buff for 2 turns",

                PassiveTriggerType.OnAllyDeath => 
                    "✓ Triggers when an ally dies\n" +
                    "Example: Enrage, gain 50% ATK",

                PassiveTriggerType.WhenFullHP => 
                    "✓ Active only when HP = 100%\n" +
                    "Example: Immunity to debuffs",

                PassiveTriggerType.WhenCriticalHP => 
                    "✓ Active when HP < 25%\n" +
                    "Example: Endure, survive 1 fatal hit",

                _ => "Select a trigger type for guidance"
            };

            EditorGUILayout.HelpBox(guidance, MessageType.None);
        }
    }
}
