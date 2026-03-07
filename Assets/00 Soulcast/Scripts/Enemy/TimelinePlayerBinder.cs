using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Soulcast.SaveSystem;

namespace Soulcast.Enemy
{
    /// <summary>
    /// Koppelt de runtime-gespawnde speler aan de Timeline tracks vlak voordat de Timeline speelt.
    /// Voeg dit component toe aan hetzelfde GameObject als de PlayableDirector.
    /// Maak in de Timeline een Animation Track aan en noem hem exact zoals 'playerAnimationTrackName'.
    /// </summary>
    public class TimelinePlayerBinder : MonoBehaviour
    {
        [Header("Track Binding")]
        [Tooltip("Exacte naam van de Animation Track in de Timeline die de speler aanstuurt")]
        [SerializeField] private string playerAnimationTrackName = "Player";

        [Tooltip("Exacte naam van de Activation Track in de Timeline voor de speler (optioneel)")]
        [SerializeField] private string playerActivationTrackName = "";

        [Header("Speler Positie")]
        [Tooltip("Optioneel: positioneer de speler hier naartoe voordat de Timeline start")]
        [SerializeField] private Transform playerCinematicPosition;

        private PlayableDirector director;

        private void Awake()
        {
            director = GetComponent<PlayableDirector>();

            if (director == null)
            {
                Debug.LogError("[TimelinePlayerBinder] Geen PlayableDirector gevonden op dit GameObject!");
            }
        }

        /// <summary>
        /// Zoek de al-gespawnde speler op, pas zijn positie aan en bind hem aan de Timeline tracks.
        /// Roep dit aan vlak voordat director.Play() wordt aangeroepen.
        /// </summary>
        public bool BindPlayerToTimeline()
        {
            GameObject player = FindSpawnedPlayer();

            if (player == null)
            {
                Debug.LogError("[TimelinePlayerBinder] Speler niet gevonden — kan niet binden aan Timeline!");
                return false;
            }

            if (playerCinematicPosition != null)
            {
                PositionPlayer(player);
            }

            FreezePlayerInput(player);
            BindTracksToPlayer(player);

            Debug.Log($"[TimelinePlayerBinder] Speler '{player.name}' gebonden aan Timeline tracks.");
            return true;
        }

        /// <summary>Ontvriest de spelerbewegingsinvoer na de cinematic</summary>
        public void ReleasePlayer()
        {
            GameObject player = FindSpawnedPlayer();

            if (player != null)
            {
                UnfreezePlayerInput(player);
            }
        }

        /// <summary>Vind de gespawnde speler via PlayerSpawner of via tag als fallback</summary>
        private GameObject FindSpawnedPlayer()
        {
            PlayerSpawner playerSpawner = FindFirstObjectByType<PlayerSpawner>();

            if (playerSpawner != null)
            {
                GameObject spawnedPlayer = playerSpawner.GetSpawnedPlayer();
                if (spawnedPlayer != null)
                {
                    return spawnedPlayer;
                }
            }

            // Fallback: zoek via tag
            return GameObject.FindGameObjectWithTag("Player");
        }

        /// <summary>Verplaats de speler naar de cinematic positie zonder CharacterController conflicten</summary>
        private void PositionPlayer(GameObject player)
        {
            CharacterController characterController = player.GetComponent<CharacterController>();

            if (characterController != null)
            {
                characterController.enabled = false;
            }

            player.transform.SetPositionAndRotation(
                playerCinematicPosition.position,
                playerCinematicPosition.rotation
            );

            if (characterController != null)
            {
                characterController.enabled = true;
            }
        }

        /// <summary>Freeze de spelerbewegingsinvoer tijdens de cinematic</summary>
        private void FreezePlayerInput(GameObject player)
        {
            PlayerInput playerInput = player.GetComponent<PlayerInput>();

            if (playerInput != null)
            {
                playerInput.enabled = false;
                Debug.Log("[TimelinePlayerBinder] PlayerInput uitgeschakeld voor cinematic.");
            }
            else
            {
                Debug.LogWarning("[TimelinePlayerBinder] Geen PlayerInput gevonden op speler.");
            }
        }

        /// <summary>Ontvriest de spelerbewegingsinvoer na de cinematic</summary>
        private void UnfreezePlayerInput(GameObject player)
        {
            PlayerInput playerInput = player.GetComponent<PlayerInput>();

            if (playerInput != null)
            {
                playerInput.enabled = true;
                Debug.Log("[TimelinePlayerBinder] PlayerInput weer ingeschakeld na cinematic.");
            }
        }

        /// <summary>Doorzoek alle output tracks van de Timeline en bind de speler aan de juiste tracks op naam</summary>
        private void BindTracksToPlayer(GameObject player)
        {
            if (director == null || director.playableAsset == null)
            {
                return;
            }

            TimelineAsset timeline = director.playableAsset as TimelineAsset;

            if (timeline == null)
            {
                Debug.LogError("[TimelinePlayerBinder] PlayableAsset is geen TimelineAsset!");
                return;
            }

            Animator playerAnimator = player.GetComponent<Animator>();

            foreach (TrackAsset track in timeline.GetOutputTracks())
            {
                BindTrackIfMatching(track, player, playerAnimator);
            }
        }

        /// <summary>Bind een individuele track aan de speler als de naam overeenkomt</summary>
        private void BindTrackIfMatching(TrackAsset track, GameObject player, Animator playerAnimator)
        {
            if (track.name == playerAnimationTrackName && track is AnimationTrack)
            {
                if (playerAnimator != null)
                {
                    director.SetGenericBinding(track, playerAnimator);
                    Debug.Log($"[TimelinePlayerBinder] Animator gebonden aan track '{track.name}'.");
                }
                else
                {
                    Debug.LogWarning("[TimelinePlayerBinder] Speler heeft geen Animator component!");
                }
            }
            else if (!string.IsNullOrEmpty(playerActivationTrackName)
                     && track.name == playerActivationTrackName
                     && track is ActivationTrack)
            {
                director.SetGenericBinding(track, player);
                Debug.Log($"[TimelinePlayerBinder] GameObject gebonden aan Activation Track '{track.name}'.");
            }

            // Recursief door groep-tracks zoeken
            foreach (TrackAsset childTrack in track.GetChildTracks())
            {
                BindTrackIfMatching(childTrack, player, playerAnimator);
            }
        }
    }
}
