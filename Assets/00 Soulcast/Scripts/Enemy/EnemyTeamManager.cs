using System;
using System.Collections.Generic;
using UnityEngine;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Combat.Managers;
using Soulcast.Inventory;
using Soulcast.SaveSystem;
using Soulcast.SceneManagement;

namespace Soulcast.Enemy
{
    public class EnemyTeamManager : MonoBehaviour
    {
        [Header("World State")]
        [Tooltip("Unieke ID voor deze vijand in het world state systeem. Wordt automatisch gegenereerd als leeg.")]
        [SerializeField] private string uniqueEnemyId;

        [Tooltip("Als true, respawnt deze vijand NIET wanneer de speler de scene opnieuw betreedt (bijv. bosses).")]
        [SerializeField] private bool isPermanentDefeat = false;

        /// <summary>
        /// Returns the unique identifier for this enemy in the world state system.
        /// </summary>
        public string UniqueEnemyId => uniqueEnemyId;

        /// <summary>
        /// Returns true if this enemy should never respawn after being defeated.
        /// </summary>
        public bool IsPermanentDefeat => isPermanentDefeat;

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

            [Tooltip("De evolutie stage van dit monster (0 = basisvorm)")]
            [Range(0, 2)]
            public int evolutionStage = 0;

            [Tooltip("Als true, overschrijft de modelScale hieronder de scale die in de MonsterData is ingesteld")]
            public bool overrideMonsterDataScale = false;

            [Tooltip("Schaalfactor van het gespawnd model. Alleen actief als overrideMonsterDataScale aan staat.")]
            public Vector3 modelScale = Vector3.one;
        }
        
        [System.Serializable]
        public class RuneReward
        {
            [Tooltip("Het type rune set dat gegeven moet worden")]
            public RuneSetType setType = RuneSetType.Swift;
            
            [Tooltip("De rarity van de rune")]
            public RuneRarity rarity = RuneRarity.Common;
            
            [Tooltip("Hoeveel runes van dit type")]
            [Range(1, 10)]
            public int quantity = 1;
        }
        
        [System.Serializable]
        public class SoulStoneReward
        {
            [Tooltip("Het type soul stone dat gegeven kan worden")]
            public SoulStoneData soulStone;
            
            [Tooltip("Drop rate percentage (0-100)")]
            [Range(0, 100)]
            public float dropRate = 50f;
            
            [Tooltip("Hoeveel soul stones worden gegeven als drop succesvol is")]
            [Range(1, 5)]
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
            
            [Header("Soul Stone Rewards")]
            [Tooltip("Welke soul stones de speler kan krijgen (op basis van droprate)")]
            public List<SoulStoneReward> soulStoneRewards = new List<SoulStoneReward>();
            
            [Header("Rune Rewards")]
            [Tooltip("Welke runes de speler krijgt")]
            public List<RuneReward> runeRewards = new List<RuneReward>();
        }
        
        [Header("Combat Scene")]
        [Tooltip("Sleep hier de combat scene naartoe die geladen moet worden bij het starten van het gevecht")]
        [SerializeField] public SceneReference combatScene = new SceneReference();

        /// <summary>Naam van de combat scene die geladen wordt (leeg = geen scene geconfigureerd)</summary>
        public string CombatSceneName => combatScene.SceneName;

        /// <summary>Geeft true als een geldige combat scene is ingesteld</summary>
        public bool HasCombatScene => combatScene.IsValid;

        [Header("Boss Battle Configuratie")]
        [Tooltip("Is dit een boss battle? Indien ja, wordt het eerste monster als boss behandeld en de rest als minions")]
        [SerializeField] private bool isBossBattle = false;
        
        [Tooltip("Index van het monster in de lijst dat de boss is (standaard 0 = eerste monster)")]
        [Range(0, 3)]
        [SerializeField] private int bossMonsterIndex = 0;
        
        public bool IsBossBattle => isBossBattle;
        public int BossMonsterIndex => bossMonsterIndex;
        
        [Header("Team Configuratie")]
        [Tooltip("Maximale grootte van het team")]
        [SerializeField] private int maxTeamSize = 4;
        
