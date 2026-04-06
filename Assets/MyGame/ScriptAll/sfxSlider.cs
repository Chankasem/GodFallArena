using UnityEngine;
using UnityEngine.Audio; 
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [Header("Audio Setup")]
    public AudioMixer mainMixer;    
    public Slider sfxSlider;     
    public Slider bgmSlider;       

    private void Start()
    {
        if (sfxSlider != null)
        {
            sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
            SetSFXVolume(sfxSlider.value);

            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (bgmSlider != null)
        {
            bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 0.75f);
            SetBGMVolume(bgmSlider.value);
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }
    }

    public void SetSFXVolume(float value)
    {
        float dbValue = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
        mainMixer.SetFloat("SFXVol", dbValue); 

        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    public void SetBGMVolume(float value)
    {
        float dbValue = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
        mainMixer.SetFloat("BGMVol", dbValue);
        PlayerPrefs.SetFloat("BGMVolume", value);
    }
}