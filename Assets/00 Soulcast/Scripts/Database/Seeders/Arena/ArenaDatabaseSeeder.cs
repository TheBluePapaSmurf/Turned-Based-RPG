using System;
using System.Collections.Generic;
using SQLite;
using Soulcast.Database.Models;
using Soulcast.Database.Models.Arena;
using Soulcast.Database.Repositories;
using Soulcast.Database.Repositories.Arena;
using UnityEngine;

namespace Soulcast.Database.Seeders.Arena
{
    public class ArenaDatabaseSeeder : MonoBehaviour
    {
        public const string BronzeI = "ARENA_RANK_BRONZE_I";
        public const string BronzeII = "ARENA_RANK_BRONZE_II";
        public const string SilverI = "ARENA_RANK_SILVER_I";
        public const string SilverII = "ARENA_RANK_SILVER_II";
        public const string GoldI = "ARENA_RANK_GOLD_I";
        public const string GoldII = "ARENA_RANK_GOLD_II";

        public void SeedDatabase(SoulCastersDatabase database = null)
        {
            SoulCastersDatabase db = database ?? SoulCastersDatabase.Instance;
            if (!db.IsInitialized)
                db.InitDatabase();

            SQLiteConnection connection = db.GetOpenConnection();
            var monsterRepository = new MonsterRepository(connection);
            var teamRepository = new ArenaNpcTeamRepository(connection);
            var rankRepository = new ArenaRankTierRepository(connection);
            var rewardRepository = new ArenaRewardRepository(connection);

            List<MonsterDbModel> monsters = monsterRepository.GetAll();
            if (monsters.Count == 0)
            {
                Debug.LogWarning("[ArenaDatabaseSeeder] Monsters table is empty. Seeding Arena NPC teams with TODO monster ids. Seed Monsters first for real references.");
            }

            int rankCount = 0;
            int teamCount = 0;
            int memberCount = 0;
            int rewardCount = 0;

            connection.RunInTransaction(() =>
            {
                rankCount = SeedRankTiers(rankRepository);
                (teamCount, memberCount) = SeedNpcTeams(teamRepository, monsters);
                rewardCount = SeedRewards(rewardRepository);
            });

            Debug.Log($"[ArenaDatabaseSeeder] Arena seed complete. RankTiers: {rankCount}, NpcTeams: {teamCount}, Members: {memberCount}, Rewards: {rewardCount}");
        }

        private int SeedRankTiers(ArenaRankTierRepository repository)
        {
            var tiers = new List<ArenaRankTierDbModel>
            {
                CreateRankTier(BronzeI, "Bronze I", 0, 999, 10),
                CreateRankTier(BronzeII, "Bronze II", 1000, 1199, 20),
                CreateRankTier(SilverI, "Silver I", 1200, 1399, 30),
                CreateRankTier(SilverII, "Silver II", 1400, 1599, 40),
                CreateRankTier(GoldI, "Gold I", 1600, 1899, 50),
                CreateRankTier(GoldII, "Gold II", 1900, int.MaxValue, 60)
            };

            foreach (ArenaRankTierDbModel tier in tiers)
                repository.Upsert(tier);

            Debug.Log($"[ArenaDatabaseSeeder] Seeded {tiers.Count} arena rank tiers.");
            return tiers.Count;
        }

