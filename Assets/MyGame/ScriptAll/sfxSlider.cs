using UnityEngine;
using UnityEngine.Audio; // จำเป็นต้องใช้เพื่อควบคุม Mixer
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [Header("Audio Setup")]
    public AudioMixer mainMixer;    // ลากไฟล์ Audio Mixer ที่สร้างมาใส่ที่นี่
    public Slider sfxSlider;        // ลาก Slider สำหรับ SFX มาใส่ที่นี่
    public Slider bgmSlider;        // ลาก Slider สำหรับ BGM มาใส่ที่นี่ (ถ้ามี)

    private void Start()
    {
        // ตั้งค่าเริ่มต้นให้ Slider (ถ้าเคยเซฟไว้ หรือตั้งเป็นค่าสูงสุด)
        if (sfxSlider != null)
        {
            sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
            SetSFXVolume(sfxSlider.value);
            // เชื่อมต่อ Event เวลาเลื่อน Slider ให้เรียกฟังก์ชันอัตโนมัติ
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
        // สูตรแปลงค่า Slider (0-1) เป็น Decibel (-80 ถึง 20)
        // ใช้ Mathf.Log10 เพื่อให้การลดเสียงดูเป็นธรรมชาติเหมือนหูมนุษย์ได้ยิน
        float dbValue = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
        mainMixer.SetFloat("SFXVol", dbValue); // "SFXVol" ต้องสะกดให้ตรงกับที่ตั้งใน Mixer

        // เซฟค่าไว้ใช้ในฉากถัดไปหรือตอนเปิดเกมใหม่
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    public void SetBGMVolume(float value)
    {
        float dbValue = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f;
        mainMixer.SetFloat("BGMVol", dbValue);
        PlayerPrefs.SetFloat("BGMVolume", value);
    }
}