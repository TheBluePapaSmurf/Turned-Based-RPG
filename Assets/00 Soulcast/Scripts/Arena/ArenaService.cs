using System.Collections.Generic;
using Soulcast.Arena.Save;
using Soulcast.Database;
using Soulcast.Database.Models.Arena;
using Soulcast.Database.Repositories.Arena;
using UnityEngine;

namespace Soulcast.Arena
{
    public class ArenaService
    {
        private readonly SoulCastersDatabase database;
        private readonly ArenaSaveService saveService;
        private readonly ArenaNpcTeamRepository npcTeamRepository;
        private readonly ArenaRankTierRepository rankTierRepository;
        private readonly ArenaRewardRepository rewardRepository;

        public ArenaService(SoulCastersDatabase database = null, ArenaSaveService saveService = null)
        {
            this.database = database ?? SoulCastersDatabase.Instance;
            if (!this.database.IsInitialized)
                this.database.InitDatabase();

            this.saveService = saveService ?? new ArenaSaveService();
            this.saveService.LoadArenaSave();

            npcTeamRepository = new ArenaNpcTeamRepository(this.database.GetOpenConnection());
            rankTierRepository = new ArenaRankTierRepository(this.database.GetOpenConnection());
            rewardRepository = new ArenaRewardRepository(this.database.GetOpenConnection());
        }

        public List<ArenaNpcTeamWithMembers> GetAvailableNpcTeams()
        {
            // TODO: When online async PvP exists, merge backend ghost teams with local NPC fallback teams here.
            return npcTeamRepository.GetAllTeamsWithMembers();
        }

        public List<ArenaRankTierDbModel> GetAllRankTiers()
        {
            return rankTierRepository.GetAll();
        }

        public ArenaRankTierDbModel GetCurrentRankTier()
        {
            ArenaPlayerSaveData saveData = saveService.CurrentData;
            ArenaRankTierDbModel tier = rankTierRepository.GetTierForPoints(saveData.ArenaPoints);

            if (tier == null && !string.IsNullOrWhiteSpace(saveData.CurrentRankTierInternalId))
                tier = rankTierRepository.GetByInternalId(saveData.CurrentRankTierInternalId);

            if (tier != null && saveData.CurrentRankTierInternalId != tier.InternalId)
                saveService.SetCurrentRankTier(tier.InternalId);

            return tier;
        }

        public List<ArenaRewardTableDbModel> GetRewardsForCurrentRank()
        {
            ArenaRankTierDbModel currentRank = GetCurrentRankTier();
            if (currentRank == null)
                return new List<ArenaRewardTableDbModel>();

            return rewardRepository.GetByRankTier(currentRank.InternalId);
        }

        public void SetPlayerDefenseTeam(List<string> monsterInternalIds)
        {
            saveService.SetDefenseTeam(monsterInternalIds);
        }

        public void RegisterBattleResult(string opponentTeamInternalId, bool playerWon, int pointsGained = 20, int pointsLost = 10)
        {
            // TODO: Later, enqueue or submit this battle result to PlayFab/Firebase/backend when online sync is introduced.
            if (playerWon)
                saveService.AddWin(opponentTeamInternalId, pointsGained);
            else
                saveService.AddLoss(opponentTeamInternalId, pointsLost);

            GetCurrentRankTier();
        }

        public int GetPlayerArenaPoints()
        {
            return saveService.CurrentData.ArenaPoints;
        }

        public List<ArenaBattleHistoryEntry> GetBattleHistory()
        {
            return new List<ArenaBattleHistoryEntry>(saveService.CurrentData.BattleHistory);
        }

        public bool ClaimReward(string rewardInternalId)
        {
            // TODO: Grant actual inventory/currency through your reward pipeline, then persist the claim here.
            return saveService.ClaimReward(rewardInternalId);
        }

        public bool HasClaimedReward(string rewardInternalId)
        {
            return saveService.HasClaimedReward(rewardInternalId);
        }

        public void LogDebugSnapshot()
        {
            ArenaRankTierDbModel rank = GetCurrentRankTier();
            Debug.Log($"[ArenaService] Points: {GetPlayerArenaPoints()}, Rank: {(rank != null ? rank.DisplayName : "Unknown")}, History: {GetBattleHistory().Count}");
        }
    }
}
