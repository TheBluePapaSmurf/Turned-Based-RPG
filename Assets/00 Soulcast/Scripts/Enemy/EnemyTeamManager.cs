using System;
using System.Collections.Generic;
using UnityEngine;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Combat.Managers;
using Soulcast.Inventory;

namespace Soulcast.Enemy
{
    public class EnemyTeamManager : MonoBehaviour
    {
        [System.Serializable]
        public class EnemyMonsterSetup
        {
            [Tooltip("Het monster dat gebruikt wordt")]
            public MonsterData monsterData;
            
            [Tooltip("Het level van dit monster")]
            [Range(1, 100)]
            public int level = 1;
            
            [Tooltip("Het aantal sterren van dit monster")]
            [Range(1, 6)]
            public int stars = 1;
        }
        
        [System.Serializable]
        public class RuneReward
        {
            [Tooltip("De rune die de speler kan krijgen")]
            public RuneData runeData;
            
            [Tooltip("Hoeveel van deze rune")]
            [Range(1, 10)]
            public int quantity = 1;
        }
        
        [System.Serializable]
        public class BattleRewards
        {
            [Header("Currency Rewards")]
            [Tooltip("Hoeveel Soul Coins de speler krijgt")]
            [Range(0, 10000)]
            public int soulCoins = 0;
            
            [Tooltip("Hoeveel Crystals de speler krijgt")]
            [Range(0, 1000)]
            public int crystals = 0;
            
            [Header("Experience Rewards")]
            [Tooltip("Hoeveel XP elk monster krijgt dat heeft deelgenomen aan het gevecht")]
            [Range(0, 10000)]
            public int experiencePerMonster = 100;
            
            [Header("Rune Rewards")]
            [Tooltip("Welke runes de speler krijgt")]
            public List<RuneReward> runeRewards = new List<RuneReward>();
        }
        
        [Header("Team Configuratie")]
        [Tooltip("Maximale grootte van het team")]
        [SerializeField] private int maxTeamSize = 4;
        
        [Tooltip("Configureer hier het monster team van deze enemy")]
        [SerializeField] private List<EnemyMonsterSetup> monsterSetups = new List<EnemyMonsterSetup>();
        
        [Header("Rewards")]
        [Tooltip("Rewards die de speler krijgt bij het verslaan van dit team")]
        [SerializeField] private BattleRewards rewards = new BattleRewards();
        
        private List<MonsterInstance> teamInstances = new List<MonsterInstance>();
        
        public int MaxTeamSize => maxTeamSize;
        public List<MonsterInstance> TeamInstances => teamInstances;
        public BattleRewards Rewards => rewards;
        
        private void Awake()
        {
            InitializeTeam();
        }
        
        public void InitializeTeam()
        {
            teamInstances.Clear();
            
            int monstersToCreate = Mathf.Min(monsterSetups.Count, maxTeamSize);
            
            for (int i = 0; i < monstersToCreate; i++)
            {
                EnemyMonsterSetup setup = monsterSetups[i];
                
                if (setup.monsterData != null)
                {
                    int validLevel = Mathf.Clamp(setup.level, 1, 100);
                    int validStars = Mathf.Clamp(setup.stars, 1, 6);
                    
                    MonsterInstance instance = new MonsterInstance(
                        setup.monsterData,
                        validLevel,
                        validStars
                    );
                    
                    teamInstances.Add(instance);
                    
                    Debug.Log($"[EnemyTeamManager] {gameObject.name} - Monster aangemaakt: {instance.MonsterName} (Level {instance.CurrentLevel}, {instance.CurrentStars} sterren)");
                }
                else
                {
                    Debug.LogWarning($"[EnemyTeamManager] {gameObject.name} - Monster setup {i} heeft geen MonsterData toegewezen!");
                }
            }
            
            Debug.Log($"[EnemyTeamManager] {gameObject.name} - Team geïnitialiseerd met {teamInstances.Count} monsters");
        }
        
        public List<MonsterInstance> GetTeam()
        {
            return new List<MonsterInstance>(teamInstances);
        }
        
        public MonsterInstance GetMonsterAtIndex(int index)
        {
            if (index >= 0 && index < teamInstances.Count)
            {
                return teamInstances[index];
            }
            
            Debug.LogWarning($"[EnemyTeamManager] Index {index} is buiten bereik!");
            return null;
        }
        
        public int GetTeamSize()
        {
            return teamInstances.Count;
        }
        
        public bool HasAnyMonstersAlive()
        {
            foreach (var monster in teamInstances)
            {
                if (monster != null && monster.Stats.CurrentHealth > 0)
                {
                    return true;
                }
            }
            
            return false;
        }
        
