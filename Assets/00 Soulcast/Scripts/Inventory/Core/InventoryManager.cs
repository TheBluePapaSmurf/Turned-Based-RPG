using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Soulcast.Combat;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.SaveSystem;

namespace Soulcast.Inventory
{
    [DefaultExecutionOrder(-200)]
    public class InventoryManager : MonoBehaviour
    {
        private static InventoryManager instance;
        public static InventoryManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<InventoryManager>();
                    if (instance == null)
                    {
                        GameObject managerObject = new GameObject("InventoryManager");
                        instance = managerObject.AddComponent<InventoryManager>();
                    }
                }
                return instance;
            }
        }

        [Header("References")]
        [SerializeField] private MonsterDatabase monsterDatabase;
        [SerializeField] private RuneDatabase runeDatabase;
        [SerializeField] private MaterialDatabase materialDatabase;
        [SerializeField] private ElementDatabase elementDatabase;
        [SerializeField] private SkillDatabase skillDatabase;

        [Header("Soul Stones")]
        [SerializeField] private List<SoulStoneData> availableSoulStones;

        [Header("Inventory Limits")]
        [SerializeField] private int maxMonsterCapacity = 150;
        [SerializeField] private int maxRuneCapacity = 500;

        private InventoryData inventoryData;
        private Dictionary<string, MonsterInstance> monsterInstances;
        private Dictionary<string, RuneData> runeInstances;

        public static event Action<CurrencyType, int> OnCurrencyChanged;
        public static event Action<SoulStoneData, int> OnSoulStoneChanged;
        public static event Action<MonsterInstance> OnMonsterAdded;
        public static event Action<MonsterInstance> OnPlayerMonsterCreated;
        public static event Action<string> OnMonsterRemoved;
        public static event Action<string> OnSkillCollected;
        public static event Action<string, int> OnRuneAdded;
        public static event Action<string> OnRuneRemoved;
        public static event Action OnInventoryLoaded;
        public static event Action<string, int> OnMaterialChanged;
        public static event Action OnMonsterInventoryFull;
        public static event Action OnRuneInventoryFull;
        public static event Action<string, int> OnSoulFragmentsChanged;
        public static event Action<string, int> OnSkillUpgraded;
        public static event Action<MonsterInstance> OnMonsterEvolved;

        public IReadOnlyDictionary<CurrencyType, int> Currencies => inventoryData.currencies;
        public IReadOnlyCollection<MonsterInstance> Monsters => monsterInstances.Values;
        public IReadOnlyCollection<string> CollectedSkills => inventoryData.collectedSkillIds;
        public IReadOnlyCollection<RuneData> Runes => runeInstances.Values;
        public IReadOnlyDictionary<string, int> Materials => inventoryData.materials;
        public IReadOnlyDictionary<string, int> SoulFragments => inventoryData.soulFragments;
        public MonsterDatabase MonsterDatabase => monsterDatabase;
        public RuneDatabase RuneDatabase => runeDatabase;
        public IReadOnlyList<SoulStoneData> AvailableSoulStones => availableSoulStones;

        /// <summary>
        /// Provides raw access to inventory data for save modules.
        /// </summary>
        public InventoryData RawData => inventoryData;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            monsterInstances = new Dictionary<string, MonsterInstance>();
            runeInstances = new Dictionary<string, RuneData>();
            inventoryData = new InventoryData();

            RegisterWithSaveSystem();
        }

        /// <summary>
        /// Subscribes to save system events for post-load rebuilding and new game resets.
        /// </summary>
        private void RegisterWithSaveSystem()
        {
            SaveManager.OnAfterLoad += RebuildAfterModuleLoad;
            SaveManager.OnNewGameStarted += ResetInventory;
        }

        /// <summary>
        /// Syncs runtime monster instances to serializable data for the save modules to capture.
        /// </summary>
        public void PrepareMonsterDataForSave()
        {
            inventoryData.monsters.Clear();

            foreach (var kvp in monsterInstances)
            {
                MonsterInstance monsterInstance = kvp.Value;

                var serializedMonster = new SerializableMonsterInstance(monsterInstance);
                serializedMonster.uniqueInstanceId = monsterInstance.InstanceId;

                inventoryData.monsters.Add(serializedMonster);
            }

            Debug.Log($"[InventoryManager] PrepareMonsterDataForSave - Synced {inventoryData.monsters.Count} monsters.");
        }

        /// <summary>
        /// Called after all save modules have loaded their data into RawData.
        /// Rebuilds runtime instances from the restored data.
        /// </summary>
        private void RebuildAfterModuleLoad()
        {
            if (inventoryData.soulFragments == null)
            {
                inventoryData.soulFragments = new Dictionary<string, int>();
            }

            if (inventoryData.skillLevels == null)
            {
                inventoryData.skillLevels = new Dictionary<string, int>();
            }

            RebuildRuntimeInstances();
            OnInventoryLoaded?.Invoke();
            Debug.Log("[InventoryManager] Rebuilt runtime instances after module load.");
        }

        private void ResetInventory()
        {
            inventoryData = new InventoryData();
            monsterInstances.Clear();
            runeInstances.Clear();
        }

        private void RebuildRuntimeInstances()
        {
            monsterInstances.Clear();
            runeInstances.Clear();

            if (monsterDatabase == null)
            {
                Debug.LogError("MonsterDatabase reference is missing!");
                return;
            }

            if (runeDatabase == null)
            {
                Debug.LogError("RuneDatabase reference is missing!");
                return;
            }

            foreach (var serializedRune in inventoryData.runes)
            {
                var runeData = runeDatabase.GetRuneById(serializedRune.runeId);
                if (runeData != null)
                {
                    runeInstances[serializedRune.uniqueInstanceId] = runeData;
                }
            }

            foreach (var serializedMonster in inventoryData.monsters)
            {
                MonsterData monsterData = null;
                
                if (serializedMonster.isPlayerCharacter)
                {
                    var playerModule = SaveSystem.PlayerCharacterSaveModule.Instance;
                    if (playerModule?.PlayerMonsterData != null)
                    {
                        Debug.Log($"[InventoryManager] Deserializing player monster via PlayerCharacterSaveModule");

                        monsterData = PlayerMonsterFactory.DeserializePlayerMonster(
                            playerModule.PlayerMonsterData,
                            elementDatabase,
                            skillDatabase
                        );
                        
                        if (monsterData != null)
                        {
                            Sprite loadedPortrait = CharacterCustomization.PlayerPortraitManager.LoadPortrait();
                            if (loadedPortrait != null)
                            {
                                PlayerMonsterFactory.AssignPlayerVisuals(monsterData, loadedPortrait, null, null);
                                Debug.Log($"[InventoryManager] Loaded player portrait from persistent storage");
                            }

                            Debug.Log($"[InventoryManager] Deserialized player monster: {monsterData.MonsterName}");
                        }
                        else
                        {
                            Debug.LogError($"[InventoryManager] Failed to deserialize player monster!");
                            continue;
                        }
                    }
                    else
                    {
                        Debug.LogError($"[InventoryManager] Player monster data not found in PlayerCharacterSaveModule! ID: {serializedMonster.monsterDataId}");
                        continue;
                    }
                }
                else
                {
                    monsterData = monsterDatabase.GetMonsterById(serializedMonster.monsterDataId);
                }
                
                if (monsterData != null)
                {
                    var instance = new MonsterInstance(
                        monsterData,
                        serializedMonster.currentLevel,
                        serializedMonster.currentStars,
                        isEnemy: false,
                        chapterId: 0,
                        existingInstanceId: serializedMonster.uniqueInstanceId,
                        isPlayerCharacter: serializedMonster.isPlayerCharacter,
                        evolutionStage: serializedMonster.evolutionStage
                    );
                    instance.GainExperience(serializedMonster.currentExperience);
                    instance.SetLocked(serializedMonster.isLocked);

                    for (int i = 0; i < serializedMonster.equippedRuneIds.Length && i < 6; i++)
                    {
                        string runeId = serializedMonster.equippedRuneIds[i];
                        if (!string.IsNullOrEmpty(runeId))
                        {
                            var runeData = runeDatabase.GetRuneById(runeId);
                            if (runeData != null)
                            {
                                instance.EquipRune(runeData);
                            }
                        }
                    }

                    monsterInstances[instance.InstanceId] = instance;
                }
            }
        }

        public int GetCurrency(CurrencyType currencyType)
        {
            return inventoryData.currencies.TryGetValue(currencyType, out int amount) ? amount : 0;
        }

        public bool AddCurrency(CurrencyType currencyType, int amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("Cannot add negative currency amount.");
                return false;
            }

            if (!inventoryData.currencies.ContainsKey(currencyType))
            {
                inventoryData.currencies[currencyType] = 0;
            }

            inventoryData.currencies[currencyType] += amount;
            OnCurrencyChanged?.Invoke(currencyType, inventoryData.currencies[currencyType]);
            return true;
        }

        public bool SpendCurrency(CurrencyType currencyType, int amount)
        {
            if (amount < 0)
            {
                Debug.LogWarning("Cannot spend negative currency amount.");
                return false;
            }

            int currentAmount = GetCurrency(currencyType);
            if (currentAmount < amount)
            {
                Debug.LogWarning($"Not enough {currencyType}. Required: {amount}, Available: {currentAmount}");
                return false;
            }

            inventoryData.currencies[currencyType] -= amount;
            OnCurrencyChanged?.Invoke(currencyType, inventoryData.currencies[currencyType]);
            return true;
        }

        public bool HasCurrency(CurrencyType currencyType, int amount)
        {
            return GetCurrency(currencyType) >= amount;
        }

        public MonsterInstance AddMonster(MonsterData monsterData, int level = 1, int stars = -1, bool isPlayerCharacter = false)
        {
            if (monsterData == null)
            {
                Debug.LogError("Cannot add null monster data.");
                return null;
            }

            if (inventoryData.monsters.Count >= maxMonsterCapacity)
            {
                Debug.LogWarning($"[InventoryManager] Monster inventory is full ({maxMonsterCapacity}/{maxMonsterCapacity}). Cannot add {monsterData.MonsterName}.");
                OnMonsterInventoryFull?.Invoke();
                return null;
            }

            var instance = new MonsterInstance(monsterData, level, stars, isPlayerCharacter: isPlayerCharacter);
            var serializedMonster = new SerializableMonsterInstance(instance);
            serializedMonster.uniqueInstanceId = instance.InstanceId;

            inventoryData.monsters.Add(serializedMonster);
            monsterInstances[instance.InstanceId] = instance;

            OnMonsterAdded?.Invoke(instance);
            
            if (instance.IsPlayerCharacter)
            {
                OnPlayerMonsterCreated?.Invoke(instance);
                Debug.Log($"[InventoryManager] Player monster created: {monsterData.MonsterName} with InstanceId: {instance.InstanceId}");
            }
            
            Debug.Log($"[InventoryManager] Monster added: {monsterData.MonsterName} ({inventoryData.monsters.Count}/{maxMonsterCapacity})");
            return instance;
        }

        public bool RemoveMonster(string uniqueInstanceId)
        {
            if (!monsterInstances.ContainsKey(uniqueInstanceId))
            {
                Debug.LogWarning($"Monster with ID {uniqueInstanceId} not found in inventory.");
                return false;
            }

            var serializedMonster = inventoryData.monsters.FirstOrDefault(m => m.uniqueInstanceId == uniqueInstanceId);
            if (serializedMonster != null)
            {
                inventoryData.monsters.Remove(serializedMonster);
            }

            monsterInstances.Remove(uniqueInstanceId);
            OnMonsterRemoved?.Invoke(uniqueInstanceId);
            return true;
        }

        /// <summary>Evolves a monster to its next evolution stage and triggers a save.</summary>
        public bool EvolveMonster(string uniqueInstanceId)
        {
            if (!monsterInstances.TryGetValue(uniqueInstanceId, out MonsterInstance monsterInstance))
            {
                Debug.LogWarning($"[InventoryManager] Monster with ID {uniqueInstanceId} not found for evolution.");
                return false;
            }

            if (!monsterInstance.CanEvolve())
            {
                Debug.LogWarning($"[InventoryManager] {monsterInstance.MonsterName} cannot evolve further.");
                return false;
            }

            EvolutionCost cost = monsterInstance.GetEvolutionCost();
            if (!HasEvolutionResources(monsterInstance))
            {
                Debug.LogWarning(
                    $"[InventoryManager] Not enough resources to evolve {monsterInstance.MonsterName}. " +
                    $"Required: {cost.SoulCoins:N0} Soul Coins, {cost.SoulFragments:N0} Soul Fragments.");
                return false;
            }

            if (!SpendEvolutionCost(monsterInstance, cost))
                return false;

            bool evolutionSucceeded = monsterInstance.Evolve();
            if (!evolutionSucceeded)
            {
                RefundEvolutionCost(monsterInstance, cost);
                return false;
            }

            OnMonsterEvolved?.Invoke(monsterInstance);
            
            SaveManager.Instance?.SaveGame();

            Debug.Log($"[InventoryManager] {monsterInstance.MonsterName} evolved to stage {monsterInstance.CurrentEvolutionStage}. Save triggered.");
            return true;
        }

        public bool HasEvolutionResources(MonsterInstance monsterInstance)
        {
            if (monsterInstance == null)
                return false;

            EvolutionCost cost = monsterInstance.GetEvolutionCost();
            return HasCurrency(CurrencyType.SoulCoins, cost.SoulCoins) &&
                   HasSoulFragments(monsterInstance.MonsterId, cost.SoulFragments);
        }

        public bool HasEvolutionResources(MonsterInstance monsterInstance, int targetEvolutionStage)
        {
            if (monsterInstance == null)
                return false;

            EvolutionCost cost = monsterInstance.MonsterData.GetEvolutionCostToLevel(
                monsterInstance.CurrentEvolutionStage,
                targetEvolutionStage);

            return HasCurrency(CurrencyType.SoulCoins, cost.SoulCoins) &&
                   HasSoulFragments(monsterInstance.MonsterId, cost.SoulFragments);
        }

        private bool SpendEvolutionCost(MonsterInstance monsterInstance, EvolutionCost cost)
        {
            if (cost.SoulCoins > 0 && !SpendCurrency(CurrencyType.SoulCoins, cost.SoulCoins))
                return false;

            if (cost.SoulFragments > 0 && !SpendSoulFragments(monsterInstance.MonsterId, cost.SoulFragments))
            {
                if (cost.SoulCoins > 0)
                    AddCurrency(CurrencyType.SoulCoins, cost.SoulCoins);

                return false;
            }

            return true;
        }

        private void RefundEvolutionCost(MonsterInstance monsterInstance, EvolutionCost cost)
        {
            if (cost.SoulCoins > 0)
                AddCurrency(CurrencyType.SoulCoins, cost.SoulCoins);

            if (cost.SoulFragments > 0)
                AddSoulFragments(monsterInstance.MonsterId, cost.SoulFragments);
        }

        public MonsterInstance GetMonsterByInstanceId(string uniqueInstanceId)
        {
            return monsterInstances.TryGetValue(uniqueInstanceId, out MonsterInstance instance) ? instance : null;
        }

        public List<MonsterInstance> GetAllMonsters()
        {
            if (monsterInstances == null)
            {
                Debug.LogWarning("[InventoryManager] GetAllMonsters called before initialization");
                return new List<MonsterInstance>();
            }
            
            return monsterInstances.Values.ToList();
        }

        public List<MonsterInstance> GetMonstersByElement(ElementType elementType)
        {
            return monsterInstances.Values.Where(m => m.Element == elementType).ToList();
        }

        public List<MonsterInstance> GetMonstersByStars(int stars)
        {
            return monsterInstances.Values.Where(m => m.CurrentStars == stars).ToList();
        }
        
        public MonsterInstance GetPlayerMonster()
        {
            return monsterInstances.Values.FirstOrDefault(m => m.IsPlayerCharacter);
        }
        
        public bool HasPlayerMonster()
        {
            return GetPlayerMonster() != null;
        }

        public bool CollectSkill(string skillId)
        {
            if (string.IsNullOrEmpty(skillId))
            {
                Debug.LogWarning("Cannot collect skill with empty ID.");
                return false;
            }

            if (inventoryData.collectedSkillIds.Contains(skillId))
            {
                Debug.LogWarning($"Skill {skillId} is already collected.");
                return false;
            }

            inventoryData.collectedSkillIds.Add(skillId);
            OnSkillCollected?.Invoke(skillId);
            return true;
        }

        public bool HasSkill(string skillId)
        {
            return inventoryData.collectedSkillIds.Contains(skillId);
        }

        public string AddRune(RuneData runeData)
        {
            if (runeData == null)
            {
                Debug.LogError("Cannot add null rune data.");
                return null;
            }

            if (inventoryData.runes.Count >= maxRuneCapacity)
            {
                Debug.LogWarning($"[InventoryManager] Rune inventory is full ({maxRuneCapacity}/{maxRuneCapacity}). Cannot add {runeData.name}.");
                OnRuneInventoryFull?.Invoke();
                return null;
            }

            var serializedRune = new SerializableRuneInstance(runeData.RuneId);
            inventoryData.runes.Add(serializedRune);
            runeInstances[serializedRune.uniqueInstanceId] = runeData;

            OnRuneAdded?.Invoke(serializedRune.uniqueInstanceId, serializedRune.runeLevel);
            Debug.Log($"[InventoryManager] Rune added: {runeData.name} ({inventoryData.runes.Count}/{maxRuneCapacity})");
            return serializedRune.uniqueInstanceId;
        }

        public bool RemoveRune(string uniqueInstanceId)
        {
            if (!runeInstances.ContainsKey(uniqueInstanceId))
            {
                Debug.LogWarning($"Rune with ID {uniqueInstanceId} not found in inventory.");
                return false;
            }

            var serializedRune = inventoryData.runes.FirstOrDefault(r => r.uniqueInstanceId == uniqueInstanceId);
            if (serializedRune != null)
            {
                inventoryData.runes.Remove(serializedRune);
            }

            runeInstances.Remove(uniqueInstanceId);
            OnRuneRemoved?.Invoke(uniqueInstanceId);
            return true;
        }

        public RuneData GetRuneByInstanceId(string uniqueInstanceId)
        {
            return runeInstances.TryGetValue(uniqueInstanceId, out RuneData rune) ? rune : null;
        }

        public List<RuneData> GetAllRunes()
        {
            return runeInstances.Values.ToList();
        }

        public Dictionary<string, RuneData> GetAllRunesWithInstanceIds()
        {
            return new Dictionary<string, RuneData>(runeInstances);
        }

        public bool AddMaterial(MaterialData material, int amount)
        {
            if (material == null)
            {
                Debug.LogError("Cannot add null material.");
                return false;
            }

            if (amount <= 0)
            {
                Debug.LogWarning("Cannot add zero or negative material amount.");
                return false;
            }

            if (!inventoryData.materials.ContainsKey(material.MaterialId))
            {
                inventoryData.materials[material.MaterialId] = 0;
            }

            int newAmount = Mathf.Min(
                inventoryData.materials[material.MaterialId] + amount,
                material.MaxStackSize
            );

            int actualAdded = newAmount - inventoryData.materials[material.MaterialId];
            inventoryData.materials[material.MaterialId] = newAmount;

            if (actualAdded > 0)
            {
                OnMaterialChanged?.Invoke(material.MaterialId, newAmount);
            }

            return actualAdded == amount;
        }

        public bool RemoveMaterial(string materialId, int amount)
        {
            if (!inventoryData.materials.ContainsKey(materialId))
            {
                Debug.LogWarning($"Material {materialId} not found in inventory.");
                return false;
            }

            if (inventoryData.materials[materialId] < amount)
            {
                Debug.LogWarning($"Not enough {materialId}. Required: {amount}, Available: {inventoryData.materials[materialId]}");
                return false;
            }

            inventoryData.materials[materialId] -= amount;

            if (inventoryData.materials[materialId] <= 0)
            {
                inventoryData.materials.Remove(materialId);
            }

            OnMaterialChanged?.Invoke(materialId, GetMaterialCount(materialId));
            return true;
        }

        public int GetMaterialCount(string materialId)
        {
            return inventoryData.materials.TryGetValue(materialId, out int count) ? count : 0;
        }

        public bool HasMaterial(string materialId, int amount)
        {
            return GetMaterialCount(materialId) >= amount;
        }

        public Dictionary<string, int> GetAllMaterials()
        {
            return new Dictionary<string, int>(inventoryData.materials);
        }

        public MaterialDatabase GetMaterialDatabase()
        {
            return materialDatabase;
        }

        public bool AddSoulFragments(string monsterId, int amount)
        {
            if (string.IsNullOrEmpty(monsterId))
            {
                Debug.LogError("Cannot add soul fragments with null or empty monster ID.");
                return false;
            }

            if (amount <= 0)
            {
                Debug.LogWarning("Cannot add zero or negative soul fragment amount.");
                return false;
            }

            if (!inventoryData.soulFragments.ContainsKey(monsterId))
            {
                inventoryData.soulFragments[monsterId] = 0;
            }

            inventoryData.soulFragments[monsterId] += amount;
            OnSoulFragmentsChanged?.Invoke(monsterId, inventoryData.soulFragments[monsterId]);
            
            MonsterData monsterData = monsterDatabase?.GetMonsterById(monsterId);
            string monsterName = monsterData?.MonsterName ?? monsterId;
            Debug.Log($"[InventoryManager] Added {amount} soul fragments for {monsterName}. Total: {inventoryData.soulFragments[monsterId]}");
            
            return true;
        }

        public bool SpendSoulFragments(string monsterId, int amount)
        {
            if (string.IsNullOrEmpty(monsterId))
            {
                Debug.LogError("Cannot spend soul fragments with null or empty monster ID.");
                return false;
            }

            if (amount <= 0)
            {
                Debug.LogWarning("Cannot spend zero or negative soul fragment amount.");
                return false;
            }

            int currentAmount = GetSoulFragments(monsterId);
            if (currentAmount < amount)
            {
                MonsterData monsterData = monsterDatabase?.GetMonsterById(monsterId);
                string monsterName = monsterData?.MonsterName ?? monsterId;
                Debug.LogWarning($"Not enough soul fragments for {monsterName}. Required: {amount}, Available: {currentAmount}");
                return false;
            }

            inventoryData.soulFragments[monsterId] -= amount;
            OnSoulFragmentsChanged?.Invoke(monsterId, inventoryData.soulFragments[monsterId]);
            
            MonsterData monster = monsterDatabase?.GetMonsterById(monsterId);
            string name = monster?.MonsterName ?? monsterId;
            Debug.Log($"[InventoryManager] Spent {amount} soul fragments for {name}. Remaining: {inventoryData.soulFragments[monsterId]}");
            
            return true;
        }

        public int GetSoulFragments(string monsterId)
        {
            if (string.IsNullOrEmpty(monsterId))
                return 0;

            return inventoryData.soulFragments.TryGetValue(monsterId, out int count) ? count : 0;
        }

        public bool HasSoulFragments(string monsterId, int amount)
        {
            return GetSoulFragments(monsterId) >= amount;
        }

        public Dictionary<string, int> GetAllSoulFragments()
        {
            return new Dictionary<string, int>(inventoryData.soulFragments);
        }

        public bool HasMonsterOfType(string monsterId, string excludeInstanceId = null)
        {
            foreach (var monster in monsterInstances.Values)
            {
                if (monster.MonsterId == monsterId && monster.InstanceId != excludeInstanceId)
                {
                    return true;
                }
            }
            return false;
        }

        public int GetSoulStone(SoulStoneData soulStone)
        {
            if (soulStone == null)
                return 0;

            if (inventoryData == null || inventoryData.soulStones == null)
            {
                Debug.LogWarning("[InventoryManager] inventoryData or soulStones list is null!");
                return 0;
            }

            var stack = inventoryData.soulStones.Find(s => s != null && s.soulStoneId == soulStone.name);
            return stack?.count ?? 0;
        }

        public bool AddSoulStone(SoulStoneData soulStone, int amount)
        {
            if (soulStone == null)
            {
                Debug.LogError("Cannot add null soul stone.");
                return false;
            }

            if (amount < 0)
            {
                Debug.LogWarning("Cannot add negative soul stone amount.");
                return false;
            }

            var stack = inventoryData.soulStones.Find(s => s.soulStoneId == soulStone.name);
            if (stack == null)
            {
                stack = new SoulStoneStack(soulStone.name, 0);
                inventoryData.soulStones.Add(stack);
            }

            stack.count += amount;
            OnSoulStoneChanged?.Invoke(soulStone, stack.count);
            return true;
        }

        public bool SpendSoulStone(SoulStoneData soulStone, int amount)
        {
            if (soulStone == null)
            {
                Debug.LogError("Cannot spend null soul stone.");
                return false;
            }

            if (amount < 0)
            {
                Debug.LogWarning("Cannot spend negative soul stone amount.");
                return false;
            }

            int currentAmount = GetSoulStone(soulStone);
            if (currentAmount < amount)
            {
                Debug.LogWarning($"Not enough {soulStone.StoneName}. Required: {amount}, Available: {currentAmount}");
                return false;
            }

            var stack = inventoryData.soulStones.Find(s => s.soulStoneId == soulStone.name);
            if (stack != null)
            {
                stack.count -= amount;
                OnSoulStoneChanged?.Invoke(soulStone, stack.count);
                return true;
            }

            return false;
        }

        public bool HasSoulStone(SoulStoneData soulStone, int amount)
        {
            return GetSoulStone(soulStone) >= amount;
        }

        public SoulStoneData GetSoulStoneByName(string stoneName)
        {
            return availableSoulStones?.Find(s => s.name == stoneName);
        }

        public List<(SoulStoneData stone, int count)> GetAllSoulStones()
        {
            var result = new List<(SoulStoneData, int)>();

            if (availableSoulStones == null)
                return result;

            foreach (var soulStone in availableSoulStones)
            {
                int count = GetSoulStone(soulStone);
                result.Add((soulStone, count));
            }

            return result;
        }

        public int GetMonsterInventoryCount()
        {
            return inventoryData.monsters.Count;
        }

        public int GetMaxMonsterCapacity()
        {
            return maxMonsterCapacity;
        }

        public int GetRuneInventoryCount()
        {
            return inventoryData.runes.Count;
        }

        public int GetMaxRuneCapacity()
        {
            return maxRuneCapacity;
        }

        public bool HasMonsterInventorySpace()
        {
            return inventoryData.monsters.Count < maxMonsterCapacity;
        }

        public bool HasRuneInventorySpace()
        {
            return inventoryData.runes.Count < maxRuneCapacity;
        }

        public int GetSkillLevel(string skillId)
        {
            if (string.IsNullOrEmpty(skillId))
                return 1;

            if (inventoryData.skillLevels == null)
            {
                inventoryData.skillLevels = new Dictionary<string, int>();
                return 1;
            }

            return inventoryData.skillLevels.TryGetValue(skillId, out int level) ? level : 1;
        }

        public bool UpgradeSkill(SkillData skill)
        {
            if (skill == null)
            {
                Debug.LogError("[InventoryManager] Cannot upgrade null skill.");
                return false;
            }

            if (string.IsNullOrEmpty(skill.OwnerMonsterId))
            {
                Debug.LogError($"[InventoryManager] Skill '{skill.SkillName}' heeft geen owner monster ID ingesteld.");
                return false;
            }

            int currentLevel = GetSkillLevel(skill.SkillId);
            
            if (!skill.CanUpgrade(currentLevel))
            {
                Debug.LogWarning($"[InventoryManager] Skill '{skill.SkillName}' is al op max level ({skill.GetMaxLevel()}).");
                return false;
            }

            int upgradeCost = skill.GetUpgradeCost(currentLevel);
            
            if (!HasSoulFragments(skill.OwnerMonsterId, upgradeCost))
            {
                int currentFragments = GetSoulFragments(skill.OwnerMonsterId);
                MonsterData ownerMonster = monsterDatabase?.GetMonsterById(skill.OwnerMonsterId);
                string monsterName = ownerMonster?.MonsterName ?? skill.OwnerMonsterId;
                
                Debug.LogWarning($"[InventoryManager] Niet genoeg soul fragments voor '{skill.SkillName}'. Nodig: {upgradeCost}x {monsterName} fragments, Beschikbaar: {currentFragments}");
                return false;
            }

            if (!SpendSoulFragments(skill.OwnerMonsterId, upgradeCost))
            {
                Debug.LogError($"[InventoryManager] Fout bij uitgeven van soul fragments voor '{skill.SkillName}'.");
                return false;
            }

            if (inventoryData.skillLevels == null)
            {
                inventoryData.skillLevels = new Dictionary<string, int>();
            }

            int newLevel = currentLevel + 1;
            inventoryData.skillLevels[skill.SkillId] = newLevel;

            MonsterData monster = monsterDatabase?.GetMonsterById(skill.OwnerMonsterId);
            string name = monster?.MonsterName ?? skill.OwnerMonsterId;
            
            Debug.Log($"[InventoryManager] Skill '{skill.SkillName}' upgraded naar level {newLevel}! Gebruikt: {upgradeCost}x {name} fragments.");
            OnSkillUpgraded?.Invoke(skill.SkillId, newLevel);
            
            return true;
        }

        public bool CanUpgradeSkill(SkillData skill)
        {
            if (skill == null || string.IsNullOrEmpty(skill.OwnerMonsterId))
                return false;

            int currentLevel = GetSkillLevel(skill.SkillId);
            
            if (!skill.CanUpgrade(currentLevel))
                return false;

            int upgradeCost = skill.GetUpgradeCost(currentLevel);
            return HasSoulFragments(skill.OwnerMonsterId, upgradeCost);
        }

        public (int currentLevel, int maxLevel, int upgradeCost, int availableFragments, bool canUpgrade) GetSkillUpgradeInfo(SkillData skill)
        {
            if (skill == null || string.IsNullOrEmpty(skill.OwnerMonsterId))
            {
                return (1, 1, 0, 0, false);
            }

            int currentLevel = GetSkillLevel(skill.SkillId);
            int maxLevel = skill.GetMaxLevel();
            int upgradeCost = skill.GetUpgradeCost(currentLevel);
            int availableFragments = GetSoulFragments(skill.OwnerMonsterId);
            bool canUpgrade = CanUpgradeSkill(skill);

            return (currentLevel, maxLevel, upgradeCost, availableFragments, canUpgrade);
        }

        public Dictionary<string, int> GetAllSkillLevels()
        {
            if (inventoryData.skillLevels == null)
            {
                inventoryData.skillLevels = new Dictionary<string, int>();
            }
            
            return new Dictionary<string, int>(inventoryData.skillLevels);
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                SaveManager.OnAfterLoad -= RebuildAfterModuleLoad;
                SaveManager.OnNewGameStarted -= ResetInventory;

                instance = null;
            }
        }
    }
}
