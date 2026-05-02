using System;
using System.Collections.Generic;
using System.Linq;
using SQLite;
using Soulcast.Database.Models.Arena;
using UnityEngine;

namespace Soulcast.Database.Repositories.Arena
{
    public class ArenaNpcTeamRepository
    {
        private readonly SQLiteConnection connection;

        public ArenaNpcTeamRepository(SQLiteConnection connection)
        {
            this.connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }

        public List<ArenaNpcTeamDbModel> GetAllTeams()
        {
            return connection.Table<ArenaNpcTeamDbModel>()
                .ToList()
                .OrderBy(team => team.TeamPower)
                .ThenBy(team => team.DisplayName)
                .ToList();
        }

        public ArenaNpcTeamDbModel GetTeamByInternalId(string internalId)
        {
            if (string.IsNullOrWhiteSpace(internalId))
                return null;

            return connection.Table<ArenaNpcTeamDbModel>()
                .FirstOrDefault(team => team.InternalId == internalId);
        }

        public List<ArenaNpcTeamDbModel> GetTeamsByRankTier(string rankTierInternalId)
        {
            if (string.IsNullOrWhiteSpace(rankTierInternalId))
                return new List<ArenaNpcTeamDbModel>();

            return connection.Table<ArenaNpcTeamDbModel>()
                .Where(team => team.RankTierInternalId == rankTierInternalId)
                .ToList();
        }

        public List<ArenaNpcTeamMemberDbModel> GetMembersForTeam(string teamInternalId)
        {
            if (string.IsNullOrWhiteSpace(teamInternalId))
                return new List<ArenaNpcTeamMemberDbModel>();

            return connection.Table<ArenaNpcTeamMemberDbModel>()
                .Where(member => member.TeamInternalId == teamInternalId)
                .ToList()
                .OrderBy(member => member.SlotIndex)
                .ToList();
        }

        public List<ArenaNpcTeamWithMembers> GetAllTeamsWithMembers()
        {
            List<ArenaNpcTeamDbModel> teams = GetAllTeams();
            var result = new List<ArenaNpcTeamWithMembers>(teams.Count);

            foreach (ArenaNpcTeamDbModel team in teams)
            {
                result.Add(new ArenaNpcTeamWithMembers
                {
                    Team = team,
                    Members = GetMembersForTeam(team.InternalId)
                });
            }

            return result;
        }

        public void UpsertTeam(ArenaNpcTeamDbModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (string.IsNullOrWhiteSpace(model.InternalId))
            {
                Debug.LogWarning("[ArenaNpcTeamRepository] Skipped NPC team with empty InternalId.");
                return;
            }

            ArenaNpcTeamDbModel existing = GetTeamByInternalId(model.InternalId);
            if (existing == null)
            {
                model.Id = 0;
                connection.Insert(model);
                return;
            }

            model.Id = existing.Id;
            connection.Update(model);
        }

        public void UpsertMember(ArenaNpcTeamMemberDbModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (string.IsNullOrWhiteSpace(model.TeamInternalId))
            {
                Debug.LogWarning("[ArenaNpcTeamRepository] Skipped NPC team member with empty TeamInternalId.");
                return;
            }

            ArenaNpcTeamMemberDbModel existing = connection.Table<ArenaNpcTeamMemberDbModel>()
                .FirstOrDefault(member => member.TeamInternalId == model.TeamInternalId && member.SlotIndex == model.SlotIndex);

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

    public class ArenaNpcTeamWithMembers
    {
        public ArenaNpcTeamDbModel Team { get; set; }
        public List<ArenaNpcTeamMemberDbModel> Members { get; set; } = new List<ArenaNpcTeamMemberDbModel>();
    }
}
