using System;
using System.Collections.Generic;
using System.Text;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using Soulcast.Database.Models;
using Soulcast.Database.Repositories;
using Soulcast.Inventory;
using UnityEngine;

namespace Soulcast.Database.Seeders
{
    public class ScriptableObjectDatabaseSeeder : MonoBehaviour
    {
        [Header("Database Assets")]
        [SerializeField] private MonsterDatabase monsterDatabase;
        [SerializeField] private SkillDatabase skillDatabase;
        [SerializeField] private MaterialDatabase materialDatabase;

        [Header("Inspector Sources")]
        [SerializeField] private List<MonsterData> monsterAssets = new List<MonsterData>();
        [SerializeField] private List<SkillData> skillAssets = new List<SkillData>();
        [SerializeField] private List<MaterialData> materialAssets = new List<MaterialData>();
        [SerializeField] private List<SoulStoneData> soulStoneAssets = new List<SoulStoneData>();
        [SerializeField] private List<ShopBundleSeedData> shopBundles = new List<ShopBundleSeedData>();

        [Header("Resources Loading")]
        [Tooltip("Only finds assets that are inside a Unity Resources folder. Inspector lists and database assets are preferred for production.")]
        [SerializeField] private bool loadScriptableObjectsFromResources = true;
        [Tooltip("Leave empty to load all matching assets from every Resources folder, or set a Resources-relative path like Data/Monsters.")]
        [SerializeField] private string resourcesRootPath = "";

        public void SeedDatabase(SoulCastersDatabase database = null)
        {
            SoulCastersDatabase db = database ?? SoulCastersDatabase.Instance;
            if (!db.IsInitialized)
                db.InitDatabase();

            var monsterRepository = new MonsterRepository(db.GetOpenConnection());
            var skillRepository = new SkillRepository(db.GetOpenConnection());
            var itemRepository = new ItemRepository(db.GetOpenConnection());
            var shopBundleRepository = new ShopBundleRepository(db.GetOpenConnection());

            Dictionary<SkillData, string> skillOwnerLookup = new Dictionary<SkillData, string>();
            List<MonsterData> monsters = CollectMonsters(skillOwnerLookup);
            List<SkillData> skills = CollectSkills(skillOwnerLookup, monsters);
            List<ItemDbModel> items = CollectItems();
            List<ShopBundleDbModel> bundles = CollectShopBundles();

            int monsterCount = SeedMonsters(monsterRepository, monsters);
            int skillCount = SeedSkills(skillRepository, skills, skillOwnerLookup);
            int itemCount = SeedItems(itemRepository, items);
            int bundleCount = SeedShopBundles(shopBundleRepository, bundles);

            Debug.Log($"[ScriptableObjectDatabaseSeeder] Seed complete. Monsters: {monsterCount}, Skills: {skillCount}, Items: {itemCount}, ShopBundles: {bundleCount}");
        }

        private List<MonsterData> CollectMonsters(Dictionary<SkillData, string> skillOwnerLookup)
        {
            var monsters = new List<MonsterData>();
            var seen = new HashSet<string>();

            if (monsterDatabase != null)
                AddMonsters(monsters, seen, monsterDatabase.AllMonsters, skillOwnerLookup);

            AddMonsters(monsters, seen, monsterAssets, skillOwnerLookup);

            if (loadScriptableObjectsFromResources)
                AddMonsters(monsters, seen, Resources.LoadAll<MonsterData>(resourcesRootPath), skillOwnerLookup);

            return monsters;
        }

        private List<SkillData> CollectSkills(Dictionary<SkillData, string> skillOwnerLookup, IReadOnlyList<MonsterData> monsters)
        {
            var skills = new List<SkillData>();
            var seen = new HashSet<string>();

            if (skillDatabase != null)
                AddSkills(skills, seen, skillDatabase.GetAllSkills(), skillOwnerLookup, null);

            AddSkills(skills, seen, skillAssets, skillOwnerLookup, null);

            foreach (MonsterData monster in monsters)
            {
                if (monster == null)
                    continue;

                AddSkills(skills, seen, monster.GetAllSkills(), skillOwnerLookup, GetStableInternalId(monster.MonsterId, monster, "MONSTER"));
            }

            if (loadScriptableObjectsFromResources)
                AddSkills(skills, seen, Resources.LoadAll<SkillData>(resourcesRootPath), skillOwnerLookup, null);

            return skills;
        }

