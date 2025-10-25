using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public AudioClip buttonClickSFX;

    public static SoundManager Instance;

    public AudioSource bgmSource;
    public AudioSource sfxSource;

    const string MasterKey = "MasterVolume";
    const string MusicKey = "MusicVolume";
    const string SFXKey = "SFXVolume";

    float master = 1f, music = 1f, sfx = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadVolumes();
    }

    void LoadVolumes()
    {
        master = PlayerPrefs.GetFloat(MasterKey, 1f);
        music  = PlayerPrefs.GetFloat(MusicKey, 1f);
        sfx    = PlayerPrefs.GetFloat(SFXKey, 1f);
        ApplyVolumes();
    }

    void ApplyVolumes()
    {
        if (bgmSource) bgmSource.volume = master * music;
        if (sfxSource) sfxSource.volume = master * sfx;
    }

    public void SetMaster(float value)
    {
        master = value;
        SaveAll();
    }
    public void SetMusic(float value)
    {
        music = value;
        SaveAll();
    }
    public void SetSFX(float value)
    {
        sfx = value;
        SaveAll();
    }

    void SaveAll()
    {
        PlayerPrefs.SetFloat(MasterKey, master);
        PlayerPrefs.SetFloat(MusicKey, music);
        PlayerPrefs.SetFloat(SFXKey, sfx);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    public void PlaySFX(AudioClip clip)
{
    if (sfxSource != null && clip != null)
    {
        sfxSource.PlayOneShot(clip);
    }
}

}

