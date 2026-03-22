using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Soulcast.Combat.Monsters;
using Soulcast.SaveSystem;

namespace Soulcast.Combat.Managers
{
    [DefaultExecutionOrder(-150)]
    public class PlayerTeamManager : MonoBehaviour
    {
        private static PlayerTeamManager instance;
        public static PlayerTeamManager Instance => instance;
        
        public static event Action<List<MonsterInstance>> OnTeamChanged;
        
        [SerializeField] private int maxTeamSize = 4;
        
        private List<string> activeTeamMonsterIds = new List<string>();
        
        public int MaxTeamSize => maxTeamSize;
        
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("[PlayerTeamManager] Multiple instances detected! Destroying duplicate.");
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[PlayerTeamManager] Instance created and registered as DontDestroyOnLoad");
            
            RegisterWithSaveSystem();
            Soulcast.Inventory.InventoryManager.OnInventoryLoaded += RefreshTeamFromInventory;
        }
        
        private void Start()
        {
            Debug.Log($"[PlayerTeamManager] Start - Team has {activeTeamMonsterIds.Count} monster(s)");
            RefreshTeamFromInventory();
        }
        
        /// <summary>
        /// Subscribes to save system events for post-load rebuilding and new game resets.
        /// </summary>
        private void RegisterWithSaveSystem()
        {
            SaveManager.OnNewGameStarted += ResetTeam;
            Soulcast.Inventory.InventoryManager.OnPlayerMonsterCreated += OnPlayerMonsterCreated;
        }

        /// <summary>
        /// Returns the active team monster IDs for the save module to capture.
        /// </summary>
        public List<string> GetActiveTeamIds()
        {
            return new List<string>(activeTeamMonsterIds);
        }

        /// <summary>
        /// Restores team monster IDs from a save module during load.
        /// </summary>
        public void RestoreTeamIds(List<string> teamIds)
        {
            activeTeamMonsterIds = teamIds != null
                ? new List<string>(teamIds)
                : new List<string>();
            Debug.Log($"[PlayerTeamManager] RestoreTeamIds - Restored {activeTeamMonsterIds.Count} monster IDs: {string.Join(", ", activeTeamMonsterIds)}");
        }
        
        public void SetActiveTeam(List<MonsterInstance> team)
        {
            activeTeamMonsterIds.Clear();
            
            if (team != null)
            {
                int count = Mathf.Min(team.Count, maxTeamSize);
                for (int i = 0; i < count; i++)
                {
                    if (team[i] != null)
                    {
                        activeTeamMonsterIds.Add(team[i].InstanceId);
                    }
                }
            }
            
            OnTeamChanged?.Invoke(GetActiveTeam());
            
            Debug.Log($"[PlayerTeamManager] Active team set with {activeTeamMonsterIds.Count} monsters");
        }
        
        public List<MonsterInstance> GetActiveTeam()
        {
            return GetActiveTeamInternal();
        }
        
        private void EnsureMinimumTeam()
        {
            if (Soulcast.Inventory.InventoryManager.Instance == null)
            {
                return;
            }
            
            if (activeTeamMonsterIds.Count > 0)
            {
                return;
            }
            
            var allMonsters = Soulcast.Inventory.InventoryManager.Instance.GetAllMonsters();
            
            if (allMonsters.Count == 0)
            {
                return;
            }
            
            var playerMonster = Soulcast.Inventory.InventoryManager.Instance.GetPlayerMonster();
            
            if (playerMonster != null)
            {
                activeTeamMonsterIds.Add(playerMonster.InstanceId);
                Debug.Log($"[PlayerTeamManager] Automatisch player monster '{playerMonster.MonsterName}' toegevoegd aan team");
            }
            else
            {
                var firstMonster = allMonsters[0];
                activeTeamMonsterIds.Add(firstMonster.InstanceId);
                Debug.Log($"[PlayerTeamManager] Automatisch {firstMonster.MonsterName} toegevoegd aan team (minimum team vereiste)");
            }
            
            OnTeamChanged?.Invoke(GetActiveTeamInternal());
        }
        
