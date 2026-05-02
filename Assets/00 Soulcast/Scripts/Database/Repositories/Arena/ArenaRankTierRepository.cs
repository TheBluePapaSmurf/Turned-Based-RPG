using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;
using Soulcast.Database.Models.Arena;
using UnityEngine;

namespace Soulcast.Database.Repositories.Arena
{
    public class ArenaRankTierRepository
    {
        private readonly SQLiteConnection connection;

        public ArenaRankTierRepository(SQLiteConnection connection)
        {
            this.connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public List<ArenaRankTierDbModel> GetAll()
        {
            return connection.Table<ArenaRankTierDbModel>()
                .ToList()
                .OrderBy(tier => tier.SortOrder)
                .ToList();
        }

        public ArenaRankTierDbModel GetByInternalId(string internalId)
        {
            if (string.IsNullOrWhiteSpace(internalId))
                return null;

            return connection.Table<ArenaRankTierDbModel>()
                .FirstOrDefault(tier => tier.InternalId == internalId);
        }

        public ArenaRankTierDbModel GetTierForPoints(int arenaPoints)
        {
            return connection.Table<ArenaRankTierDbModel>()
                .ToList()
                .Where(tier => arenaPoints >= tier.MinArenaPoints && arenaPoints <= tier.MaxArenaPoints)
                .OrderByDescending(tier => tier.SortOrder)
                .FirstOrDefault();
        }

        public void Upsert(ArenaRankTierDbModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (string.IsNullOrWhiteSpace(model.InternalId))
            {
                Debug.LogWarning("[ArenaRankTierRepository] Skipped rank tier with empty InternalId.");
                return;
            }

            ArenaRankTierDbModel existing = GetByInternalId(model.InternalId);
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
