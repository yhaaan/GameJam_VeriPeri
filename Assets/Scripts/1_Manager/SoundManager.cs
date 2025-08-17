using System;
using UnityEngine;
using UnityEngine.Audio;

public class  SoundManager
{
    public AudioMixer audioMixer;
    AudioClip[] clipBGM;
    AudioClip[] clipSFX;

    AudioSource sourceBGM;
    AudioSource sourceSFX;

    GameObject soundRoot;

    public void Init()
    {
        if (soundRoot != null) return;
        // Create a root GameObject for sound management
        soundRoot = new GameObject("@SoundRoot");
        UnityEngine.Object.DontDestroyOnLoad(soundRoot);

        audioMixer = Resources.Load<AudioMixer>("Audio/Mixer");
        GameObject bgm = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Audio/BGMSource"),soundRoot.transform);
        GameObject sfx = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefabs/Audio/SFXSource"),soundRoot.transform);
        sourceBGM = soundRoot.GetOrAddComponent<AudioSource>();
        sourceSFX = soundRoot.GetOrAddComponent<AudioSource>();
        sourceBGM.loop = true;
        sourceSFX.loop = false;
        clipBGM = Resources.LoadAll<AudioClip>("Audio/BGM");
        clipSFX = Resources.LoadAll<AudioClip>("Audio/SFX");

        VolumeInit(-80f, true);
    }

    void VolumeInit( float defaultValue, bool force = false)
    {
        if(force)
        {
            SetVolume(AudioType.Master, defaultValue);
            SetVolume(AudioType.BGM, defaultValue);
            SetVolume(AudioType.SFX, defaultValue);
        }
        else
        {
            SetVolume(AudioType.Master, PlayerPrefs.GetFloat(nameof(AudioType.Master), defaultValue));
            SetVolume(AudioType.BGM, PlayerPrefs.GetFloat(nameof(AudioType.BGM), defaultValue));
            SetVolume(AudioType.SFX, PlayerPrefs.GetFloat(nameof(AudioType.SFX), defaultValue));
        }
    }

    void SetVolume(AudioType type, float value)
    {
        string name = Enum.GetName(typeof(AudioType), type);
        PlayerPrefs.SetFloat(name, value);
        audioMixer.SetFloat(name, Mathf.Log10(value)*20);
    }

    public void PlayBGM(string name, bool force = false)
    {
        if(force)
        {
            sourceBGM.Stop();
            sourceBGM.clip = Array.Find(clipBGM, clip => clip.name == name);
            sourceBGM.Play();
            return;
        }
        if (sourceBGM.clip?.name == name && sourceBGM.isPlaying) return;
        sourceBGM.clip = Array.Find(clipBGM, clip => clip.name == name);
        sourceBGM.Play();
    }

    public void PlaySFX(string name)
    => sourceSFX.PlayOneShot(Array.Find(clipSFX, clip => clip.name == name));
}
