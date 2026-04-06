using UnityEngine;

public class IntoTrigger : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject interactIconCanvas; // ลาก Canvas ของ Icon มาใส่ที่นี่ใน Inspector

    [Header("Dialogue Settings")]
    public string[] storyLines;
    public bool destroyAfterUse = true; // คุยครั้งเดียวแล้วหายไปเลยไหม?

    private bool isPlayerNearby = false;
    private bool hasTriggered = false;

    void Awake()
    {
        // ตรวจสอบให้แน่ใจว่า Icon ปิดอยู่ตอนเริ่มเกม
        if (interactIconCanvas != null)
        {
            interactIconCanvas.SetActive(false);
        }
    }

    void Update()
    {
        // 1. ถ้า DialogueManager บอกว่ากำลังคุยอยู่ ให้หยุดการทำงาน Input
        if (DialogueManager.isTalking) return;

        // ถ้าอยู่ใกล้, ยังไม่เคยคุย, และกดปุ่ม E
        if (isPlayerNearby && !hasTriggered && Input.GetKeyDown(KeyCode.E))
        {
            TriggerDialogue();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // เมื่อ Player เดินเข้ามาใกล้ และยังไม่เคยคุย
        if (collision.CompareTag("Player") && !hasTriggered)
        {
            isPlayerNearby = true;

            // 2. เปิดสัญลักษณ์ Icon
            if (interactIconCanvas != null)
            {
                interactIconCanvas.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // เมื่อ Player เดินออกไป
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;

            // 3. ปิดสัญลักษณ์ Icon
            if (interactIconCanvas != null)
            {
                interactIconCanvas.SetActive(false);
            }
        }
    }

    public void TriggerDialogue()
    {
        DialogueManager manager = FindObjectOfType<DialogueManager>();
        if (manager != null)
        {
            hasTriggered = true; // ทำเครื่องหมายว่าคุยแล้ว

            // 4. เมื่อเริ่มคุย ให้ปิด Icon ทันที
            if (interactIconCanvas != null)
            {
                interactIconCanvas.SetActive(false);
            }

            // หยุดตัวละครไว้ก่อนคุย
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.enabled = false;

                // สั่งให้ตัวละครหยุดเดิน (Reset Velocity)
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.velocity = Vector2.zero;

                Animator anim = player.GetComponent<Animator>();
                if (anim != null) anim.SetFloat("Speed", 0);
            }

            // เริ่มบทพูด (ข้างในจะสั่ง isTalking = true เอง)
            manager.StartDialogue(storyLines);

            // 5. ถ้าตั้งไว้ให้ใช้ครั้งเดียว ให้ทำลาย GameObject นี้ทิ้งหลังจากคุยจบ
            // เราจะไม่ทำลายทันที แต่จะรอให้คุยจบก่อน หรือปิดสคริปต์นี้ไปเลย
            if (destroyAfterUse)
            {
                // วิธีที่ง่ายที่สุดคือปิด Collider และสคริปต์นี้
                GetComponent<Collider2D>().enabled = false;
                this.enabled = false;

                // หรือถ้าอยากทำลายทิ้งจริงๆ ต้องทำผ่านโค้ดใน DialogueManager ตอน EndDialogue
                // Debug.Log("คุยจบแล้ว เตรียมทำลาย Object");
            }
        }
    }
}