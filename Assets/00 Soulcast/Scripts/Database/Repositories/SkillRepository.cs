using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;
using Soulcast.Database.Models;
using UnityEngine;

namespace Soulcast.Database.Repositories
{
    public class SkillRepository
    {
        private readonly SQLiteConnection connection;

        public SkillRepository(SQLiteConnection connection)
        {
            this.connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public List<SkillDbModel> GetAll()
        {
            return connection.Table<SkillDbModel>()
                .ToList()
                .OrderBy(skill => skill.DisplayName)
                .ToList();
        }

        public SkillDbModel GetById(int id)
        {
            return connection.Find<SkillDbModel>(id);
        }

        public SkillDbModel GetByInternalId(string internalId)
        {
            if (string.IsNullOrWhiteSpace(internalId))
                return null;

            return connection.Table<SkillDbModel>()
                .FirstOrDefault(skill => skill.InternalId == internalId);
        }

        public List<SkillDbModel> GetByMonsterInternalId(string monsterInternalId)
        {
            if (string.IsNullOrWhiteSpace(monsterInternalId))
                return new List<SkillDbModel>();

            return connection.Table<SkillDbModel>()
                .Where(skill => skill.MonsterInternalId == monsterInternalId)
                .ToList();
        }

        public List<SkillDbModel> GetBySkillType(string skillType)
        {
            return connection.Table<SkillDbModel>()
                .Where(skill => skill.SkillType == skillType)
                .ToList();
        }

        public void Upsert(SkillDbModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (string.IsNullOrWhiteSpace(model.InternalId))
            {
                Debug.LogWarning("[SkillRepository] Skipped skill with empty InternalId.");
                return;
            }

            SkillDbModel existing = GetByInternalId(model.InternalId);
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
