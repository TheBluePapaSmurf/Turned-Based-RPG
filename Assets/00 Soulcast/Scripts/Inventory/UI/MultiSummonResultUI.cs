using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    public class MultiSummonResultUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private CanvasGroup resultCanvasGroup;
        
        [Header("Monster Items Grid")]
        [SerializeField] private Transform monsterItemsContainer;
        [SerializeField] private GameObject monsterItemPrefab;
        
        [Header("Center 3D Model Display")]
        [SerializeField] private Transform centerModelSpawnPoint;
        [SerializeField] private UnityEngine.Camera modelCamera;
        [SerializeField] private UnityEngine.UI.RawImage modelRenderDisplay;
        
        [Header("Buttons")]
        [SerializeField] private Button viewDetailsButton;
        [SerializeField] private Button closeButton;
        
        [Header("Animation Settings")]
        [SerializeField] private float itemSpawnDelay = 0.1f;
        [SerializeField] private float modelSpawnDelay = 0.5f;
        
        private GameObject currentCenterModel;
        private List<MonsterInstance> currentMonsters;
        private List<SummonReward> currentRewards;

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }
            
            if (viewDetailsButton != null)
            {
                viewDetailsButton.onClick.AddListener(OnViewDetails);
            }

            Hide();
        }

        public void Show(List<SummonReward> rewards)
        {
            if (rewards == null || rewards.Count == 0)
            {
                Debug.LogError("[MultiSummonResultUI] No rewards to display!");
                return;
            }

            currentRewards = rewards;
            Debug.Log($"[MultiSummonResultUI] Showing results for {rewards.Count} rewards");

            resultPanel.SetActive(true);
            StartCoroutine(ShowRewardsSequence(rewards));
        }

        public void Show(List<MonsterInstance> monsters)
        {
            if (monsters == null || monsters.Count == 0)
            {
                Debug.LogError("[MultiSummonResultUI] No monsters to display!");
                return;
            }

            currentMonsters = monsters;
            Debug.Log($"[MultiSummonResultUI] Showing results for {monsters.Count} monsters");

            resultPanel.SetActive(true);
            StartCoroutine(ShowResultsSequence(monsters));
        }

        private System.Collections.IEnumerator ShowRewardsSequence(List<SummonReward> rewards)
        {
            ClearMonsterItems();
            ClearCenterModel();

            resultCanvasGroup.alpha = 0f;
            resultCanvasGroup.DOFade(1f, 0.5f).SetUpdate(true);

            yield return new WaitForSecondsRealtime(0.3f);

            for (int i = 0; i < rewards.Count; i++)
            {
                SpawnRewardItem(rewards[i], i);
                yield return new WaitForSecondsRealtime(itemSpawnDelay);
            }

            yield return new WaitForSecondsRealtime(modelSpawnDelay);

            SummonReward bestReward = GetBestReward(rewards);
            if (bestReward != null)
            {
                if (bestReward.RewardType == SummonRewardType.Monster)
                {
                    SpawnCenterModelWithCamera(bestReward.Monster);
                }
                else
                {
                    SpawnFragmentCenterDisplay(bestReward);
                }
            }
        }

        private System.Collections.IEnumerator ShowResultsSequence(List<MonsterInstance> monsters)
        {
            // Clear previous items
            ClearMonsterItems();
            ClearCenterModel();

            // Fade in panel
            resultCanvasGroup.alpha = 0f;
            resultCanvasGroup.DOFade(1f, 0.5f).SetUpdate(true);

            yield return new WaitForSecondsRealtime(0.3f);

            // Spawn monster items one by one
            for (int i = 0; i < monsters.Count; i++)
            {
                SpawnMonsterItem(monsters[i], i);
                yield return new WaitForSecondsRealtime(itemSpawnDelay);
            }

            yield return new WaitForSecondsRealtime(modelSpawnDelay);

            // Spawn strongest monster in center using camera system
            MonsterInstance strongestMonster = GetStrongestMonster(monsters);
            if (strongestMonster != null)
            {
                SpawnCenterModelWithCamera(strongestMonster);
            }
        }

        private void SpawnMonsterItem(MonsterInstance monster, int index)
        {
            if (monsterItemPrefab == null || monsterItemsContainer == null)
            {
                Debug.LogError("[MultiSummonResultUI] MonsterItemPrefab or container not assigned!");
                return;
            }

            GameObject itemObj = Instantiate(monsterItemPrefab, monsterItemsContainer);
            
            MonsterItem monsterItem = itemObj.GetComponent<MonsterItem>();
            if (monsterItem != null)
            {
                monsterItem.Setup(monster);
                Debug.Log($"[MultiSummonResultUI] Set up MonsterItem #{index + 1}: {monster.MonsterName}");
            }
            else
            {
                Debug.LogWarning("[MultiSummonResultUI] MonsterItemPrefab missing MonsterItem component!");
            }

            itemObj.transform.localScale = Vector3.zero;
            itemObj.transform.DOScale(Vector3.one, 0.3f)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }

        private void SpawnRewardItem(SummonReward reward, int index)
        {
            if (monsterItemPrefab == null || monsterItemsContainer == null)
            {
                Debug.LogError("[MultiSummonResultUI] MonsterItemPrefab or container not assigned!");
                return;
            }

            GameObject itemObj = Instantiate(monsterItemPrefab, monsterItemsContainer);
            
            MonsterItem monsterItem = itemObj.GetComponent<MonsterItem>();
            if (monsterItem != null)
            {
                if (reward.RewardType == SummonRewardType.Monster)
                {
                    monsterItem.Setup(reward.Monster);
                    Debug.Log($"[MultiSummonResultUI] Set up MonsterItem #{index + 1}: {reward.Monster.MonsterName}");
                }
                else
                {
                    monsterItem.SetupFragment(reward.FragmentMonsterData, reward.FragmentAmount, reward.FragmentStars);
                    Debug.Log($"[MultiSummonResultUI] Set up FragmentItem #{index + 1}: {reward.FragmentMonsterData.MonsterName} x{reward.FragmentAmount}");
                }
            }
            else
            {
                Debug.LogWarning("[MultiSummonResultUI] MonsterItemPrefab missing MonsterItem component!");
            }

            itemObj.transform.localScale = Vector3.zero;
            itemObj.transform.DOScale(Vector3.one, 0.3f)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }

        private void SpawnFragmentCenterDisplay(SummonReward reward)
        {
            Debug.Log($"[MultiSummonResultUI] Displaying fragment reward for: {reward.FragmentMonsterData.MonsterName}");
        }

        private SummonReward GetBestReward(List<SummonReward> rewards)
        {
            if (rewards == null || rewards.Count == 0)
                return null;

            return rewards
                .OrderByDescending(r => r.RewardType == SummonRewardType.Monster ? 1 : 0)
                .ThenByDescending(r => r.RewardType == SummonRewardType.Monster ? r.Monster.CurrentStars : r.FragmentStars)
                .ThenByDescending(r => r.RewardType == SummonRewardType.Monster ? r.Monster.CurrentLevel : 0)
                .FirstOrDefault();
        }

        private void SpawnCenterModelWithCamera(MonsterInstance monster)
        {
            if (centerModelSpawnPoint == null)
            {
                Debug.LogWarning("[MultiSummonResultUI] Center model spawn point not assigned!");
                return;
            }

            if (monster.MonsterData.ModelPrefab == null)
            {
                Debug.LogWarning($"[MultiSummonResultUI] Monster '{monster.MonsterName}' has no model prefab!");
                return;
            }

            // Activate camera
            if (modelCamera != null)
            {
                modelCamera.gameObject.SetActive(true);
            }

            // Show render display
            if (modelRenderDisplay != null)
            {
                modelRenderDisplay.gameObject.SetActive(true);
                
                // Ensure the RenderTexture is assigned
                if (modelCamera != null && modelCamera.targetTexture != null)
                {
                    modelRenderDisplay.texture = modelCamera.targetTexture;
                }
            }

            // Instantiate model at spawn point
            currentCenterModel = Instantiate(
                monster.MonsterData.ModelPrefab, 
                centerModelSpawnPoint.position, 
                centerModelSpawnPoint.rotation
            );

            // Setup animator
            Animator animator = currentCenterModel.GetComponent<Animator>();
            if (animator != null)
            {
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                animator.SetTrigger("Idle");
            }

            // Spawn animation
            currentCenterModel.transform.localScale = Vector3.zero;
            currentCenterModel.transform.DOScale(Vector3.one, 0.8f)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);

            Debug.Log($"[MultiSummonResultUI] Spawned center model: {monster.MonsterName} (rendered via camera)");
        }

        private MonsterInstance GetStrongestMonster(List<MonsterInstance> monsters)
        {
            if (monsters == null || monsters.Count == 0)
                return null;

            // Sort by: stars desc, level desc, total stats desc
            return monsters
                .OrderByDescending(m => m.MonsterData.BaseStars)
                .ThenByDescending(m => m.CurrentLevel)
                .ThenByDescending(m => 
                {
                    var stats = m.Stats.FinalStats;
                    return stats.healthPoints + stats.attack + stats.defense + stats.speed;
                })
                .FirstOrDefault();
        }

        private void ClearMonsterItems()
        {
            if (monsterItemsContainer == null) return;

            foreach (Transform child in monsterItemsContainer)
            {
                Destroy(child.gameObject);
            }
        }

        private void ClearCenterModel()
        {
            if (currentCenterModel != null)
            {
                Destroy(currentCenterModel);
                currentCenterModel = null;
            }
        }

        private void OnViewDetails()
        {
            Debug.Log("[MultiSummonResultUI] View Details clicked");
            // TODO: Open detailed inventory view
        }

        public void Close()
        {
            Debug.Log("[MultiSummonResultUI] Closing result screen");
            
            resultCanvasGroup.DOFade(0f, 0.3f)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    Hide();
                    ClearMonsterItems();
                    ClearCenterModel();
                    
                    // Deactivate camera and render display
                    if (modelCamera != null)
                    {
                        modelCamera.gameObject.SetActive(false);
                    }
                    
                    if (modelRenderDisplay != null)
                    {
                        modelRenderDisplay.gameObject.SetActive(false);
                    }
                });
        }

        private void Hide()
        {
            resultPanel.SetActive(false);
            resultCanvasGroup.alpha = 0f;
        }

        private void OnDestroy()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
            }
            
            if (viewDetailsButton != null)
            {
                viewDetailsButton.onClick.RemoveAllListeners();
            }
        }
    }
}
