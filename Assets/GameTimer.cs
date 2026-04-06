using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public static GameTimer instance;

    public float elapsedTime = 0f;
    private bool isTimerRunning = false;
    private string lastSceneName;

    void Awake()
    {
        // ทำให้ Timer ตัวนี้อยู่ยาวไปจนจบเกม ไม่หายไปตอนเปลี่ยนฉาก
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (isTimerRunning)
        {
            // ต้องเป็น unscaledDeltaTime เท่านั้น! 
            // ถ้าเป็น deltaTime เฉยๆ เวลาจะหยุดเดินตอนคุย
            elapsedTime += Time.unscaledDeltaTime;
        }
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        isTimerRunning = true;
        Debug.Log("Timer Start: " + isTimerRunning);
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    // ฟังก์ชันแปลงเวลาเป็นตัวหนังสือสวยๆ (นาที:วินาที.เสี้ยววินาที)
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        float fraction = (elapsedTime * 100) % 100;
        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, fraction);
    }

    // เพิ่มฟังก์ชันนี้ใน GameTimer.cs
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // ถ้าเพิ่งมาจากหน้า MenuScene แสดงว่าเป็นการเริ่มเกมใหม่ครั้งแรก
        if (lastSceneName == "MainMenu" && scene.name != "MainMenu")
        {
            ResetAndStartTimer();
        }
        else if (scene.name != "MenuScene")
        {
            // ถ้าเป็นการเปลี่ยนฉากด่าน (เช่น Stage 1 -> Stage 2) ให้เดินต่อจากเดิม
            ResumeTimer();
        }

        lastSceneName = scene.name; // เก็บชื่อฉากล่าสุดไว้เช็คในครั้งถัดไป
    }

    public void ResumeTimer()
    {
        isTimerRunning = true;
    }

    // ฟังก์ชันสำหรับรีเซ็ตเป็น 0 และเริ่มนับใหม่ (ใช้ตอน Restart)
    public void ResetAndStartTimer()
    {
        elapsedTime = 0f;
        isTimerRunning = true;
        Debug.Log("Timer Reset and Started");
    }
}