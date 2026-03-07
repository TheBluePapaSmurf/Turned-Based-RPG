using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using PixelCrushers.DialogueSystem;
using Soulcast.Combat.Core;
using Soulcast.Combat.Managers;
using Soulcast.Combat.Monsters;
using Soulcast.SceneManagement;

namespace Soulcast.Enemy
{
    /// <summary>
    /// Koppelt het binnenlopen van de trigger zone aan een dip-to-black, gevolgd door een Timeline.
    /// De Timeline bevat de camera-shots en een ConversationTrack voor de boss dialoog.
    /// Na afloop van de Timeline wordt de boss combat gestart.
    /// </summary>
    public class BossCombatDialogueTrigger : MonoBehaviour
    {
        [Header("Referenties")]
        [Tooltip("De EnemyTeamManager op de boss — wordt automatisch gezocht in de parent als leeg")]
        [SerializeField] private EnemyTeamManager bossTeamManager;

        [Tooltip("De PlayableDirector met de boss intro Timeline")]
        [SerializeField] private PlayableDirector introTimeline;

        [Tooltip("De TimelinePlayerBinder op het BossIntroCinematic object — wordt automatisch gezocht als leeg")]
        [SerializeField] private TimelinePlayerBinder playerBinder;

        [Header("Fade Instellingen")]
        [Tooltip("Duur van de fade-out naar zwart (in seconden)")]
        [SerializeField] private float fadeOutDuration = 0.5f;

        [Tooltip("Duur van de fade-in terug naar beeld (in seconden)")]
        [SerializeField] private float fadeInDuration = 0.5f;

        [Tooltip("Hoe lang het scherm volledig zwart blijft voordat de Timeline start (in seconden)")]
        [SerializeField] private float blackHoldDuration = 0.3f;

        private bool hasTriggered = false;

        private void Awake()
        {
            if (bossTeamManager == null)
            {
                bossTeamManager = GetComponentInParent<EnemyTeamManager>();
            }

            if (bossTeamManager == null)
            {
                Debug.LogError("[BossCombatDialogueTrigger] Geen EnemyTeamManager gevonden in parent!");
            }

            if (introTimeline == null)
            {
                introTimeline = GetComponentInParent<PlayableDirector>();
            }

            if (playerBinder == null)
            {
                playerBinder = GetComponentInParent<TimelinePlayerBinder>();
            }
        }

        private void OnEnable()
        {
            if (introTimeline != null)
            {
                introTimeline.stopped += HandleTimelineStopped;
            }
        }

        private void OnDisable()
        {
            if (introTimeline != null)
            {
                introTimeline.stopped -= HandleTimelineStopped;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasTriggered || !other.CompareTag("Player"))
            {
                return;
            }

            hasTriggered = true;

            // Schakel input direct uit zodat de speler niet kan bewegen tijdens fade en cinematic
            PlayerInput playerInput = other.GetComponent<PlayerInput>();
            if (playerInput != null)
            {
                playerInput.enabled = false;
            }

            StartCoroutine(FadeThenPlayTimeline());
        }

        /// <summary>Fade naar zwart via SceneTransitionController, wacht even, start de Timeline, fade terug naar beeld</summary>
        private IEnumerator FadeThenPlayTimeline()
        {
            SceneTransitionController transitionController = SceneTransitionController.Instance;

            if (transitionController == null)
            {
                Debug.LogWarning("[BossCombatDialogueTrigger] SceneTransitionController niet gevonden — start Timeline zonder fade.");
                introTimeline?.Play();
                gameObject.SetActive(false);
                yield break;
            }

            // Fade out naar zwart
            yield return transitionController.FadeOut(fadeOutDuration);

            // Kort zwart houden zodat de camera-overgang niet zichtbaar is
            yield return new WaitForSeconds(blackHoldDuration);

            // Start de Timeline
            if (introTimeline != null)
            {
                // Bind de gespawnde speler (met correcte appearance) aan de Timeline tracks
                playerBinder?.BindPlayerToTimeline();
                introTimeline.Play();
            }

            // Fade terug naar beeld
            yield return transitionController.FadeIn(fadeInDuration);

            // Pas na de coroutine het trigger object uitzetten
            gameObject.SetActive(false);
        }

        /// <summary>Zodra de Timeline klaar is, geef de speler vrij en start de boss combat</summary>
        private void HandleTimelineStopped(PlayableDirector director)
        {
            playerBinder?.ReleasePlayer();
            StartBossCombat();
        }

        /// <summary>Start de boss combat via de CombatTransitionManager</summary>
        private void StartBossCombat()
        {
            if (bossTeamManager == null)
            {
                Debug.LogError("[BossCombatDialogueTrigger] Kan combat niet starten: EnemyTeamManager ontbreekt!");
                return;
            }

            if (CombatTransitionManager.Instance == null)
            {
                Debug.LogError("[BossCombatDialogueTrigger] CombatTransitionManager niet gevonden!");
                return;
            }

            if (PlayerTeamManager.Instance == null)
            {
                Debug.LogError("[BossCombatDialogueTrigger] PlayerTeamManager niet gevonden!");
                return;
            }

            List<MonsterInstance> playerTeam = PlayerTeamManager.Instance.GetActiveTeam();
            List<MonsterInstance> enemyTeam = bossTeamManager.GetTeam();

            if (playerTeam == null || playerTeam.Count == 0)
            {
                Debug.LogError("[BossCombatDialogueTrigger] Player team is leeg!");
                return;
            }

            string enemyId = GetComponentInParent<Soulcast.Core.UniqueIdentifier>()?.UniqueId;

            Debug.Log("[BossCombatDialogueTrigger] Timeline afgerond — boss combat wordt gestart!");

            CombatTransitionManager.Instance.InitiateCombat(
                playerTeam,
                enemyTeam,
                bossTeamManager.Rewards,
                enemyId,
                bossTeamManager.IsBossBattle,
                bossTeamManager.BossMonsterIndex
            );
        }
    }
}
