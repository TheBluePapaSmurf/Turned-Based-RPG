using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;
using Soulcast.Database.Models;
using UnityEngine;

namespace Soulcast.Database.Repositories
{
    public class MonsterRepository
    {
        private readonly SQLiteConnection connection;

        public MonsterRepository(SQLiteConnection connection)
        {
            this.connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public List<MonsterDbModel> GetAll()
        {
            return connection.Table<MonsterDbModel>()
                .ToList()
                .OrderBy(monster => monster.DisplayName)
                .ToList();
        }

        public MonsterDbModel GetById(int id)
        {
            return connection.Find<MonsterDbModel>(id);
        }

        public MonsterDbModel GetByInternalId(string internalId)
        {
            if (string.IsNullOrWhiteSpace(internalId))
                return null;

            return connection.Table<MonsterDbModel>()
                .FirstOrDefault(monster => monster.InternalId == internalId);
        }

        public List<MonsterDbModel> GetByElement(string element)
        {
            return connection.Table<MonsterDbModel>()
                .Where(monster => monster.Element == element)
                .ToList();
        }

        public List<MonsterDbModel> GetByRarityStars(int rarityStars)
        {
            return connection.Table<MonsterDbModel>()
                .Where(monster => monster.RarityStars == rarityStars)
                .ToList();
        }

        public void Upsert(MonsterDbModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (string.IsNullOrWhiteSpace(model.InternalId))
            {
                Debug.LogWarning("[MonsterRepository] Skipped monster with empty InternalId.");
                return;
            }

            MonsterDbModel existing = GetByInternalId(model.InternalId);
            if (existing == null)
            {
                model.Id = 0;
                connection.Insert(model);
                return;
            }

            model.Id = existing.Id;
            connection.Update(model);
        }
    }
}
