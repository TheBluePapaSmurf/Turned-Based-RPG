using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Soulcast.Combat.Monsters;
using Soulcast.SaveSystem;

namespace Soulcast.Combat.Managers
{
    public class PlayerTeamManager : MonoBehaviour, ISaveable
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
            
            RegisterSaveSystem();
            Soulcast.Inventory.InventoryManager.OnInventoryLoaded += RefreshTeamFromInventory;
        }
        
        private void Start()
        {
            Debug.Log($"[PlayerTeamManager] Start - Team has {activeTeamMonsterIds.Count} monster(s)");
            RefreshTeamFromInventory();
        }
        
        private void RegisterSaveSystem()
        {
            SaveManager.OnBeforeSave += () => SaveState(SaveManager.Instance.GetCurrentSaveData());
            SaveManager.OnAfterLoad += () => LoadState(SaveManager.Instance.GetCurrentSaveData());
            SaveManager.OnNewGameStarted += ResetTeam;
            Soulcast.Inventory.InventoryManager.OnPlayerMonsterCreated += OnPlayerMonsterCreated;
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
        
        public void SaveState(SaveData saveData)
        {
            if (saveData.playerTeamData == null)
            {
                saveData.playerTeamData = new PlayerTeamData();
            }
            
            saveData.playerTeamData.activeTeamMonsterIds = new List<string>(activeTeamMonsterIds);
            Debug.Log($"[PlayerTeamManager] SaveState called - Saving {activeTeamMonsterIds.Count} monster IDs: {string.Join(", ", activeTeamMonsterIds)}");
        }
        
        public void LoadState(SaveData saveData)
        {
            if (saveData.playerTeamData != null && saveData.playerTeamData.activeTeamMonsterIds != null)
            {
                activeTeamMonsterIds = new List<string>(saveData.playerTeamData.activeTeamMonsterIds);
                Debug.Log($"[PlayerTeamManager] LoadState called - Loaded {activeTeamMonsterIds.Count} monster IDs: {string.Join(", ", activeTeamMonsterIds)}");
            }
            else
            {
                activeTeamMonsterIds.Clear();
                Debug.Log("[PlayerTeamManager] LoadState called - No team data to load, cleared team");
            }
        }

        private void ResetTeam()
        {
            activeTeamMonsterIds.Clear();
            Debug.Log("[PlayerTeamManager] Team reset for new game");
        }
        
        private void RefreshTeamFromInventory()
        {
            if (Soulcast.Inventory.InventoryManager.Instance == null)
            {
                Debug.LogWarning("[PlayerTeamManager] InventoryManager not available yet");
                return;
            }
            
            var allMonsters = Soulcast.Inventory.InventoryManager.Instance.GetAllMonsters();
            Debug.Log($"[PlayerTeamManager] RefreshTeamFromInventory - Current team IDs count: {activeTeamMonsterIds.Count}, IDs: {string.Join(", ", activeTeamMonsterIds)}");
            Debug.Log($"[PlayerTeamManager] Available monsters in inventory: {allMonsters.Count}");
            
            foreach (var monster in allMonsters)
            {
                Debug.Log($"[PlayerTeamManager] - Monster: {monster.MonsterName}, InstanceId: {monster.InstanceId}");
            }
            
            CleanupInvalidTeamMembers();
            EnsureMinimumTeam();
            OnTeamChanged?.Invoke(GetActiveTeamInternal());
        }
        
        private void CleanupInvalidTeamMembers()
        {
            if (Soulcast.Inventory.InventoryManager.Instance == null)
            {
                return;
            }
            
            var allMonsters = Soulcast.Inventory.InventoryManager.Instance.GetAllMonsters();
            var validMonsterIds = new HashSet<string>(allMonsters.Select(m => m.InstanceId));
            
            int removedCount = activeTeamMonsterIds.RemoveAll(id => !validMonsterIds.Contains(id));
            
            if (removedCount > 0)
            {
                Debug.Log($"[PlayerTeamManager] Removed {removedCount} invalid team member(s)");
            }
        }
        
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
            else
            {
                Debug.Log($"[PlayerTeamManager] Player monster '{playerMonster.MonsterName}' already in team");
            }
        }
        
        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
            
            SaveManager.OnBeforeSave -= () => SaveState(SaveManager.Instance.GetCurrentSaveData());
            SaveManager.OnAfterLoad -= () => LoadState(SaveManager.Instance.GetCurrentSaveData());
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
