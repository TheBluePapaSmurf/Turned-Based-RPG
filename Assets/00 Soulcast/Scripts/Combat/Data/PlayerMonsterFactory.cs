using UnityEngine;
using Soulcast.CharacterCustomization;
using Soulcast.SaveSystem;

namespace Soulcast.Combat.Data
{
    public static class PlayerMonsterFactory
    {
        public static MonsterData CreatePlayerMonsterData(
            string playerName,
            CharacterAppearanceData appearance,
            ElementData element,
            MonsterRole role,
            int baseStars = 2)
        {
            MonsterData playerMonster = ScriptableObject.CreateInstance<MonsterData>();

            SetPrivateField(playerMonster, "monsterId", $"PLAYER_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}");
            SetPrivateField(playerMonster, "monsterName", playerName);
            SetPrivateField(playerMonster, "element", element);
            SetPrivateField(playerMonster, "role", role);
            SetPrivateField(playerMonster, "description", $"{playerName}, Soul Caster van {element.ElementName}");
            SetPrivateField(playerMonster, "baseStars", Mathf.Clamp(baseStars, MonsterEvolutionConfig.MinDefaultRarity, MonsterEvolutionConfig.MaxDefaultRarity));

            BaseStats generatedStats = MonsterStatGenerator.GenerateBaseStatsForRole(role);
            SetPrivateField(playerMonster, "baseStats", generatedStats);

            SetPrivateField(playerMonster, "levelScalingFactor", GameConstants.Scaling.DefaultLevelScalingFactor);
            SetPrivateField(playerMonster, "starScalingFactor", GameConstants.Scaling.DefaultStarScalingFactor);
            SetPrivateField(playerMonster, "maxEnergy", GameConstants.Energy.DefaultMaxEnergy);
            SetPrivateField(playerMonster, "energyRegenPerTurn", GameConstants.Energy.DefaultRegenPerTurn);

            Debug.Log($"[PlayerMonsterFactory] Created player monster: {playerName} ({role}, {element.ElementName}, {baseStars}★)");
            return playerMonster;
        }

        public static SerializablePlayerMonsterData SerializePlayerMonster(MonsterData playerMonster)
        {
            if (playerMonster == null)
            {
                Debug.LogError("[PlayerMonsterFactory] Cannot serialize null MonsterData");
                return null;
            }

            var serialized = new SerializablePlayerMonsterData
            {
                monsterId = playerMonster.MonsterId,
                monsterName = playerMonster.MonsterName,
                description = playerMonster.Description,
                baseStars = playerMonster.BaseStars,
                elementId = playerMonster.Element?.ElementId ?? string.Empty,
                role = playerMonster.Role.ToString(),
                baseStats = new BaseStatsData(playerMonster.BaseStats),
                levelScalingFactor = playerMonster.LevelScalingFactor,
                starScalingFactor = playerMonster.StarScalingFactor,
                maxEnergy = playerMonster.MaxEnergy,
                energyRegenPerTurn = playerMonster.EnergyRegenPerTurn,
                passiveSkillId = playerMonster.PassiveSkill?.SkillId ?? string.Empty,
                basicSkillId = playerMonster.BasicSkill?.SkillId ?? string.Empty,
                normalSkillId = playerMonster.NormalSkill?.SkillId ?? string.Empty,
                specialSkillId = playerMonster.SpecialSkill?.SkillId ?? string.Empty,
                modelPrefabPath = GetAssetPath(playerMonster.ModelPrefab),
                animatorControllerPath = GetAssetPath(playerMonster.AnimatorController)
            };

            Debug.Log($"[PlayerMonsterFactory] Serialized player monster: {serialized.monsterName} (ID: {serialized.monsterId})");
            return serialized;
        }

