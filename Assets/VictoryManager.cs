using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;// เพิ่มบรรทัดนี้เพื่อใช้ SceneManager

public class VictoryManager : MonoBehaviour
{
    public TMP_Text victoryDisplayText;
    public TMP_InputField nameInputField; // ลาก InputField จาก Hierarchy มาใส่ตรงนี้
    public GameObject submitSection;      // โฟลเดอร์ UI ที่รวม InputField และปุ่มส่ง (เพื่อปิดเมื่อส่งเสร็จ)
    public ScoreSubmitter scoreSubmitter;

    public float delayBeforeShow = 1.0f;
    private float finalTime;

    void Start()
    {
        if (GameTimer.instance != null)
        {
            GameTimer.instance.StopTimer();
            finalTime = GameTimer.instance.elapsedTime;
        }

        if (victoryDisplayText != null) victoryDisplayText.gameObject.SetActive(false);
        if (submitSection != null) submitSection.SetActive(false);

        StartCoroutine(ShowVictoryRoutine());
    }

    IEnumerator ShowVictoryRoutine()
    {
        yield return new WaitForSecondsRealtime(delayBeforeShow);

        if (victoryDisplayText != null)
        {
            victoryDisplayText.gameObject.SetActive(true);
            if (submitSection != null) submitSection.SetActive(true); // เปิดส่วนกรอกชื่อ

            // จัดการเรื่องสถิติ (Best Time)
            float bestTime = PlayerPrefs.GetFloat("BestTime", 999999f);
            string newRecordText = "";

            if (finalTime < bestTime)
            {
                PlayerPrefs.SetFloat("BestTime", finalTime);
                bestTime = finalTime;
                newRecordText = "\n<color=yellow>NEW BEST RECORD!</color>";
            }

            string finalTimeStr = GameTimer.instance.GetFormattedTime();
            victoryDisplayText.text = $"VICTORY!{newRecordText}\n" +
                                       $"<size=60%>Time: {finalTimeStr}\n" +
                                       $"Best: {FormatTime(bestTime)}</size>";
        }
    }

    // ฟังก์ชันนี้ให้เชื่อมกับ "ปุ่ม Submit" ใน Unity
    // ใน VictoryManager.cs ตรงฟังก์ชัน OnClickSubmit
    public void OnClickSubmit()
    {
        // ตัดช่องว่างหน้าหลังออก (Trim)
        string pName = nameInputField.text.Trim();

        // ถ้าผู้เล่นไม่พิมพ์อะไรเลย หรือพิมพ์แค่ Space bar
        if (string.IsNullOrEmpty(pName))
        {
            pName = "Player_" + Random.Range(1000, 9999); // สุ่มชื่อให้แทน เช่น Player_1234
        }

        if (scoreSubmitter != null)
        {
            scoreSubmitter.SendData(pName, finalTime);

            // ปิด UI หลังจากส่งเสร็จ เพื่อกันผู้เล่นกดรัวๆ
            if (submitSection != null) submitSection.SetActive(false);

            Debug.Log("กำลังส่งคะแนนของ: " + pName);
        }
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        float fraction = (time * 100) % 100;
        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, fraction);
    }


    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}