        private (int teamCount, int memberCount) SeedNpcTeams(ArenaNpcTeamRepository repository, List<MonsterDbModel> monsters)
        {
            var teams = new List<ArenaNpcTeamSeed>
            {
                new ArenaNpcTeamSeed(
                    "ARENA_NPC_TEAM_BRONZE_RUSTY_SPIRITS",
                    "Rusty Spirits",
                    BronzeI,
                    820,
                    false,
                    new[]
                    {
                        CreateMember(0, GetMonsterInternalId(monsters, 0, "TODO_MONSTER_BRONZE_SLOT_0"), 8, 0, 1, "RUNE_PRESET_STARTER_ATTACK", "Balanced"),
                        CreateMember(1, GetMonsterInternalId(monsters, 1, "TODO_MONSTER_BRONZE_SLOT_1"), 8, 0, 1, "RUNE_PRESET_STARTER_DEFENSE", "Defensive"),
                        CreateMember(2, GetMonsterInternalId(monsters, 2, "TODO_MONSTER_BRONZE_SLOT_2"), 9, 0, 2, "RUNE_PRESET_STARTER_SPEED", "Aggressive")
                    }),
                new ArenaNpcTeamSeed(
                    "ARENA_NPC_TEAM_BRONZE_GATEKEEPERS",
                    "Bronze Gatekeepers",
                    BronzeII,
                    1080,
                    true,
                    new[]
                    {
                        CreateMember(0, GetMonsterInternalId(monsters, 3, "TODO_MONSTER_BRONZE_BOSS_SLOT_0"), 12, 0, 2, "RUNE_PRESET_BRONZE_ATTACK", "Aggressive"),
                        CreateMember(1, GetMonsterInternalId(monsters, 4, "TODO_MONSTER_BRONZE_BOSS_SLOT_1"), 12, 0, 2, "RUNE_PRESET_BRONZE_GUARD", "Defensive"),
                        CreateMember(2, GetMonsterInternalId(monsters, 5, "TODO_MONSTER_BRONZE_BOSS_SLOT_2"), 13, 1, 2, "RUNE_PRESET_BRONZE_SUPPORT", "Support")
                    }),
                new ArenaNpcTeamSeed(
                    "ARENA_NPC_TEAM_SILVER_MOON_SENTINELS",
                    "Moon Sentinels",
                    SilverI,
                    1360,
                    false,
                    new[]
                    {
                        CreateMember(0, GetMonsterInternalId(monsters, 6, "TODO_MONSTER_SILVER_SLOT_0"), 18, 1, 3, "RUNE_PRESET_SILVER_SWIFT", "Aggressive"),
                        CreateMember(1, GetMonsterInternalId(monsters, 7, "TODO_MONSTER_SILVER_SLOT_1"), 17, 1, 3, "RUNE_PRESET_SILVER_SHIELD", "Defensive"),
                        CreateMember(2, GetMonsterInternalId(monsters, 8, "TODO_MONSTER_SILVER_SLOT_2"), 18, 1, 3, "RUNE_PRESET_SILVER_FOCUS", "Debuffer"),
                        CreateMember(3, GetMonsterInternalId(monsters, 9, "TODO_MONSTER_SILVER_SLOT_3"), 16, 0, 3, "RUNE_PRESET_SILVER_ENERGY", "Support")
                    }),
                new ArenaNpcTeamSeed(
                    "ARENA_NPC_TEAM_SILVER_STARBREAKERS",
                    "Starbreakers",
                    SilverII,
                    1540,
                    true,
                    new[]
                    {
                        CreateMember(0, GetMonsterInternalId(monsters, 10, "TODO_MONSTER_SILVER_BOSS_SLOT_0"), 22, 1, 3, "RUNE_PRESET_SILVER_FATAL", "Aggressive"),
                        CreateMember(1, GetMonsterInternalId(monsters, 11, "TODO_MONSTER_SILVER_BOSS_SLOT_1"), 22, 1, 3, "RUNE_PRESET_SILVER_GUARD", "Defensive"),
                        CreateMember(2, GetMonsterInternalId(monsters, 12, "TODO_MONSTER_SILVER_BOSS_SLOT_2"), 23, 1, 4, "RUNE_PRESET_SILVER_CONTROL", "Debuffer"),
                        CreateMember(3, GetMonsterInternalId(monsters, 13, "TODO_MONSTER_SILVER_BOSS_SLOT_3"), 21, 1, 3, "RUNE_PRESET_SILVER_HEAL", "Support")
                    }),
                new ArenaNpcTeamSeed(
                    "ARENA_NPC_TEAM_GOLD_ECLIPSE_COURT",
                    "Eclipse Court",
                    GoldI,
                    1840,
                    false,
                    new[]
                    {
                        CreateMember(0, GetMonsterInternalId(monsters, 14, "TODO_MONSTER_GOLD_SLOT_0"), 30, 2, 4, "RUNE_PRESET_GOLD_RAGE", "Aggressive"),
                        CreateMember(1, GetMonsterInternalId(monsters, 15, "TODO_MONSTER_GOLD_SLOT_1"), 29, 2, 4, "RUNE_PRESET_GOLD_SHIELD", "Defensive"),
                        CreateMember(2, GetMonsterInternalId(monsters, 16, "TODO_MONSTER_GOLD_SLOT_2"), 30, 2, 4, "RUNE_PRESET_GOLD_DESPAIR", "Debuffer"),
                        CreateMember(3, GetMonsterInternalId(monsters, 17, "TODO_MONSTER_GOLD_SLOT_3"), 28, 1, 4, "RUNE_PRESET_GOLD_WILL", "Support")
                    }),
                new ArenaNpcTeamSeed(
                    "ARENA_NPC_TEAM_GOLD_CROWNED_LEGENDS",
                    "Crowned Legends",
                    GoldII,
                    2200,
                    true,
                    new[]
                    {
                        CreateMember(0, GetMonsterInternalId(monsters, 18, "TODO_MONSTER_GOLD_BOSS_SLOT_0"), 40, 2, 5, "RUNE_PRESET_GOLD_FATAL", "Aggressive"),
                        CreateMember(1, GetMonsterInternalId(monsters, 19, "TODO_MONSTER_GOLD_BOSS_SLOT_1"), 40, 2, 5, "RUNE_PRESET_GOLD_GUARD", "Defensive"),
                        CreateMember(2, GetMonsterInternalId(monsters, 20, "TODO_MONSTER_GOLD_BOSS_SLOT_2"), 40, 2, 5, "RUNE_PRESET_GOLD_FOCUS", "Debuffer"),
                        CreateMember(3, GetMonsterInternalId(monsters, 21, "TODO_MONSTER_GOLD_BOSS_SLOT_3"), 40, 2, 5, "RUNE_PRESET_GOLD_ENERGY", "Support")
                    })
            };

            int memberCount = 0;
            foreach (ArenaNpcTeamSeed team in teams)
            {
                repository.UpsertTeam(team.ToTeamModel());
                foreach (ArenaNpcTeamMemberDbModel member in team.Members)
                {
                    repository.UpsertMember(member);
                    memberCount++;
                }
            }

            Debug.Log($"[ArenaDatabaseSeeder] Seeded {teams.Count} NPC teams with {memberCount} members.");
            return (teams.Count, memberCount);
        }