        public static MonsterData DeserializePlayerMonster(
            SerializablePlayerMonsterData data,
            ElementDatabase elementDatabase,
            SkillDatabase skillDatabase)
        {
            if (data == null)
            {
                Debug.LogError("[PlayerMonsterFactory] Cannot deserialize null data");
                return null;
            }

            MonsterData playerMonster = ScriptableObject.CreateInstance<MonsterData>();

            SetPrivateField(playerMonster, "monsterId", data.monsterId);
            SetPrivateField(playerMonster, "monsterName", data.monsterName);
            SetPrivateField(playerMonster, "description", data.description);
            SetPrivateField(playerMonster, "baseStars", Mathf.Clamp(data.baseStars, MonsterEvolutionConfig.MinDefaultRarity, MonsterEvolutionConfig.MaxDefaultRarity));

            ElementData element = null;
            if (!string.IsNullOrEmpty(data.elementId) && elementDatabase != null)
            {
                element = elementDatabase.GetElementById(data.elementId);
            }
            SetPrivateField(playerMonster, "element", element);

            MonsterRole role = MonsterRole.Hybrid;
            if (System.Enum.TryParse(data.role, out MonsterRole parsedRole))
            {
                role = parsedRole;
            }
            SetPrivateField(playerMonster, "role", role);

            SetPrivateField(playerMonster, "baseStats", data.baseStats.ToBaseStats());
            SetPrivateField(playerMonster, "levelScalingFactor", data.levelScalingFactor);
            SetPrivateField(playerMonster, "starScalingFactor", data.starScalingFactor);
            SetPrivateField(playerMonster, "maxEnergy", data.maxEnergy);
            SetPrivateField(playerMonster, "energyRegenPerTurn", data.energyRegenPerTurn);

            if (skillDatabase != null)
            {
                Debug.Log($"[PlayerMonsterFactory] Loading skills from database...");

                if (!string.IsNullOrEmpty(data.passiveSkillId))
                {
                    var skill = skillDatabase.GetSkillById(data.passiveSkillId);
                    if (skill != null)
                    {
                        Debug.Log($"[PlayerMonsterFactory] Loaded PassiveSkill: {skill.SkillName} (ID: {data.passiveSkillId})");
                    }
                    else
                    {
                        Debug.LogWarning($"[PlayerMonsterFactory] PassiveSkill not found in database! ID: {data.passiveSkillId}");
                    }
                    SetPrivateField(playerMonster, "passiveSkill", skill);
                }

                if (!string.IsNullOrEmpty(data.basicSkillId))
                {
                    var skill = skillDatabase.GetSkillById(data.basicSkillId);
                    if (skill != null)
                    {
                        Debug.Log($"[PlayerMonsterFactory] Loaded BasicSkill: {skill.SkillName} (ID: {data.basicSkillId})");
                    }
                    else
                    {
                        Debug.LogWarning($"[PlayerMonsterFactory] BasicSkill not found in database! ID: {data.basicSkillId}");
                    }
                    SetPrivateField(playerMonster, "basicSkill", skill);
                }

                if (!string.IsNullOrEmpty(data.normalSkillId))
                {
                    var skill = skillDatabase.GetSkillById(data.normalSkillId);
                    if (skill != null)
                    {
                        Debug.Log($"[PlayerMonsterFactory] Loaded NormalSkill: {skill.SkillName} (ID: {data.normalSkillId})");
                    }
                    else
                    {
                        Debug.LogWarning($"[PlayerMonsterFactory] NormalSkill not found in database! ID: {data.normalSkillId}");
                    }
                    SetPrivateField(playerMonster, "normalSkill", skill);
                }

                if (!string.IsNullOrEmpty(data.specialSkillId))
                {
                    var skill = skillDatabase.GetSkillById(data.specialSkillId);
                    if (skill != null)
                    {
                        Debug.Log($"[PlayerMonsterFactory] Loaded SpecialSkill: {skill.SkillName} (ID: {data.specialSkillId})");
                    }
                    else
                    {
                        Debug.LogWarning($"[PlayerMonsterFactory] SpecialSkill not found in database! ID: {data.specialSkillId}");
                    }
                    SetPrivateField(playerMonster, "specialSkill", skill);
                }
            }
            else
            {
                Debug.LogError("[PlayerMonsterFactory] SkillDatabase is NULL! Cannot load skills!");
            }

            if (!string.IsNullOrEmpty(data.modelPrefabPath))
            {
                GameObject prefab = LoadAsset<GameObject>(data.modelPrefabPath);
                if (prefab == null)
                {
                    Debug.LogWarning($"[PlayerMonsterFactory] Could not load model prefab at path: {data.modelPrefabPath}");
                }
                else
                {
                    Debug.Log($"[PlayerMonsterFactory] Loaded model prefab: {data.modelPrefabPath}");
                }
                SetPrivateField(playerMonster, "modelPrefab", prefab);
            }

            if (!string.IsNullOrEmpty(data.animatorControllerPath))
            {
                RuntimeAnimatorController animator = LoadAsset<RuntimeAnimatorController>(data.animatorControllerPath);
                if (animator == null)
                {
                    Debug.LogWarning($"[PlayerMonsterFactory] Could not load animator controller at path: {data.animatorControllerPath}");
                }
                else
                {
                    Debug.Log($"[PlayerMonsterFactory] Loaded animator controller: {data.animatorControllerPath}");
                }
                SetPrivateField(playerMonster, "animatorController", animator);
            }

            Debug.Log($"[PlayerMonsterFactory] Deserialized player monster: {data.monsterName} ({role}, {element?.ElementName ?? "No Element"})");
            return playerMonster;
        }

