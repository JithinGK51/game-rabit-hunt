using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource ambientSource;
    public AudioSource weaponSource;
    
    [Header("Background Music")]
    public AudioClip mainMenuMusic;
    public AudioClip gameMusic;
    public AudioClip huntingMusic;
    public AudioClip victoryMusic;
    public AudioClip gameOverMusic;
    
    [Header("UI Sounds")]
    public AudioClip buttonClickSound;
    public AudioClip menuOpenSound;
    public AudioClip menuCloseSound;
    public AudioClip sliderMoveSound;
    
    [Header("Weapon Sounds")]
    public AudioClip bowDrawSound;
    public AudioClip bowReleaseSound;
    public AudioClip gunFireSound;
    public AudioClip gunReloadSound;
    public AudioClip gunEmptySound;
    public AudioClip shellEjectSound;
    
    [Header("Projectile Sounds")]
    public AudioClip arrowFlySound;
    public AudioClip bulletFlySound;
    public AudioClip hitSound;
    public AudioClip missSound;
    
    [Header("Rabbit Sounds")]
    public AudioClip rabbitHurtSound;
    public AudioClip rabbitDeathSound;
    public AudioClip rabbitPanicSound;
    public AudioClip rabbitIdleSound;
    
    [Header("Ambient Sounds")]
    public AudioClip forestAmbience;
    public AudioClip windSound;
    public AudioClip birdChirpSound;
    public AudioClip leafRustleSound;
    
    [Header("Audio Settings")]
    public float masterVolume = 1f;
    public float musicVolume = 0.7f;
    public float sfxVolume = 1f;
    public float ambientVolume = 0.5f;
    public bool musicEnabled = true;
    public bool sfxEnabled = true;
    public bool ambientEnabled = true;
    
    // Private variables
    private Dictionary<string, AudioClip> audioClips;
    private Coroutine fadeCoroutine;
    private AudioClip currentMusic;
    private bool isMusicFading = false;
    
    // Singleton pattern
    public static AudioManager Instance { get; private set; }
    
    // Events
    public System.Action<float> OnMasterVolumeChanged;
    public System.Action<float> OnMusicVolumeChanged;
    public System.Action<float> OnSFXVolumeChanged;
    public System.Action<bool> OnMusicToggled;
    public System.Action<bool> OnSFXToggled;
    
    private void Awake()
    {
        // Singleton pattern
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
        
        InitializeAudioSources();
        LoadAudioSettings();
        SetupAudioClips();
    }
    
    private void InitializeAudioSources()
    {
        // Create audio sources if they don't exist
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
        
        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
        
        if (ambientSource == null)
        {
            GameObject ambientObj = new GameObject("AmbientSource");
            ambientObj.transform.SetParent(transform);
            ambientSource = ambientObj.AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.playOnAwake = false;
        }
        
        if (weaponSource == null)
        {
            GameObject weaponObj = new GameObject("WeaponSource");
            weaponObj.transform.SetParent(transform);
            weaponSource = weaponObj.AddComponent<AudioSource>();
            weaponSource.playOnAwake = false;
        }
    }
    
    private void SetupAudioClips()
    {
        audioClips = new Dictionary<string, AudioClip>();
        
        // Add all audio clips to dictionary for easy access
        if (mainMenuMusic != null) audioClips["MainMenuMusic"] = mainMenuMusic;
        if (gameMusic != null) audioClips["GameMusic"] = gameMusic;
        if (huntingMusic != null) audioClips["HuntingMusic"] = huntingMusic;
        if (victoryMusic != null) audioClips["VictoryMusic"] = victoryMusic;
        if (gameOverMusic != null) audioClips["GameOverMusic"] = gameOverMusic;
        
        if (buttonClickSound != null) audioClips["ButtonClick"] = buttonClickSound;
        if (menuOpenSound != null) audioClips["MenuOpen"] = menuOpenSound;
        if (menuCloseSound != null) audioClips["MenuClose"] = menuCloseSound;
        
        if (bowDrawSound != null) audioClips["BowDraw"] = bowDrawSound;
        if (bowReleaseSound != null) audioClips["BowRelease"] = bowReleaseSound;
        if (gunFireSound != null) audioClips["GunFire"] = gunFireSound;
        if (gunReloadSound != null) audioClips["GunReload"] = gunReloadSound;
        if (gunEmptySound != null) audioClips["GunEmpty"] = gunEmptySound;
        
        if (arrowFlySound != null) audioClips["ArrowFly"] = arrowFlySound;
        if (hitSound != null) audioClips["Hit"] = hitSound;
        if (missSound != null) audioClips["Miss"] = missSound;
        
        if (rabbitHurtSound != null) audioClips["RabbitHurt"] = rabbitHurtSound;
        if (rabbitDeathSound != null) audioClips["RabbitDeath"] = rabbitDeathSound;
        if (rabbitPanicSound != null) audioClips["RabbitPanic"] = rabbitPanicSound;
        
        if (forestAmbience != null) audioClips["ForestAmbience"] = forestAmbience;
        if (windSound != null) audioClips["Wind"] = windSound;
        if (birdChirpSound != null) audioClips["BirdChirp"] = birdChirpSound;
    }
    
    private void LoadAudioSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        ambientVolume = PlayerPrefs.GetFloat("AmbientVolume", 0.5f);
        musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        sfxEnabled = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
        ambientEnabled = PlayerPrefs.GetInt("AmbientEnabled", 1) == 1;
        
        ApplyAudioSettings();
    }
    
    private void ApplyAudioSettings()
    {
        if (musicSource != null)
        {
            musicSource.volume = masterVolume * musicVolume * (musicEnabled ? 1f : 0f);
        }
        
        if (sfxSource != null)
        {
            sfxSource.volume = masterVolume * sfxVolume * (sfxEnabled ? 1f : 0f);
        }
        
        if (ambientSource != null)
        {
            ambientSource.volume = masterVolume * ambientVolume * (ambientEnabled ? 1f : 0f);
        }
        
        if (weaponSource != null)
        {
            weaponSource.volume = masterVolume * sfxVolume * (sfxEnabled ? 1f : 0f);
        }
    }
    
    // Music methods
    public void PlayMusic(string musicName, bool fadeIn = true)
    {
        if (!musicEnabled || !audioClips.ContainsKey(musicName))
            return;
            
        AudioClip clip = audioClips[musicName];
        if (clip == currentMusic && musicSource.isPlaying)
            return;
            
        if (fadeIn)
        {
            StartCoroutine(FadeMusic(clip));
        }
        else
        {
            currentMusic = clip;
            musicSource.clip = clip;
            musicSource.Play();
        }
    }
    
    public void StopMusic(bool fadeOut = true)
    {
        if (fadeOut)
        {
            StartCoroutine(FadeMusicOut());
        }
        else
        {
            musicSource.Stop();
            currentMusic = null;
        }
    }
    
    private IEnumerator FadeMusic(AudioClip newMusic)
    {
        if (isMusicFading)
            yield break;
            
        isMusicFading = true;
        
        // Fade out current music
        if (musicSource.isPlaying)
        {
            yield return StartCoroutine(FadeAudioSource(musicSource, 0f, 1f));
        }
        
        // Play new music
        currentMusic = newMusic;
        musicSource.clip = newMusic;
        musicSource.volume = 0f;
        musicSource.Play();
        
        // Fade in new music
        yield return StartCoroutine(FadeAudioSource(musicSource, masterVolume * musicVolume, 1f));
        
        isMusicFading = false;
    }
    
    private IEnumerator FadeMusicOut()
    {
        if (isMusicFading)
            yield break;
            
        isMusicFading = true;
        yield return StartCoroutine(FadeAudioSource(musicSource, 0f, 1f));
        musicSource.Stop();
        currentMusic = null;
        isMusicFading = false;
    }
    
    private IEnumerator FadeAudioSource(AudioSource source, float targetVolume, float duration)
    {
        float startVolume = source.volume;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
            yield return null;
        }
        
        source.volume = targetVolume;
    }
    
    // SFX methods
    public void PlaySFX(string sfxName, float volumeScale = 1f)
    {
        if (!sfxEnabled || !audioClips.ContainsKey(sfxName))
            return;
            
        AudioClip clip = audioClips[sfxName];
        sfxSource.PlayOneShot(clip, volumeScale);
    }
    
    public void PlayWeaponSound(string soundName, float volumeScale = 1f)
    {
        if (!sfxEnabled || !audioClips.ContainsKey(soundName))
            return;
            
        AudioClip clip = audioClips[soundName];
        weaponSource.PlayOneShot(clip, volumeScale);
    }
    
    public void PlayProjectileSound(string soundName, float volumeScale = 1f)
    {
        if (!sfxEnabled || !audioClips.ContainsKey(soundName))
            return;
            
        AudioClip clip = audioClips[soundName];
        sfxSource.PlayOneShot(clip, volumeScale);
    }
    
    public void PlayRabbitSound(string soundName, float volumeScale = 1f)
    {
        if (!sfxEnabled || !audioClips.ContainsKey(soundName))
            return;
            
        AudioClip clip = audioClips[soundName];
        sfxSource.PlayOneShot(clip, volumeScale);
    }
    
    // Ambient methods
    public void PlayAmbient(string ambientName, bool loop = true)
    {
        if (!ambientEnabled || !audioClips.ContainsKey(ambientName))
            return;
            
        AudioClip clip = audioClips[ambientName];
        ambientSource.clip = clip;
        ambientSource.loop = loop;
        ambientSource.Play();
    }
    
    public void StopAmbient()
    {
        if (ambientSource != null)
        {
            ambientSource.Stop();
        }
    }
    
    // Volume control methods
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.Save();
        ApplyAudioSettings();
        OnMasterVolumeChanged?.Invoke(masterVolume);
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.Save();
        ApplyAudioSettings();
        OnMusicVolumeChanged?.Invoke(musicVolume);
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.Save();
        ApplyAudioSettings();
        OnSFXVolumeChanged?.Invoke(sfxVolume);
    }
    
    public void SetAmbientVolume(float volume)
    {
        ambientVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("AmbientVolume", ambientVolume);
        PlayerPrefs.Save();
        ApplyAudioSettings();
    }
    
    // Toggle methods
    public void ToggleMusic(bool enabled)
    {
        musicEnabled = enabled;
        PlayerPrefs.SetInt("MusicEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudioSettings();
        OnMusicToggled?.Invoke(enabled);
    }
    
    public void ToggleSFX(bool enabled)
    {
        sfxEnabled = enabled;
        PlayerPrefs.SetInt("SFXEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudioSettings();
        OnSFXToggled?.Invoke(enabled);
    }
    
    public void ToggleAmbient(bool enabled)
    {
        ambientEnabled = enabled;
        PlayerPrefs.SetInt("AmbientEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudioSettings();
    }
    
    // Game state music methods
    public void PlayMainMenuMusic()
    {
        PlayMusic("MainMenuMusic");
        PlayAmbient("ForestAmbience");
    }
    
    public void PlayGameMusic()
    {
        PlayMusic("GameMusic");
        PlayAmbient("ForestAmbience");
    }
    
    public void PlayHuntingMusic()
    {
        PlayMusic("HuntingMusic");
    }
    
    public void PlayVictoryMusic()
    {
        PlayMusic("VictoryMusic");
    }
    
    public void PlayGameOverMusic()
    {
        PlayMusic("GameOverMusic");
    }
    
    // Utility methods
    public AudioClip GetAudioClip(string clipName)
    {
        return audioClips.ContainsKey(clipName) ? audioClips[clipName] : null;
    }
    
    public bool IsMusicPlaying()
    {
        return musicSource != null && musicSource.isPlaying;
    }
    
    public float GetCurrentMusicTime()
    {
        return musicSource != null ? musicSource.time : 0f;
    }
    
    public float GetCurrentMusicLength()
    {
        return musicSource != null && musicSource.clip != null ? musicSource.clip.length : 0f;
    }
    
    public void PauseAllAudio()
    {
        if (musicSource != null) musicSource.Pause();
        if (sfxSource != null) sfxSource.Pause();
        if (ambientSource != null) ambientSource.Pause();
        if (weaponSource != null) weaponSource.Pause();
    }
    
    public void UnpauseAllAudio()
    {
        if (musicSource != null) musicSource.UnPause();
        if (sfxSource != null) sfxSource.UnPause();
        if (ambientSource != null) ambientSource.UnPause();
        if (weaponSource != null) weaponSource.UnPause();
    }
    
    public void StopAllAudio()
    {
        if (musicSource != null) musicSource.Stop();
        if (sfxSource != null) sfxSource.Stop();
        if (ambientSource != null) ambientSource.Stop();
        if (weaponSource != null) weaponSource.Stop();
    }
}
