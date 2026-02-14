using UnityEngine;
using UnityEditor;
using System.IO;

namespace Soulcast.UI.InGameMenu.Editor
{
    public class MenuPanelDataCreator : EditorWindow
    {
        private string panelId = "";
        private string displayName = "";
        private string description = "";
        private Sprite icon;
        private GameObject panelPrefab;
        private int sortOrder = 0;
        private bool hasShortcut = false;
        private string shortcutActionName = "";
        private string shortcutDisplayText = "";
        private int minimumLevel = 1;

        [MenuItem("Soulcast/UI/Create Menu Panel Data")]
        public static void ShowWindow()
        {
            var window = GetWindow<MenuPanelDataCreator>("Create Menu Panel Data");
            window.minSize = new Vector2(400, 500);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("Create Menu Panel Data", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox("Create a new MenuPanelData ScriptableObject asset.", MessageType.Info);
            GUILayout.Space(10);

            EditorGUILayout.LabelField("Panel Info", EditorStyles.boldLabel);
            panelId = EditorGUILayout.TextField("Panel ID", panelId);
            displayName = EditorGUILayout.TextField("Display Name", displayName);
            description = EditorGUILayout.TextField("Description", description, GUILayout.Height(60));
            icon = (Sprite)EditorGUILayout.ObjectField("Icon", icon, typeof(Sprite), false);

            GUILayout.Space(10);
            EditorGUILayout.LabelField("Panel Settings", EditorStyles.boldLabel);
            panelPrefab = (GameObject)EditorGUILayout.ObjectField("Panel Prefab", panelPrefab, typeof(GameObject), false);
            sortOrder = EditorGUILayout.IntField("Sort Order", sortOrder);

            GUILayout.Space(10);
            EditorGUILayout.LabelField("Shortcut Settings", EditorStyles.boldLabel);
            hasShortcut = EditorGUILayout.Toggle("Has Shortcut", hasShortcut);
            
            if (hasShortcut)
            {
                EditorGUI.indentLevel++;
                shortcutActionName = EditorGUILayout.TextField("Action Name", shortcutActionName);
                shortcutDisplayText = EditorGUILayout.TextField("Display Text", shortcutDisplayText);
                EditorGUI.indentLevel--;
            }

            GUILayout.Space(10);
            EditorGUILayout.LabelField("Requirements", EditorStyles.boldLabel);
            minimumLevel = EditorGUILayout.IntField("Minimum Level", minimumLevel);

            GUILayout.Space(20);

            GUI.enabled = !string.IsNullOrEmpty(panelId) && !string.IsNullOrEmpty(displayName);
            if (GUILayout.Button("Create MenuPanelData", GUILayout.Height(40)))
            {
                CreateMenuPanelData();
            }
            GUI.enabled = true;

            GUILayout.Space(10);
            if (GUILayout.Button("Create Quick Set (All Default Panels)", GUILayout.Height(30)))
            {
                CreateQuickSet();
            }
        }

        private void CreateMenuPanelData()
        {
            MenuPanelData data = ScriptableObject.CreateInstance<MenuPanelData>();
            data.panelId = panelId;
            data.displayName = displayName;
            data.description = description;
            data.icon = icon;
            data.panelPrefab = panelPrefab;
            data.sortOrder = sortOrder;
            data.isAvailableInMenu = true;
            data.hasShortcut = hasShortcut;
            data.shortcutKey = UnityEngine.InputSystem.Key.None; // Set in Inspector later
            data.shortcutDisplayText = shortcutDisplayText;
            data.minimumLevel = minimumLevel;

            string path = $"Assets/00 Soulcast/Data/UI/MenuPanels/{displayName}.asset";
            string directory = Path.GetDirectoryName(path);
            
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            AssetDatabase.CreateAsset(data, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = data;

            Debug.Log($"[MenuPanelDataCreator] Created MenuPanelData at: {path}");

            ResetFields();
        }

        private void CreateQuickSet()
        {
            var panelsData = new[]
            {
                new { id = "inventory", name = "Inventory", order = 0, shortcut = "I", action = "OpenInventory" },
                new { id = "shop", name = "Shop", order = 1, shortcut = "P", action = "OpenShop" },
                new { id = "mail", name = "Mail", order = 2, shortcut = "M", action = "OpenMail" },
                new { id = "summoning", name = "Summoning", order = 3, shortcut = "S", action = "OpenSummoning" },
                new { id = "monsters", name = "Monster Collection", order = 4, shortcut = "C", action = "OpenMonsters" },
                new { id = "runes", name = "Rune Collection", order = 5, shortcut = "R", action = "OpenRunes" },
                new { id = "soulcaster", name = "Soul Caster", order = 6, shortcut = "", action = "" },
                new { id = "wardrobe", name = "Klerenkast", order = 7, shortcut = "", action = "" },
                new { id = "arena", name = "Arena", order = 8, shortcut = "A", action = "OpenArena" },
                new { id = "raids", name = "Raids", order = 9, shortcut = "", action = "" },
                new { id = "dungeon", name = "Dungeon", order = 10, shortcut = "D", action = "OpenDungeon" },
                new { id = "trial", name = "Trial", order = 11, shortcut = "", action = "" },
                new { id = "party", name = "Party", order = 12, shortcut = "L", action = "OpenParty" }
            };

            string directory = "Assets/00 Soulcast/Data/UI/MenuPanels";
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            int created = 0;
            foreach (var panel in panelsData)
            {
                MenuPanelData data = ScriptableObject.CreateInstance<MenuPanelData>();
                data.panelId = panel.id;
                data.displayName = panel.name;
                data.description = $"{panel.name} panel";
                data.sortOrder = panel.order;
                data.isAvailableInMenu = true;
                data.hasShortcut = !string.IsNullOrEmpty(panel.shortcut);
                data.shortcutKey = UnityEngine.InputSystem.Key.None; // Set in Inspector
                data.shortcutDisplayText = panel.shortcut;
                data.minimumLevel = 1;

                string path = $"{directory}/{panel.name}.asset";
                
                if (!File.Exists(path))
                {
                    AssetDatabase.CreateAsset(data, path);
                    created++;
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[MenuPanelDataCreator] Created {created} MenuPanelData assets in {directory}");
            
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<Object>(directory);
        }

        private void ResetFields()
        {
            panelId = "";
            displayName = "";
            description = "";
            icon = null;
            panelPrefab = null;
            sortOrder++;
            hasShortcut = false;
            shortcutActionName = "";
            shortcutDisplayText = "";
            minimumLevel = 1;
        }
    }
}
