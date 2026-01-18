using UnityEngine;

namespace Soulcast.Audio
{
    public class SceneMusicController : MonoBehaviour
    {
        [Header("Scene Music")]
        [SerializeField] private AudioClip ambientMusic;
        [SerializeField] private bool playOnStart = true;
        [SerializeField] private bool loopMusic = true;
        [SerializeField] private bool useFadeIn = true;
        [SerializeField] private float fadeInDuration = 2f;

        [Header("Optional Settings")]
        [SerializeField] private bool stopPreviousMusic = true;

        private void Start()
        {
            if (playOnStart && ambientMusic != null)
            {
                PlaySceneMusic();
            }
        }

        public void PlaySceneMusic()
        {
            if (AudioManager.Instance == null)
            {
                Debug.LogWarning("[SceneMusicController] AudioManager niet gevonden!");
                return;
            }

            if (ambientMusic == null)
            {
                Debug.LogWarning("[SceneMusicController] Geen ambient music geconfigureerd!");
                return;
            }

            if (stopPreviousMusic)
            {
                AudioManager.Instance.StopMusic();
            }

            if (useFadeIn && fadeInDuration > 0)
            {
                AudioManager.Instance.PlayMusicWithFade(ambientMusic, fadeInDuration, loopMusic);
            }
            else
            {
                AudioManager.Instance.PlayMusic(ambientMusic, loopMusic);
            }

            Debug.Log($"[SceneMusicController] Nu speelt: {ambientMusic.name}");
        }

        public void StopSceneMusic()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopMusic();
            }
        }
    }
}
