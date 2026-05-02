using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;
using Soulcast.Database.Models.Arena;
using UnityEngine;

namespace Soulcast.Database.Repositories.Arena
{
    public class ArenaRewardRepository
    {
        private readonly SQLiteConnection connection;

        public ArenaRewardRepository(SQLiteConnection connection)
        {
            this.connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public List<ArenaRewardTableDbModel> GetAll()
        {
            return connection.Table<ArenaRewardTableDbModel>()
                .ToList()
                .OrderBy(reward => reward.RankTierInternalId)
                .ThenBy(reward => reward.ClaimType)
                .ToList();
        }

        public ArenaRewardTableDbModel GetByInternalId(string internalId)
        {
            if (string.IsNullOrWhiteSpace(internalId))
                return null;

            return connection.Table<ArenaRewardTableDbModel>()
                .FirstOrDefault(reward => reward.InternalId == internalId);
        }

        public List<ArenaRewardTableDbModel> GetByRankTier(string rankTierInternalId)
        {
            if (string.IsNullOrWhiteSpace(rankTierInternalId))
                return new List<ArenaRewardTableDbModel>();

            return connection.Table<ArenaRewardTableDbModel>()
                .Where(reward => reward.RankTierInternalId == rankTierInternalId)
                .ToList();
        }

        public List<ArenaRewardTableDbModel> GetByClaimType(string claimType)
        {
            if (string.IsNullOrWhiteSpace(claimType))
                return new List<ArenaRewardTableDbModel>();

            return connection.Table<ArenaRewardTableDbModel>()
                .Where(reward => reward.ClaimType == claimType)
                .ToList();
        }

        public void Upsert(ArenaRewardTableDbModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (string.IsNullOrWhiteSpace(model.InternalId))
            {
                Debug.LogWarning("[ArenaRewardRepository] Skipped reward with empty InternalId.");
                return;
            }

            ArenaRewardTableDbModel existing = GetByInternalId(model.InternalId);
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