        public List<MonsterInstance> GetAliveMonstersInTeam()
        {
            List<MonsterInstance> aliveMonstersInTeam = new List<MonsterInstance>();
            
            foreach (var monster in teamInstances)
            {
                if (monster != null && monster.Stats.CurrentHealth > 0)
                {
                    aliveMonstersInTeam.Add(monster);
                }
            }
            
            return aliveMonstersInTeam;
        }
        
        public void ResetTeam()
        {
            foreach (var monster in teamInstances)
            {
                if (monster != null)
                {
                    monster.Stats.FullHeal();
                }
            }
            
            Debug.Log($"[EnemyTeamManager] {gameObject.name} - Team gereset");
        }
        
        public void GiveRewardsToPlayer()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("[EnemyTeamManager] InventoryManager instance niet gevonden!");
                return;
            }
            
            int totalRewards = 0;
            
            if (rewards.soulCoins > 0)
            {
                InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, rewards.soulCoins);
                Debug.Log($"[EnemyTeamManager] {gameObject.name} - {rewards.soulCoins} Soul Coins toegevoegd");
                totalRewards++;
            }
            
            if (rewards.crystals > 0)
            {
                InventoryManager.Instance.AddCurrency(CurrencyType.Crystals, rewards.crystals);
                Debug.Log($"[EnemyTeamManager] {gameObject.name} - {rewards.crystals} Crystals toegevoegd");
                totalRewards++;
            }
            
            if (rewards.experiencePerMonster > 0)
            {
                GiveExperienceToPlayerTeam(rewards.experiencePerMonster);
                totalRewards++;
            }
            
            foreach (var runeReward in rewards.runeRewards)
            {
                if (runeReward.runeData != null)
                {
                    for (int i = 0; i < runeReward.quantity; i++)
                    {
                        InventoryManager.Instance.AddRune(runeReward.runeData);
                    }
                    
                    Debug.Log($"[EnemyTeamManager] {gameObject.name} - {runeReward.quantity}x {runeReward.runeData.name} toegevoegd");
                    totalRewards++;
                }
            }
            
            Debug.Log($"[EnemyTeamManager] {gameObject.name} - Alle rewards uitgedeeld ({totalRewards} types)");
        }
        
        private void GiveExperienceToPlayerTeam(int experience)
        {
            if (PlayerTeamManager.Instance == null)
            {
                Debug.LogWarning("[EnemyTeamManager] PlayerTeamManager niet gevonden, kan geen XP uitdelen");
                return;
            }
            
            var playerTeam = PlayerTeamManager.Instance.GetActiveTeam();
            
            if (playerTeam == null || playerTeam.Count == 0)
            {
                Debug.LogWarning("[EnemyTeamManager] Geen actief player team gevonden");
                return;
            }
            
            int monstersReceivedXP = 0;
            foreach (var monster in playerTeam)
            {
                if (monster != null)
                {
                    int previousLevel = monster.CurrentLevel;
                    monster.GainExperience(experience);
                    int newLevel = monster.CurrentLevel;
                    
                    if (newLevel > previousLevel)
                    {
                        Debug.Log($"[EnemyTeamManager] {monster.MonsterName} levelde op van level {previousLevel} naar {newLevel}!");
                    }
                    
                    monstersReceivedXP++;
                }
            }
            
            Debug.Log($"[EnemyTeamManager] {gameObject.name} - {experience} XP uitgedeeld aan {monstersReceivedXP} monsters");
        }
        
        public string GetRewardsSummary()
        {
            List<string> rewardsList = new List<string>();
            
            if (rewards.soulCoins > 0)
            {
                rewardsList.Add($"{rewards.soulCoins} Soul Coins");
            }
            
            if (rewards.crystals > 0)
            {
                rewardsList.Add($"{rewards.crystals} Crystals");
            }
            
            if (rewards.experiencePerMonster > 0)
            {
                rewardsList.Add($"{rewards.experiencePerMonster} XP per monster");
            }
            
            foreach (var runeReward in rewards.runeRewards)
            {
                if (runeReward.runeData != null)
                {
                    rewardsList.Add($"{runeReward.quantity}x {runeReward.runeData.name}");
                }
            }
            
            if (rewardsList.Count == 0)
            {
                return "Geen rewards";
            }
            
            return string.Join(", ", rewardsList);
        }
        
        private void OnValidate()
        {
            maxTeamSize = Mathf.Max(1, maxTeamSize);
            
            foreach (var setup in monsterSetups)
            {
                setup.level = Mathf.Clamp(setup.level, 1, 100);
                setup.stars = Mathf.Clamp(setup.stars, 1, 6);
            }
        }
    }
}
