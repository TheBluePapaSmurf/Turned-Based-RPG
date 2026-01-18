using UnityEngine;
using System.Collections;

namespace Soulcast.Audio
{
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager instance;
        public static AudioManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<AudioManager>();
                    
                    if (instance == null)
                    {
                        Debug.LogWarning("[AudioManager] No AudioManager found in scene!");
                    }
                }
                return instance;
            }
        }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;

        [Header("Volume Settings")]
        [SerializeField] [Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.7f;
        [SerializeField] [Range(0f, 1f)] private float sfxVolume = 1f;
        [SerializeField] [Range(0f, 1f)] private float uiVolume = 1f;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeAudioSources();
        }

        private void InitializeAudioSources()
        {
            if (musicSource == null)
            {
                musicSource = CreateAudioSource("Music Source");
                musicSource.loop = true;
            }

            if (sfxSource == null)
            {
                sfxSource = CreateAudioSource("SFX Source");
            }

            if (uiSource == null)
            {
                uiSource = CreateAudioSource("UI Source");
            }

            UpdateVolumes();
        }

        private AudioSource CreateAudioSource(string sourceName)
        {
            GameObject sourceObj = new GameObject(sourceName);
            sourceObj.transform.SetParent(transform);
            AudioSource source = sourceObj.AddComponent<AudioSource>();
            source.playOnAwake = false;
            return source;
        }

        private void UpdateVolumes()
        {
            if (musicSource != null)
                musicSource.volume = musicVolume * masterVolume;
            
            if (sfxSource != null)
                sfxSource.volume = sfxVolume * masterVolume;
            
            if (uiSource != null)
                uiSource.volume = uiVolume * masterVolume;
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (musicSource == null || clip == null) return;

            if (musicSource.clip == clip && musicSource.isPlaying)
                return;

            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
        }

        public void PlayMusicWithFade(AudioClip clip, float fadeDuration = 2f, bool loop = true)
        {
            if (musicSource == null || clip == null) return;

            if (musicSource.clip == clip && musicSource.isPlaying)
                return;

            StartCoroutine(FadeMusic(clip, fadeDuration, loop));
        }

        private IEnumerator FadeMusic(AudioClip newClip, float fadeDuration, bool loop)
        {
            float startVolume = musicSource.volume;

            if (musicSource.isPlaying)
            {
                while (musicSource.volume > 0)
                {
                    musicSource.volume -= startVolume * Time.deltaTime / (fadeDuration * 0.5f);
                    yield return null;
                }

                musicSource.Stop();
            }

            musicSource.clip = newClip;
            musicSource.loop = loop;
            musicSource.volume = 0f;
            musicSource.Play();

            while (musicSource.volume < startVolume)
            {
                musicSource.volume += startVolume * Time.deltaTime / (fadeDuration * 0.5f);
                yield return null;
            }

            musicSource.volume = startVolume;
        }

        public void StopMusic()
        {
            if (musicSource != null)
                musicSource.Stop();
        }

        public void PlaySFX(AudioClip clip, float volumeScale = 1f)
        {
            if (sfxSource != null && clip != null)
            {
                sfxSource.PlayOneShot(clip, volumeScale);
            }
        }

        public void PlayUI(AudioClip clip, float volumeScale = 1f)
        {
            if (uiSource != null && clip != null)
            {
                uiSource.PlayOneShot(clip, volumeScale);
            }
        }

        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void SetUIVolume(float volume)
        {
            uiVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        private void OnValidate()
        {
            UpdateVolumes();
        }
    }
}
