using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;

    // ใช้ static เพื่อให้ค่านี้คงอยู่ใน Memory ตราบใดที่เกมยังไม่ปิด (ข้าม Scene ได้)
    // ตั้งค่าเริ่มต้นเป็น -1 เพื่อเช็คว่าเป็นการเข้าเกมครั้งแรกสุดหรือไม่
    private static int currentHealth = -1;

    [Header("References")]
    public HealthDisplay healthUI;
    public GameOverManager gameOverManager;

    [Header("Invincible Settings")]
    public float invincibilityDuration = 1.5f;
    private bool isInvincible = false;

    [HideInInspector] public bool isDead = false;

    // Components
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    public int GetCurrentHealth() { return currentHealth; }

    void Awake()
    {
        // 1. ตรวจสอบว่าเป็นการเริ่มเกมครั้งแรกหรือไม่
        if (currentHealth == -1)
        {
            currentHealth = maxHealth;
        }

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        // 2. อัปเดต UI ทันทีที่เริ่มฉากใหม่ (โดยใช้ค่า currentHealth ที่จำมาจากฉากก่อน)
        healthUI?.RefreshHealth();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // อัปเดต UI ทุกครั้งที่เสียเลือด
        healthUI?.RefreshHealth();

        // เล่นเสียงเจ็บ
        var pc = GetComponent<PlayerController>();
        if (pc != null) pc.PlayHurtSound();

        // เอฟเฟกต์โดนตี
        anim.SetTrigger("TakeHit");
        rb.velocity = Vector2.zero;
        rb.AddForce(new Vector2(-transform.localScale.x * 6f, 4f), ForceMode2D.Impulse);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(BecomeInvincible());
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // สำคัญ: รีเซ็ตเลือด static กลับเป็นเต็ม เผื่อตอนกดปุ่ม Restart ในหน้า GameOver
        currentHealth = maxHealth;

        // เรียกหน้าจอ GameOver
        if (gameOverManager != null)
            gameOverManager.SetupGameOver();

        anim.SetTrigger("Die");
        anim.Play("Die_Player");

        // ปรับ Collider ให้นอนลง
        CapsuleCollider2D col = GetComponent<CapsuleCollider2D>();
        if (col != null)
        {
            col.size = new Vector2(col.size.y, 0.4f);
            col.offset = new Vector2(0, 0f);
            col.direction = CapsuleDirection2D.Horizontal;
        }

        // ปิดการควบคุมผู้เล่น
        if (TryGetComponent(out PlayerController pc))
            pc.enabled = false;

        // รอให้ศพตกลงพื้นก่อนหยุดฟิสิกส์
        StartCoroutine(FreezePositionAfterLanding());
    }

    IEnumerator FreezePositionAfterLanding()
    {
        // รอ 1 วินาทีให้แรงโน้มถ่วงทำงาน
        yield return new WaitForSeconds(1.0f);
        rb.velocity = new Vector2(0, rb.velocity.y);
        rb.bodyType = RigidbodyType2D.Static;

        // ถ้าต้องการให้ตัวละครหายไปค่อยสั่งตรงนี้ (หลังจากจบ Coroutine ทั้งหมด)
        // gameObject.SetActive(false); 
    }

    IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        float timer = 0;
        while (timer < invincibilityDuration)
        {
            // กระพริบสีแดงจางๆ
            sprite.color = new Color(1f, 0.4f, 0.4f, 0.5f);
            yield return new WaitForSeconds(0.1f);
            sprite.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            timer += 0.2f;
        }
        sprite.color = Color.white;
        isInvincible = false;
    }

    // ฟังก์ชันสำหรับเรียกใช้เวลาเก็บไอเทมเพิ่มเลือด (ถ้ามี)
    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        healthUI?.RefreshHealth();
    }
}