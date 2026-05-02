using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Arena.Save
{
    public class ArenaSaveService
    {
        public const string SaveKey = "ArenaPlayerSaveData";
        private const string SaveFileName = "GameSave.es3";
        private const int DefaultArenaPoints = 1000;
        private const int MaxBattleHistoryEntries = 20;

        private ArenaPlayerSaveData cachedData;

        public ArenaPlayerSaveData CurrentData => cachedData ?? LoadArenaSave();

        public ArenaPlayerSaveData LoadArenaSave()
        {
            if (ES3.KeyExists(SaveKey, SaveFileName))
            {
                cachedData = ES3.Load<ArenaPlayerSaveData>(SaveKey, SaveFileName);
                if (cachedData == null)
                    cachedData = ArenaPlayerSaveData.CreateDefault();

                EnsureValidSaveData(cachedData);
                Debug.Log($"[ArenaSaveService] Loaded arena save. Points: {cachedData.ArenaPoints}, Wins: {cachedData.Wins}, Losses: {cachedData.Losses}");
                return cachedData;
            }

            cachedData = ArenaPlayerSaveData.CreateDefault();
            cachedData.ArenaPoints = DefaultArenaPoints;
            SaveArenaSave();
            Debug.Log("[ArenaSaveService] No arena save found. Created default arena save.");
            return cachedData;
        }

        public void SaveArenaSave()
        {
            EnsureValidSaveData(CurrentData);
            ES3.Save(SaveKey, CurrentData, SaveFileName);
            Debug.Log($"[ArenaSaveService] Saved arena data. Points: {CurrentData.ArenaPoints}, History: {CurrentData.BattleHistory.Count}");
        }

        public void SetDefenseTeam(List<string> monsterInternalIds)
        {
            ArenaPlayerSaveData data = CurrentData;
            data.PlayerDefenseTeamId = string.IsNullOrWhiteSpace(data.PlayerDefenseTeamId)
                ? "PLAYER_DEFENSE_TEAM_LOCAL"
                : data.PlayerDefenseTeamId;

            data.DefenseMonsterInternalIds = monsterInternalIds != null
                ? new List<string>(monsterInternalIds)
                : new List<string>();

            SaveArenaSave();
            Debug.Log($"[ArenaSaveService] Defense team set with {data.DefenseMonsterInternalIds.Count} monster ids.");
        }

        public void AddWin(string opponentTeamInternalId, int pointsGained)
        {
            ArenaPlayerSaveData data = CurrentData;
            int pointChange = Mathf.Abs(pointsGained);

            data.Wins++;
            data.ArenaPoints += pointChange;
            AddBattleHistoryEntry(data, opponentTeamInternalId, true, pointChange);
            SaveArenaSave();
        }

        public void AddLoss(string opponentTeamInternalId, int pointsLost)
        {
            ArenaPlayerSaveData data = CurrentData;
            int pointChange = -Mathf.Abs(pointsLost);

            data.Losses++;
            data.ArenaPoints = Mathf.Max(0, data.ArenaPoints + pointChange);
            AddBattleHistoryEntry(data, opponentTeamInternalId, false, pointChange);
            SaveArenaSave();
        }

        public bool ClaimReward(string rewardInternalId)
        {
            if (string.IsNullOrWhiteSpace(rewardInternalId))
                return false;

            ArenaPlayerSaveData data = CurrentData;
            if (data.ClaimedRewardInternalIds.Contains(rewardInternalId))
                return false;

            data.ClaimedRewardInternalIds.Add(rewardInternalId);
            SaveArenaSave();
            Debug.Log($"[ArenaSaveService] Claimed arena reward: {rewardInternalId}");
            return true;
        }

        public bool HasClaimedReward(string rewardInternalId)
        {
            if (string.IsNullOrWhiteSpace(rewardInternalId))
                return false;

            return CurrentData.ClaimedRewardInternalIds.Contains(rewardInternalId);
        }

        public void SetCurrentRankTier(string rankTierInternalId)
        {
            if (string.IsNullOrWhiteSpace(rankTierInternalId))
                return;

            CurrentData.CurrentRankTierInternalId = rankTierInternalId;
            SaveArenaSave();
        }

        private static void AddBattleHistoryEntry(ArenaPlayerSaveData data, string opponentTeamInternalId, bool playerWon, int arenaPointChange)
        {
            data.BattleHistory.Insert(0, new ArenaBattleHistoryEntry
            {
                BattleId = Guid.NewGuid().ToString("N"),
                OpponentTeamInternalId = opponentTeamInternalId,
                PlayerWon = playerWon,
                ArenaPointChange = arenaPointChange,
                BattleDateTime = DateTime.UtcNow.ToString("O")
            });

            while (data.BattleHistory.Count > MaxBattleHistoryEntries)
                data.BattleHistory.RemoveAt(data.BattleHistory.Count - 1);
        }

        private static void EnsureValidSaveData(ArenaPlayerSaveData data)
        {
            if (data == null)
                return;

            if (string.IsNullOrWhiteSpace(data.PlayerDefenseTeamId))
                data.PlayerDefenseTeamId = "PLAYER_DEFENSE_TEAM_LOCAL";

            if (data.DefenseMonsterInternalIds == null)
                data.DefenseMonsterInternalIds = new List<string>();

            if (data.BattleHistory == null)
                data.BattleHistory = new List<ArenaBattleHistoryEntry>();

            if (data.ClaimedRewardInternalIds == null)
                data.ClaimedRewardInternalIds = new List<string>();

            if (data.ArenaPoints < 0)
                data.ArenaPoints = DefaultArenaPoints;

            if (string.IsNullOrWhiteSpace(data.CurrentRankTierInternalId))
                data.CurrentRankTierInternalId = "ARENA_RANK_BRONZE_II";
        }
    }
}