        private List<ItemDbModel> CollectItems()
        {
            var items = new List<ItemDbModel>();
            var seen = new HashSet<string>();

            if (materialDatabase != null)
                AddMaterialItems(items, seen, materialDatabase.AllMaterials);

            AddMaterialItems(items, seen, materialAssets);

            if (loadScriptableObjectsFromResources)
                AddMaterialItems(items, seen, Resources.LoadAll<MaterialData>(resourcesRootPath));

            AddSoulStoneItems(items, seen, soulStoneAssets);

            if (loadScriptableObjectsFromResources)
                AddSoulStoneItems(items, seen, Resources.LoadAll<SoulStoneData>(resourcesRootPath));

            return items;
        }

        private List<ShopBundleDbModel> CollectShopBundles()
        {
            var bundles = new List<ShopBundleDbModel>();
            var seen = new HashSet<string>();

            foreach (ShopBundleSeedData bundle in shopBundles)
            {
                if (bundle == null)
                    continue;

                ShopBundleDbModel model = bundle.ToDbModel();
                if (!seen.Add(model.InternalId))
                    continue;

                bundles.Add(model);
            }

            return bundles;
        }

        private int SeedMonsters(MonsterRepository repository, IReadOnlyList<MonsterData> monsters)
        {
            int count = 0;
            foreach (MonsterData monster in monsters)
            {
                if (monster == null)
                    continue;

                repository.Upsert(MapMonster(monster));
                count++;
            }

            Debug.Log($"[ScriptableObjectDatabaseSeeder] Seeded {count} monsters.");
            return count;
        }

        private int SeedSkills(SkillRepository repository, IReadOnlyList<SkillData> skills, IReadOnlyDictionary<SkillData, string> skillOwnerLookup)
        {
            int count = 0;
            foreach (SkillData skill in skills)
            {
                if (skill == null)
                    continue;

                skillOwnerLookup.TryGetValue(skill, out string ownerMonsterInternalId);
                repository.Upsert(MapSkill(skill, ownerMonsterInternalId));
                count++;
            }

            Debug.Log($"[ScriptableObjectDatabaseSeeder] Seeded {count} skills.");
            return count;
        }

        private int SeedItems(ItemRepository repository, IReadOnlyList<ItemDbModel> items)
        {
            int count = 0;
            foreach (ItemDbModel item in items)
            {
                repository.Upsert(item);
                count++;
            }

            Debug.Log($"[ScriptableObjectDatabaseSeeder] Seeded {count} items.");
            return count;
        }

        private int SeedShopBundles(ShopBundleRepository repository, IReadOnlyList<ShopBundleDbModel> bundles)
        {
            int count = 0;
            foreach (ShopBundleDbModel bundle in bundles)
            {
                repository.Upsert(bundle);
                count++;
            }

            Debug.Log($"[ScriptableObjectDatabaseSeeder] Seeded {count} shop bundles.");
            return count;
        }

        private void AddMonsters(List<MonsterData> target, HashSet<string> seen, IEnumerable<MonsterData> source, Dictionary<SkillData, string> skillOwnerLookup)
        {
            if (source == null)
                return;

            foreach (MonsterData monster in source)
            {
                if (monster == null)
                    continue;

                string internalId = GetStableInternalId(monster.MonsterId, monster, "MONSTER");
                if (!seen.Add(internalId))
                    continue;

                target.Add(monster);

                foreach (SkillData skill in monster.GetAllSkills())
                {
                    if (skill != null && !skillOwnerLookup.ContainsKey(skill))
                        skillOwnerLookup.Add(skill, internalId);
                }
            }
        }

