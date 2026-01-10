using UnityEngine;
using UnityEditor;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.Editor
{
    [CustomEditor(typeof(MonsterData))]
    public class MonsterDataEditor : UnityEditor.Editor
    {
        private MonsterData monsterData;
        private int previewLevel = 1;
        private int previewStars = 1;

        private void OnEnable()
        {
            monsterData = (MonsterData)target;
            previewStars = monsterData.BaseStars;
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space(20);
            EditorGUILayout.LabelField("Stats Preview", EditorStyles.boldLabel);

            previewLevel = EditorGUILayout.IntSlider("Preview Level", previewLevel, 1, 40);
            previewStars = EditorGUILayout.IntSlider("Preview Stars", previewStars, monsterData.BaseStars, 6);

            if (GUILayout.Button("Calculate Stats Preview"))
            {
                var stats = Systems.StatsCalculator.CalculateFinalStats(
                    monsterData,
                    previewLevel,
                    previewStars,
                    null
                );

                EditorGUILayout.HelpBox(stats.ToString(), MessageType.Info);
            }

            EditorGUILayout.Space(10);

            if (monsterData.Element != null)
            {
                EditorGUILayout.LabelField("Element", monsterData.Element.ElementName);
            }

            if (monsterData.PassiveSkill != null || monsterData.BasicSkill != null ||
                monsterData.NormalSkill != null || monsterData.SpecialSkill != null)
            {
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField("Equipped Skills", EditorStyles.boldLabel);

                if (monsterData.PassiveSkill != null)
                    EditorGUILayout.LabelField("Passive", monsterData.PassiveSkill.SkillName);
                if (monsterData.BasicSkill != null)
                    EditorGUILayout.LabelField("Basic", monsterData.BasicSkill.SkillName);
                if (monsterData.NormalSkill != null)
                    EditorGUILayout.LabelField("Normal", monsterData.NormalSkill.SkillName);
                if (monsterData.SpecialSkill != null)
                    EditorGUILayout.LabelField("Special", monsterData.SpecialSkill.SkillName);
            }
        }
    }
}
