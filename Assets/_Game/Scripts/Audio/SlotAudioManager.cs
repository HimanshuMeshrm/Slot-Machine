
using UnityEngine;

public class SlotAudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource reelSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip leverPull;
    [SerializeField] private AudioClip reelSpin;
    [SerializeField] private AudioClip reelStop;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip jackpotSound;

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;

    public void PlayButtonClick()
    {
        PlaySFX(buttonClick);
    }

    public void PlayLeverPull()
    {
        PlaySFX(leverPull);
    }

    public void StartReelSound()
    {
        if (reelSpin == null || reelSource.isPlaying)
            return;

        reelSource.clip = reelSpin;
        reelSource.loop = true;
        reelSource.Play();
    }

    public void StopReelSound()
    {
        reelSource.Stop();
    }

    public void PlayReelStop()
    {
        PlaySFX(reelStop);
    }

    public void PlayWin(bool isJackpot)
    {
        AudioClip clip = isJackpot && jackpotSound != null
            ? jackpotSound
            : winSound;

        PlaySFX(clip);
    }

    public void PlayMusic()
    {
        if (backgroundMusic == null || musicSource.isPlaying)
            return;

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }

    private void OnDisable()
    {
        reelSource.Stop();
        musicSource.Stop();
        sfxSource.Stop();
    }
}
