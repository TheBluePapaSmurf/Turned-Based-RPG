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
    public class InventoryManager : MonoBehaviour, ISaveable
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

        private InventoryData inventoryData;
        private Dictionary<string, MonsterInstance> monsterInstances;
        private Dictionary<string, RuneData> runeInstances;

        public static event Action<CurrencyType, int> OnCurrencyChanged;
        public static event Action<MonsterInstance> OnMonsterAdded;
        public static event Action<string> OnMonsterRemoved;
        public static event Action<string> OnSkillCollected;
        public static event Action<string, int> OnRuneAdded;
        public static event Action<string> OnRuneRemoved;
        public static event Action<string, int> OnMaterialChanged;

        public IReadOnlyDictionary<CurrencyType, int> Currencies => inventoryData.currencies;
        public IReadOnlyCollection<MonsterInstance> Monsters => monsterInstances.Values;
        public IReadOnlyCollection<string> CollectedSkills => inventoryData.collectedSkillIds;
        public IReadOnlyCollection<RuneData> Runes => runeInstances.Values;
        public IReadOnlyDictionary<string, int> Materials => inventoryData.materials;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeInventory();
            RegisterSaveSystem();
        }

        private void InitializeInventory()
        {
            inventoryData = new InventoryData();
            monsterInstances = new Dictionary<string, MonsterInstance>();
            runeInstances = new Dictionary<string, RuneData>();
        }

        private void RegisterSaveSystem()
        {
            SaveManager.OnBeforeSave += () => SaveState(SaveManager.Instance.GetCurrentSaveData());
            SaveManager.OnAfterLoad += () => LoadState(SaveManager.Instance.GetCurrentSaveData());
        }

        public void SaveState(SaveData saveData)
        {
            saveData.inventoryData = inventoryData;
        }

        public void LoadState(SaveData saveData)
        {
            if (saveData.inventoryData != null)
            {
                inventoryData = saveData.inventoryData;
                RebuildRuntimeInstances();
            }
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

            foreach (var serializedMonster in inventoryData.monsters)
            {
                var monsterData = monsterDatabase.GetMonsterById(serializedMonster.monsterDataId);
                if (monsterData != null)
                {
                    var instance = new MonsterInstance(
                        monsterData,
                        serializedMonster.currentLevel,
                        serializedMonster.currentStars
                    );
                    instance.GainExperience(serializedMonster.currentExperience);
                    instance.SetLocked(serializedMonster.isLocked);

                    monsterInstances[serializedMonster.uniqueInstanceId] = instance;
                }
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

        public MonsterInstance AddMonster(MonsterData monsterData, int level = 1, int stars = -1)
        {
            if (monsterData == null)
            {
                Debug.LogError("Cannot add null monster data.");
                return null;
            }

            var instance = new MonsterInstance(monsterData, level, stars);
            var serializedMonster = new SerializableMonsterInstance(instance);

            inventoryData.monsters.Add(serializedMonster);
            monsterInstances[serializedMonster.uniqueInstanceId] = instance;

            OnMonsterAdded?.Invoke(instance);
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

        public MonsterInstance GetMonsterByInstanceId(string uniqueInstanceId)
        {
            return monsterInstances.TryGetValue(uniqueInstanceId, out MonsterInstance instance) ? instance : null;
        }

        public List<MonsterInstance> GetAllMonsters()
        {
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

            var serializedRune = new SerializableRuneInstance(runeData.RuneId);
            inventoryData.runes.Add(serializedRune);
            runeInstances[serializedRune.uniqueInstanceId] = runeData;

            OnRuneAdded?.Invoke(serializedRune.uniqueInstanceId, serializedRune.runeLevel);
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

        private void OnDestroy()
        {
            if (instance == this)
            {
                SaveManager.OnBeforeSave -= () => SaveState(SaveManager.Instance.GetCurrentSaveData());
                SaveManager.OnAfterLoad -= () => LoadState(SaveManager.Instance.GetCurrentSaveData());
            }
        }
    }
}
