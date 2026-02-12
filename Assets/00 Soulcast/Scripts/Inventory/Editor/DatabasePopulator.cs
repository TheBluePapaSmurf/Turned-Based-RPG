using UnityEngine;
using UnityEditor;
using System.Linq;
using Soulcast.Combat.Data;
using Soulcast.Combat.VFX;

namespace Soulcast.Inventory.Editor
{
    public class DatabasePopulator : EditorWindow
    {
        private MonsterDatabase monsterDatabase;
        private RuneDatabase runeDatabase;
        private MaterialDatabase materialDatabase;
        private SkillDatabase skillDatabase;
        private VFXConfigurationLibrary vfxLibrary;

        private string monsterFolderPath = "Assets/00 Soulcast/Data/Monsters";
        private string runeFolderPath = "Assets/00 Soulcast/Data/Runes";
        private string materialFolderPath = "Assets/00 Soulcast/Data/Materials";
        private string skillFolderPath = "Assets/00 Soulcast/Data/Skills";
        private string vfxFolderPath = "Assets/00 Soulcast/Data/VFX";

        private Vector2 scrollPosition;

        [MenuItem("Soul Casters/Database/Auto-Populate Databases")]
        public static void ShowWindow()
        {
            var window = GetWindow<DatabasePopulator>("Database Populator");
            window.minSize = new Vector2(500, 600);
            window.Show();
        }

        private void OnEnable()
        {
            LoadDatabases();
        }

        private void LoadDatabases()
        {
            string[] guids = AssetDatabase.FindAssets("t:MonsterDatabase");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                monsterDatabase = AssetDatabase.LoadAssetAtPath<MonsterDatabase>(path);
            }

            guids = AssetDatabase.FindAssets("t:RuneDatabase");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                runeDatabase = AssetDatabase.LoadAssetAtPath<RuneDatabase>(path);
            }