        private void AddSkills(List<SkillData> target, HashSet<string> seen, IEnumerable<SkillData> source, Dictionary<SkillData, string> skillOwnerLookup, string ownerMonsterInternalId)
        {
            if (source == null)
                return;

            foreach (SkillData skill in source)
            {
                if (skill == null)
                    continue;

                string internalId = GetStableInternalId(skill.SkillId, skill, "SKILL");
                if (!seen.Add(internalId))
                    continue;

                target.Add(skill);

                if (!string.IsNullOrWhiteSpace(ownerMonsterInternalId) && !skillOwnerLookup.ContainsKey(skill))
                    skillOwnerLookup.Add(skill, ownerMonsterInternalId);
            }
        }

        private void AddMaterialItems(List<ItemDbModel> target, HashSet<string> seen, IEnumerable<MaterialData> source)
        {
            if (source == null)
                return;

            foreach (MaterialData material in source)
            {
                if (material == null)
                    continue;

                ItemDbModel model = MapMaterialItem(material);
                if (!seen.Add(model.InternalId))
                    continue;

                target.Add(model);
            }
        }

        private void AddSoulStoneItems(List<ItemDbModel> target, HashSet<string> seen, IEnumerable<SoulStoneData> source)
        {
            if (source == null)
                return;

            foreach (SoulStoneData soulStone in source)
            {
                if (soulStone == null)
                    continue;

                ItemDbModel model = MapSoulStoneItem(soulStone);
                if (!seen.Add(model.InternalId))
                    continue;

                target.Add(model);
            }
        }

        private MonsterDbModel MapMonster(MonsterData monster)
        {
            BaseStats stats = monster.BaseStats;

            return new MonsterDbModel
            {
                InternalId = GetStableInternalId(monster.MonsterId, monster, "MONSTER"),
                DisplayName = GetDisplayName(monster.MonsterName, monster.name),
                Element = monster.Element != null ? monster.Element.ElementType.ToString() : ElementType.Neutral.ToString(),
                RarityStars = monster.BaseStars,
                Role = monster.Role.ToString(),
                BaseHp = stats.healthPoints,
                BaseAttack = stats.attack,
                BaseDefense = stats.defense,
                BaseSpeed = stats.speed,
                BaseAccuracy = stats.accuracy,
                BaseResistance = stats.resistance,
                BaseCriticalDamage = stats.criticalDamage,
                BaseCriticalRate = stats.criticalRate
            };
        }

        private SkillDbModel MapSkill(SkillData skill, string ownerMonsterInternalId)
        {
            SkillEffect primaryEffect = skill.Effects != null && skill.Effects.Count > 0 ? skill.Effects[0] : null;

            // TODO: SkillData currently has no EnergyCost field. Replace this when energy cost is added to SkillData.
            int energyCost = 0;

            // TODO: If a skill can have multiple effects, consider adding a SkillEffects table.
            return new SkillDbModel
            {
                InternalId = GetStableInternalId(skill.SkillId, skill, "SKILL"),
                MonsterInternalId = !string.IsNullOrWhiteSpace(skill.OwnerMonsterId) ? skill.OwnerMonsterId : ownerMonsterInternalId,
                DisplayName = GetDisplayName(skill.SkillName, skill.name),
                SkillType = skill.SkillType.ToString(),
                TargetType = skill.TargetType.ToString(),
                EnergyCost = energyCost,
                DamageMultiplier = primaryEffect != null ? primaryEffect.scalingMultiplier : 0f,
                EffectType = GetEffectType(primaryEffect),
                BaseChance = primaryEffect != null ? primaryEffect.baseChance : 0,
                Duration = primaryEffect != null ? primaryEffect.turnDuration : 0
            };
        }

        private ItemDbModel MapMaterialItem(MaterialData material)
        {
            return new ItemDbModel
            {
                InternalId = GetStableInternalId(material.MaterialId, material, "MATERIAL"),
                DisplayName = GetDisplayName(material.MaterialName, material.name),
                ItemType = material.MaterialType.ToString(),
                Rarity = material.Rarity.ToString(),
                Description = material.Description ?? string.Empty
            };
        }

