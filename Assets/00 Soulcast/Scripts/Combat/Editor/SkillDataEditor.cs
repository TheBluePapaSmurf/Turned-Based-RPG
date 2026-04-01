using UnityEditor;
using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.QTE;

namespace Soulcast.Combat.Editor
{
    [CustomEditor(typeof(SkillData))]
    public class SkillDataEditor : UnityEditor.Editor
    {
        private SerializedProperty skillIdProp;
        private SerializedProperty skillNameProp;
        private SerializedProperty skillTypeProp;
        private SerializedProperty descriptionProp;
        private SerializedProperty elementalVariantsProp;
        private SerializedProperty allowedCombatStylesProp;
        private SerializedProperty targetTypeProp;
        private SerializedProperty numberOfTargetsProp;
        private SerializedProperty rangeTypeProp;
        private SerializedProperty numberOfHitsProp;
        private SerializedProperty cooldownTurnsProp;
        private SerializedProperty effectsProp;
        private SerializedProperty requiresQTEProp;
        private SerializedProperty qteTypeProp;
        private SerializedProperty qteDifficultyProp;
        private SerializedProperty qteTimeLimitProp;
        private SerializedProperty qteMetaIdProp;
        private SerializedProperty iconProp;
        private SerializedProperty vfxConfigurationProp;
        private SerializedProperty passiveTriggerProp;
        private SerializedProperty hpThresholdPercentProp;
        private SerializedProperty useCinematicProp;
        private SerializedProperty cinematicIdProp;
        private SerializedProperty targetBoneNameProp;
        private SerializedProperty useCustomBlendDurationProp;
        private SerializedProperty customBlendDurationProp;
        private SerializedProperty useCameraShakeProp;
        private SerializedProperty shakeAmplitudeProp;
        private SerializedProperty isParryableProp;
        private SerializedProperty ownerMonsterIdProp;
        private SerializedProperty upgradeRequirementProp;
        private SerializedProperty levelBonusProp;

        private bool showQTESettings = true;
        private bool showCinematicSettings = true;
        private bool showVisualsAudio = true;
        private bool showPassiveSettings = true;
        private bool showElementalVariants = true;
        private bool showSkillLeveling = true;