        [Tooltip("Configureer hier het monster team van deze enemy")]
        [SerializeField] private List<EnemyMonsterSetup> monsterSetups = new List<EnemyMonsterSetup>();
        
        [Header("Pacing & Difficulty")]
        [Tooltip("Chapter/Zone nummer - bepaalt enemy stat pacing (Ch1 = makkelijk, Ch5+ = moeilijk)")]
        [Range(1, 20)]
        [SerializeField] private int chapterId = 1;
        
        [Header("Rewards")]
        [Tooltip("Rewards die de speler krijgt bij het verslaan van dit team")]
        [SerializeField] private BattleRewards rewards = new BattleRewards();
        
        [Header("Database References")]
        [Tooltip("Reference naar de RuneDatabase voor het vinden van runes")]
        [SerializeField] private RuneDatabase runeDatabase;
        
        private List<MonsterInstance> teamInstances = new List<MonsterInstance>();
        
        public int MaxTeamSize => maxTeamSize;
        public List<MonsterInstance> TeamInstances => teamInstances;
        public BattleRewards Rewards => rewards;
        public int ChapterId => chapterId;
        
        private void Awake()
        {
            EnsureUniqueId();
            InitializeTeam();
        }

        /// <summary>
        /// Checks if this enemy was already defeated and deactivates it if so.
        /// Checks both WorldStateSaveModule (persistent) and DefeatedEnemyTracker (session).
        /// </summary>
        private void Start()
        {
            bool isPermanentlyDefeated = WorldStateSaveModule.Instance != null
                && WorldStateSaveModule.Instance.IsEnemyDefeated(uniqueEnemyId);

            bool isSessionDefeated = DefeatedEnemyTracker.Instance != null
                && DefeatedEnemyTracker.Instance.IsEnemyDefeated(uniqueEnemyId);

            if (isPermanentlyDefeated || isSessionDefeated)
            {
                Debug.Log($"[EnemyTeamManager] {gameObject.name} (ID: {uniqueEnemyId}) is already defeated (permanent: {isPermanentlyDefeated}, session: {isSessionDefeated}). Deactivating.");
                gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Generates a unique ID if one hasn't been set in the Inspector.
        /// Uses the scene name and GameObject name combined with position for uniqueness.
        /// </summary>
        private void EnsureUniqueId()
        {
            if (string.IsNullOrEmpty(uniqueEnemyId))
            {
                string sceneName = gameObject.scene.name;
                Vector3 position = transform.position;
                uniqueEnemyId = $"{sceneName}_{gameObject.name}_{position.x:F1}_{position.y:F1}_{position.z:F1}";
                Debug.Log($"[EnemyTeamManager] Auto-generated uniqueEnemyId: {uniqueEnemyId}");
            }
        }

        /// <summary>
        /// Registers this enemy as defeated in the WorldStateSaveModule.
        /// Call this after a successful combat encounter against this enemy.
        /// </summary>
        public void RegisterDefeat()
        {
            if (WorldStateSaveModule.Instance == null)
            {
                Debug.LogWarning("[EnemyTeamManager] WorldStateSaveModule not found, cannot register defeat.");
                return;
            }

            if (isPermanentDefeat)
            {
                WorldStateSaveModule.Instance.MarkEnemyPermanentlyDefeated(uniqueEnemyId);
            }
            else
            {
                WorldStateSaveModule.Instance.MarkEnemyDefeated(uniqueEnemyId);
            }

            Debug.Log($"[EnemyTeamManager] {gameObject.name} (ID: {uniqueEnemyId}) registered as defeated. Permanent: {isPermanentDefeat}");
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
                    int validStage = Mathf.Clamp(setup.evolutionStage, 0, setup.monsterData.MaxEvolutionStages);
                    Vector3? scaleOverride = setup.overrideMonsterDataScale ? setup.modelScale : (Vector3?)null;

                    MonsterInstance instance = new MonsterInstance(
                        setup.monsterData,
                        validLevel,
                        validStars,
                        isEnemy: true,
                        chapterId: chapterId,
                        evolutionStage: validStage,
                        modelScale: scaleOverride
                    );
                    
                    teamInstances.Add(instance);
                    
                    Debug.Log($"[EnemyTeamManager] {gameObject.name} - Monster aangemaakt: {instance.MonsterName} (Level {instance.CurrentLevel}, {instance.CurrentStars} sterren, Stage {instance.CurrentEvolutionStage})");
                }
                else
                {
                    Debug.LogWarning($"[EnemyTeamManager] {gameObject.name} - Monster setup {i} heeft geen MonsterData toegewezen!");
                }
            }
            
            Debug.Log($"[EnemyTeamManager] {gameObject.name} - Team geïnitialiseerd met {teamInstances.Count} monsters");
        }
        
