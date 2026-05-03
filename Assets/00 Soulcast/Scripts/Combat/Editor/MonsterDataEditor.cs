using UnityEngine;
using UnityEditor;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using Data = Soulcast.Combat.Data;

namespace Soulcast.Combat.Editor
{
    [CustomEditor(typeof(MonsterData))]
    public class MonsterDataEditor : UnityEditor.Editor
    {
        private MonsterData monsterData;
        private int previewLevel = 1;
        private int previewStars = 1;
        private int previewEvolutionLevel = 0;
        private SerializedProperty monsterIdProp;
        private SerializedProperty evolutionConfigProp;
        private SerializedProperty canEvolveProp;
        private SerializedProperty maxEvolutionStagesProp;
        private SerializedProperty evolutionFormsProp;
        private SerializedProperty skillUnlockRequirementsProp;

        private void OnEnable()
        {
            monsterData = (MonsterData)target;
            previewStars = monsterData.BaseStars;
            monsterIdProp = serializedObject.FindProperty("monsterId");
            evolutionConfigProp = serializedObject.FindProperty("evolutionConfig");
            canEvolveProp = serializedObject.FindProperty("canEvolve");
            maxEvolutionStagesProp = serializedObject.FindProperty("maxEvolutionStages");
            evolutionFormsProp = serializedObject.FindProperty("evolutionForms");
            skillUnlockRequirementsProp = serializedObject.FindProperty("skillUnlockRequirements");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.Space(5);

            DrawEditableMonsterId();

            EditorGUILayout.Space(10);

            DrawDefaultInspectorExcluding(
                "monsterId",
                "evolutionConfig",
                "canEvolve",
                "maxEvolutionStages",
                "evolutionForms",
                "skillUnlockRequirements");

            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space(10);

            DrawCalculatedEvolutionInfo();

            EditorGUILayout.Space(10);

            DrawEvolutionSection();

            EditorGUILayout.Space(20);
            EditorGUILayout.LabelField("Combat Stats Preview", EditorStyles.boldLabel);

            previewLevel = EditorGUILayout.IntSlider("Preview Level", previewLevel, 1, 40);
            previewEvolutionLevel = EditorGUILayout.IntSlider(
                "Preview Evolution Level",
                Mathf.Clamp(previewEvolutionLevel, 0, monsterData.MaxEvolutionStages),
                0,
                monsterData.MaxEvolutionStages);
            previewStars = monsterData.GetCurrentStarCount(previewEvolutionLevel);

            if (GUILayout.Button("Calculate Stats Preview"))
            {
                var stats = Systems.StatsCalculator.CalculateFinalStats(
                    monsterData,
                    previewLevel,
                    previewStars,
                    null,
                    evolutionStage: previewEvolutionLevel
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

        /// <summary>Draws the evolution section with conditional visibility based on canEvolve.</summary>
        private void DrawEvolutionSection()
        {
            serializedObject.Update();

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Evolution", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(evolutionConfigProp, new GUIContent("Evolution Config"));
            canEvolveProp.boolValue = true;

            EditorGUILayout.LabelField("Can Evolve", "True (all monsters use Evo 0-5)");
            EditorGUI.indentLevel++;

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.IntField(
                    new GUIContent("Max Evolution Levels", "All monsters use exactly 5 evolution levels."),
                    MonsterEvolutionConfig.MaxEvolutionLevel);
            }

            maxEvolutionStagesProp.intValue = MonsterEvolutionConfig.MaxEvolutionLevel;
            int requiredStages = MonsterEvolutionConfig.MaxEvolutionLevel;
            SyncEvolutionFormsArraySize(requiredStages);

            EditorGUILayout.Space(5);

            for (int i = 0; i < requiredStages; i++)
            {
                if (i < evolutionFormsProp.arraySize)
                {
                    string stageLabel = $"Evolution Stage {i + 1}";
                    EditorGUILayout.PropertyField(
                        evolutionFormsProp.GetArrayElementAtIndex(i),
                        new GUIContent(stageLabel),
                        true);
                }
            }

            EditorGUI.indentLevel--;

            EditorGUILayout.Space(8);
            DrawSkillUnlockTable(requiredStages);

            EditorGUILayout.EndVertical();

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>Draws a table showing each skill slot and the evolution stage required to unlock it.</summary>
        private void DrawSkillUnlockTable(int maxStages)
        {
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Skill Unlock Requirements", EditorStyles.boldLabel);

            EditorGUILayout.HelpBox(
                "Set the minimum evolution stage required to unlock each skill.\n" +
                "Stage 0 = always unlocked. Stage 1-5 = unlocked after that evolution level.",
                MessageType.None);

            EditorGUILayout.Space(4);

            var skillSlots = new[]
            {
                (Data.SkillType.Passive,  "Passive Skill",  monsterData.PassiveSkill),
                (Data.SkillType.Basic,    "Basic Skill",    monsterData.BasicSkill),
                (Data.SkillType.Normal,   "Normal Skill",   monsterData.NormalSkill),
                (Data.SkillType.Special,  "Special Skill",  monsterData.SpecialSkill),
            };

            foreach (var (skillType, label, skillData) in skillSlots)
            {
                if (skillData == null)
                    continue;

                EditorGUILayout.BeginHorizontal();

                int currentRequiredStage = FindOrGetRequirementIndex(skillType);

                EditorGUI.BeginChangeCheck();

                string skillName = skillData.SkillName;
                string slotLabel = $"{label}: {skillName}";

                EditorGUILayout.LabelField(slotLabel, GUILayout.MinWidth(200));

                int newStage = EditorGUILayout.IntSlider(
                    currentRequiredStage,
                    0, maxStages,
                    GUILayout.Width(180));

                string stageText = newStage == 0 ? "Always Unlocked" : $"Unlocks at Evo {newStage}";
                Color stageColor = newStage == 0 ? new Color(0.4f, 0.8f, 0.4f) : new Color(1f, 0.75f, 0.2f);
                GUIStyle tagStyle = new GUIStyle(EditorStyles.miniLabel) { normal = { textColor = stageColor } };
                EditorGUILayout.LabelField(stageText, tagStyle, GUILayout.Width(120));

                if (EditorGUI.EndChangeCheck())
                {
                    SetRequirementForSkillType(skillType, newStage);
                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(target);
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        /// <summary>Returns the current required evolution stage for the given skill type from the serialized list.</summary>
        private int FindOrGetRequirementIndex(Data.SkillType skillType)
        {
            for (int i = 0; i < skillUnlockRequirementsProp.arraySize; i++)
            {
                var element = skillUnlockRequirementsProp.GetArrayElementAtIndex(i);
                var typeProp = element.FindPropertyRelative("skillType");
                if (typeProp != null && typeProp.enumValueIndex == (int)skillType)
                {
                    var stageProp = element.FindPropertyRelative("requiredEvolutionStage");
                    return stageProp?.intValue ?? 0;
                }
            }
            return 0;
        }

        /// <summary>Sets or updates the required evolution stage for the given skill type in the serialized list.</summary>
        private void SetRequirementForSkillType(Data.SkillType skillType, int stage)
        {
            for (int i = 0; i < skillUnlockRequirementsProp.arraySize; i++)
            {
                var element = skillUnlockRequirementsProp.GetArrayElementAtIndex(i);
                var typeProp = element.FindPropertyRelative("skillType");
                if (typeProp != null && typeProp.enumValueIndex == (int)skillType)
                {
                    var stageProp = element.FindPropertyRelative("requiredEvolutionStage");
                    if (stageProp != null)
                        stageProp.intValue = stage;
                    return;
                }
            }

            skillUnlockRequirementsProp.InsertArrayElementAtIndex(skillUnlockRequirementsProp.arraySize);
            var newElement = skillUnlockRequirementsProp.GetArrayElementAtIndex(skillUnlockRequirementsProp.arraySize - 1);
            newElement.FindPropertyRelative("skillType").enumValueIndex = (int)skillType;
            newElement.FindPropertyRelative("requiredEvolutionStage").intValue = stage;
        }

        /// <summary>Ensures the evolutionForms array matches the required number of stages.</summary>
        private void SyncEvolutionFormsArraySize(int requiredSize)
        {
            if (evolutionFormsProp.arraySize == requiredSize)
                return;

            while (evolutionFormsProp.arraySize < requiredSize)
            {
                evolutionFormsProp.InsertArrayElementAtIndex(evolutionFormsProp.arraySize);
            }

            while (evolutionFormsProp.arraySize > requiredSize)
            {
                evolutionFormsProp.DeleteArrayElementAtIndex(evolutionFormsProp.arraySize - 1);
            }
        }

        /// <summary>Draws all default inspector properties while skipping the specified property names.</summary>
        private void DrawDefaultInspectorExcluding(params string[] excludedProperties)
        {
            SerializedProperty iterator = serializedObject.GetIterator();
            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                bool shouldSkip = false;
                foreach (string excluded in excludedProperties)
                {
                    if (iterator.name == excluded)
                    {
                        shouldSkip = true;
                        break;
                    }
                }

                if (shouldSkip) continue;

                EditorGUILayout.PropertyField(iterator, true);
            }
        }

        /// <summary>Draws an editable Monster ID field with a generate button and auto-generate on empty.</summary>
        private void DrawEditableMonsterId()
        {
            EditorGUILayout.BeginHorizontal();

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(monsterIdProp, new GUIContent("Monster Id"));
            bool idChanged = EditorGUI.EndChangeCheck();

            if (idChanged)
            {
                serializedObject.ApplyModifiedProperties();

                if (string.IsNullOrWhiteSpace(monsterIdProp.stringValue))
                {
                    monsterIdProp.stringValue = $"MONSTER_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(target);
                }
            }

            bool generateClicked = GUILayout.Button(
                new GUIContent("↺", "Genereer een nieuw Monster ID"),
                GUILayout.Width(24),
                GUILayout.Height(EditorGUIUtility.singleLineHeight));

            if (generateClicked)
            {
                monsterIdProp.stringValue = $"MONSTER_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
                serializedObject.ApplyModifiedProperties();
                EditorUtility.SetDirty(target);
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawCalculatedEvolutionInfo()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Calculated Evolution Stats", EditorStyles.boldLabel);

            int maxPreviewLevel = monsterData.MaxEvolutionStages;
            previewEvolutionLevel = EditorGUILayout.IntSlider(
                "Current Evolution Level",
                Mathf.Clamp(previewEvolutionLevel, 0, maxPreviewLevel),
                0,
                maxPreviewLevel);

            BaseStats baseStats = monsterData.BaseStats;
            BaseStats finalStats = monsterData.GetFinalStats(previewEvolutionLevel);
            EvolutionCost cost = monsterData.GetEvolutionCost(previewEvolutionLevel);

            EditorGUILayout.LabelField("Default Rarity", $"{monsterData.BaseStars}\u2605");
            EditorGUILayout.LabelField("Current Star Display", monsterData.GetCurrentStarDisplay(previewEvolutionLevel));
            EditorGUILayout.LabelField("Default Rarity Multiplier", monsterData.GetDefaultRarityMultiplier().ToString("0.##"));
            EditorGUILayout.LabelField("Evolution Multiplier", monsterData.GetEvolutionStatMultiplier(previewEvolutionLevel).ToString("0.##"));

            EditorGUILayout.Space(4);
            DrawStatComparisonRow("Health Point", baseStats.healthPoints, finalStats.healthPoints);
            DrawStatComparisonRow("Attack", baseStats.attack, finalStats.attack);
            DrawStatComparisonRow("Defense", baseStats.defense, finalStats.defense);
            DrawStatComparisonRow("Speed", baseStats.speed, finalStats.speed);

            EditorGUILayout.Space(4);
            if (monsterData.CanEvolveFromLevel(previewEvolutionLevel))
            {
                EditorGUILayout.LabelField("Next Evolution Cost", $"{cost.SoulCoins:N0} Soul Coins, {cost.SoulFragments:N0} Soul Fragments");
            }
            else
            {
                EditorGUILayout.LabelField("Next Evolution Cost", "Max evolution reached");
            }

            EditorGUILayout.HelpBox(
                "Primary stats are calculated as Base Stat x Default Rarity Multiplier x Evolution Multiplier. Secondary stats stay unchanged.",
                MessageType.Info);

            EditorGUILayout.EndVertical();
        }

        private void DrawStatComparisonRow(string label, int baseValue, int finalValue)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(label, GUILayout.Width(120));
            EditorGUILayout.LabelField(baseValue.ToString(), GUILayout.Width(80));
            EditorGUILayout.LabelField("->", GUILayout.Width(24));
            EditorGUILayout.LabelField(finalValue.ToString(), GUILayout.Width(80));
            EditorGUILayout.EndHorizontal();
        }
    }
}
