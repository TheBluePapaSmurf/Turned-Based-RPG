using System.Collections.Generic;
using Soulcast.Database.Models;
using Soulcast.Database.Repositories;
using Soulcast.Database.Seeders;
using UnityEngine;

namespace Soulcast.Database
{
    [DefaultExecutionOrder(-100)]
    public class DatabaseBootstrapper : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ScriptableObjectDatabaseSeeder seeder;

        [Header("Startup")]
        [SerializeField] private bool initializeOnAwake = true;
        [SerializeField] private bool seedDatabaseOnStart = true;
        [SerializeField] private bool logMonstersAfterSeed = true;
        [SerializeField] private bool dontDestroyOnLoad = true;
        [SerializeField] private bool closeDatabaseOnApplicationQuit = true;

        private void Awake()
        {
            if (dontDestroyOnLoad)
                DontDestroyOnLoad(gameObject);

            if (initializeOnAwake)
                SoulCastersDatabase.Instance.InitDatabase();
        }

        private void Start()
        {
            if (seedDatabaseOnStart)
            {
                if (seeder == null)
                    seeder = GetComponent<ScriptableObjectDatabaseSeeder>();

                if (seeder != null)
                    seeder.SeedDatabase(SoulCastersDatabase.Instance);
                else
                    Debug.LogWarning("[DatabaseBootstrapper] No ScriptableObjectDatabaseSeeder assigned. Database initialized without seeding.");
            }

            if (logMonstersAfterSeed)
                LogAllMonstersExample();
        }

        private void OnApplicationQuit()
        {
            if (closeDatabaseOnApplicationQuit)
                SoulCastersDatabase.Instance.CloseDatabase();
        }

        private void LogAllMonstersExample()
        {
            if (!SoulCastersDatabase.Instance.IsInitialized)
                return;

            var monsterRepository = new MonsterRepository(SoulCastersDatabase.Instance.GetOpenConnection());
            List<MonsterDbModel> monsters = monsterRepository.GetAll();

            Debug.Log($"[DatabaseBootstrapper] Example query: loaded {monsters.Count} monsters from SQLite.");

            foreach (MonsterDbModel monster in monsters)
            {
                Debug.Log($"[DatabaseBootstrapper] Monster: {monster.DisplayName} ({monster.InternalId}) - {monster.Element}, {monster.RarityStars}★");
            }
        }
    }
}