        /// <summary>Retourneer het volledige team als kopie</summary>
        public List<MonsterInstance> GetTeam()
        {
            return new List<MonsterInstance>(teamInstances);
        }
        
        /// <summary>Geeft de boss MonsterInstance terug als dit een boss battle is</summary>
        public MonsterInstance GetBossMonster()
        {
            if (!isBossBattle || teamInstances.Count == 0)
            {
                return null;
            }
            
            int clampedIndex = Mathf.Clamp(bossMonsterIndex, 0, teamInstances.Count - 1);
            return teamInstances[clampedIndex];
        }
        
        /// <summary>Geeft de minion MonsterInstances terug (alle behalve de boss)</summary>
        public List<MonsterInstance> GetMinionMonsters()
        {
            List<MonsterInstance> minions = new List<MonsterInstance>();
            
            if (!isBossBattle)
            {
                return minions;
            }
            
            int clampedBossIndex = Mathf.Clamp(bossMonsterIndex, 0, teamInstances.Count - 1);
            
            for (int i = 0; i < teamInstances.Count; i++)
            {
                if (i != clampedBossIndex)
                {
                    minions.Add(teamInstances[i]);
                }
            }
            
            return minions;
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
            int runesSkipped = 0;
            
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
            
            foreach (var soulStoneReward in rewards.soulStoneRewards)
            {
                float randomValue = UnityEngine.Random.Range(0f, 100f);
                
                if (randomValue <= soulStoneReward.dropRate)
                {
                    if (soulStoneReward.soulStone != null)
                    {
                        bool added = InventoryManager.Instance.AddSoulStone(soulStoneReward.soulStone, soulStoneReward.quantity);
                        if (added)
                        {
                            Debug.Log($"[EnemyTeamManager] {gameObject.name} - {soulStoneReward.quantity}x {soulStoneReward.soulStone.StoneName} toegevoegd (drop rate: {soulStoneReward.dropRate}%)");
                            totalRewards++;
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"[EnemyTeamManager] {gameObject.name} - Soul Stone reward heeft geen SoulStoneData toegewezen!");
                    }
                }
                else
                {
                    Debug.Log($"[EnemyTeamManager] {gameObject.name} - Soul Stone drop gefaald (rolled {randomValue:F1}%, needed <= {soulStoneReward.dropRate}%)");
                }
            }
            
            foreach (var runeReward in rewards.runeRewards)
            {
                for (int i = 0; i < runeReward.quantity; i++)
                {
                    if (!InventoryManager.Instance.HasRuneInventorySpace())
                    {
                        runesSkipped++;
                        Debug.LogWarning($"[EnemyTeamManager] {gameObject.name} - Rune inventory vol! Rune niet toegevoegd (Set: {runeReward.setType}, Rarity: {runeReward.rarity})");
                        continue;
                    }
                    
                    RuneData selectedRune = GetRandomRuneBySetAndRarity(runeReward.setType, runeReward.rarity);
                    
                    if (selectedRune != null)
                    {
                        string runeInstanceId = InventoryManager.Instance.AddRune(selectedRune);
                        if (runeInstanceId != null)
                        {
                            Debug.Log($"[EnemyTeamManager] {gameObject.name} - {selectedRune.name} toegevoegd (Set: {runeReward.setType}, Rarity: {runeReward.rarity})");
                            totalRewards++;
                        }
                        else
                        {
                            runesSkipped++;
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"[EnemyTeamManager] {gameObject.name} - Geen rune gevonden voor Set: {runeReward.setType}, Rarity: {runeReward.rarity}");
                    }
                }
            }
            
            string rewardSummary = $"[EnemyTeamManager] {gameObject.name} - Alle rewards uitgedeeld ({totalRewards} types)";
            if (runesSkipped > 0)
            {
                rewardSummary += $" - {runesSkipped} runes overgeslagen (inventory vol)";
            }
            Debug.Log(rewardSummary);

            RegisterDefeat();
            
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SaveGame();
                Debug.Log($"[EnemyTeamManager] {gameObject.name} - Game saved after awarding rewards");
            }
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
        
