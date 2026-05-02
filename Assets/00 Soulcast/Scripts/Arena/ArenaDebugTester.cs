using System.Collections.Generic;
using System.Linq;
using Soulcast.Arena.Save;
using Soulcast.Database;
using Soulcast.Database.Models;
using Soulcast.Database.Models.Arena;
using Soulcast.Database.Repositories;
using Soulcast.Database.Repositories.Arena;
using Soulcast.Database.Seeders.Arena;
using UnityEngine;

namespace Soulcast.Arena
{
    public class ArenaDebugTester : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ArenaDatabaseSeeder arenaDatabaseSeeder;

        [Header("Debug Flow")]
        [SerializeField] private bool runOnStart = true;
        [SerializeField] private int testWinPoints = 25;
        [SerializeField] private int maxTeamsToLog = 3;

        private void Start()
        {
            if (runOnStart)
                RunDebugTest();
        }

        [ContextMenu("Run Arena Debug Test")]
        public void RunDebugTest()
        {
            SoulCastersDatabase database = SoulCastersDatabase.Instance;
            database.InitDatabase();

            if (arenaDatabaseSeeder == null)
                arenaDatabaseSeeder = GetComponent<ArenaDatabaseSeeder>();

            if (arenaDatabaseSeeder == null)
                arenaDatabaseSeeder = gameObject.AddComponent<ArenaDatabaseSeeder>();

            arenaDatabaseSeeder.SeedDatabase(database);

            var arenaSaveService = new ArenaSaveService();
            ArenaPlayerSaveData saveData = arenaSaveService.LoadArenaSave();
            var arenaService = new ArenaService(database, arenaSaveService);

            LogRankTiers(database);
            List<ArenaNpcTeamWithMembers> teams = LogNpcTeams(arenaService);
            SetExampleDefenseTeam(database, arenaService);

            string opponentTeamInternalId = teams.Count > 0 ? teams[0].Team.InternalId : "ARENA_NPC_TEAM_BRONZE_RUSTY_SPIRITS";
            arenaService.RegisterBattleResult(opponentTeamInternalId, true, testWinPoints);

            ArenaRankTierDbModel currentRank = arenaService.GetCurrentRankTier();
            Debug.Log($"[ArenaDebugTester] Test win registered vs {opponentTeamInternalId}.");
            Debug.Log($"[ArenaDebugTester] Arena points: {arenaService.GetPlayerArenaPoints()}");
            Debug.Log($"[ArenaDebugTester] Current rank: {(currentRank != null ? currentRank.DisplayName : saveData.CurrentRankTierInternalId)}");
            Debug.Log($"[ArenaDebugTester] Battle history entries: {arenaService.GetBattleHistory().Count}");
        }

        private static void LogRankTiers(SoulCastersDatabase database)
        {
            var rankRepository = new ArenaRankTierRepository(database.GetOpenConnection());
            List<ArenaRankTierDbModel> ranks = rankRepository.GetAll();

            Debug.Log($"[ArenaDebugTester] Rank tiers: {ranks.Count}");
            foreach (ArenaRankTierDbModel rank in ranks)
            {
                Debug.Log($"[ArenaDebugTester] Rank: {rank.DisplayName} ({rank.InternalId}) {rank.MinArenaPoints}-{rank.MaxArenaPoints}");
            }
        }

        private List<ArenaNpcTeamWithMembers> LogNpcTeams(ArenaService arenaService)
        {
            List<ArenaNpcTeamWithMembers> teams = arenaService.GetAvailableNpcTeams();

            Debug.Log($"[ArenaDebugTester] NPC teams available: {teams.Count}");
            foreach (ArenaNpcTeamWithMembers team in teams.Take(Mathf.Max(0, maxTeamsToLog)))
            {
                Debug.Log($"[ArenaDebugTester] Team: {team.Team.DisplayName} ({team.Team.InternalId}) Power: {team.Team.TeamPower}, Members: {team.Members.Count}");

                foreach (ArenaNpcTeamMemberDbModel member in team.Members)
                {
                    Debug.Log($"[ArenaDebugTester]  Slot {member.SlotIndex}: {member.MonsterInternalId}, Lvl {member.Level}, Stars {member.Stars}, AI {member.AiBehaviorType}");
                }
            }

            return teams;
        }

        private static void SetExampleDefenseTeam(SoulCastersDatabase database, ArenaService arenaService)
        {
            var monsterRepository = new MonsterRepository(database.GetOpenConnection());
            List<string> monsterInternalIds = monsterRepository.GetAll()
                .Take(4)
                .Select(monster => monster.InternalId)
                .ToList();

            if (monsterInternalIds.Count == 0)
            {
                // TODO: Replace these with real Monster.InternalId values after seeding Monsters.
                monsterInternalIds.Add("TODO_PLAYER_DEFENSE_MONSTER_0");
                monsterInternalIds.Add("TODO_PLAYER_DEFENSE_MONSTER_1");
                monsterInternalIds.Add("TODO_PLAYER_DEFENSE_MONSTER_2");
            }

            arenaService.SetPlayerDefenseTeam(monsterInternalIds);
            Debug.Log($"[ArenaDebugTester] Set example defense team: {string.Join(", ", monsterInternalIds)}");
        }
    }
}
