using UnityEditor;
using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat;

namespace Soulcast.Combat.Editor
{
    [CustomEditor(typeof(ElementalSkillVariantData))]
    public class ElementalSkillVariantDataEditor : UnityEditor.Editor
    {
        private SerializedProperty variantsProp;
        private SerializedProperty defaultVariantProp;

        private bool showDefaultVariant = false;
        private bool[] variantFoldouts = new bool[0];

        private void OnEnable()
        {
            variantsProp = serializedObject.FindProperty("variants");
            defaultVariantProp = serializedObject.FindProperty("defaultVariant");

            SyncFoldoutArray();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SyncFoldoutArray();

            DrawHeader();
            EditorGUILayout.Space(8);
            DrawVariantsSection();
            EditorGUILayout.Space(8);
            DrawDefaultVariantSection();

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Tekent de bovenkant van de inspector met asset naam en korte uitleg.
        /// </summary>
        private void DrawHeader()
        {
            EditorGUILayout.LabelField("Elemental Skill Variants", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Definieer per element type een volledige override van naam, beschrijving, icon, VFX en effects.\n" +
                "De Default Variant wordt gebruikt als fallback wanneer geen matching element gevonden wordt.",
                MessageType.None);
        }

        /// <summary>
        /// Tekent de volledige lijst van element varianten als gekleurde cards met secties per veld.
        /// </summary>
        private void DrawVariantsSection()
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Elemental Variants ({variantsProp.arraySize})", EditorStyles.boldLabel);

            if (GUILayout.Button("+", GUILayout.Width(26)))
            {
                variantsProp.arraySize++;
                SyncFoldoutArray();
                variantFoldouts[variantsProp.arraySize - 1] = true;
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(4);

            for (int i = 0; i < variantsProp.arraySize; i++)
            {
                DrawVariantCard(i);
                EditorGUILayout.Space(4);
            }
        }

        /// <summary>
        /// Tekent een enkele element variant als gekleurde card met foldout header.
        /// </summary>
        private void DrawVariantCard(int index)
        {
            SerializedProperty variantProp = variantsProp.GetArrayElementAtIndex(index);
            SerializedProperty elementTypeProp = variantProp.FindPropertyRelative("elementType");

            ElementType elementType = (ElementType)elementTypeProp.enumValueIndex;
            Color elementColor = elementType.GetElementColor();
            string elementLabel = elementType.ToString();

            // Teken gekleurde achtergrond voor de card header
            Rect cardRect = EditorGUILayout.BeginVertical();
            Color previousColor = GUI.backgroundColor;

            // Header bar met element kleur
            GUI.backgroundColor = elementColor * 0.85f;
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUI.backgroundColor = previousColor;

            // Foldout header met element naam en verwijder knop
            EditorGUILayout.BeginHorizontal();

            Color headerTextColor = GUI.contentColor;
            GUI.contentColor = elementColor;
            variantFoldouts[index] = EditorGUILayout.Foldout(
                variantFoldouts[index],
                $"  Element {index + 1}  —  {elementLabel}",
                true,
                EditorStyles.foldoutHeader);
            GUI.contentColor = headerTextColor;

            GUIStyle deleteButtonStyle = new GUIStyle(EditorStyles.miniButton)
            {
                normal = { textColor = new Color(0.9f, 0.3f, 0.3f) },
                fontStyle = FontStyle.Bold
            };

            if (GUILayout.Button("✕", deleteButtonStyle, GUILayout.Width(24)))
            {
                variantsProp.DeleteArrayElementAtIndex(index);
                SyncFoldoutArray();
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndVertical();
                return;
            }

            EditorGUILayout.EndHorizontal();

            // Inhoud van de card
            if (variantFoldouts[index])
            {
                EditorGUILayout.Space(4);

                DrawVariantSection("Element Configuration", () =>
                {
                    EditorGUILayout.PropertyField(elementTypeProp, new GUIContent("Element Type"));
                });

                DrawVariantSection("Skill Identity Override", () =>
                {
                    EditorGUILayout.PropertyField(
                        variantProp.FindPropertyRelative("skillName"),
                        new GUIContent("Skill Name"));
                    EditorGUILayout.PropertyField(
                        variantProp.FindPropertyRelative("description"),
                        new GUIContent("Description"));
                });

                DrawVariantSection("Visual Override", () =>
                {
                    EditorGUILayout.PropertyField(
                        variantProp.FindPropertyRelative("icon"),
                        new GUIContent("Icon"));
                });

                DrawVariantSection("VFX Override", () =>
                {
                    EditorGUILayout.PropertyField(
                        variantProp.FindPropertyRelative("vfxConfiguration"),
                        new GUIContent("Vfx Configuration"));
                });

                DrawElementalEffectsSection(variantProp);
                DrawPassiveOverrideSection(variantProp);
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// Tekent een visueel gelabelde sectie binnen een variant card.
        /// </summary>
        private void DrawVariantSection(string sectionTitle, System.Action drawContents)
        {
            GUIStyle sectionLabelStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 11
            };

            EditorGUILayout.LabelField(sectionTitle, sectionLabelStyle);
            EditorGUI.indentLevel++;
            drawContents();
            EditorGUI.indentLevel--;
            EditorGUILayout.Space(4);
        }

        /// <summary>
        /// Tekent de Elemental Effects lijst met + / - knoppen en contextgevoelige veldweergave per EffectType.
        /// </summary>
        private void DrawElementalEffectsSection(SerializedProperty variantProp)
        {
            SerializedProperty effectsProp = variantProp.FindPropertyRelative("elementalEffects");

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();

            GUIStyle sectionLabelStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 11 };
            EditorGUILayout.LabelField("Effects Override (Optioneel)", sectionLabelStyle);

            EditorGUILayout.LabelField($"{effectsProp.arraySize}", EditorStyles.centeredGreyMiniLabel, GUILayout.Width(20));

            if (GUILayout.Button("+", EditorStyles.miniButtonLeft, GUILayout.Width(22)))
                effectsProp.arraySize++;

            if (GUILayout.Button("-", EditorStyles.miniButtonRight, GUILayout.Width(22)))
            {
                if (effectsProp.arraySize > 0)
                    effectsProp.arraySize--;
            }

            EditorGUILayout.EndHorizontal();

            if (effectsProp.arraySize == 0)
            {
                EditorGUILayout.HelpBox(
                    "Geen effects — de basis skill effects worden gebruikt voor dit element.",
                    MessageType.None);
            }
            else
            {
                EditorGUILayout.Space(3);
                for (int i = 0; i < effectsProp.arraySize; i++)
                {
                    DrawSingleEffect(effectsProp, i);
                    EditorGUILayout.Space(2);
                }
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// Tekent één enkel SkillEffect element met contextgevoelige veldweergave.
        /// Verbergt irrelevante velden afhankelijk van het gekozen EffectType.
        /// </summary>
        private void DrawSingleEffect(SerializedProperty effectsProp, int index)
        {
            SerializedProperty effectProp = effectsProp.GetArrayElementAtIndex(index);
            SerializedProperty effectTypeProp = effectProp.FindPropertyRelative("effectType");
            EffectType effectType = (EffectType)effectTypeProp.enumValueIndex;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Effect {index} — {effectType}", EditorStyles.miniBoldLabel);

            if (GUILayout.Button("✕", GUILayout.Width(22)))
            {
                effectsProp.DeleteArrayElementAtIndex(index);
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                return;
            }

            EditorGUILayout.EndHorizontal();

            bool isLifesteal = effectType == EffectType.Lifesteal;
            bool isCleanse = effectType == EffectType.Cleanse;
            bool needsStatusEffect = effectType == EffectType.Buff
                || effectType == EffectType.Debuff
                || effectType == EffectType.StatusEffect;

            EditorGUILayout.PropertyField(effectTypeProp, new GUIContent("Effect Type"));

            if (needsStatusEffect)
            {
                EditorGUILayout.PropertyField(
                    effectProp.FindPropertyRelative("statusEffect"),
                    new GUIContent("Status Effect"));
            }

            if (!isCleanse)
            {
                SerializedProperty scalingMultiplier = effectProp.FindPropertyRelative("scalingMultiplier");
                string multiplierLabel = isLifesteal
                    ? "Lifesteal % (0.5 = 50% van schade)"
                    : "Scaling Multiplier";
                EditorGUILayout.PropertyField(scalingMultiplier, new GUIContent(multiplierLabel));

                if (isLifesteal)
                {
                    EditorGUILayout.HelpBox(
                        $"Healt de caster voor {scalingMultiplier.floatValue * 100f:F0}% van de daadwerkelijk toegebrachte schade per hit.",
                        MessageType.Info);
                }
            }

            if (!isLifesteal && !isCleanse)
            {
                EditorGUILayout.PropertyField(
                    effectProp.FindPropertyRelative("scalingStat"),
                    new GUIContent("Scaling Stat"));
            }

            EditorGUILayout.PropertyField(
                effectProp.FindPropertyRelative("baseChance"),
                new GUIContent("Base Chance (%)"));

            if (!isLifesteal && !isCleanse)
            {
                EditorGUILayout.PropertyField(
                    effectProp.FindPropertyRelative("turnDuration"),
                    new GUIContent("Turn Duration"));

                SerializedProperty canStackProp = effectProp.FindPropertyRelative("canStack");
                EditorGUILayout.PropertyField(canStackProp, new GUIContent("Can Stack"));

                if (canStackProp.boolValue)
                {
                    EditorGUILayout.PropertyField(
                        effectProp.FindPropertyRelative("maxStacks"),
                        new GUIContent("Max Stacks"));
                }
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// Tekent de Passive Override sectie. Toont Passive Trigger en Target Type
        /// alleen wanneer overridePassiveSettings aangevinkt is.
        /// </summary>
        private void DrawPassiveOverrideSection(SerializedProperty variantProp)
        {
            SerializedProperty overrideProp = variantProp.FindPropertyRelative("overridePassiveSettings");
            SerializedProperty passiveTriggerProp = variantProp.FindPropertyRelative("passiveTrigger");
            SerializedProperty targetTypeProp = variantProp.FindPropertyRelative("targetType");

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            GUIStyle sectionLabelStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 11 };
            EditorGUILayout.LabelField("Passive Override (Optioneel)", sectionLabelStyle);
            overrideProp.boolValue = EditorGUILayout.Toggle(overrideProp.boolValue, GUILayout.Width(18));
            EditorGUILayout.EndHorizontal();

            if (overrideProp.boolValue)
            {
                EditorGUILayout.Space(3);
                EditorGUI.indentLevel++;

                EditorGUILayout.PropertyField(passiveTriggerProp, new GUIContent("Passive Trigger"));

                PassiveTriggerType triggerType = (PassiveTriggerType)passiveTriggerProp.enumValueIndex;
                if (triggerType == PassiveTriggerType.WhenHPHigherThanEnemy)
                {
                    EditorGUILayout.HelpBox(
                        "Actief wanneer de HP% van dit monster HOGER is dan de HP% van het target.",
                        MessageType.Info);
                }
                else if (triggerType == PassiveTriggerType.WhenHPLowerThanEnemy)
                {
                    EditorGUILayout.HelpBox(
                        "Actief wanneer de HP% van dit monster LAGER is dan de HP% van het target.",
                        MessageType.Info);
                }

                EditorGUILayout.PropertyField(targetTypeProp, new GUIContent("Target Type"));

                EditorGUI.indentLevel--;
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "Activeer om een eigen Passive Trigger en Target Type in te stellen voor dit element.",
                    MessageType.None);
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(4);
        }

        /// <summary>
        /// Tekent de Default Variant als foldout onderaan de inspector.
        /// </summary>
        private void DrawDefaultVariantSection()
        {
            showDefaultVariant = EditorGUILayout.BeginFoldoutHeaderGroup(showDefaultVariant, "Fallback — Default Variant");

            if (showDefaultVariant)
            {
                EditorGUILayout.HelpBox(
                    "Wordt gebruikt wanneer het monster een element heeft waarvoor geen variant geconfigureerd is.",
                    MessageType.None);

                EditorGUILayout.Space(4);

                EditorGUI.indentLevel++;

                DrawVariantSection("Element Configuration", () =>
                    EditorGUILayout.PropertyField(defaultVariantProp.FindPropertyRelative("elementType"), new GUIContent("Element Type")));

                DrawVariantSection("Skill Identity Override", () =>
                {
                    EditorGUILayout.PropertyField(defaultVariantProp.FindPropertyRelative("skillName"), new GUIContent("Skill Name"));
                    EditorGUILayout.PropertyField(defaultVariantProp.FindPropertyRelative("description"), new GUIContent("Description"));
                });

                DrawVariantSection("Visual Override", () =>
                    EditorGUILayout.PropertyField(defaultVariantProp.FindPropertyRelative("icon"), new GUIContent("Icon")));

                DrawVariantSection("VFX Override", () =>
                    EditorGUILayout.PropertyField(defaultVariantProp.FindPropertyRelative("vfxConfiguration"), new GUIContent("Vfx Configuration")));

                DrawElementalEffectsSection(defaultVariantProp);
                DrawPassiveOverrideSection(defaultVariantProp);

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndFoldoutHeaderGroup();
        }

        /// <summary>
        /// Synchroniseert de foldout state array met de huidige grootte van de variants lijst.
        /// </summary>
        private void SyncFoldoutArray()
        {
            int count = variantsProp.arraySize;
            if (variantFoldouts.Length != count)
            {
                bool[] updated = new bool[count];
                for (int i = 0; i < Mathf.Min(variantFoldouts.Length, count); i++)
                    updated[i] = variantFoldouts[i];

                if (variantFoldouts.Length < count)
                    updated[count - 1] = true;

                variantFoldouts = updated;
            }
        }
    }
}