        private void OnEnable()
        {
            skillIdProp = serializedObject.FindProperty("skillId");
            skillNameProp = serializedObject.FindProperty("skillName");
            skillTypeProp = serializedObject.FindProperty("skillType");
            descriptionProp = serializedObject.FindProperty("description");
            elementalVariantsProp = serializedObject.FindProperty("elementalVariants");
            allowedCombatStylesProp = serializedObject.FindProperty("allowedCombatStyles");
            targetTypeProp = serializedObject.FindProperty("targetType");
            numberOfTargetsProp = serializedObject.FindProperty("numberOfTargets");
            rangeTypeProp = serializedObject.FindProperty("rangeType");
            numberOfHitsProp = serializedObject.FindProperty("numberOfHits");
            cooldownTurnsProp = serializedObject.FindProperty("cooldownTurns");
            effectsProp = serializedObject.FindProperty("effects");
            requiresQTEProp = serializedObject.FindProperty("requiresQTE");
            qteTypeProp = serializedObject.FindProperty("qteType");
            qteDifficultyProp = serializedObject.FindProperty("qteDifficulty");
            qteTimeLimitProp = serializedObject.FindProperty("qteTimeLimit");
            qteMetaIdProp = serializedObject.FindProperty("qteMetaId");
            iconProp = serializedObject.FindProperty("icon");
            vfxConfigurationProp = serializedObject.FindProperty("vfxConfiguration");
            passiveTriggerProp = serializedObject.FindProperty("passiveTrigger");
            hpThresholdPercentProp = serializedObject.FindProperty("hpThresholdPercent");
            useCinematicProp = serializedObject.FindProperty("useCinematic");
            cinematicIdProp = serializedObject.FindProperty("cinematicId");
            targetBoneNameProp = serializedObject.FindProperty("targetBoneName");
            useCustomBlendDurationProp = serializedObject.FindProperty("useCustomBlendDuration");
            customBlendDurationProp = serializedObject.FindProperty("customBlendDuration");
            useCameraShakeProp = serializedObject.FindProperty("useCameraShake");
            shakeAmplitudeProp = serializedObject.FindProperty("shakeAmplitude");
            ownerMonsterIdProp = serializedObject.FindProperty("ownerMonsterId");
            upgradeRequirementProp = serializedObject.FindProperty("upgradeRequirement");
            levelBonusProp = serializedObject.FindProperty("levelBonus");
            isParryableProp = serializedObject.FindProperty("isParryable");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SkillData skillData = (SkillData)target;
            SkillType currentSkillType = (SkillType)skillTypeProp.enumValueIndex;
            bool isPassive = currentSkillType == SkillType.Passive;

            EditorGUILayout.LabelField("Skill Configuration", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            DrawEditableSkillId();

            EditorGUILayout.PropertyField(skillNameProp);
            EditorGUILayout.PropertyField(skillTypeProp);
            EditorGUILayout.PropertyField(descriptionProp);

            EditorGUILayout.Space(10);
            showElementalVariants = EditorGUILayout.BeginFoldoutHeaderGroup(showElementalVariants, "⚡ Elemental Variants (Wizard Skills)");
            
            if (showElementalVariants)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.HelpBox(
                    "🔥💧🌍 MODULAIRE SKILL SYSTEEM\n\n" +
                    "Eén skill die zich VOLLEDIG aanpast aan het element type:\n" +
                    "• Skill Naam (Fireball/Waterball/Earthball)\n" +
                    "• Beschrijving (element-specifieke tekst)\n" +
                    "• Icon (element-specifieke sprite)\n" +
                    "• VFX (element-specifieke particles)\n" +
                    "• Effects (optioneel element-specifieke effecten)\n\n" +
                    "Sleep een 'Elemental Skill Variants' asset hieronder om te activeren!",
                    MessageType.Info);
                
                EditorGUILayout.Space(5);
                EditorGUILayout.PropertyField(elementalVariantsProp, new GUIContent("Elemental Variants", "Elemental Skill Variants asset met Fire/Water/Earth configuraties"));
                
                if (elementalVariantsProp.objectReferenceValue != null)
                {
                    EditorGUILayout.Space(3);
                    EditorGUILayout.HelpBox(
                        "✓ Elemental systeem actief!\n\n" +
                        "Basis Skill Name en Description worden gebruikt als fallback.\n" +
                        "Element-specifieke varianten overschrijven deze waarden automatisch.",
                        MessageType.None);
                }
                else
                {
                    EditorGUILayout.Space(3);
                    EditorGUILayout.HelpBox(
                        "⚪ Geen elemental variants - Skill gebruikt basis waarden voor alle elementen.\n\n" +
                        "Tip: Creëer een Elemental Skill Variants asset voor Wizard skills!",
                        MessageType.Warning);
                }
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndFoldoutHeaderGroup();

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Combat Style Compatibility", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(allowedCombatStylesProp, new GUIContent("Allowed Combat Styles"));
            
            string compatibilityInfo = skillData.GetCompatibilityDescription();
            MessageType messageType = skillData.AllowedCombatStyles == CombatStyleFilter.None 
                ? MessageType.Warning 
                : MessageType.Info;
            EditorGUILayout.HelpBox(compatibilityInfo, messageType);

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Targeting", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(targetTypeProp);
            EditorGUILayout.PropertyField(numberOfTargetsProp);
            
            if (!isPassive)
            {
                EditorGUILayout.Space(5);
                EditorGUILayout.PropertyField(rangeTypeProp, new GUIContent("Range Type"));
                
                SkillRangeType rangeType = (SkillRangeType)rangeTypeProp.enumValueIndex;
                EditorGUILayout.HelpBox(
                    rangeType == SkillRangeType.Ranged 
                        ? "Ranged: Monster blijft op positie staan tijdens attack" 
                        : "Melee: Monster loopt naar target, valt aan en keert terug naar spawn positie",
                    MessageType.Info);
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Multi-Hit Configuration", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(numberOfHitsProp, new GUIContent("Number of Hits"));
            
            if (numberOfHitsProp.intValue > 1)
            {
                EditorGUILayout.HelpBox(
                    $"This skill will hit {numberOfHitsProp.intValue} times. All effects will be applied {numberOfHitsProp.intValue}x per target.",
                    MessageType.Info);
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Cooldown", EditorStyles.boldLabel);

            GUI.enabled = !isPassive;
            EditorGUILayout.PropertyField(cooldownTurnsProp, new GUIContent("Cooldown Turns", "Aantal turns dat deze skill op cooldown staat na gebruik (0 = geen cooldown)"));
            GUI.enabled = true;

            if (!isPassive && cooldownTurnsProp.intValue == 0)
            {
                EditorGUILayout.HelpBox("This skill has no cooldown and can be used every turn.", MessageType.Info);
            }
            else if (!isPassive)
            {
                EditorGUILayout.HelpBox($"This skill will be unavailable for {cooldownTurnsProp.intValue} turn(s) after use.", MessageType.Info);
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Parry", EditorStyles.boldLabel);

            bool enemySkill = currentSkillType != SkillType.Passive;
            GUI.enabled = enemySkill;
            EditorGUILayout.PropertyField(isParryableProp, new GUIContent("Is Parryable", "Kan de speler deze aanval pareren? Zet uit voor boss ultimates en onafwendbare aanvallen."));
            GUI.enabled = true;

            if (!isPassive && !isParryableProp.boolValue)
            {
                EditorGUILayout.HelpBox("This skill is unparryable. No parry indicator will appear when this skill is used by an enemy.", MessageType.Warning);
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Effects", EditorStyles.boldLabel);
            DrawEffectsSection();

            if (!isPassive)
            {
                EditorGUILayout.Space(10);
                showQTESettings = EditorGUILayout.BeginFoldoutHeaderGroup(showQTESettings, "QTE Configuration");
                
                if (showQTESettings)
                {
                    EditorGUI.indentLevel++;
                    
                    EditorGUILayout.PropertyField(requiresQTEProp, new GUIContent("Requires QTE"));

                    if (requiresQTEProp.boolValue)
                    {
                        EditorGUILayout.Space(5);
                        
                        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                        
                        EditorGUILayout.PropertyField(qteTypeProp, new GUIContent("QTE Type"));
                        
                        QTEType selectedQTEType = (QTEType)qteTypeProp.enumValueIndex;
                        
                        if (selectedQTEType != QTEType.None)
                        {
                            EditorGUILayout.Space(3);
                            
                            EditorGUILayout.PropertyField(qteDifficultyProp, new GUIContent("Difficulty"));
                            
                            string difficultyLabel = qteDifficultyProp.intValue switch
                            {
                                1 => "Tutorial/Easy",
                                2 => "Normal",
                                3 => "Intermediate",
                                4 => "Hard",
                                5 => "Expert/Ultimate",
                                _ => "Custom"
                            };
                            EditorGUILayout.LabelField("   " + difficultyLabel, EditorStyles.miniLabel);
                            
                            EditorGUILayout.PropertyField(qteTimeLimitProp, new GUIContent("Time Limit (seconds)"));
                            
                            EditorGUILayout.Space(5);
                            EditorGUILayout.PropertyField(qteMetaIdProp, new GUIContent("QTE Meta ID", "Unique ID voor animation events (bijv. 'Fireball_QTE1')"));
                            
                            if (string.IsNullOrEmpty(qteMetaIdProp.stringValue))
                            {
                                EditorGUILayout.HelpBox("⚠️ Meta ID is vereist voor Animation Event systeem. Gebruik formaat: <SkillName>_QTE", MessageType.Warning);
                            }
                            
                            EditorGUILayout.Space(5);
                            EditorGUILayout.HelpBox(GetQTEDescription(selectedQTEType), MessageType.Info);
                            
                            string recommendedSettings = GetRecommendedSettings(currentSkillType);
                            if (!string.IsNullOrEmpty(recommendedSettings))
                            {
                                EditorGUILayout.HelpBox(recommendedSettings, MessageType.None);
                            }
                        }
                        else
                        {
                            EditorGUILayout.HelpBox("Select a QTE Type to enable QTE for this skill.", MessageType.Warning);
                        }
                        
                        EditorGUILayout.EndVertical();
                    }
                    else
                    {
                        EditorGUILayout.HelpBox("This skill will execute without a QTE challenge.", MessageType.Info);
                    }
                    
                    EditorGUI.indentLevel--;
                }
                
                EditorGUILayout.EndFoldoutHeaderGroup();
            }

            if (!isPassive && requiresQTEProp.boolValue)
            {
                EditorGUILayout.Space(10);
                showCinematicSettings = EditorGUILayout.BeginFoldoutHeaderGroup(showCinematicSettings, "Cinematic Configuration");
                
                if (showCinematicSettings)
                {
                    EditorGUI.indentLevel++;
                    
                    EditorGUILayout.PropertyField(useCinematicProp, new GUIContent("Use Cinematic"));

                    if (useCinematicProp.boolValue)
                    {
                        EditorGUILayout.Space(5);
                        
                        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                        
                        EditorGUILayout.PropertyField(cinematicIdProp, new GUIContent("Cinematic Id"));
                        
                        if (string.IsNullOrEmpty(cinematicIdProp.stringValue))
                        {
                            EditorGUILayout.HelpBox("Specify a Cinematic ID configured in CinematicConfiguration asset.", MessageType.Warning);
                        }
                        
                        EditorGUILayout.Space(3);
                        EditorGUILayout.PropertyField(targetBoneNameProp, new GUIContent("Target Bone Name"));
                        EditorGUILayout.LabelField("   Leave empty for root targeting (recommended)", EditorStyles.miniLabel);
                        
                        EditorGUILayout.Space(3);
                        EditorGUILayout.PropertyField(useCustomBlendDurationProp, new GUIContent("Use Custom Blend Duration"));
                        
                        if (useCustomBlendDurationProp.boolValue)
                        {
                            EditorGUILayout.PropertyField(customBlendDurationProp, new GUIContent("Custom Blend Duration"));
                        }
                        
                        EditorGUILayout.Space(3);
                        EditorGUILayout.PropertyField(useCameraShakeProp, new GUIContent("Use Camera Shake"));
                        
                        if (useCameraShakeProp.boolValue)
                        {
                            EditorGUILayout.PropertyField(shakeAmplitudeProp, new GUIContent("Shake Amplitude"));
                        }
                        
                        EditorGUILayout.Space(5);
                        EditorGUILayout.HelpBox("Cinematic camera will activate during QTE execution. Configure camera settings in CinematicConfiguration asset.", MessageType.Info);
                        
                        EditorGUILayout.EndVertical();
                    }
                    else
                    {
                        EditorGUILayout.HelpBox("This skill will use the standard camera during QTE.", MessageType.Info);
                    }
                    
                    EditorGUI.indentLevel--;
                }
                
                EditorGUILayout.EndFoldoutHeaderGroup();
            }

            EditorGUILayout.Space(10);
            showVisualsAudio = EditorGUILayout.BeginFoldoutHeaderGroup(showVisualsAudio, "Visuals & Audio");
            
            if (showVisualsAudio)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.LabelField("Icon", EditorStyles.boldLabel);
                
                if (elementalVariantsProp.objectReferenceValue != null)
                {
                    EditorGUILayout.HelpBox(
                        "ℹ️ Met Elemental Variants actief:\n" +
                        "• Dit is de FALLBACK icon\n" +
                        "• Element-specifieke icons in Variants hebben prioriteit",
                        MessageType.Info);
                }
                
                EditorGUILayout.PropertyField(iconProp, GUIContent.none);
                
                EditorGUILayout.Space(5);
                EditorGUILayout.LabelField("VFX Configuration", EditorStyles.boldLabel);
                
                if (elementalVariantsProp.objectReferenceValue != null)
                {
                    EditorGUILayout.HelpBox(
                        "ℹ️ Met Elemental Variants actief:\n" +
                        "• Dit is de FALLBACK VFX\n" +
                        "• Element-specifieke VFX in Variants hebben prioriteit\n" +
                        "• Laat leeg als alle elementen eigen VFX hebben",
                        MessageType.Info);
                }
                else
                {
                    EditorGUILayout.HelpBox(
                        "VFX Configuration Data bevat alle visual effects én audio (spawn/impact sounds) voor deze skill. " +
                        "Sleep één VFX Configuration Data asset hieronder om complete visuals en audio in te stellen.",
                        MessageType.Info);
                }
                
                EditorGUILayout.PropertyField(vfxConfigurationProp, new GUIContent("VFX Config", "Complete VFX configuratie met prefab, sounds en settings"));
                
                if (vfxConfigurationProp.objectReferenceValue != null)
                {
                    EditorGUILayout.Space(3);
                    EditorGUILayout.HelpBox(
                        "✓ VFX systeem actief - Alle visual effects en audio worden via deze VFX Configuration afgehandeld.",
                        MessageType.None);
                }
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndFoldoutHeaderGroup();

            EditorGUILayout.Space(10);
            showSkillLeveling = EditorGUILayout.BeginFoldoutHeaderGroup(showSkillLeveling, "🔼 Skill Leveling Systeem");
            
            if (showSkillLeveling)
            {
                EditorGUI.indentLevel++;
                
                EditorGUILayout.HelpBox(
                    "⭐ SKILL UPGRADE SYSTEEM\n\n" +
                    "Skills kunnen geüpgraded worden met soul fragments van het owner monster.\n" +
                    "Monster Owner ID wordt AUTOMATISCH ingesteld door MonsterData!\n\n" +
                    "Configureer hier:\n" +
                    "• Upgrade kosten (soul fragments)\n" +
                    "• Maximum level\n" +
                    "• Level bonussen (damage, energy, duur, chance)",
                    MessageType.Info);
                
                EditorGUILayout.Space(5);
                
                GUI.enabled = false;
                EditorGUILayout.PropertyField(ownerMonsterIdProp, new GUIContent("Owner Monster ID", "Wordt automatisch ingesteld door MonsterData"));
                GUI.enabled = true;
                
                if (string.IsNullOrEmpty(ownerMonsterIdProp.stringValue))
                {
                    EditorGUILayout.HelpBox(
                        "⚠️ Geen owner monster ingesteld!\n\n" +
                        "Voeg deze skill toe aan een MonsterData asset (Passive/Basic/Normal/Special slot).\n" +
                        "Unity zal de owner automatisch instellen.",
                        MessageType.Warning);
                }
                else
                {
                    EditorGUILayout.HelpBox(
                        "✓ Owner monster is ingesteld - Skill kan worden geüpgraded met soul fragments!",
                        MessageType.None);
                }
                
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField("Upgrade Requirement", EditorStyles.boldLabel);
                
                SerializedProperty baseCostProp = upgradeRequirementProp.FindPropertyRelative("baseSoulFragmentCost");
                SerializedProperty baseCoinCostProp = upgradeRequirementProp.FindPropertyRelative("baseSoulCoinCost");
                SerializedProperty costScalingProp = upgradeRequirementProp.FindPropertyRelative("costScaling");
                SerializedProperty maxLevelProp = upgradeRequirementProp.FindPropertyRelative("maxLevel");
                
                EditorGUILayout.PropertyField(baseCostProp, new GUIContent("Base Fragment Cost", "Aantal soul fragments voor level 1 → 2"));
                EditorGUILayout.PropertyField(baseCoinCostProp, new GUIContent("Base Coin Cost", "Aantal soul coins voor level 1 → 2"));
                EditorGUILayout.PropertyField(costScalingProp, new GUIContent("Cost Scaling", "Multiplier per level (bijv. 1.5 = +50% per level)"));
                EditorGUILayout.PropertyField(maxLevelProp, new GUIContent("Max Level", "Maximum skill level"));
                
                EditorGUILayout.Space(5);
                if (baseCostProp.intValue > 0 && maxLevelProp.intValue > 1)
                {
                    EditorGUILayout.LabelField("Upgrade Cost Preview:", EditorStyles.miniBoldLabel);
                    int totalFragmentCost = 0;
                    int totalCoinCost = 0;
                    
                    for (int level = 1; level < maxLevelProp.intValue; level++)
                    {
                        int fragmentCost = Mathf.RoundToInt(baseCostProp.intValue * Mathf.Pow(costScalingProp.floatValue, level - 1));
                        int coinCost = Mathf.RoundToInt(baseCoinCostProp.intValue * Mathf.Pow(costScalingProp.floatValue, level - 1));
                        totalFragmentCost += fragmentCost;
                        totalCoinCost += coinCost;
                        EditorGUILayout.LabelField($"  Level {level} → {level + 1}: {fragmentCost} fragments + {coinCost:N0} coins", EditorStyles.miniLabel);
                    }
                    
                    EditorGUILayout.Space(3);
                    EditorGUILayout.LabelField($"Total voor max level: {totalFragmentCost} fragments + {totalCoinCost:N0} coins", EditorStyles.boldLabel);
                }
                
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField("Level Bonussen", EditorStyles.boldLabel);
                
                SerializedProperty scalingIncreaseProp = levelBonusProp.FindPropertyRelative("scalingMultiplierIncrease");
                SerializedProperty cooldownReductionProp = levelBonusProp.FindPropertyRelative("cooldownReduction");
                SerializedProperty durationIncreaseProp = levelBonusProp.FindPropertyRelative("turnDurationIncrease");
                SerializedProperty chanceIncreaseProp = levelBonusProp.FindPropertyRelative("effectChanceIncrease");
                
                EditorGUILayout.PropertyField(scalingIncreaseProp, new GUIContent("Scaling Multiplier Increase", "Per level damage/healing boost (0.15 = +15% per level)"));
                
                if (scalingIncreaseProp.floatValue > 0 && maxLevelProp.intValue > 1)
                {
                    float maxBonus = scalingIncreaseProp.floatValue * (maxLevelProp.intValue - 1) * 100f;
                    EditorGUILayout.LabelField($"  → Max bonus op level {maxLevelProp.intValue}: +{maxBonus:F0}%", EditorStyles.miniLabel);
                }
                
                EditorGUILayout.PropertyField(cooldownReductionProp, new GUIContent("Cooldown Reduction", "Per level reductie in cooldown turns"));
                
                if (cooldownReductionProp.intValue > 0 && maxLevelProp.intValue > 1)
                {
                    int maxReduction = cooldownReductionProp.intValue * (maxLevelProp.intValue - 1);
                    int finalCooldown = Mathf.Max(0, cooldownTurnsProp.intValue - maxReduction);
                    EditorGUILayout.LabelField($"  → Cooldown op level {maxLevelProp.intValue}: {finalCooldown} turn(s) (van {cooldownTurnsProp.intValue})", EditorStyles.miniLabel);
                }
                
                EditorGUILayout.PropertyField(durationIncreaseProp, new GUIContent("Turn Duration Increase", "Per level extra turns voor effects"));
                
                if (durationIncreaseProp.intValue > 0 && maxLevelProp.intValue > 1)
                {
                    int maxBonus = durationIncreaseProp.intValue * (maxLevelProp.intValue - 1);
                    EditorGUILayout.LabelField($"  → Max bonus op level {maxLevelProp.intValue}: +{maxBonus} turn(s)", EditorStyles.miniLabel);
                }
                
                EditorGUILayout.PropertyField(chanceIncreaseProp, new GUIContent("Effect Chance Increase", "Per level extra application chance (%)"));
                
                if (chanceIncreaseProp.intValue > 0 && maxLevelProp.intValue > 1)
                {
                    int maxBonus = chanceIncreaseProp.intValue * (maxLevelProp.intValue - 1);
                    EditorGUILayout.LabelField($"  → Max bonus op level {maxLevelProp.intValue}: +{maxBonus}%", EditorStyles.miniLabel);
                }
                
                EditorGUILayout.Space(5);
                bool hasAnyBonus = scalingIncreaseProp.floatValue > 0 || 
                                   cooldownReductionProp.intValue > 0 || 
                                   durationIncreaseProp.intValue > 0 || 
                                   chanceIncreaseProp.intValue > 0;
                                   
                if (!hasAnyBonus)
                {
                    EditorGUILayout.HelpBox(
                        "⚠️ Geen level bonussen geconfigureerd!\n\n" +
                        "Stel ten minste één bonus in om skills upgradeable te maken.",
                        MessageType.Warning);
                }
                
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndFoldoutHeaderGroup();

            if (isPassive)
            {
                EditorGUILayout.Space(10);
                showPassiveSettings = EditorGUILayout.BeginFoldoutHeaderGroup(showPassiveSettings, "Passive Settings");
                
                if (showPassiveSettings)
                {
                    EditorGUI.indentLevel++;
                    EditorGUILayout.PropertyField(passiveTriggerProp);
                    
                    PassiveTriggerType triggerType = (PassiveTriggerType)passiveTriggerProp.enumValueIndex;
                    if (triggerType == PassiveTriggerType.WhenHPHigh || 
                        triggerType == PassiveTriggerType.WhenHPLow)
                    {
                        EditorGUILayout.PropertyField(hpThresholdPercentProp);
                    }

                    if (triggerType == PassiveTriggerType.WhenHPHigherThanEnemy)
                    {
                        EditorGUILayout.HelpBox(
                            "Passive is actief wanneer de HP% van dit monster HOGER is dan de HP% van het target.\n\n" +
                            "Voeg een Damage effect toe in de Effects lijst — de bonus schade schaalt op basis van de gekozen Scaling Stat × Scaling Multiplier.",
                            MessageType.Info);
                    }
                    else if (triggerType == PassiveTriggerType.WhenHPLowerThanEnemy)
                    {
                        EditorGUILayout.HelpBox(
                            "Passive is actief wanneer de HP% van dit monster LAGER is dan de HP% van het target.\n\n" +
                            "Voeg een Damage effect toe in de Effects lijst — de bonus schade schaalt op basis van de gekozen Scaling Stat × Scaling Multiplier.",
                            MessageType.Info);
                    }
                    
                    EditorGUI.indentLevel--;
                }
                
                EditorGUILayout.EndFoldoutHeaderGroup();
            }

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Tekent de effects lijst met contextgevoelige veldweergave per EffectType.
        /// Verbergt irrelevante velden voor types als Lifesteal en Cleanse.
        /// </summary>
        private void DrawEffectsSection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Effects ({effectsProp.arraySize})", EditorStyles.boldLabel);

            if (GUILayout.Button("+", GUILayout.Width(24)))
            {
                effectsProp.arraySize++;
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(3);

            for (int i = 0; i < effectsProp.arraySize; i++)
            {
                SerializedProperty effectProp = effectsProp.GetArrayElementAtIndex(i);
                SerializedProperty effectTypeProp = effectProp.FindPropertyRelative("effectType");
                EffectType effectType = (EffectType)effectTypeProp.enumValueIndex;

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Effect {i + 1} — {effectType}", EditorStyles.miniBoldLabel);
                if (GUILayout.Button("✕", GUILayout.Width(22)))
                {
                    effectsProp.DeleteArrayElementAtIndex(i);
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.EndVertical();
                    return;
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.PropertyField(effectTypeProp, new GUIContent("Effect Type"));

                bool isLifesteal = effectType == EffectType.Lifesteal;
                bool isCleanse = effectType == EffectType.Cleanse;
                bool needsStatusEffect = effectType == EffectType.Buff
                    || effectType == EffectType.Debuff
                    || effectType == EffectType.StatusEffect;

                if (needsStatusEffect)
                {
                    EditorGUILayout.PropertyField(effectProp.FindPropertyRelative("statusEffect"), new GUIContent("Status Effect"));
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
                    EditorGUILayout.PropertyField(effectProp.FindPropertyRelative("scalingStat"), new GUIContent("Scaling Stat"));
                }

                EditorGUILayout.PropertyField(effectProp.FindPropertyRelative("baseChance"), new GUIContent("Base Chance (%)"));

                if (!isLifesteal && !isCleanse)
                {
                    EditorGUILayout.PropertyField(effectProp.FindPropertyRelative("turnDuration"), new GUIContent("Turn Duration"));
                    EditorGUILayout.PropertyField(effectProp.FindPropertyRelative("canStack"), new GUIContent("Can Stack"));

                    SerializedProperty canStackProp = effectProp.FindPropertyRelative("canStack");
                    if (canStackProp.boolValue)
                    {
                        EditorGUILayout.PropertyField(effectProp.FindPropertyRelative("maxStacks"), new GUIContent("Max Stacks"));
                    }
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(3);
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// Draws an editable Skill ID field with a generate button.
        /// Auto-generates a new ID when the field is cleared.
        /// </summary>
        private void DrawEditableSkillId()
        {
            EditorGUILayout.BeginHorizontal();

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(skillIdProp, new GUIContent("Skill Id"));
            bool idChanged = EditorGUI.EndChangeCheck();

            if (idChanged)
            {
                serializedObject.ApplyModifiedProperties();

                if (string.IsNullOrWhiteSpace(skillIdProp.stringValue))
                {
                    skillIdProp.stringValue = $"SKILL_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(target);
                }
            }

            bool generateClicked = GUILayout.Button(
                new GUIContent("↺", "Genereer een nieuw Skill ID"),
                GUILayout.Width(24),
                GUILayout.Height(EditorGUIUtility.singleLineHeight));

            if (generateClicked)
            {
                skillIdProp.stringValue = $"SKILL_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
                serializedObject.ApplyModifiedProperties();
                EditorUtility.SetDirty(target);
            }

            EditorGUILayout.EndHorizontal();
        }

        private string GetQTEDescription(QTEType qteType)
        {
            return qteType switch
            {
                QTEType.Tapping => "Player must rapidly tap SPACE or click to fill the bar before time runs out. Fast-paced and simple.",
                QTEType.Swiping => "Player must perform directional swipes in the correct sequence. Tests accuracy and timing.",
                QTEType.Drawing => "Player must draw a specific shape (circle, triangle, square, star). Tests precision.",
                QTEType.Shouting => "Player must hold SPACE or use microphone to 'shout'. Tests sustained input.",
                QTEType.None => "No QTE selected.",
                _ => "Unknown QTE type."
            };
        }

        private string GetRecommendedSettings(SkillType skillType)
        {
            return skillType switch
            {
                SkillType.Basic => "Recommended: Difficulty 1-2, Time 2-3s\nBasic skills should have easy QTEs.",
                SkillType.Normal => "Recommended: Difficulty 2-3, Time 2.5-3.5s\nNormal skills balance challenge and accessibility.",
                SkillType.Special => "Recommended: Difficulty 3-5, Time 3-5s\nSpecial skills should have challenging QTEs with greater rewards.",
                _ => ""
            };
        }
    }
}
