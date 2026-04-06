using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel; // ลาก PausePanel มาใส่ในช่องนี้
    public string restartSceneName; // พิมพ์ชื่อฉากที่อยากให้ Restart ไปเริ่ม (เช่น Stage1)
    public GameObject settingPanel;

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // ถ้าหน้า Setting เปิดอยู่ ให้ปิด Setting แล้วกลับไปหน้า Pause ก่อน
            if (settingPanel != null && settingPanel.activeSelf)
            {
                CloseSetting();
            }
            // ถ้าหน้า Pause เปิดอยู่ (และ Setting ปิดอยู่) ให้กลับเข้าเกม (Resume)
            else if (pausePanel.activeSelf)
            {
                Resume();
            }
            // ถ้าอยู่หน้าเกมปกติ ให้เปิดหน้า Pause
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true); // เปิดหน้าเมนู
        Time.timeScale = 0f;        // หยุดเวลาในเกมทั้งหมด

        // คืนค่าเมาส์ให้กดปุ่มได้
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false); // ปิดหน้าเมนู
        Time.timeScale = 1f;         // ให้เวลาเดินปกติ

        // ซ่อนเมาส์กลับไป (ถ้าเกมคุณต้องซ่อนเมาส์ตอนเล่น)
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;
    }

    // ใน PauseManager.cs

    public void Restart()
    {
        Time.timeScale = 1f;

        if (GameTimer.instance != null)
        {
            GameTimer.instance.ResetAndStartTimer();
        }

        // --- แก้ไขบรรทัดนี้ ---
        // เปลี่ยนจาก GetActiveScene().name เป็นตัวแปร restartSceneName ที่เราประกาศไว้ด้านบน
        if (!string.IsNullOrEmpty(restartSceneName))
        {
            SceneManager.LoadScene(restartSceneName);
        }
        else
        {
            // ถ้าลืมพิมพ์ชื่อฉากใน Inspector ให้มันรีเซ็ตด่านปัจจุบันแก้ขัดไปก่อน
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void OpenSetting()
    {
        if (settingPanel != null && pausePanel != null)
        {
            settingPanel.SetActive(true); // เปิดหน้า Setting
            pausePanel.SetActive(false);  // ปิดหน้า Pause (ทำให้หน้า Pause หายไป)
        }
    }

    public void CloseSetting()
    {
        if (settingPanel != null && pausePanel != null)
        {
            settingPanel.SetActive(false); // ปิดหน้า Setting
            pausePanel.SetActive(true);   // เปิดหน้า Pause กลับมาใหม่
        }
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f; // คืนค่าเวลาก่อนกลับเมนู
        SceneManager.LoadScene("MainMenu"); // เปลี่ยนชื่อให้ตรงกับฉากเมนูของคุณ
    }
}