        private ItemDbModel MapSoulStoneItem(SoulStoneData soulStone)
        {
            // TODO: Add a dedicated stable InternalId field to SoulStoneData. Until then this uses rarity + asset name.
            string internalId = $"SOULSTONE_{soulStone.Rarity}_{SanitizeKey(soulStone.name)}";

            return new ItemDbModel
            {
                InternalId = internalId,
                DisplayName = GetDisplayName(soulStone.StoneName, soulStone.name),
                ItemType = "SoulStone",
                Rarity = soulStone.Rarity.ToString(),
                Description = soulStone.Description ?? string.Empty
            };
        }

        private string GetEffectType(SkillEffect effect)
        {
            if (effect == null)
                return StatusEffectType.None.ToString();

            if (effect.statusEffect != StatusEffectType.None)
                return effect.statusEffect.ToString();

            return effect.effectType.ToString();
        }

        private static string GetDisplayName(string preferredName, string fallbackName)
        {
            if (!string.IsNullOrWhiteSpace(preferredName))
                return preferredName.Trim();

            return string.IsNullOrWhiteSpace(fallbackName) ? "Unnamed" : fallbackName.Trim();
        }

        private static string GetStableInternalId(string preferredId, UnityEngine.Object source, string prefix)
        {
            if (!string.IsNullOrWhiteSpace(preferredId))
                return preferredId.Trim();

            string fallbackName = source != null ? source.name : "UNKNOWN";
            return $"{prefix}_{SanitizeKey(fallbackName)}";
        }

        private static string SanitizeKey(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "UNKNOWN";

            var builder = new StringBuilder(value.Length);
            foreach (char character in value.Trim().ToUpperInvariant())
            {
                if (char.IsLetterOrDigit(character))
                    builder.Append(character);
                else
                    builder.Append('_');
            }

            return builder.ToString();
        }

#if UNITY_EDITOR
        [ContextMenu("Refresh ScriptableObject Lists From AssetDatabase")]
        private void RefreshScriptableObjectListsFromAssetDatabase()
        {
            monsterAssets = FindAssetsByType<MonsterData>();
            skillAssets = FindAssetsByType<SkillData>();
            materialAssets = FindAssetsByType<MaterialData>();
            soulStoneAssets = FindAssetsByType<SoulStoneData>();

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"[ScriptableObjectDatabaseSeeder] Refreshed lists. Monsters: {monsterAssets.Count}, Skills: {skillAssets.Count}, Materials: {materialAssets.Count}, SoulStones: {soulStoneAssets.Count}");
        }

        private static List<T> FindAssetsByType<T>() where T : UnityEngine.Object
        {
            var assets = new List<T>();
            string[] guids = UnityEditor.AssetDatabase.FindAssets($"t:{typeof(T).Name}");

            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                T asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
                if (asset != null && !assets.Contains(asset))
                    assets.Add(asset);
            }

            return assets;
        }
#endif
    }

    [Serializable]
    public class ShopBundleSeedData
    {
        public string internalId;
        public string displayName;
        public string costCurrency;
        public int costAmount;
        public string rewardType;
        public int rewardAmount;
        public bool isF2PFriendly = true;

        public ShopBundleDbModel ToDbModel()
        {
            return new ShopBundleDbModel
            {
                InternalId = !string.IsNullOrWhiteSpace(internalId) ? internalId.Trim() : $"SHOP_BUNDLE_{Sanitize(displayName)}",
                DisplayName = !string.IsNullOrWhiteSpace(displayName) ? displayName.Trim() : "Unnamed Bundle",
                CostCurrency = !string.IsNullOrWhiteSpace(costCurrency) ? costCurrency.Trim() : "Unknown",
                CostAmount = Math.Max(0, costAmount),
                RewardType = !string.IsNullOrWhiteSpace(rewardType) ? rewardType.Trim() : "Unknown",
                RewardAmount = Math.Max(0, rewardAmount),
                IsF2PFriendly = isF2PFriendly
            };
        }

        private static string Sanitize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "UNKNOWN";

            var builder = new StringBuilder(value.Length);
            foreach (char character in value.Trim().ToUpperInvariant())
            {
                if (char.IsLetterOrDigit(character))
                    builder.Append(character);
                else
                    builder.Append('_');
            }

            return builder.ToString();
        }
    }
}