        private int SeedRewards(ArenaRewardRepository repository)
        {
            var rewards = new List<ArenaRewardTableDbModel>
            {
                CreateReward("ARENA_REWARD_BRONZE_I_DAILY_COINS", BronzeI, "Currency", "SoulCoins", 500, "Daily"),
                CreateReward("ARENA_REWARD_BRONZE_II_DAILY_COINS", BronzeII, "Currency", "SoulCoins", 750, "Daily"),
                CreateReward("ARENA_REWARD_SILVER_I_DAILY_COINS", SilverI, "Currency", "SoulCoins", 1000, "Daily"),
                CreateReward("ARENA_REWARD_SILVER_II_DAILY_COINS", SilverII, "Currency", "SoulCoins", 1250, "Daily"),
                CreateReward("ARENA_REWARD_GOLD_I_DAILY_COINS", GoldI, "Currency", "SoulCoins", 1750, "Daily"),
                CreateReward("ARENA_REWARD_GOLD_II_DAILY_COINS", GoldII, "Currency", "SoulCoins", 2500, "Daily"),

                CreateReward("ARENA_REWARD_BRONZE_WEEKLY_CRYSTALS", BronzeII, "Currency", "Crystals", 25, "Weekly"),
                CreateReward("ARENA_REWARD_SILVER_WEEKLY_CRYSTALS", SilverII, "Currency", "Crystals", 50, "Weekly"),
                CreateReward("ARENA_REWARD_GOLD_WEEKLY_CRYSTALS", GoldII, "Currency", "Crystals", 100, "Weekly"),

                CreateReward("ARENA_REWARD_FIRST_SILVER_NORMAL_STONE", SilverI, "Item", "SOULSTONE_Normal_NormalSoulStone", 1, "FirstTimeRankUp"),
                CreateReward("ARENA_REWARD_FIRST_GOLD_MYTHICAL_STONE", GoldI, "Item", "SOULSTONE_Mythical_MythicalSoulStone", 1, "FirstTimeRankUp")
            };

            foreach (ArenaRewardTableDbModel reward in rewards)
                repository.Upsert(reward);

            Debug.Log($"[ArenaDatabaseSeeder] Seeded {rewards.Count} arena rewards.");
            return rewards.Count;
        }