        private List<MonsterInstance> GetActiveTeamInternal()
        {
            List<MonsterInstance> team = new List<MonsterInstance>();
            
            if (Soulcast.Inventory.InventoryManager.Instance == null)
            {
                return team;
            }
            
            var allMonsters = Soulcast.Inventory.InventoryManager.Instance.GetAllMonsters();
            
            foreach (var monsterId in activeTeamMonsterIds)
            {
                var monster = allMonsters.FirstOrDefault(m => m.InstanceId == monsterId);
                if (monster != null)
                {
                    team.Add(monster);
                }
            }
            
            return team;
        }
        
        public bool IsMonsterInActiveTeam(MonsterInstance monster)
        {
            if (monster == null) return false;
            return activeTeamMonsterIds.Contains(monster.InstanceId);
        }
        
        public void ClearActiveTeam()
        {
            activeTeamMonsterIds.Clear();
            OnTeamChanged?.Invoke(new List<MonsterInstance>());
            
            Debug.Log("[PlayerTeamManager] Active team cleared");
        }

        /// <summary>
        /// Resets the team for a new game.
        /// </summary>
        private void ResetTeam()
        {
            activeTeamMonsterIds.Clear();
            Debug.Log("[PlayerTeamManager] Team reset for new game");
        }

        /// <summary>
        /// Refreshes the team from inventory, cleaning up invalid members and ensuring a minimum team.
        /// </summary>
        private void RefreshTeamFromInventory()
        {
            if (Soulcast.Inventory.InventoryManager.Instance == null)
            {
                Debug.LogWarning("[PlayerTeamManager] InventoryManager not available yet");
                return;
            }
            
            var allMonsters = Soulcast.Inventory.InventoryManager.Instance.GetAllMonsters();
            Debug.Log($"[PlayerTeamManager] RefreshTeamFromInventory - Current team IDs count: {activeTeamMonsterIds.Count}, Available monsters: {allMonsters.Count}");
            
            CleanupInvalidTeamMembers();
            EnsureMinimumTeam();
            OnTeamChanged?.Invoke(GetActiveTeamInternal());
        }

        /// <summary>
        /// Removes team members whose IDs are no longer in the inventory.
        /// </summary>
        private void CleanupInvalidTeamMembers()
        {
            if (Soulcast.Inventory.InventoryManager.Instance == null) return;
            
            var allMonsters = Soulcast.Inventory.InventoryManager.Instance.GetAllMonsters();
            var validMonsterIds = new HashSet<string>(allMonsters.Select(m => m.InstanceId));
            
            int removedCount = activeTeamMonsterIds.RemoveAll(id => !validMonsterIds.Contains(id));
            
            if (removedCount > 0)
            {
                Debug.Log($"[PlayerTeamManager] Removed {removedCount} invalid team member(s)");
            }
        }

        /// <summary>
        /// Automatically adds a newly created player monster to the team.
        /// </summary>
        private void OnPlayerMonsterCreated(MonsterInstance playerMonster)
        {
            if (playerMonster == null)
            {
                Debug.LogWarning("[PlayerTeamManager] OnPlayerMonsterCreated called with null monster");
                return;
            }
            
            if (!activeTeamMonsterIds.Contains(playerMonster.InstanceId))
            {
                activeTeamMonsterIds.Insert(0, playerMonster.InstanceId);
                Debug.Log($"[PlayerTeamManager] Player monster '{playerMonster.MonsterName}' (ID: {playerMonster.InstanceId}) automatically added to active team");
                OnTeamChanged?.Invoke(GetActiveTeamInternal());
            }
        }
        
        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
            
            SaveManager.OnNewGameStarted -= ResetTeam;
            Soulcast.Inventory.InventoryManager.OnInventoryLoaded -= RefreshTeamFromInventory;
            Soulcast.Inventory.InventoryManager.OnPlayerMonsterCreated -= OnPlayerMonsterCreated;
        }
    }
    
    [Serializable]
    public class PlayerTeamData
    {
        public List<string> activeTeamMonsterIds = new List<string>();
    }
}
