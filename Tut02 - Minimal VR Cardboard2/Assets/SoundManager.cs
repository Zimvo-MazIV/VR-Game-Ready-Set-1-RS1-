using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    public AudioClip backgroundMusic;

    [Header("Sound Effects")]
    public AudioClip footstepSound;
    public AudioClip damageSound;
    public AudioClip doorOpenSound;
    public AudioClip deathSound;
    public AudioClip boostPickupSound;
    public AudioClip enemyDetectSound;

    [Header("Music Settings")]
    public float musicVolume = 0.4f;
    public float sfxVolume = 0.8f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // Set up music source
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.volume = musicVolume;
        }

        // Set up sfx source
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.volume = sfxVolume;
        }

        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic == null) return;
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlayDamage() { PlaySFX(damageSound); }
    public void PlayDoorOpen() { PlaySFX(doorOpenSound); }
    public void PlayDeath() { PlaySFX(deathSound); }
    public void PlayBoost() { PlaySFX(boostPickupSound); }
    public void PlayEnemyDetect() { PlaySFX(enemyDetectSound); }

    public void StopMusic() { musicSource.Stop(); }
    public void PauseMusic() { musicSource.Pause(); }
    public void ResumeMusic() { musicSource.UnPause(); }
}