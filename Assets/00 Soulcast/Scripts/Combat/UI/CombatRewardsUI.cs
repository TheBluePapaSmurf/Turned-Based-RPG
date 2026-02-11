using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Core;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Managers;
using Soulcast.Combat.Data;
using Soulcast.Inventory;
using Soulcast.Enemy;
using Soulcast.SaveSystem;

namespace Soulcast.Combat.UI
{
    public class SoulStoneDropResult
    {
        public SoulStoneData soulStone;
        public int quantity;
        
        public SoulStoneDropResult(SoulStoneData soulStone, int quantity)
        {
            this.soulStone = soulStone;
            this.quantity = quantity;
        }
    }
    
    public class CombatRewardsUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject rewardsPanel;
        [SerializeField] private TextMeshProUGUI titleText;
        
        [Header("Currency Displays")]
        [SerializeField] private TextMeshProUGUI soulCoinsText;
        [SerializeField] private TextMeshProUGUI crystalsText;
        
        [Header("XP Display")]
        [SerializeField] private GameObject xpRewardsContainer;
        [SerializeField] private GameObject monsterXPRewardPrefab;
        
        [Header("Soul Stone Display")]
        [SerializeField] private GameObject soulStoneRewardsContainer;
        [SerializeField] private GameObject soulStoneRewardPrefab;
        
        [Header("Rune Display")]
        [SerializeField] private GameObject runeRewardsContainer;
        [SerializeField] private GameObject runeRewardPrefab;
        
        [Header("Animation")]
        [SerializeField] private float animationDelay = 0.3f;
        [SerializeField] private float monsterXPAnimationDelay = 0.5f;
        
        [Header("Continue Button")]
        [SerializeField] private Button continueButton;
        
        private EnemyTeamManager.BattleRewards currentRewards;
        private List<MonsterInstance> playerTeam;
        private List<SoulStoneDropResult> droppedSoulStones = new List<SoulStoneDropResult>();
        private bool isAnimating;
        
