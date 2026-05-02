using System;
using System.IO;
using SQLite;
using Soulcast.Database.Models;
using Soulcast.Database.Models.Arena;
using UnityEngine;

namespace Soulcast.Database
{
    public sealed class SoulCastersDatabase : IDisposable
    {
        public const string DatabaseFileName = "SoulCastersReferenceData.db";

        private static SoulCastersDatabase instance;

        public static SoulCastersDatabase Instance
        {
            get
            {
                if (instance == null)
                    instance = new SoulCastersDatabase();

                return instance;
            }
        }

        public SQLiteConnection Connection { get; private set; }
        public string DatabasePath { get; private set; }
        public bool IsInitialized => Connection != null;

        private SoulCastersDatabase()
        {
        }

        public void InitDatabase()
        {
            if (Connection != null)
            {
                Debug.Log($"[SoulCastersDatabase] Database already initialized at: {DatabasePath}");
                return;
            }

            Directory.CreateDirectory(Application.persistentDataPath);
            DatabasePath = Path.Combine(Application.persistentDataPath, DatabaseFileName);

            Debug.Log($"[SoulCastersDatabase] Opening SQLite database at: {DatabasePath}");

            Connection = new SQLiteConnection(
                DatabasePath,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex);

            Connection.Execute("PRAGMA foreign_keys = ON");
            CreateTables();

            Debug.Log("[SoulCastersDatabase] Database initialized.");
        }

        public void CloseDatabase()
        {
            if (Connection == null)
                return;

            Debug.Log("[SoulCastersDatabase] Closing SQLite database.");
            Connection.Close();
            Connection.Dispose();
            Connection = null;
        }

        public SQLiteConnection GetOpenConnection()
        {
            if (Connection == null)
                throw new InvalidOperationException("SoulCastersDatabase is not initialized. Call InitDatabase() first.");

            return Connection;
        }

        public void Dispose()
        {
            CloseDatabase();
        }

        private void CreateTables()
        {
            Connection.CreateTable<MonsterDbModel>();
            Connection.CreateTable<SkillDbModel>();
            Connection.CreateTable<ItemDbModel>();
            Connection.CreateTable<ShopBundleDbModel>();
            Connection.CreateTable<ArenaNpcTeamDbModel>();
            Connection.CreateTable<ArenaNpcTeamMemberDbModel>();
            Connection.CreateTable<ArenaRankTierDbModel>();
            Connection.CreateTable<ArenaRewardTableDbModel>();

            Debug.Log("[SoulCastersDatabase] Reference data tables are ready.");
        }
    }
}