        private static string GetAssetPath(Object asset)
        {
            if (asset == null) return string.Empty;

#if UNITY_EDITOR
            string path = UnityEditor.AssetDatabase.GetAssetPath(asset);

            // For Resources folder assets, return path relative to Resources
            if (path.StartsWith("Assets/Resources/"))
            {
                path = path.Substring("Assets/Resources/".Length);

                int extensionIndex = path.LastIndexOf('.');
                if (extensionIndex > 0)
                {
                    path = path.Substring(0, extensionIndex);
                }

                Debug.Log($"[PlayerMonsterFactory] GetAssetPath (Resources): {UnityEditor.AssetDatabase.GetAssetPath(asset)} -> {path}");
                return path;
            }
            // For 00 Soulcast folder assets (legacy)
            else if (path.StartsWith("Assets/00 Soulcast/"))
            {
                path = path.Substring("Assets/00 Soulcast/".Length);

                int extensionIndex = path.LastIndexOf('.');
                if (extensionIndex > 0)
                {
                    path = path.Substring(0, extensionIndex);
                }

                Debug.Log($"[PlayerMonsterFactory] GetAssetPath (Soulcast): {UnityEditor.AssetDatabase.GetAssetPath(asset)} -> {path}");
                return path;
            }
#endif

            return asset.name;
        }

        public static void AssignPlayerSkills(MonsterData playerMonster, SkillData passive, SkillData basic, SkillData normal, SkillData special, CombatStyle combatStyle)
        {
            if (passive != null)
            {
                if (passive.IsCompatibleWithCombatStyle(combatStyle))
                    SetPrivateField(playerMonster, "passiveSkill", passive);
                else
                    Debug.LogWarning($"[PlayerMonsterFactory] Passive skill '{passive.SkillName}' is not compatible with {combatStyle}");
            }

            if (basic != null)
            {
                if (basic.IsCompatibleWithCombatStyle(combatStyle))
                    SetPrivateField(playerMonster, "basicSkill", basic);
                else
                    Debug.LogWarning($"[PlayerMonsterFactory] Basic skill '{basic.SkillName}' is not compatible with {combatStyle}");
            }

            if (normal != null)
            {
                if (normal.IsCompatibleWithCombatStyle(combatStyle))
                    SetPrivateField(playerMonster, "normalSkill", normal);
                else
                    Debug.LogWarning($"[PlayerMonsterFactory] Normal skill '{normal.SkillName}' is not compatible with {combatStyle}");
            }

            if (special != null)
            {
                if (special.IsCompatibleWithCombatStyle(combatStyle))
                    SetPrivateField(playerMonster, "specialSkill", special);
                else
                    Debug.LogWarning($"[PlayerMonsterFactory] Special skill '{special.SkillName}' is not compatible with {combatStyle}");
            }

            Debug.Log($"[PlayerMonsterFactory] Assigned validated skills to {playerMonster.MonsterName}");
        }

        public static void AssignSkillsByCombatStyle(MonsterData playerMonster, CombatStyle combatStyle, CombatStyleSkillSet skillSet)
        {
            if (skillSet == null)
            {
                Debug.LogWarning("[PlayerMonsterFactory] CombatStyleSkillSet is null, cannot assign skills");
                return;
            }

            SkillSet skills = skillSet.GetSkillSetForCombatStyle(combatStyle);
            if (skills != null)
            {
                AssignPlayerSkills(playerMonster, skills.passiveSkill, skills.basicSkill, skills.normalSkill, skills.specialSkill, combatStyle);
                Debug.Log($"[PlayerMonsterFactory] Assigned {combatStyle} skill set to {playerMonster.MonsterName}");
            }
            else
            {
                Debug.LogWarning($"[PlayerMonsterFactory] No skill set found for combat style: {combatStyle}");
            }
        }

        public static GameObject LoadPlayerCombatPrefab()
        {
            const string prefabPath = "Prefabs/Combat/PlayerCombat";
            
            GameObject prefab = Resources.Load<GameObject>(prefabPath);
            
            if (prefab == null)
            {
                Debug.LogError($"[PlayerMonsterFactory] Failed to load PlayerCombat prefab from Resources: {prefabPath}");
                Debug.LogError("[PlayerMonsterFactory] Make sure PlayerCombat.prefab is in Assets/Resources/Prefabs/Combat/");
            }
            else
            {
                Debug.Log($"[PlayerMonsterFactory] Loaded PlayerCombat prefab from Resources: {prefabPath}");
            }
            
            return prefab;
        }

