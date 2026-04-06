using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverUI;

    public void SetupGameOver()
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0f; // หยุดเกม
        Cursor.lockState = CursorLockMode.None; // ปลดล็อกเมาส์ให้กดปุ่มได้
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        // โหลดฉากปัจจุบันซ้ำ
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // เปลี่ยนเป็นชื่อฉากเมนูของคุณ
    }
}