        private void Awake()
        {
            if (rewardsPanel != null)
            {
                rewardsPanel.SetActive(false);
            }
            
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClicked);
            }
        }
        
        private void OnEnable()
        {
            Debug.Log("[CombatRewardsUI] OnEnable - Subscribing to CombatEvents.OnVictory");
            CombatEvents.OnVictory += HandleVictory;
        }
        
        private void OnDisable()
        {
            Debug.Log("[CombatRewardsUI] OnDisable - Unsubscribing from CombatEvents.OnVictory");
            CombatEvents.OnVictory -= HandleVictory;
        }
        
        private void HandleVictory(CombatTeam winner)
        {
            Debug.Log($"[CombatRewardsUI] HandleVictory called with winner: {winner}");
            if (winner == CombatTeam.Player)
            {
                Debug.Log("[CombatRewardsUI] Player won - Marking victory in CombatTransitionManager");
                if (CombatTransitionManager.Instance != null)
                {
                    CombatTransitionManager.Instance.MarkPlayerVictory();
                }
                
                Debug.Log("[CombatRewardsUI] Player won - Starting ShowVictoryRewards coroutine");
                StartCoroutine(ShowVictoryRewards());
            }
            else
            {
                Debug.Log($"[CombatRewardsUI] Winner is not Player, ignoring (winner: {winner})");
            }
        }
        
        private IEnumerator ShowVictoryRewards()
        {
            Debug.Log("[CombatRewardsUI] ShowVictoryRewards coroutine started");
            yield return new WaitForSeconds(1f);
            
            Debug.Log("[CombatRewardsUI] Checking for rewards sources...");
            
            if (CombatTransitionManager.Instance != null && CombatTransitionManager.Instance.PendingRewards != null)
            {
                currentRewards = CombatTransitionManager.Instance.PendingRewards;
                Debug.Log("[CombatRewardsUI] Rewards opgehaald van CombatTransitionManager");
            }
            else
            {
                Debug.Log("[CombatRewardsUI] No pending rewards in CombatTransitionManager, trying fallback...");
                EnemyTeamManager enemyTeamManager = FindFirstObjectByType<EnemyTeamManager>();
                
                if (enemyTeamManager != null)
                {
                    currentRewards = enemyTeamManager.Rewards;
                    Debug.Log("[CombatRewardsUI] Rewards opgehaald van EnemyTeamManager (fallback voor in-scene testing)");
                }
                else
                {
                    Debug.LogWarning("[CombatRewardsUI] Geen rewards gevonden - noch in CombatTransitionManager, noch in scene EnemyTeamManager");
                    yield break;
                }
            }
            
            if (currentRewards == null)
            {
                Debug.LogWarning("[CombatRewardsUI] CurrentRewards is null");
                yield break;
            }
            
            Debug.Log($"[CombatRewardsUI] Rewards found: {currentRewards.soulCoins} coins, {currentRewards.crystals} crystals, {currentRewards.experiencePerMonster} XP");
            
            if (PlayerTeamManager.Instance != null)
            {
                playerTeam = PlayerTeamManager.Instance.GetActiveTeam();
                Debug.Log($"[CombatRewardsUI] Player team has {playerTeam?.Count ?? 0} monsters");
            }
            
            Debug.Log("[CombatRewardsUI] Calling ShowRewardsPanel()");
            ShowRewardsPanel();
            
            Debug.Log("[CombatRewardsUI] Starting AnimateRewards()");
            yield return StartCoroutine(AnimateRewards());
            
            Debug.Log("[CombatRewardsUI] Calling GiveRewardsToPlayer()");
            GiveRewardsToPlayer();
            
            Debug.Log("[CombatRewardsUI] ShowVictoryRewards coroutine completed");
        }
        
        private void ShowRewardsPanel()
        {
            Debug.Log($"[CombatRewardsUI] ShowRewardsPanel called - rewardsPanel is {(rewardsPanel != null ? "not null" : "NULL")}");
            
            if (rewardsPanel != null)
            {
                Debug.Log($"[CombatRewardsUI] Setting rewardsPanel active state to TRUE (was: {rewardsPanel.activeSelf})");
                rewardsPanel.SetActive(true);
                Debug.Log($"[CombatRewardsUI] rewardsPanel.activeSelf is now: {rewardsPanel.activeSelf}");
            }
            else
            {
                Debug.LogError("[CombatRewardsUI] rewardsPanel is NULL! Cannot show rewards!");
            }
            
            if (titleText != null)
            {
                titleText.text = "Victory!";
            }
            
            ClearRewardDisplays();
            
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(false);
            }
        }
        
        private void ClearRewardDisplays()
        {
            if (soulCoinsText != null)
            {
                soulCoinsText.text = "0";
            }
            
            if (crystalsText != null)
            {
                crystalsText.text = "0";
            }
            
            if (xpRewardsContainer != null)
            {
                foreach (Transform child in xpRewardsContainer.transform)
                {
                    Destroy(child.gameObject);
                }
            }
            
            if (soulStoneRewardsContainer != null)
            {
                foreach (Transform child in soulStoneRewardsContainer.transform)
                {
                    Destroy(child.gameObject);
                }
            }
            
            if (runeRewardsContainer != null)
            {
                foreach (Transform child in runeRewardsContainer.transform)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        
        private IEnumerator AnimateRewards()
        {
            isAnimating = true;
            
            droppedSoulStones.Clear();
            RollSoulStoneDrops();
            
            yield return new WaitForSeconds(animationDelay);
            AnimateCurrency(soulCoinsText, currentRewards.soulCoins);
            
            yield return new WaitForSeconds(animationDelay);
            AnimateCurrency(crystalsText, currentRewards.crystals);
            
            yield return new WaitForSeconds(animationDelay);
            yield return AnimateMonsterXP();
            
            yield return new WaitForSeconds(animationDelay);
            AnimateSoulStoneRewards();
            
            yield return new WaitForSeconds(animationDelay);
            AnimateRuneRewards();
            
            yield return new WaitForSeconds(animationDelay);
            
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(true);
            }
            
            isAnimating = false;
        }
        
        private void AnimateCurrency(TextMeshProUGUI textField, int targetValue)
        {
            if (textField != null)
            {
                StartCoroutine(AnimateNumber(textField, 0, targetValue, 0.5f));
            }
        }
        
        private IEnumerator AnimateNumber(TextMeshProUGUI textField, int startValue, int endValue, float duration)
        {
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                int currentValue = Mathf.RoundToInt(Mathf.Lerp(startValue, endValue, progress));
                textField.text = currentValue.ToString("N0");
                yield return null;
            }
            
            textField.text = endValue.ToString("N0");
        }
        
        private IEnumerator AnimateMonsterXP()
        {
            if (playerTeam == null || playerTeam.Count == 0 || xpRewardsContainer == null || monsterXPRewardPrefab == null)
            {
                yield break;
            }
            
            foreach (var monster in playerTeam)
            {
                if (monster != null)
                {
                    GameObject xpRewardInstance = Instantiate(monsterXPRewardPrefab, xpRewardsContainer.transform);
                    
                    TextMeshProUGUI monsterNameText = xpRewardInstance.transform.Find("MonsterName")?.GetComponent<TextMeshProUGUI>();
                    TextMeshProUGUI xpAmountText = xpRewardInstance.transform.Find("XPAmount")?.GetComponent<TextMeshProUGUI>();
                    TextMeshProUGUI levelUpText = xpRewardInstance.transform.Find("LevelUp")?.GetComponent<TextMeshProUGUI>();
                    
                    if (monsterNameText != null)
                    {
                        monsterNameText.text = $"{monster.MonsterName} Lv.{monster.CurrentLevel}";
                    }
                    
                    int previousLevel = monster.CurrentLevel;
                    int xpGained = currentRewards.experiencePerMonster;
                    
                    if (xpAmountText != null)
                    {
                        xpAmountText.text = $"+{xpGained} XP";
                    }
                    
                    if (levelUpText != null)
                    {
                        levelUpText.gameObject.SetActive(false);
                    }
                    
                    yield return new WaitForSeconds(monsterXPAnimationDelay);
                }
            }
        }
        
        private void RollSoulStoneDrops()
        {
            if (currentRewards.soulStoneRewards == null || currentRewards.soulStoneRewards.Count == 0)
            {
                return;
            }
            
            foreach (var soulStoneReward in currentRewards.soulStoneRewards)
            {
                if (soulStoneReward.soulStone == null)
                {
                    continue;
                }
                
                float randomValue = UnityEngine.Random.Range(0f, 100f);
                
                if (randomValue <= soulStoneReward.dropRate)
                {
                    droppedSoulStones.Add(new SoulStoneDropResult(soulStoneReward.soulStone, soulStoneReward.quantity));
                    Debug.Log($"[CombatRewardsUI] Soul Stone drop succeeded: {soulStoneReward.quantity}x {soulStoneReward.soulStone.StoneName} (rolled {randomValue:F1}%, needed <= {soulStoneReward.dropRate}%)");
                }
                else
                {
                    Debug.Log($"[CombatRewardsUI] Soul Stone drop failed: {soulStoneReward.soulStone.StoneName} (rolled {randomValue:F1}%, needed <= {soulStoneReward.dropRate}%)");
                }
            }
        }
        
        private void AnimateSoulStoneRewards()
        {
            if (droppedSoulStones.Count == 0 || soulStoneRewardsContainer == null || soulStoneRewardPrefab == null)
            {
                return;
            }
            
            foreach (var dropResult in droppedSoulStones)
            {
                GameObject soulStoneRewardInstance = Instantiate(soulStoneRewardPrefab, soulStoneRewardsContainer.transform);
                
                TextMeshProUGUI stoneNameText = soulStoneRewardInstance.transform.Find("StoneName")?.GetComponent<TextMeshProUGUI>();
                TextMeshProUGUI stoneQuantityText = soulStoneRewardInstance.transform.Find("StoneQuantity")?.GetComponent<TextMeshProUGUI>();
                Image stoneIcon = soulStoneRewardInstance.transform.Find("StoneIcon")?.GetComponent<Image>();
                
                if (stoneNameText != null)
                {
                    stoneNameText.text = dropResult.soulStone.StoneName;
                }
                
                if (stoneQuantityText != null)
                {
                    stoneQuantityText.text = $"x{dropResult.quantity}";
                }
                
                if (stoneIcon != null && dropResult.soulStone.Icon != null)
                {
                    stoneIcon.sprite = dropResult.soulStone.Icon;
                    stoneIcon.enabled = true;
                }
                else if (stoneIcon != null)
                {
                    stoneIcon.enabled = false;
                }
            }
        }
        
        private void AnimateRuneRewards()
        {
            if (currentRewards.runeRewards == null || currentRewards.runeRewards.Count == 0 || runeRewardsContainer == null || runeRewardPrefab == null)
            {
                return;
            }
            
            foreach (var runeReward in currentRewards.runeRewards)
            {
                GameObject runeRewardInstance = Instantiate(runeRewardPrefab, runeRewardsContainer.transform);
                
                TextMeshProUGUI runeNameText = runeRewardInstance.transform.Find("RuneName")?.GetComponent<TextMeshProUGUI>();
                TextMeshProUGUI runeQuantityText = runeRewardInstance.transform.Find("RuneQuantity")?.GetComponent<TextMeshProUGUI>();
                Image runeIcon = runeRewardInstance.transform.Find("RuneIcon")?.GetComponent<Image>();
                
                if (runeNameText != null)
                {
                    runeNameText.text = $"{runeReward.setType} Rune ({runeReward.rarity})";
                }
                
                if (runeQuantityText != null)
                {
                    runeQuantityText.text = $"x{runeReward.quantity}";
                }
                
                if (runeIcon != null)
                {
                    runeIcon.enabled = false;
                }
            }
        }
        
        private void GiveRewardsToPlayer()
        {
            if (InventoryManager.Instance != null)
            {
                if (currentRewards.soulCoins > 0)
                {
                    InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, currentRewards.soulCoins);
                    Debug.Log($"[CombatRewardsUI] Awarded {currentRewards.soulCoins} Soul Coins");
                }
                
                if (currentRewards.crystals > 0)
                {
                    InventoryManager.Instance.AddCurrency(CurrencyType.Crystals, currentRewards.crystals);
                    Debug.Log($"[CombatRewardsUI] Awarded {currentRewards.crystals} Crystals");
                }
                
                if (currentRewards.runeRewards != null && currentRewards.runeRewards.Count > 0)
                {
                    GiveRuneRewardsToPlayer();
                }
                
                if (droppedSoulStones.Count > 0)
                {
                    GiveSoulStonesToPlayer();
                }
            }
            
            if (currentRewards.experiencePerMonster > 0)
            {
                Debug.Log($"[CombatRewardsUI] XP reward exists: {currentRewards.experiencePerMonster} XP");
                Debug.Log($"[CombatRewardsUI] playerTeam field is {(playerTeam != null ? "not null" : "NULL")}");
                Debug.Log($"[CombatRewardsUI] PlayerTeamManager.Instance is {(PlayerTeamManager.Instance != null ? "not null" : "NULL")}");
                
                GiveExperienceToPlayerTeam(currentRewards.experiencePerMonster);
            }
            else
            {
                Debug.LogWarning($"[CombatRewardsUI] NO XP reward - experiencePerMonster = {currentRewards.experiencePerMonster}");
            }
            
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SaveGame();
                Debug.Log("[CombatRewardsUI] Game saved after awarding rewards");
            }
        }
        
        private void GiveRuneRewardsToPlayer()
        {
            int totalRunesAdded = 0;
            int runesSkipped = 0;
            
            foreach (var runeReward in currentRewards.runeRewards)
            {
                for (int i = 0; i < runeReward.quantity; i++)
                {
                    if (!InventoryManager.Instance.HasRuneInventorySpace())
                    {
                        runesSkipped++;
                        Debug.LogWarning($"[CombatRewardsUI] Rune inventory vol! Rune niet toegevoegd (Set: {runeReward.setType}, Rarity: {runeReward.rarity})");
                        continue;
                    }
                    
                    RuneData selectedRune = GetRandomRuneBySetAndRarity(runeReward.setType, runeReward.rarity);
                    
                    if (selectedRune != null)
                    {
                        string runeInstanceId = InventoryManager.Instance.AddRune(selectedRune);
                        if (!string.IsNullOrEmpty(runeInstanceId))
                        {
                            totalRunesAdded++;
                            Debug.Log($"[CombatRewardsUI] Rune toegevoegd: {selectedRune.name} (Set: {runeReward.setType}, Rarity: {runeReward.rarity})");
                        }
                        else
                        {
                            runesSkipped++;
                        }
                    }
                    else
                    {
                        runesSkipped++;
                        Debug.LogWarning($"[CombatRewardsUI] Geen rune gevonden voor Set: {runeReward.setType}, Rarity: {runeReward.rarity}");
                    }
                }
            }
            
            string summary = $"[CombatRewardsUI] Rune rewards: {totalRunesAdded} toegevoegd";
            if (runesSkipped > 0)
            {
                summary += $", {runesSkipped} overgeslagen";
            }
            Debug.Log(summary);
        }
        
        private void GiveSoulStonesToPlayer()
        {
            int totalSoulStonesAdded = 0;
            
            foreach (var dropResult in droppedSoulStones)
            {
                bool added = InventoryManager.Instance.AddSoulStone(dropResult.soulStone, dropResult.quantity);
                if (added)
                {
                    totalSoulStonesAdded += dropResult.quantity;
                    Debug.Log($"[CombatRewardsUI] Soul Stone toegevoegd: {dropResult.quantity}x {dropResult.soulStone.StoneName}");
                }
                else
                {
                    Debug.LogWarning($"[CombatRewardsUI] Soul Stone kon niet worden toegevoegd: {dropResult.soulStone.StoneName}");
                }
            }
            
            if (totalSoulStonesAdded > 0)
            {
                Debug.Log($"[CombatRewardsUI] Soul Stone rewards: {totalSoulStonesAdded} toegevoegd");
            }
        }
        
        private RuneData GetRandomRuneBySetAndRarity(RuneSetType setType, RuneRarity rarity)
        {
            List<RuneData> matchingRunes = new List<RuneData>();
            
            if (InventoryManager.Instance != null && InventoryManager.Instance.RuneDatabase != null)
            {
                matchingRunes = InventoryManager.Instance.RuneDatabase.GetRunesBySetAndRarity(setType, rarity);
                Debug.Log($"[CombatRewardsUI] Using RuneDatabase - Found {matchingRunes.Count} runes for Set: {setType}, Rarity: {rarity}");
            }
            else
            {
                Debug.LogWarning($"[CombatRewardsUI] RuneDatabase reference is missing! Trying fallback methods...");
                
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
                Debug.Log($"[CombatRewardsUI] Editor fallback - Found {matchingRunes.Count} runes");
#else
                Debug.LogError("[CombatRewardsUI] In build without RuneDatabase! Cannot find runes. Please assign RuneDatabase to InventoryManager.");
                return null;
#endif
            }
            
            if (matchingRunes.Count == 0)
            {
                Debug.LogWarning($"[CombatRewardsUI] Geen runes gevonden voor Set: {setType}, Rarity: {rarity}");
                return null;
            }
            
            int randomIndex = UnityEngine.Random.Range(0, matchingRunes.Count);
            RuneData selectedRune = matchingRunes[randomIndex];
            
            Debug.Log($"[CombatRewardsUI] Random rune geselecteerd: {selectedRune.name} (Slot {selectedRune.Slot}) uit {matchingRunes.Count} mogelijke opties");
            
            return selectedRune;
        }
        
        private void GiveExperienceToPlayerTeam(int experience)
        {
            Debug.Log($"[CombatRewardsUI] GiveExperienceToPlayerTeam called with {experience} XP");
            
            if (PlayerTeamManager.Instance == null)
            {
                Debug.LogError("[CombatRewardsUI] PlayerTeamManager.Instance is NULL!");
                return;
            }
            
            List<MonsterInstance> activeTeam = PlayerTeamManager.Instance.GetActiveTeam();
            
            if (activeTeam == null || activeTeam.Count == 0)
            {
                Debug.LogWarning("[CombatRewardsUI] Geen actief player team gevonden");
                return;
            }
            
            Debug.Log($"[CombatRewardsUI] Active team has {activeTeam.Count} monsters");
            
            int monstersReceivedXP = 0;
            foreach (var monster in activeTeam)
            {
                if (monster != null)
                {
                    Debug.Log($"[CombatRewardsUI] Monster BEFORE XP: {monster.MonsterName} - Level {monster.CurrentLevel}, XP: {monster.CurrentExperience}");
                    
                    int previousLevel = monster.CurrentLevel;
                    int previousXP = monster.CurrentExperience;
                    
                    monster.GainExperience(experience);
                    
                    int newLevel = monster.CurrentLevel;
                    int newXP = monster.CurrentExperience;
                    
                    Debug.Log($"[CombatRewardsUI] Monster AFTER XP: {monster.MonsterName} - Level {newLevel}, XP: {newXP}");
                    Debug.Log($"[CombatRewardsUI] XP change: {previousXP} -> {newXP} (gained {newXP - previousXP})");
                    
                    if (newLevel > previousLevel)
                    {
                        Debug.Log($"[CombatRewardsUI] {monster.MonsterName} levelde op van level {previousLevel} naar {newLevel}!");
                        ShowLevelUpNotification(monster, previousLevel, newLevel);
                    }
                    
                    monstersReceivedXP++;
                }
            }
            
            Debug.Log($"[CombatRewardsUI] {experience} XP uitgedeeld aan {monstersReceivedXP} monsters");
        }
        
        private void ShowLevelUpNotification(MonsterInstance monster, int oldLevel, int newLevel)
        {
            if (xpRewardsContainer == null)
            {
                return;
            }
            
            foreach (Transform child in xpRewardsContainer.transform)
            {
                TextMeshProUGUI monsterNameText = child.Find("MonsterName")?.GetComponent<TextMeshProUGUI>();
                TextMeshProUGUI levelUpText = child.Find("LevelUp")?.GetComponent<TextMeshProUGUI>();
                
                if (monsterNameText != null && monsterNameText.text.Contains(monster.MonsterName))
                {
                    if (levelUpText != null)
                    {
                        levelUpText.gameObject.SetActive(true);
                        levelUpText.text = $"LEVEL UP! {oldLevel} → {newLevel}";
                    }
                    
                    monsterNameText.text = $"{monster.MonsterName} Lv.{newLevel}";
                    break;
                }
            }
        }
        
        private void OnContinueClicked()
        {
            if (isAnimating)
            {
                return;
            }
            
            HideRewardsPanel();
            
            if (CombatTransitionManager.Instance != null && CombatTransitionManager.Instance.HasReturnScene)
            {
                Debug.Log("[CombatRewardsUI] Returning to overworld scene...");
                CombatTransitionManager.Instance.ReturnToOverworld();
            }
            else
            {
                Debug.Log("[CombatRewardsUI] Geen return scene - blijven in huidige scene (test modus)");
            }
        }
        
        private void HideRewardsPanel()
        {
            if (rewardsPanel != null)
            {
                rewardsPanel.SetActive(false);
            }
        }
    }
}
