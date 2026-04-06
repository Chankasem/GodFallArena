using UnityEngine;
using UnityEngine.SceneManagement; // ต้องใส่ตัวนี้เพื่อใช้คำสั่งเปลี่ยนฉาก

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private string sceneName; // พิมพ์ชื่อฉากที่ต้องการไปใน Inspector

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ตรวจสอบว่าสิ่งที่มาชนคือ Player หรือไม่ (ต้องตั้ง Tag ที่ตัวละครว่า "Player")
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}