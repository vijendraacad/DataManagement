using System.Collections;
using UnityEngine;

public class AudioButtons : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioSource weaponSource;
    [SerializeField] private AudioSource playerSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip gunFire;
    [SerializeField] private AudioClip reload;
    [SerializeField] private AudioClip jump;

    // Connect to ordinary UI Button OnClick.
    public void OnMenuButtonClick()
    {
        PlaySFX(uiSource, buttonClick);
    }

    // Connect to Fire UI Button OnClick.
    public void OnFireButtonPressed()
    {
        PlaySFX(weaponSource, gunFire);
    }

    public void OnReloadButtonClick()
    {
        PlaySFX(weaponSource, reload);
    }

    public void OnJumpButtonClick()
    {
        PlaySFX(playerSource, jump);
    }

    private void PlaySFX(AudioSource source, AudioClip clip)
    {
        if (source == null || clip == null)
        {
            Debug.LogWarning("AudioButtons: AudioSource or AudioClip is not assigned.");
            return;
        }

        // Every PlaySFX call is counted, including overlapping sound effects.
        if (AudioManager.Instance != null)
            AudioManager.Instance.SFXStarted();

        source.PlayOneShot(clip);
        StartCoroutine(NotifySFXFinished(clip.length, source.pitch));
    }

    private IEnumerator NotifySFXFinished(float clipLength, float pitch)
    {
        // Wait using real time so pausing Time.timeScale does not leave music ducked.
        float safePitch = Mathf.Max(Mathf.Abs(pitch), 0.01f);
        yield return new WaitForSecondsRealtime(clipLength / safePitch);

        if (AudioManager.Instance != null)
            AudioManager.Instance.SFXFinished();
    }
}
