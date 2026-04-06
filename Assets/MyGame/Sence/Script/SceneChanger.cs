using UnityEngine;
using UnityEngine.SceneManagement; // ต้องมีบรรทัดนี้เพื่อสั่งเปลี่ยนฉาก

public class SceneChanger : MonoBehaviour
{
    // ฟังก์ชันสำหรับปุ่ม Start
    public void GoToGame()
    {
        SceneManager.LoadScene("Way1");
    }

    // ฟังก์ชันสำหรับปุ่ม Quit
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Exited");
    }
}