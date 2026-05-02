using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;
using Soulcast.Database.Models;
using UnityEngine;

namespace Soulcast.Database.Repositories
{
    public class ItemRepository
    {
        private readonly SQLiteConnection connection;

        public ItemRepository(SQLiteConnection connection)
        {
            this.connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public List<ItemDbModel> GetAll()
        {
            return connection.Table<ItemDbModel>()
                .ToList()
                .OrderBy(item => item.DisplayName)
                .ToList();
        }

        public ItemDbModel GetById(int id)
        {
            return connection.Find<ItemDbModel>(id);
        }

        public ItemDbModel GetByInternalId(string internalId)
        {
            if (string.IsNullOrWhiteSpace(internalId))
                return null;

            return connection.Table<ItemDbModel>()
                .FirstOrDefault(item => item.InternalId == internalId);
        }

        public List<ItemDbModel> GetByItemType(string itemType)
        {
            return connection.Table<ItemDbModel>()
                .Where(item => item.ItemType == itemType)
                .ToList();
        }

        public List<ItemDbModel> GetByRarity(string rarity)
        {
            return connection.Table<ItemDbModel>()
                .Where(item => item.Rarity == rarity)
                .ToList();
        }

        public void Upsert(ItemDbModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (string.IsNullOrWhiteSpace(model.InternalId))
            {
                Debug.LogWarning("[ItemRepository] Skipped item with empty InternalId.");
                return;
            }

            ItemDbModel existing = GetByInternalId(model.InternalId);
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
