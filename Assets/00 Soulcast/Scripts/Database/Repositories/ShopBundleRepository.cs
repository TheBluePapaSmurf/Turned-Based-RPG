using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;
using Soulcast.Database.Models;
using UnityEngine;

namespace Soulcast.Database.Repositories
{
    public class ShopBundleRepository
    {
        private readonly SQLiteConnection connection;

        public ShopBundleRepository(SQLiteConnection connection)
        {
            this.connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public List<ShopBundleDbModel> GetAll()
        {
            return connection.Table<ShopBundleDbModel>()
                .ToList()
                .OrderBy(bundle => bundle.DisplayName)
                .ToList();
        }

        public ShopBundleDbModel GetById(int id)
        {
            return connection.Find<ShopBundleDbModel>(id);
        }

        public ShopBundleDbModel GetByInternalId(string internalId)
        {
            if (string.IsNullOrWhiteSpace(internalId))
                return null;

            return connection.Table<ShopBundleDbModel>()
                .FirstOrDefault(bundle => bundle.InternalId == internalId);
        }

        public List<ShopBundleDbModel> GetF2PFriendlyBundles()
        {
            return connection.Table<ShopBundleDbModel>()
                .Where(bundle => bundle.IsF2PFriendly)
                .ToList();
        }

        public List<ShopBundleDbModel> GetByRewardType(string rewardType)
        {
            return connection.Table<ShopBundleDbModel>()
                .Where(bundle => bundle.RewardType == rewardType)
                .ToList();
        }

        public void Upsert(ShopBundleDbModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (string.IsNullOrWhiteSpace(model.InternalId))
            {
                Debug.LogWarning("[ShopBundleRepository] Skipped shop bundle with empty InternalId.");
                return;
            }

            ShopBundleDbModel existing = GetByInternalId(model.InternalId);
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