        private RuneData GetRandomRuneBySetAndRarity(RuneSetType setType, RuneRarity rarity)
        {
            List<RuneData> matchingRunes = new List<RuneData>();
            
            if (runeDatabase != null)
            {
                matchingRunes = runeDatabase.GetRunesBySetAndRarity(setType, rarity);
                Debug.Log($"[EnemyTeamManager] Using RuneDatabase - Found {matchingRunes.Count} runes for Set: {setType}, Rarity: {rarity}");
            }
            else
            {
                Debug.LogWarning($"[EnemyTeamManager] RuneDatabase reference is missing! Trying fallback methods...");
                
#if UNITY_EDITOR
                string[] guids = UnityEditor.AssetDatabase.FindAssets("t:RuneData", new[] { "Assets/00 Soulcast/Data/Runes" });
                
                foreach (string guid in guids)
                {
                    string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                    RuneData rune = UnityEditor.AssetDatabase.LoadAssetAtPath<RuneData>(path);
                    
                    if (rune != null && rune.SetType == setType && rune.Rarity == rarity)
                    {
                        matchingRunes.Add(rune);
                    }
                }
                Debug.Log($"[EnemyTeamManager] Editor fallback - Found {matchingRunes.Count} runes");
#else
                if (InventoryManager.Instance != null && InventoryManager.Instance.MonsterDatabase != null)
                {
                    Debug.LogError("[EnemyTeamManager] In build without RuneDatabase! Cannot find runes. Please assign RuneDatabase in the inspector.");
                }
                return null;
#endif
            }
            
            if (matchingRunes.Count == 0)
            {
                Debug.LogWarning($"[EnemyTeamManager] Geen runes gevonden voor Set: {setType}, Rarity: {rarity}");
                return null;
            }
            
            int randomIndex = UnityEngine.Random.Range(0, matchingRunes.Count);
            RuneData selectedRune = matchingRunes[randomIndex];
            
            Debug.Log($"[EnemyTeamManager] Random rune geselecteerd: {selectedRune.name} (Slot {selectedRune.Slot}) uit {matchingRunes.Count} mogelijke opties");
            
            return selectedRune;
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
            
            foreach (var soulStoneReward in rewards.soulStoneRewards)
            {
                if (soulStoneReward.soulStone != null)
                {
                    rewardsList.Add($"{soulStoneReward.quantity}x {soulStoneReward.soulStone.StoneName} ({soulStoneReward.dropRate}% chance)");
                }
            }
            
            foreach (var runeReward in rewards.runeRewards)
            {
                rewardsList.Add($"{runeReward.quantity}x {runeReward.setType} Rune ({runeReward.rarity})");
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
            chapterId = Mathf.Max(1, chapterId);
            
            foreach (var setup in monsterSetups)
            {
                setup.level = Mathf.Clamp(setup.level, 1, 100);
                setup.stars = Mathf.Clamp(setup.stars, 1, 6);
            }

            if (string.IsNullOrEmpty(uniqueEnemyId) && gameObject.scene.IsValid())
            {
                Vector3 position = transform.position;
                uniqueEnemyId = $"{gameObject.scene.name}_{gameObject.name}_{position.x:F1}_{position.y:F1}_{position.z:F1}";
            }
        }
    }
}
