using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public string gameSceneName = "GameScene";
    public GameObject settingsPanel;
    public Slider volumeSlider;

    [Header("Timer Setup")]
    public GameObject timerPrefab; // ลาก Prefab ที่ใส่สคริปต์ GameTimer มาใส่ที่นี่

    public void StartGame()
    {
        GameTimer timerScript = null;

        // 1. ตรวจสอบว่ามี GameTimer อยู่ในฉากหรือยัง
        if (GameTimer.instance == null)
        {
            if (timerPrefab != null)
            {
                // สร้างขึ้นมาและเก็บค่าไว้ในตัวแปรชั่วคราว
                GameObject go = Instantiate(timerPrefab);
                timerScript = go.GetComponent<GameTimer>();
            }
        }
        else
        {
            timerScript = GameTimer.instance;
        }

        // 2. สั่งเริ่มจับเวลาจากตัวแปรที่เราเพิ่งได้มา (ไม่ต้องรอ Singleton)
        if (timerScript != null)
        {
            timerScript.StartTimer();
            Debug.Log("Timer Started Successfully!");
        }
        else
        {
            Debug.LogError("ไม่พบสคริปต์ GameTimer ใน Prefab! กรุณาเช็คการลากใส่ช่อง Timer Prefab");
        }

        // 3. โหลดฉาก
        SceneManager.LoadScene(gameSceneName);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void OpenSettings() => settingsPanel.SetActive(true);
    public void CloseSettings() => settingsPanel.SetActive(false);
    public void QuitGame() => Application.Quit();
}