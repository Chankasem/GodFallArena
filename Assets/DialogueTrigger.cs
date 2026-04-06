using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public string[] storyLines;

    void Start()
    {
        // แนะนำให้หน่วงเวลาเล็กน้อย (0.1 วินาที) เพื่อให้ระบบอื่นๆ โหลดเสร็จก่อน
        Invoke("TriggerDialogue", 0.1f);
    }

    public void TriggerDialogue()
    {
        DialogueManager manager = FindObjectOfType<DialogueManager>();

        if (manager != null)
        {
            // 1. หยุดตัวละคร (ปิดสคริปต์ควบคุม)
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.enabled = false;

                // 2. รีเซ็ตความเร็วให้เป็น 0 (ป้องกันตัวละครไถลตอนหยุดเวลา)
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.velocity = Vector2.zero;

                // 3. รีเซ็ต Animation ให้ยืนนิ่ง
                Animator anim = player.GetComponent<Animator>();
                if (anim != null) anim.SetFloat("Speed", 0);
            }

            // 4. เริ่มบทพูด (ซึ่งข้างในจะสั่ง Time.timeScale = 0 ให้เราเอง)
            manager.StartDialogue(storyLines);
        }
    }
}