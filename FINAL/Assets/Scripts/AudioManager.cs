using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource, sfxSource;
    public AudioClip musicClip, clickClip, correctClip, wrongClip, grabClip;

    const string MusicKey = "music_on";
    const string SfxKey = "sfx_on";

    public bool MusicOn { get; private set; }
    public bool SfxOn { get; private set; }

    void Awake()
    {
        Instance = this;
        MusicOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;
        SfxOn = PlayerPrefs.GetInt(SfxKey, 1) == 1;
    }

    void Start()
    {
        musicSource.clip = musicClip;
        musicSource.loop = true;
        ApplyMusic();
    }

    public void SetMusic(bool on)
    {
        MusicOn = on;
        PlayerPrefs.SetInt(MusicKey, on ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMusic();
    }

    public void SetSfx(bool on)
    {
        SfxOn = on;
        PlayerPrefs.SetInt(SfxKey, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    void ApplyMusic()
    {
        if (MusicOn) { if (!musicSource.isPlaying) musicSource.Play(); }
        else musicSource.Stop();
    }

    public void PlaySfx(AudioClip clip)
    {
        if (SfxOn && clip != null) sfxSource.PlayOneShot(clip);
    }

    public void PlayClick() { PlaySfx(clickClip); }
    public void PlayCorrect() { PlaySfx(correctClip); }
    public void PlayWrong() { PlaySfx(wrongClip); }
    public void PlayItemGrab() { PlaySfx(grabClip); }
}