            guids = AssetDatabase.FindAssets("t:MaterialDatabase");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                materialDatabase = AssetDatabase.LoadAssetAtPath<MaterialDatabase>(path);
            }

            guids = AssetDatabase.FindAssets("t:SkillDatabase");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                skillDatabase = AssetDatabase.LoadAssetAtPath<SkillDatabase>(path);
            }

            guids = AssetDatabase.FindAssets("t:VFXConfigurationLibrary");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                vfxLibrary = AssetDatabase.LoadAssetAtPath<VFXConfigurationLibrary>(path);
            }
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Database Auto-Populator", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Dit tool vult automatisch de databases met alle assets uit de opgegeven folders.\n\n" +
                "BELANGRIJK: Databases zijn NIET de inventory van de speler!\n" +
                "- Databases = Alle content die in de game bestaat (referentie)\n" +
                "- Player Inventory = Wat de speler daadwerkelijk bezit (save data)",
                MessageType.Info
            );

            EditorGUILayout.Space(10);

            DrawMonsterSection();
            EditorGUILayout.Space(5);
            DrawRuneSection();
            EditorGUILayout.Space(5);
            DrawMaterialSection();
            EditorGUILayout.Space(5);
            DrawSkillSection();

            EditorGUILayout.Space(20);

            if (GUILayout.Button("Populate All Databases", GUILayout.Height(40)))
            {
                PopulateAllDatabases();
            }
            
            EditorGUILayout.EndScrollView();
        }

        private void DrawMonsterSection()
        {
            EditorGUILayout.LabelField("Monster Database", EditorStyles.boldLabel);
            monsterDatabase = (MonsterDatabase)EditorGUILayout.ObjectField(
                "Database",
                monsterDatabase,
                typeof(MonsterDatabase),
                false
            );

            monsterFolderPath = EditorGUILayout.TextField("Folder Path", monsterFolderPath);

            int count = CountAssetsInFolder<MonsterData>(monsterFolderPath);
            EditorGUILayout.LabelField($"Found: {count} MonsterData assets");

            if (GUILayout.Button("Populate Monster Database"))
            {
                PopulateMonsterDatabase();
            }
        }

        private void DrawRuneSection()
        {
            EditorGUILayout.LabelField("Rune Database", EditorStyles.boldLabel);
            runeDatabase = (RuneDatabase)EditorGUILayout.ObjectField(
                "Database",
                runeDatabase,
                typeof(RuneDatabase),
                false
            );

            runeFolderPath = EditorGUILayout.TextField("Folder Path", runeFolderPath);

            int count = CountAssetsInFolder<RuneData>(runeFolderPath);
            EditorGUILayout.LabelField($"Found: {count} RuneData assets");

            if (GUILayout.Button("Populate Rune Database"))
            {
                PopulateRuneDatabase();
            }
        }

        private void DrawMaterialSection()
        {
            EditorGUILayout.LabelField("Material Database", EditorStyles.boldLabel);
            materialDatabase = (MaterialDatabase)EditorGUILayout.ObjectField(
                "Database",
                materialDatabase,
                typeof(MaterialDatabase),
                false
            );

            materialFolderPath = EditorGUILayout.TextField("Folder Path", materialFolderPath);

            int count = CountAssetsInFolder<MaterialData>(materialFolderPath);
            EditorGUILayout.LabelField($"Found: {count} MaterialData assets");

            if (GUILayout.Button("Populate Material Database"))
            {
                PopulateMaterialDatabase();
            }
        }

        private void DrawSkillSection()
        {
            EditorGUILayout.LabelField("Skill Database", EditorStyles.boldLabel);
            skillDatabase = (SkillDatabase)EditorGUILayout.ObjectField(
                "Database",
                skillDatabase,
                typeof(SkillDatabase),
                false
            );

            skillFolderPath = EditorGUILayout.TextField("Folder Path", skillFolderPath);

            int count = CountAssetsInFolder<SkillData>(skillFolderPath);
            EditorGUILayout.LabelField($"Found: {count} SkillData assets");

            if (GUILayout.Button("Populate Skill Database"))
            {
                PopulateSkillDatabase();
            }

            EditorGUILayout.Space(20);
            EditorGUILayout.LabelField("VFX Configuration Library", EditorStyles.boldLabel);
            vfxLibrary = (VFXConfigurationLibrary)EditorGUILayout.ObjectField(
                "Library",
                vfxLibrary,
                typeof(VFXConfigurationLibrary),
                false
            );

            vfxFolderPath = EditorGUILayout.TextField("Folder Path", vfxFolderPath);

            int vfxCount = CountAssetsInFolder<VFXConfigurationData>(vfxFolderPath);
            EditorGUILayout.LabelField($"Found: {vfxCount} VFX Configuration assets");

            if (GUILayout.Button("Populate VFX Library"))
            {
                PopulateVFXLibrary();
            }
        }

        private void PopulateAllDatabases()
        {
            PopulateMonsterDatabase();
            PopulateRuneDatabase();
            PopulateMaterialDatabase();
            PopulateSkillDatabase();
            PopulateVFXLibrary();

            EditorUtility.DisplayDialog(
                "Success",
                "All databases populated successfully!",
                "OK"
            );
        }

        private void PopulateMonsterDatabase()
        {
            if (monsterDatabase == null)
            {
                EditorUtility.DisplayDialog("Error", "Monster Database is not assigned!", "OK");
                return;
            }

            var monsters = LoadAllAssetsInFolder<MonsterData>(monsterFolderPath);
            
            SerializedObject so = new SerializedObject(monsterDatabase);
            SerializedProperty prop = so.FindProperty("allMonsters");
            
            prop.ClearArray();
            
            for (int i = 0; i < monsters.Length; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                prop.GetArrayElementAtIndex(i).objectReferenceValue = monsters[i];
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(monsterDatabase);
            AssetDatabase.SaveAssets();

            Debug.Log($"Monster Database populated with {monsters.Length} monsters");
        }

        private void PopulateRuneDatabase()
        {
            if (runeDatabase == null)
            {
                EditorUtility.DisplayDialog("Error", "Rune Database is not assigned!", "OK");
                return;
            }

            var runes = LoadAllAssetsInFolder<RuneData>(runeFolderPath);
            
            SerializedObject so = new SerializedObject(runeDatabase);
            SerializedProperty prop = so.FindProperty("allRunes");
            
            prop.ClearArray();
            
            for (int i = 0; i < runes.Length; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                prop.GetArrayElementAtIndex(i).objectReferenceValue = runes[i];
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(runeDatabase);
            AssetDatabase.SaveAssets();

            Debug.Log($"Rune Database populated with {runes.Length} runes");
        }

        private void PopulateMaterialDatabase()
        {
            if (materialDatabase == null)
            {
                EditorUtility.DisplayDialog("Error", "Material Database is not assigned!", "OK");
                return;
            }

            var materials = LoadAllAssetsInFolder<MaterialData>(materialFolderPath);
            
            SerializedObject so = new SerializedObject(materialDatabase);
            SerializedProperty prop = so.FindProperty("allMaterials");
            
            prop.ClearArray();
            
            for (int i = 0; i < materials.Length; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                prop.GetArrayElementAtIndex(i).objectReferenceValue = materials[i];
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(materialDatabase);
            AssetDatabase.SaveAssets();

            Debug.Log($"Material Database populated with {materials.Length} materials");
        }

        private void PopulateSkillDatabase()
        {
            if (skillDatabase == null)
            {
                EditorUtility.DisplayDialog("Error", "Skill Database is not assigned!", "OK");
                return;
            }

            var skills = LoadAllAssetsInFolder<SkillData>(skillFolderPath);
            
            SerializedObject so = new SerializedObject(skillDatabase);
            SerializedProperty prop = so.FindProperty("skills");
            
            prop.ClearArray();
            
            for (int i = 0; i < skills.Length; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                prop.GetArrayElementAtIndex(i).objectReferenceValue = skills[i];
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(skillDatabase);
            AssetDatabase.SaveAssets();

            Debug.Log($"Skill Database populated with {skills.Length} skills");
        }

        private void PopulateVFXLibrary()
        {
            if (vfxLibrary == null)
            {
                EditorUtility.DisplayDialog("Error", "VFX Configuration Library is not assigned!", "OK");
                return;
            }

            var vfxConfigs = LoadAllAssetsInFolder<VFXConfigurationData>(vfxFolderPath);
            
            SerializedObject so = new SerializedObject(vfxLibrary);
            SerializedProperty prop = so.FindProperty("vfxConfigurations");
            
            prop.ClearArray();
            
            for (int i = 0; i < vfxConfigs.Length; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                prop.GetArrayElementAtIndex(i).objectReferenceValue = vfxConfigs[i];
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(vfxLibrary);
            AssetDatabase.SaveAssets();

            Debug.Log($"VFX Configuration Library populated with {vfxConfigs.Length} VFX configurations");
        }

        private T[] LoadAllAssetsInFolder<T>(string folderPath) where T : Object
        {
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                Debug.LogWarning($"Folder does not exist: {folderPath}");
                return new T[0];
            }

            string[] guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { folderPath });
            
            return guids
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .Select(path => AssetDatabase.LoadAssetAtPath<T>(path))
                .Where(asset => asset != null)
                .OrderBy(asset => asset.name)
                .ToArray();
        }

        private int CountAssetsInFolder<T>(string folderPath) where T : Object
        {
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                return 0;
            }

            string[] guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { folderPath });
            return guids.Length;
        }
    }
}
