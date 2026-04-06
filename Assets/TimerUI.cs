using UnityEngine;
using TMPro;

public class TimerDisplay : MonoBehaviour
{
    private TMP_Text timeText;

    void Start()
    {
        timeText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        // ตรวจสอบว่ามี GameTimer อยู่ในฉากไหม
        if (GameTimer.instance != null)
        {
            // เรียกใช้ GetFormattedTime() ที่เราเขียนไว้
            // ข้อความจะอัปเดตทุกเฟรม แม้เกมจะหยุดเวลา (Pause) อยู่ก็ตาม
            timeText.text = GameTimer.instance.GetFormattedTime();
        }
    }
}