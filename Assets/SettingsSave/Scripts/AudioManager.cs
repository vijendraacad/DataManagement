using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer mixer;

    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SFXVolume";
    private const string UiKey = "UIVolume";

    [Header("Music Ducking")]
    [Range(0f, 1f)]
    [SerializeField] private float duckVolume = 0.3f;
    [SerializeField] private float fadeSpeed = 3f;

    private float musicVolume = 0.8f;
    private float sfxVolume = 1f;
    private float uiVolume = 1f;

    private float currentDuck = 1f;
    private int activeSFXCount;
    private Coroutine musicFadeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadVolumeSettings();
    }

    // ---------------- VOLUME SLIDERS ----------------

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplyMusicVolume();
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        SetMixerVolume(SfxKey, sfxVolume);
    }

    public void SetUIVolume(float value)
    {
        uiVolume = Mathf.Clamp01(value);
        SetMixerVolume(UiKey, uiVolume);
    }

    private void SetMixerVolume(string parameter, float value)
    {
        if (mixer == null)
        {
            Debug.LogError("AudioManager: Audio Mixer is not assigned.");
            return;
        }

        float decibels = value <= 0.0001f
            ? -80f
            : Mathf.Log10(value) * 20f;

        if (!mixer.SetFloat(parameter, decibels))
            Debug.LogWarning("Audio Mixer parameter not found: " + parameter);
    }

    private void ApplyMusicVolume()
    {
        SetMixerVolume(MusicKey, musicVolume * currentDuck);
    }

    // ---------------- MUSIC DUCKING ----------------

    // Call once whenever an SFX clip starts playing.
    public void SFXStarted()
    {
        activeSFXCount++;
        UpdateMusicDucking();
    }

    // Call once when that SFX clip has finished.
    public void SFXFinished()
    {
        activeSFXCount = Mathf.Max(0, activeSFXCount - 1);
        UpdateMusicDucking();
    }

    private void UpdateMusicDucking()
    {
        float targetDuck = activeSFXCount > 0 ? duckVolume : 1f;

        if (musicFadeCoroutine != null)
            StopCoroutine(musicFadeCoroutine);

        musicFadeCoroutine = StartCoroutine(FadeMusic(targetDuck));
    }

    private IEnumerator FadeMusic(float targetDuck)
    {
        while (Mathf.Abs(currentDuck - targetDuck) > 0.001f)
        {
            currentDuck = Mathf.MoveTowards(
                currentDuck,
                targetDuck,
                fadeSpeed * Time.unscaledDeltaTime
            );

            ApplyMusicVolume();
            yield return null;
        }

        currentDuck = targetDuck;
        ApplyMusicVolume();
        musicFadeCoroutine = null;
    }

    // ---------------- SAVE / LOAD ----------------

    public void SaveVolumeSettings()
    {
        // Save the user's slider values, not the temporarily ducked mixer value.
        PlayerPrefs.SetFloat(MusicKey, musicVolume);
        PlayerPrefs.SetFloat(SfxKey, sfxVolume);
        PlayerPrefs.SetFloat(UiKey, uiVolume);
        PlayerPrefs.Save();

        Debug.Log("Audio volume settings saved.");
    }

    public void LoadVolumeSettings()
    {
        musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 0.8f));
        sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, 1f));
        uiVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(UiKey, 1f));

        ApplyMusicVolume();
        SetMixerVolume(SfxKey, sfxVolume);
        SetMixerVolume(UiKey, uiVolume);

        Debug.Log("Audio volume settings loaded.");
    }

    // ---------------- MASTER MUTE ----------------

    public void MuteAll(bool mute)
    {
        if (mixer == null) return;
        mixer.SetFloat("MasterVolume", mute ? -80f : 0f);
    }
}
