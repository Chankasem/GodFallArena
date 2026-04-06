using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsControl : MonoBehaviour
{
    public AudioMixer masterMixer;

    [Header("Sliders")]
    public Slider musicSlider; 
    public Slider sfxSlider;   

    void Start()
    {

        float savedMusicVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        if (musicSlider != null)
        {
            musicSlider.value = savedMusicVol;
            SetMusicVolume(savedMusicVol);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        float savedSFXVol = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        if (sfxSlider != null)
        {
            sfxSlider.value = savedSFXVol;
            SetSFXVolume(savedSFXVol);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }


    public void SetMusicVolume(float sliderValue)
    {
        float dB = Mathf.Log10(Mathf.Max(0.0001f, sliderValue)) * 20;
        masterMixer.SetFloat("MusicVol", dB);
        PlayerPrefs.SetFloat("MusicVolume", sliderValue);
    }


    public void SetSFXVolume(float sliderValue)
    {
        float dB = Mathf.Log10(Mathf.Max(0.0001f, sliderValue)) * 20;
        masterMixer.SetFloat("SFXVol", dB); 
        PlayerPrefs.SetFloat("SFXVolume", sliderValue);
    }
}