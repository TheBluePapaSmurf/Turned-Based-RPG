using UnityEditor;
using UnityEngine;
using Soulcast.Combat.Core;

namespace Soulcast.Editor
{
    public class SpawnPointSetupTool : EditorWindow
    {
        private GameObject playerSpawnParent;
        private GameObject enemySpawnParent;
        private int playerSpawnCount = 3;
        private int enemySpawnCount = 3;
        private float spacing = 2f;
        private float yPosition = 0f;

        [MenuItem("Soul Casters/Combat/Setup Spawn Points")]
        public static void ShowWindow()
        {
            GetWindow<SpawnPointSetupTool>("Spawn Point Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Combat Spawn Points Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "Deze tool helpt bij het aanmaken van spawn points voor combat monsters.", 
                MessageType.Info
            );
            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Parent Objects", EditorStyles.boldLabel);
            playerSpawnParent = EditorGUILayout.ObjectField("Player Spawn Parent", playerSpawnParent, typeof(GameObject), true) as GameObject;
            enemySpawnParent = EditorGUILayout.ObjectField("Enemy Spawn Parent", enemySpawnParent, typeof(GameObject), true) as GameObject;
            
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Spawn Configuration", EditorStyles.boldLabel);
            playerSpawnCount = EditorGUILayout.IntSlider("Player Spawns", playerSpawnCount, 1, 6);
            enemySpawnCount = EditorGUILayout.IntSlider("Enemy Spawns", enemySpawnCount, 1, 6);
            spacing = EditorGUILayout.Slider("Spacing", spacing, 1f, 5f);
            yPosition = EditorGUILayout.FloatField("Y Position", yPosition);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Player Spawn Points", GUILayout.Height(30)))
            {
                CreateSpawnPoints(playerSpawnParent, playerSpawnCount, CombatTeam.Player);
            }

            if (GUILayout.Button("Create Enemy Spawn Points", GUILayout.Height(30)))
            {
                CreateSpawnPoints(enemySpawnParent, enemySpawnCount, CombatTeam.Enemy);
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Both Teams", GUILayout.Height(40)))
            {
                CreateSpawnPoints(playerSpawnParent, playerSpawnCount, CombatTeam.Player);
                CreateSpawnPoints(enemySpawnParent, enemySpawnCount, CombatTeam.Enemy);
            }
        }

        private void CreateSpawnPoints(GameObject parent, int count, CombatTeam team)
        {
            if (parent == null)
            {
                EditorUtility.DisplayDialog("Error", $"Selecteer eerst een parent object voor {team} team!", "OK");
                return;
            }

            foreach (Transform child in parent.transform)
            {
                if (EditorUtility.DisplayDialog(
                    "Bestaande spawn points gevonden",
                    $"Er zijn al spawn points in {parent.name}. Wil je deze verwijderen?",
                    "Ja, verwijder",
                    "Annuleer"))
                {
                    DestroyImmediate(child.gameObject);
                }
                else
                {
                    return;
                }
            }

            float totalWidth = (count - 1) * spacing;
            float startX = -totalWidth / 2f;

            Quaternion rotation = team == CombatTeam.Enemy ? Quaternion.Euler(0, 180, 0) : Quaternion.identity;

            for (int i = 0; i < count; i++)
            {
                GameObject spawnPoint = new GameObject($"{team} Spawn {i + 1}");
                spawnPoint.transform.SetParent(parent.transform);
                
                Vector3 localPosition = new Vector3(startX + (i * spacing), yPosition, 0);
                spawnPoint.transform.localPosition = localPosition;
                spawnPoint.transform.localRotation = rotation;

                SpawnPoint spawnPointComponent = spawnPoint.AddComponent<SpawnPoint>();
                
                SerializedObject so = new SerializedObject(spawnPointComponent);
                so.FindProperty("team").enumValueIndex = (int)team;
                so.FindProperty("slotIndex").intValue = i;
                so.ApplyModifiedProperties();

                Undo.RegisterCreatedObjectUndo(spawnPoint, "Create Spawn Point");
            }

            Debug.Log($"✓ {count} spawn points aangemaakt voor {team} team");
        }
    }
}
