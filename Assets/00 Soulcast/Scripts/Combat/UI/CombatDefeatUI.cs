using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Core;
using UnityEngine.SceneManagement;

namespace Soulcast.Combat.UI
{
    public class CombatDefeatUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject defeatPanel;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI messageText;
        
        [Header("Buttons")]
        [SerializeField] private Button retryButton;
        [SerializeField] private Button ReturnToLastSceneButton;
        
        [Header("Animation Settings")]
        [SerializeField] private float showDelay = 1.5f;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private float fadeDuration = 0.5f;
        
        private void Awake()
        {
            if (defeatPanel != null)
            {
                defeatPanel.SetActive(false);
            }
            
            if (retryButton != null)
            {
                retryButton.onClick.AddListener(OnRetryClicked);
            }
            
            if (ReturnToLastSceneButton != null)
            {
                ReturnToLastSceneButton.onClick.AddListener(OnContinueClicked);
            }
            
            if (panelCanvasGroup == null && defeatPanel != null)
            {
                panelCanvasGroup = defeatPanel.GetComponent<CanvasGroup>();
                if (panelCanvasGroup == null)
                {
                    panelCanvasGroup = defeatPanel.AddComponent<CanvasGroup>();
                }
            }
        }
        
        private void OnEnable()
        {
            Debug.Log("[CombatDefeatUI] OnEnable - Subscribing to CombatEvents.OnDefeat");
            CombatEvents.OnDefeat += HandleDefeat;
        }
        
        private void OnDisable()
        {
            Debug.Log("[CombatDefeatUI] OnDisable - Unsubscribing from CombatEvents.OnDefeat");
            CombatEvents.OnDefeat -= HandleDefeat;
        }
        
        private void HandleDefeat(CombatTeam loser)
        {
            Debug.Log($"[CombatDefeatUI] HandleDefeat called with loser: {loser}");
            
            if (loser == CombatTeam.Player)
            {
                Debug.Log("[CombatDefeatUI] Player lost - Marking defeat in CombatTransitionManager");
                if (CombatTransitionManager.Instance != null)
                {
                    CombatTransitionManager.Instance.MarkPlayerDefeat();
                }
                
                Debug.Log("[CombatDefeatUI] Player lost - Starting ShowDefeatScreen coroutine");
                StartCoroutine(ShowDefeatScreen());
            }
            else
            {
                Debug.Log($"[CombatDefeatUI] Loser is not Player, ignoring (loser: {loser})");
            }
        }
        
        private IEnumerator ShowDefeatScreen()
        {
            Debug.Log("[CombatDefeatUI] ShowDefeatScreen coroutine started");
            
            yield return new WaitForSeconds(showDelay);
            
            if (defeatPanel != null)
            {
                defeatPanel.SetActive(true);
                Debug.Log("[CombatDefeatUI] Defeat panel activated");
                
                if (panelCanvasGroup != null)
                {
                    StartCoroutine(FadeInPanel());
                }
            }
            
            if (titleText != null)
            {
                titleText.text = "Defeat";
            }
            
            if (messageText != null)
            {
                messageText.text = "Your team has been defeated...";
            }
            
            if (retryButton != null)
            {
                retryButton.gameObject.SetActive(true);
            }
            
            if (ReturnToLastSceneButton != null)
            {
                ReturnToLastSceneButton.gameObject.SetActive(true);
            }
            
            Debug.Log("[CombatDefeatUI] ShowDefeatScreen coroutine completed");
        }
        
        private IEnumerator FadeInPanel()
        {
            if (panelCanvasGroup == null)
                yield break;
            
            panelCanvasGroup.alpha = 0f;
            float elapsed = 0f;
            
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                panelCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
                yield return null;
            }
            
            panelCanvasGroup.alpha = 1f;
        }
        
        private void OnRetryClicked()
        {
            Debug.Log("[CombatDefeatUI] Retry button clicked - Restarting combat with same teams");
            
            // Ensure CombatTransitionManager has the pending combat data
            if (CombatTransitionManager.Instance != null && CombatTransitionManager.Instance.HasPendingCombat)
            {
                Debug.Log("[CombatDefeatUI] Pending combat found - Healing teams and reloading combat scene");
                
                // Heal both teams to full HP before retry
                CombatTransitionManager.Instance.HealPendingTeams();
                
                // Simply reload the scene - CombatSceneController will use the pending teams
                string currentSceneName = SceneManager.GetActiveScene().name;
                SceneManager.LoadScene(currentSceneName);
            }
            else
            {
                Debug.LogWarning("[CombatDefeatUI] No pending combat data found - Cannot retry");
                
                // Fallback: if we don't have pending teams, try to reconstruct them
                if (Soulcast.Combat.Managers.PlayerTeamManager.Instance != null)
                {
                    var playerTeam = Soulcast.Combat.Managers.PlayerTeamManager.Instance.GetActiveTeam();
                    
                    // Try to find an EnemyTeamManager in the scene
                    var enemyTeamManager = FindFirstObjectByType<Soulcast.Enemy.EnemyTeamManager>();
                    
                    if (enemyTeamManager != null && playerTeam != null && playerTeam.Count > 0)
                    {
                        var enemyTeam = enemyTeamManager.GetTeam();
                        
                        Debug.Log($"[CombatDefeatUI] Reconstructing combat: {playerTeam.Count} vs {enemyTeam.Count}");
                        
                        // Reinitiate combat, behoudt boss battle configuratie
                        CombatTransitionManager.Instance.InitiateCombat(
                            playerTeam,
                            enemyTeam,
                            enemyTeamManager.Rewards,
                            null,
                            enemyTeamManager.IsBossBattle,
                            enemyTeamManager.BossMonsterIndex
                        );
                    }
                    else
                    {
                        Debug.LogError("[CombatDefeatUI] Cannot retry - no valid teams found");
                    }
                }
            }
        }

        private void OnContinueClicked()
        {
            if (CombatTransitionManager.Instance != null && CombatTransitionManager.Instance.HasReturnScene)
            {
                Debug.Log("[CombatDefeatUI] Returning to overworld scene...");
                CombatTransitionManager.Instance.ReturnToOverworld();
            }
            else
            {
                Debug.Log("[CombatDefeatUI] Geen return scene - blijven in huidige scene (test modus)");
            }
        }
        
        private void OnDestroy()
        {
            if (retryButton != null)
            {
                retryButton.onClick.RemoveListener(OnRetryClicked);
            }
            
            if (ReturnToLastSceneButton != null)
            {
                ReturnToLastSceneButton.onClick.RemoveListener(OnContinueClicked);
            }
        }
    }
}
