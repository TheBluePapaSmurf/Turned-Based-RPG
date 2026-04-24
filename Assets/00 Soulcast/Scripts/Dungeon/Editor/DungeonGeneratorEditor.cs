using UnityEditor;
using UnityEngine;
using Soulcast.Dungeon.Data;

namespace Soulcast.Dungeon.Editor
{
    [CustomEditor(typeof(DungeonGenerator))]
    public class DungeonGeneratorEditor : UnityEditor.Editor
    {
        private SerializedProperty dungeonConfigProp;
        private SerializedProperty dungeonRootProp;

        private void OnEnable()
        {
            dungeonConfigProp = serializedObject.FindProperty("dungeonConfig");
            dungeonRootProp = serializedObject.FindProperty("dungeonRoot");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Dungeon Generator", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(dungeonConfigProp, new GUIContent("Dungeon Config"));
            EditorGUILayout.PropertyField(dungeonRootProp, new GUIContent("Dungeon Root"));

            DungeonGenerator generator = (DungeonGenerator)target;
            DungeonConfig config = generator.dungeonConfig;

            // Grid dimension controls
            if (config != null)
            {
                EditorGUI.BeginChangeCheck();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField("Grid Settings", EditorStyles.miniBoldLabel);

                int newWidth = EditorGUILayout.IntSlider("Grid Width", config.gridWidth, 3, 200);
                int newHeight = EditorGUILayout.IntSlider("Grid Height", config.gridHeight, 3, 200);
                float newSize = EditorGUILayout.FloatField("Cell Size (World)", config.cellSize);

                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(config, "Resize Dungeon Grid");
                    config.gridWidth = newWidth;
                    config.gridHeight = newHeight;
                    config.cellSize = Mathf.Max(0.1f, newSize);
                    config.InitializeFloors();
                    EditorUtility.SetDirty(config);
                }
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.Space(10);

            // Open window button
            GUI.backgroundColor = new Color(0.3f, 0.6f, 1f);
            if (GUILayout.Button("Open Dungeon Generator Window", GUILayout.Height(32)))
            {
                DungeonGeneratorWindow.OpenWithGenerator(generator);
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.Space(5);

            // Action buttons
            EditorGUILayout.BeginHorizontal();

            GUI.backgroundColor = new Color(0.3f, 0.85f, 0.3f);
            if (GUILayout.Button("Generate Dungeon", GUILayout.Height(28)))
            {
                Undo.RegisterFullObjectHierarchyUndo(generator.gameObject, "Generate Dungeon");
                generator.GenerateDungeon();
            }

            GUI.backgroundColor = new Color(0.9f, 0.35f, 0.35f);
            if (GUILayout.Button("Clear Dungeon", GUILayout.Height(28)))
            {
                Undo.RegisterFullObjectHierarchyUndo(generator.gameObject, "Clear Dungeon");
                generator.ClearDungeon();
            }

            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            serializedObject.ApplyModifiedProperties();
        }
    }
}
