using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsControl : MonoBehaviour
{
    public AudioMixer masterMixer;

    [Header("Sliders")]
    public Slider musicSlider; // Slider สำหรับเพลงประกอบ
    public Slider sfxSlider;   // Slider สำหรับเสียงเอฟเฟกต์ (ตัวใหม่)

    void Start()
    {
        // --- ส่วนของ Music ---
        float savedMusicVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        if (musicSlider != null)
        {
            musicSlider.value = savedMusicVol;
            SetMusicVolume(savedMusicVol);
            // เชื่อมต่อ Event อัตโนมัติ (ไม่ต้องลากใส่ช่อง OnValueChanged ใน Unity ก็ได้)
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        // --- ส่วนของ SFX ---
        float savedSFXVol = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        if (sfxSlider != null)
        {
            sfxSlider.value = savedSFXVol;
            SetSFXVolume(savedSFXVol);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }

    // ฟังก์ชันควบคุมเสียงเพลง
    public void SetMusicVolume(float sliderValue)
    {
        float dB = Mathf.Log10(Mathf.Max(0.0001f, sliderValue)) * 20;
        masterMixer.SetFloat("MusicVol", dB);
        PlayerPrefs.SetFloat("MusicVolume", sliderValue);
    }

    // ฟังก์ชันควบคุมเสียงเอฟเฟกต์ (ฟันดาบ, บอส, ฯลฯ)
    public void SetSFXVolume(float sliderValue)
    {
        float dB = Mathf.Log10(Mathf.Max(0.0001f, sliderValue)) * 20;
        masterMixer.SetFloat("SFXVol", dB); // ต้องสะกดให้ตรงกับใน Exposed Parameters
        PlayerPrefs.SetFloat("SFXVolume", sliderValue);
    }
}