        public static void AssignPlayerVisuals(MonsterData playerMonster, Sprite portrait, GameObject modelPrefab, RuntimeAnimatorController animator)
        {
            if (portrait != null) SetPrivateField(playerMonster, "portrait", portrait);
            if (modelPrefab != null) SetPrivateField(playerMonster, "modelPrefab", modelPrefab);
            if (animator != null) SetPrivateField(playerMonster, "animatorController", animator);
        }

        public static RuntimeAnimatorController GetAnimatorForCombatStyle(CombatStyle combatStyle)
        {
            // Try to load from CombatStyleDatabase first
#if UNITY_EDITOR
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:CombatStyleDatabase");
            if (guids.Length > 0)
            {
                string dbPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
                CombatStyleDatabase database = UnityEditor.AssetDatabase.LoadAssetAtPath<CombatStyleDatabase>(dbPath);
                
                if (database != null)
                {
                    var styleEntry = database.GetStyleEntry(combatStyle);
                    if (styleEntry != null && styleEntry.animatorController != null)
                    {
                        Debug.Log($"[PlayerMonsterFactory] Loaded animator for {combatStyle} from CombatStyleDatabase: {styleEntry.animatorController.name}");
                        return styleEntry.animatorController;
                    }
                }
            }
#endif
            
            // Fallback to hardcoded paths for Resources loading (runtime)
            string animatorPath = combatStyle switch
            {
                CombatStyle.Knight => "Animator/Player/CombatStyles/SwordAndShieldStance",
                CombatStyle.Berserker => "Animator/Player/CombatStyles/THS_Stance",
                CombatStyle.Assassin => "Animator/Player/CombatStyles/DoubleSwordStance",
                CombatStyle.Ranger => "Animator/Player/CombatStyles/BowAndArrowStance",
                CombatStyle.Wizard => "Animator/Player/CombatStyles/MagicWandStance",
                CombatStyle.Lancer => "Animator/Player/CombatStyles/SpearStance",
                _ => null
            };

            if (string.IsNullOrEmpty(animatorPath))
            {
                Debug.LogWarning($"[PlayerMonsterFactory] No animator mapping found for combat style: {combatStyle}");
                return null;
            }

            RuntimeAnimatorController animator = Resources.Load<RuntimeAnimatorController>(animatorPath);
            if (animator == null)
            {
                Debug.LogError($"[PlayerMonsterFactory] Failed to load animator at path: {animatorPath}");
            }
            else
            {
                Debug.Log($"[PlayerMonsterFactory] Loaded animator for {combatStyle}: {animatorPath}");
            }

            return animator;
        }

        private static T LoadAsset<T>(string path) where T : Object
        {
            if (string.IsNullOrEmpty(path))
                return null;

            T asset = Resources.Load<T>(path);
            if (asset != null)
            {
                Debug.Log($"[PlayerMonsterFactory] Loaded {typeof(T).Name} from Resources: {path}");
                return asset;
            }

#if UNITY_EDITOR
            string fullPath = $"Assets/00 Soulcast/{path}";
            if (!fullPath.Contains("."))
            {
                fullPath += ".prefab";
            }

            asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(fullPath);
            if (asset != null)
            {
                Debug.Log($"[PlayerMonsterFactory] Loaded {typeof(T).Name} from AssetDatabase: {fullPath}");
                return asset;
            }

            fullPath = $"Assets/{path}";
            if (!fullPath.Contains("."))
            {
                if (typeof(T) == typeof(GameObject))
                    fullPath += ".prefab";
                else if (typeof(T) == typeof(RuntimeAnimatorController))
                    fullPath += ".controller";
            }

            asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(fullPath);
            if (asset != null)
            {
                Debug.Log($"[PlayerMonsterFactory] Loaded {typeof(T).Name} from AssetDatabase: {fullPath}");
                return asset;
            }
#endif

            Debug.LogWarning($"[PlayerMonsterFactory] Failed to load {typeof(T).Name} at path: {path}");
            return null;
        }

        private static void SetPrivateField<T>(object obj, string fieldName, T value)
        {
            var field = obj.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(obj, value);
            }
            else
            {
                Debug.LogWarning($"[PlayerMonsterFactory] Could not find field: {fieldName}");
            }
        }
    }
}
