using UnityEngine;
using System;
using System.Collections.Generic;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Managers;

namespace Soulcast.UI
{
    public class TeamCompositionUI : MonoBehaviour
    {
        public static TeamCompositionUI Instance { get; private set; }
        
        public event Action<List<MonsterInstance>> OnTeamChanged;
        
        [Header("References")]
        [SerializeField] private TeamCompositionManager teamManager;
        [SerializeField] private TeamMonsterListView monsterListView;
        
        private PlayerTeamManager cachedPlayerTeamManager;
        
        private PlayerTeamManager PlayerTeam
        {
            get
            {
                if (cachedPlayerTeamManager == null)
                {
                    cachedPlayerTeamManager = PlayerTeamManager.Instance;
                }
                return cachedPlayerTeamManager;
            }
        }
        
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
            
            InitializeComponents();
        }
        
        private void OnEnable()
        {
            RefreshTeamDisplay();
        }
        
        private void InitializeComponents()
        {
            if (teamManager != null)
            {
                teamManager.OnTeamChanged += HandleTeamChanged;
            }
            
            if (PlayerTeam != null)
            {
                PlayerTeamManager.OnTeamChanged += HandlePlayerTeamChanged;
            }
            else
            {
                Debug.LogWarning("[TeamCompositionUI] PlayerTeamManager.Instance not found. Make sure Init scene is loaded first.");
            }
        }
        
        private void HandlePlayerTeamChanged(List<MonsterInstance> team)
        {
            RefreshTeamDisplay();
        }
        
        public void Show()
        {
            Show(null);
        }
        
        public void Show(List<MonsterInstance> currentTeam)
        {
            if (teamManager != null)
            {
                List<MonsterInstance> teamToLoad = null;
                
                if (currentTeam != null && currentTeam.Count > 0)
                {
                    teamToLoad = currentTeam;
                }
                else if (PlayerTeam != null)
                {
                    teamToLoad = PlayerTeam.GetActiveTeam();
                }
                
                if (teamToLoad != null && teamToLoad.Count > 0)
                {
                    teamManager.LoadTeam(teamToLoad);
                }
                else
                {
                    teamManager.ClearTeam();
                }
            }
            
            if (monsterListView != null)
            {
                monsterListView.RefreshMonsterList();
            }
        }
        
        public void Hide()
        {
            gameObject.SetActive(false);
        }
        
        private void HandleTeamChanged(List<MonsterInstance> team)
        {
            OnTeamChanged?.Invoke(team);
            
            if (monsterListView != null)
            {
                monsterListView.RefreshMonsterList();
            }
        }
        
        public void RefreshMonsterList()
        {
            if (monsterListView != null)
            {
                monsterListView.RefreshMonsterList();
            }
        }
        
        public void RefreshTeamDisplay()
        {
            if (PlayerTeam != null)
            {
                var currentTeam = PlayerTeam.GetActiveTeam();
                if (teamManager != null && currentTeam != null && currentTeam.Count > 0)
                {
                    teamManager.LoadTeam(currentTeam);
                }
            }
        }
        
        public List<MonsterInstance> GetCurrentTeam()
        {
            if (teamManager != null)
            {
                return teamManager.GetCurrentTeam();
            }
            
            return new List<MonsterInstance>();
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
            
            if (teamManager != null)
            {
                teamManager.OnTeamChanged -= HandleTeamChanged;
            }
            
            if (PlayerTeam != null)
            {
                PlayerTeamManager.OnTeamChanged -= HandlePlayerTeamChanged;
            }
        }
        
        public PlayerTeamManager GetPlayerTeamManager()
        {
            return PlayerTeam;
        }
    }
}