        private static ArenaRankTierDbModel CreateRankTier(string internalId, string displayName, int minArenaPoints, int maxArenaPoints, int sortOrder)
        {
            return new ArenaRankTierDbModel
            {
                InternalId = internalId,
                DisplayName = displayName,
                MinArenaPoints = minArenaPoints,
                MaxArenaPoints = maxArenaPoints,
                SortOrder = sortOrder
            };
        }

        private static ArenaNpcTeamMemberDbModel CreateMember(int slotIndex, string monsterInternalId, int level, int evolutionStage, int stars, string runePresetInternalId, string aiBehaviorType)
        {
            return new ArenaNpcTeamMemberDbModel
            {
                SlotIndex = slotIndex,
                MonsterInternalId = monsterInternalId,
                Level = level,
                EvolutionStage = evolutionStage,
                Stars = stars,
                RunePresetInternalId = runePresetInternalId,
                AiBehaviorType = aiBehaviorType
            };
        }

        private static ArenaRewardTableDbModel CreateReward(string internalId, string rankTierInternalId, string rewardType, string rewardInternalId, int amount, string claimType)
        {
            return new ArenaRewardTableDbModel
            {
                InternalId = internalId,
                RankTierInternalId = rankTierInternalId,
                RewardType = rewardType,
                RewardInternalId = rewardInternalId,
                Amount = amount,
                ClaimType = claimType
            };
        }

        private static string GetMonsterInternalId(IReadOnlyList<MonsterDbModel> monsters, int index, string fallbackInternalId)
        {
            if (monsters == null || monsters.Count == 0)
            {
                // TODO: Replace fallback ids by real Monster.InternalId values once the Monsters table is seeded.
                return fallbackInternalId;
            }

            int safeIndex = Math.Abs(index) % monsters.Count;
            return monsters[safeIndex].InternalId;
        }

        private class ArenaNpcTeamSeed
        {
            public ArenaNpcTeamSeed(string internalId, string displayName, string rankTierInternalId, int teamPower, bool isBossTeam, IEnumerable<ArenaNpcTeamMemberDbModel> members)
            {
                InternalId = internalId;
                DisplayName = displayName;
                RankTierInternalId = rankTierInternalId;
                TeamPower = teamPower;
                IsBossTeam = isBossTeam;
                Members = new List<ArenaNpcTeamMemberDbModel>(members);

                foreach (ArenaNpcTeamMemberDbModel member in Members)
                    member.TeamInternalId = internalId;
            }

            public string InternalId { get; }
            public string DisplayName { get; }
            public string RankTierInternalId { get; }
            public int TeamPower { get; }
            public bool IsBossTeam { get; }
            public List<ArenaNpcTeamMemberDbModel> Members { get; }

            public ArenaNpcTeamDbModel ToTeamModel()
            {
                return new ArenaNpcTeamDbModel
                {
                    InternalId = InternalId,
                    DisplayName = DisplayName,
                    RankTierInternalId = RankTierInternalId,
                    TeamPower = TeamPower,
                    IsBossTeam = IsBossTeam
                };
            }
        }
    }
}
