using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider soundEffectSlider;
    [SerializeField] AudioMixer masterMixer;

    private void Start()
    {
        if (PlayerPrefs.HasKey("SavedMasterVolume"))
        {
            LoadMasterVolume();
        }
        else
        {
            setMasterVolume();
        }

        if (PlayerPrefs.HasKey("SavedMusicVolume"))
        {
            LoadMusicVolume();
        }
        else
        {
            setMusicVolume();
        }

        if (PlayerPrefs.HasKey("SavedSoundEffectVolume"))
        {
            LoadSoundEffectVolume();
        }
        else
        {
            setSoundEffectVolume();
        }
    }

    public void setMasterVolume()
    {
        float volume = masterSlider.value;
        masterMixer.SetFloat("MasterVolume", Mathf.Log10(volume)*20f);
        PlayerPrefs.SetFloat("SavedMasterVolume", volume);
    }

    public void setMusicVolume()
    {
        float volume = musicSlider.value;
        masterMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20f);
        PlayerPrefs.SetFloat("SavedMusicVolume", volume);
    }

    public void setSoundEffectVolume()
    {
        float volume = soundEffectSlider.value;
        masterMixer.SetFloat("SoundEffectVolume", Mathf.Log10(volume) * 20f);
        PlayerPrefs.SetFloat("SavedSoundEffectVolume", volume);
    }

    private void LoadMasterVolume()
    {
        masterSlider.value = PlayerPrefs.GetFloat("SavedMasterVolume");
        setMasterVolume();

        musicSlider.value = PlayerPrefs.GetFloat("SavedMusicVolume");
        setMusicVolume();

        soundEffectSlider.value = PlayerPrefs.GetFloat("SavedSoundEffectVolume");
        setSoundEffectVolume();
    }

    private void LoadMusicVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("SavedMusicVolume");
        setMusicVolume();
    }

    private void LoadSoundEffectVolume()
    {
        soundEffectSlider.value = PlayerPrefs.GetFloat("SavedSoundEffectVolume");
        setSoundEffectVolume();
    }
}
