using UnityEngine;

public class DamageOnContact : MonoBehaviour
{
    public int damage = 1; // ปรับดาเมจตามความเหมาะสม

    // เมื่อ Collider ของ Player "เริ่ม" เข้ามาสัมผัส
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // เรียกใช้ฟังก์ชัน TakeDamage ทันที
            // ระบบอมตะ (isInvincible) ใน PlayerHealth จะเป็นตัวกันไม่ให้เจ็บรัวๆ เองครับ
            collision.GetComponent<PlayerHealth>()?.TakeDamage(damage);
        }
    }

    // กรณีที่ Player ยืนแช่อยู่ในตัวบอส (เผื่อระบบอมตะหมดแล้วยังไม่ออกไป)
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>()?.TakeDamage(damage);
        }
    }
}