using UnityEngine;
using System;
using System.Collections.Generic;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Managers;

namespace Soulcast.UI
{
    public class TeamCompositionManager : MonoBehaviour
    {
        public static TeamCompositionManager Instance { get; private set; }
        
        public event Action<List<MonsterInstance>> OnTeamChanged;
        
        [Header("Team Slots")]
        [SerializeField] private TeamSlot[] teamSlots = new TeamSlot[4];
        
        private List<MonsterInstance> currentTeam = new List<MonsterInstance>();
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            InitializeSlots();
        }
        
        private void InitializeSlots()
        {
            for (int i = 0; i < teamSlots.Length; i++)
            {
                int slotIndex = i;
                if (teamSlots[i] != null)
                {
                    teamSlots[i].Initialize(slotIndex, OnSlotClicked);
                }
            }
        }
        
        public void AddMonsterToTeam(MonsterInstance monster)
        {
            if (monster == null)
            {
                Debug.LogWarning("[TeamCompositionManager] Monster is null!");
                return;
            }
            
            if (IsMonsterInTeam(monster))
            {
                Debug.Log($"[TeamCompositionManager] {monster.MonsterName} is already in the team!");
                return;
            }
            
            int emptySlotIndex = FindFirstEmptySlot();
            if (emptySlotIndex >= 0)
            {
                AddMonsterToSlot(monster, emptySlotIndex);
            }
            else
            {
                Debug.Log("[TeamCompositionManager] Team is full!");
            }
        }
        
        public void AddMonsterToSlot(MonsterInstance monster, int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= teamSlots.Length)
            {
                Debug.LogWarning("[TeamCompositionManager] Invalid slot index!");
                return;
            }
            
            if (monster == null)
            {
                Debug.LogWarning("[TeamCompositionManager] Monster is null!");
                return;
            }
            
            RemoveMonsterFromTeam(monster);
            
            if (currentTeam.Count > slotIndex)
            {
                currentTeam[slotIndex] = monster;
            }
            else
            {
                while (currentTeam.Count < slotIndex)
                {
                    currentTeam.Add(null);
                }
                currentTeam.Add(monster);
            }
            
            teamSlots[slotIndex].SetMonster(monster);
            SaveTeam();
        }
        
        public void RemoveMonsterFromSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= teamSlots.Length)
            {
                Debug.LogWarning("[TeamCompositionManager] Invalid slot index!");
                return;
            }
            
            if (slotIndex < currentTeam.Count)
            {
                currentTeam[slotIndex] = null;
            }
            
            teamSlots[slotIndex].ClearSlot();
            SaveTeam();
        }
        
        public void RemoveMonsterFromTeam(MonsterInstance monster)
        {
            if (monster == null) return;
            
            for (int i = 0; i < currentTeam.Count; i++)
            {
                if (currentTeam[i] == monster)
                {
                    RemoveMonsterFromSlot(i);
                    break;
                }
            }
        }
        
        public bool IsMonsterInTeam(MonsterInstance monster)
        {
            if (monster == null) return false;
            
            foreach (var m in currentTeam)
            {
                if (m == monster)
                {
                    return true;
                }
            }
            
            return false;
        }
        
        private int FindFirstEmptySlot()
        {
            for (int i = 0; i < teamSlots.Length; i++)
            {
                if (i >= currentTeam.Count || currentTeam[i] == null)
                {
                    return i;
                }
            }
            
            return -1;
        }
        
        private void OnSlotClicked(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= teamSlots.Length)
            {
                return;
            }
            
            if (slotIndex < currentTeam.Count && currentTeam[slotIndex] != null)
            {
                RemoveMonsterFromSlot(slotIndex);
                Debug.Log($"[TeamCompositionManager] Removed monster from slot {slotIndex}");
            }
        }
        
        private void SaveTeam()
        {
            List<MonsterInstance> team = GetCurrentTeam();
            
            if (PlayerTeamManager.Instance != null)
            {
                PlayerTeamManager.Instance.SetActiveTeam(team);
            }
            
            if (Soulcast.SaveSystem.SaveManager.Instance != null)
            {
                Soulcast.SaveSystem.SaveManager.Instance.SaveGame();
            }
            
            OnTeamChanged?.Invoke(team);
            Debug.Log($"[TeamCompositionManager] Team saved with {team.Count} monsters");
        }
        
        public void LoadTeam(List<MonsterInstance> team)
        {
            ClearTeam();
            
            if (team != null)
            {
                for (int i = 0; i < Mathf.Min(team.Count, teamSlots.Length); i++)
                {
                    if (team[i] != null)
                    {
                        if (currentTeam.Count > i)
                        {
                            currentTeam[i] = team[i];
                        }
                        else
                        {
                            while (currentTeam.Count < i)
                            {
                                currentTeam.Add(null);
                            }
                            currentTeam.Add(team[i]);
                        }
                        
                        teamSlots[i].SetMonster(team[i]);
                    }
                }
            }
        }
        
        public void ClearTeam()
        {
            currentTeam.Clear();
            
            for (int i = 0; i < teamSlots.Length; i++)
            {
                if (teamSlots[i] != null)
                {
                    teamSlots[i].ClearSlot();
                }
            }
        }
        
        public List<MonsterInstance> GetCurrentTeam()
        {
            List<MonsterInstance> team = new List<MonsterInstance>();
            
            foreach (var monster in currentTeam)
            {
                if (monster != null)
                {
                    team.Add(monster);
                }
            }
            
            return team;
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
