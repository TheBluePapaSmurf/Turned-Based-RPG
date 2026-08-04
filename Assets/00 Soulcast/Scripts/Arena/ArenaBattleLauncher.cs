using System.Collections.Generic;
using UnityEngine;
using Soulcast.Arena.UI.Data;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Managers;
using Soulcast.Combat.Monsters;
using Soulcast.Inventory;

namespace Soulcast.Arena
{
    public class ArenaBattleLauncher : MonoBehaviour
    {
        private const int RequiredTeamSize = GameConstants.Combat.MaxTeamSize;

        [Header("Scene")]
        [SerializeField] private string arenaSceneName = GameStrings.SceneNames.Arena;

        [Header("References")]
        [SerializeField] private InventoryManager inventoryManager;

        [Header("Enemy")]
        [SerializeField] private int arenaEnemyChapterId = 1;
        [SerializeField] private int bossMonsterIndex = 0;

        [Header("Player Team")]
        [SerializeField] private bool updatePlayerTeamManager = true;

        public bool LaunchArenaBattle(ArenaRivalTeamUiData rivalTeam, IReadOnlyList<ArenaMonsterUiData> selectedPlayerMonsters)
        {
            if (rivalTeam == null)
            {
                Debug.LogError("[ArenaBattleLauncher] Cannot launch Arena battle without a selected rival team.");
                return false;
            }

            if (selectedPlayerMonsters == null || selectedPlayerMonsters.Count != RequiredTeamSize)
            {
                Debug.LogError($"[ArenaBattleLauncher] Player team must contain exactly {RequiredTeamSize} monsters.");
                return false;
            }

            InventoryManager resolvedInventoryManager = inventoryManager != null
                ? inventoryManager
                : InventoryManager.Instance;

            if (resolvedInventoryManager == null)
            {
                Debug.LogError("[ArenaBattleLauncher] InventoryManager not found. Cannot resolve selected player monsters.");
                return false;
            }

            List<MonsterInstance> playerTeam = BuildPlayerTeam(resolvedInventoryManager, selectedPlayerMonsters);
            List<MonsterInstance> enemyTeam = BuildEnemyTeam(resolvedInventoryManager, rivalTeam);

            if (playerTeam.Count != RequiredTeamSize)
            {
                Debug.LogError($"[ArenaBattleLauncher] Resolved player team has {playerTeam.Count} monsters instead of {RequiredTeamSize}.");
                return false;
            }

            if (enemyTeam.Count == 0)
            {
                Debug.LogError($"[ArenaBattleLauncher] Rival team '{rivalTeam.TeamName}' has no valid monsters.");
                return false;
            }

            if (updatePlayerTeamManager && PlayerTeamManager.Instance != null)
                PlayerTeamManager.Instance.SetActiveTeam(playerTeam);

            int resolvedBossIndex = rivalTeam.IsBossTeam
                ? Mathf.Clamp(bossMonsterIndex, 0, enemyTeam.Count - 1)
                : 0;

            CombatTransitionManager.Instance.InitiateCombatInScene(
                playerTeam,
                enemyTeam,
                arenaSceneName,
                isBossBattle: rivalTeam.IsBossTeam,
                bossIndex: resolvedBossIndex);

            Debug.Log($"[ArenaBattleLauncher] Loading '{arenaSceneName}' for Arena battle: PlayerTeam={playerTeam.Count}, Rival='{rivalTeam.TeamName}', EnemyTeam={enemyTeam.Count}.");
            return true;
        }

        private List<MonsterInstance> BuildPlayerTeam(InventoryManager inventoryManager, IReadOnlyList<ArenaMonsterUiData> selectedPlayerMonsters)
        {
            List<MonsterInstance> playerTeam = new List<MonsterInstance>();

            foreach (ArenaMonsterUiData selectedMonster in selectedPlayerMonsters)
            {
                if (selectedMonster == null || string.IsNullOrEmpty(selectedMonster.InternalId))
                    continue;

                MonsterInstance monster = inventoryManager.GetMonsterByInstanceId(selectedMonster.InternalId);
                if (monster == null)
                {
                    Debug.LogWarning($"[ArenaBattleLauncher] Player monster instance '{selectedMonster.InternalId}' was not found in InventoryManager.");
                    continue;
                }

                playerTeam.Add(monster);
            }

            return playerTeam;
        }

        private List<MonsterInstance> BuildEnemyTeam(InventoryManager inventoryManager, ArenaRivalTeamUiData rivalTeam)
        {
            List<MonsterInstance> enemyTeam = new List<MonsterInstance>();
            List<ArenaMonsterUiData> rivalMonsters = rivalTeam.MonsterPreviews;

            for (int i = 0; i < rivalMonsters.Count && i < RequiredTeamSize; i++)
            {
                ArenaMonsterUiData rivalMonster = rivalMonsters[i];
                if (rivalMonster == null)
                    continue;

                MonsterData monsterData = ResolveMonsterData(inventoryManager, rivalMonster);
                if (monsterData == null)
                {
                    Debug.LogWarning($"[ArenaBattleLauncher] Rival monster '{rivalMonster.DisplayName}' could not be resolved to MonsterData.");
                    continue;
                }

                int level = Mathf.Max(GameConstants.Leveling.MinLevel, rivalMonster.Level);
                int stars = Mathf.Clamp(
                    rivalMonster.RarityStars,
                    GameConstants.Stars.MinStars,
                    GameConstants.Stars.MaxStars);
                int evolutionStage = Mathf.Clamp(
                    rivalMonster.EvolutionStage,
                    GameConstants.Evolution.MinEvolutionLevel,
                    monsterData.MaxEvolutionStages);

                enemyTeam.Add(new MonsterInstance(
                    monsterData,
                    level,
                    stars,
                    isEnemy: true,
                    chapterId: Mathf.Max(1, arenaEnemyChapterId),
                    evolutionStage: evolutionStage));
            }

            return enemyTeam;
        }

        private MonsterData ResolveMonsterData(InventoryManager inventoryManager, ArenaMonsterUiData monster)
        {
            if (monster.MonsterData != null)
                return monster.MonsterData;

            if (inventoryManager != null &&
                inventoryManager.MonsterDatabase != null &&
                !string.IsNullOrEmpty(monster.InternalId))
            {
                return inventoryManager.MonsterDatabase.GetMonsterById(monster.InternalId);
            }

            return null;
        }

        private void OnValidate()
        {
            arenaEnemyChapterId = Mathf.Max(GameConstants.Leveling.MinLevel, arenaEnemyChapterId);
            bossMonsterIndex = Mathf.Max(GameConstants.Evolution.MinEvolutionLevel, bossMonsterIndex);
        }
    }
}
