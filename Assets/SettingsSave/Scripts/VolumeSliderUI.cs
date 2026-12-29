using UnityEngine;
using UnityEngine.UI;

public class VolumeSliderUI : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider uiSlider;

    private void Start()
    {
        // Display the saved values without firing slider callbacks.
        musicSlider?.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume", 0.8f));
        sfxSlider?.SetValueWithoutNotify(PlayerPrefs.GetFloat("SFXVolume", 1f));
        uiSlider?.SetValueWithoutNotify(PlayerPrefs.GetFloat("UIVolume", 1f));
    }

    public void ChangeMusic(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(value);
    }

    public void ChangeSFX(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(value);
    }

    public void ChangeUI(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetUIVolume(value);
    }

    public void SaveSettings()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SaveVolumeSettings();
    }

    // Optional: connect a Load button to this method.
    public void LoadSettings()
    {
        if (AudioManager.Instance == null) return;

        AudioManager.Instance.LoadVolumeSettings();

        musicSlider?.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume", 0.8f));
        sfxSlider?.SetValueWithoutNotify(PlayerPrefs.GetFloat("SFXVolume", 1f));
        uiSlider?.SetValueWithoutNotify(PlayerPrefs.GetFloat("UIVolume", 1f));
    }
}
