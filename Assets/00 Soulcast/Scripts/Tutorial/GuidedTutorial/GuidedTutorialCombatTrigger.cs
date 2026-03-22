using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Listens for combat scene loads and triggers the first-combat guided tutorial.
    /// Place on a persistent GameObject (e.g. alongside GuidedTutorialManager).
    /// </summary>
    public class GuidedTutorialCombatTrigger : MonoBehaviour
    {
        [Header("Scene Setup")]
        [Tooltip("Exact name of the combat scene in Build Settings.")]
        [SerializeField] private string combatSceneName = "CombatTestScene";

        [Tooltip("Delay before showing the tutorial after the combat scene loads.")]
        [SerializeField] private float delayAfterSceneLoad = 1.0f;

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        /// <summary>Triggers the first-combat tutorial when the combat scene loads.</summary>
        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != combatSceneName)
                return;

            StartCoroutine(TriggerAfterDelay());
        }

        /// <summary>Waits for the combat scene to finish initializing before showing the tutorial.</summary>
        private IEnumerator TriggerAfterDelay()
        {
            yield return new WaitForSeconds(delayAfterSceneLoad);

            if (GuidedTutorialManager.Instance != null)
            {
                GuidedTutorialManager.Instance.TryStartTutorial(GuidedTutorialIds.FirstCombat);
            }
        }
    }
}
