using UnityEngine;
using System.Collections;

public class Mino_Boss : MonoBehaviour
{
    [Header("Visual Effects (VFX)")]
    public ParticleSystem hitEffect;      // เอฟเฟกต์ตอนโดนตีและระเบิดตอนตาย
    public Color hitColor = Color.white;  
    public float flashDuration = 0.1f;    
    private SpriteRenderer sprite;
    private Color originalColor;

    [Header("Attack Settings")]
    public Transform bossAttackPoint;     
    public float attackAreaRadius = 1.0f; 
    public float attackRange = 2.5f;      
    public LayerMask playerLayer;         
    public int attackDamage = 1;

    [Header("Stats & Status")]
    public float health = 50f;            
    public float moveSpeed = 3f;          
    public float detectionRange = 12f;
    public float knockbackForce = 4f;

    [Header("Audio Settings")]
    public AudioClip attackSwingSound; 
    public AudioClip bossHurtSound;   
    public AudioClip bossDieSound;    
    private AudioSource audioSource;

    private Transform player;
    private Animator anim;
    private Rigidbody2D rb;
    private bool isDead = false;
    private bool isAttacking = false;
    private bool isKnockback = false;
    private bool isInvincible = false;

    [Header("Phase Settings")]
    public GameObject bossBarrier;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null) originalColor = sprite.color;

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        Physics2D.IgnoreLayerCollision(7, 6, true); 
    }

    void Update()
    {
        // 1. ถ้าตาย หรือกำลังโดน Knockback ให้หยุดคำนวณทุกอย่าง
        if (isDead || player == null || isKnockback) return;

        // 2. ถ้ากำลังโจมตี ให้หยุดนิ่งและไม่ทำบรรทัดต่อๆ ไป
        if (isAttacking)
        {
            rb.velocity = new Vector2(0, rb.velocity.y); // ล็อกความเร็วแกน X เป็น 0
            return;
        }

        // 3. คำนวณระยะห่าง
        float distance = Vector2.Distance(transform.position, player.position);

        // 4. เช็คตามลำดับความสำคัญ (ตี -> เดิน -> อยู่เฉยๆ)
        if (distance <= attackRange)
        {
            StartCoroutine(PerformAttack());
        }
        else if (distance <= detectionRange)
        {
            MoveTowardsPlayer(); // จะเดินก็ต่อเมื่อไม่อยู่ในระยะตี และไม่ได้กำลังตี
        }
        else
        {
            Idle();
        }
    }

    // --- ระบบรับดาเมจ (ไม่มี TakeHit Animation) ---
    public void TakeDamage(float amount)
    {
        if (isDead || isInvincible) return;

        health -= amount;
        
        // 1. เล่นเอฟเฟกต์ Particle
        if (hitEffect != null) hitEffect.Play();
        
        // 2. เล่นเสียงโดนตี
        if (bossHurtSound != null) audioSource.PlayOneShot(bossHurtSound);

        // 3. กระพริบสี (Visual Feedback สำคัญมากเมื่อไม่มี Animation)
        StopCoroutine("FlashColorRoutine");
        StartCoroutine(FlashColorRoutine());

        // 4. แรงกระแทกถอยหลัง
        ApplyKnockback();

        if (health <= 0)
        {
            Die(); 
        }
        else
        {
            // อมตะชั่วคราวเพื่อป้องกันดาเมจซ้อน
            StartCoroutine(BecomeInvincible());
        }
    }

    IEnumerator FlashColorRoutine()
    {
        if (sprite != null)
        {
            sprite.color = hitColor;
            yield return new WaitForSeconds(flashDuration);
            sprite.color = originalColor;
        }
    }

    IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        yield return new WaitForSeconds(0.2f);
        isInvincible = false;
    }

    void ApplyKnockback()
    {
        if (player == null) return;
        isKnockback = true;
        Vector2 dir = (transform.position - player.position).normalized;
        rb.velocity = Vector2.zero;
        // ผลักออกไปด้านหลังเล็กน้อย
        rb.AddForce(new Vector2(dir.x * knockbackForce, 0.5f), ForceMode2D.Impulse);
        Invoke("StopKnockback", 0.15f);
    }
    void StopKnockback() => isKnockback = false;

    // --- ระบบโจมตี ---
    IEnumerator PerformAttack()
    {
        isAttacking = true;
        rb.velocity = Vector2.zero;
        if (anim != null) anim.SetTrigger("Attack");
        
        if (attackSwingSound != null) audioSource.PlayOneShot(attackSwingSound);

        yield return new WaitForSeconds(1.0f); 
        isAttacking = false;
    }

    public void BossHitPlayer() 
    {
        if (isDead || bossAttackPoint == null) return;
        Collider2D hit = Physics2D.OverlapCircle(bossAttackPoint.position, attackAreaRadius, playerLayer);
        if (hit != null)
        {
            hit.GetComponent<PlayerHealth>()?.TakeDamage(attackDamage);
        }
    }

    // --- การเคลื่อนที่ ---
    void MoveTowardsPlayer()
    {
        if (anim != null) anim.SetBool("isWalking", true);
        float dir = Mathf.Sign(player.position.x - transform.position.x);
        rb.velocity = new Vector2(dir * moveSpeed, rb.velocity.y);
        transform.localScale = new Vector3(dir * Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
    }

    void Idle()
    {
        if (anim != null) anim.SetBool("isWalking", false);
        rb.velocity = new Vector2(0, rb.velocity.y);
    }

    // --- ระบบตาย (VFX ระเบิดหายไป) ---
    void Die()
    {
        if (isDead) return;
        isDead = true;

        // --- ส่วนที่เพิ่มเข้ามา: ปิด Barrier ทันทีที่บอสตาย ---
        if (bossBarrier != null)
        {
            bossBarrier.SetActive(false);
        }
        // ------------------------------------------

        if (bossDieSound != null) audioSource.PlayOneShot(bossDieSound);

        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        // ปิด Collider เพื่อไม่ให้ผู้เล่นชน
        if (TryGetComponent(out Collider2D col)) col.enabled = false;

        StartCoroutine(DieVFXRoutine());
    }

    IEnumerator DieVFXRoutine()
    {
        float duration = 0.6f;
        float elapsed = 0f;
        Vector3 startPos = transform.position;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            // สั่นและกระพริบตามโค้ดเดิมของคุณ
            transform.position = startPos + (Vector3)Random.insideUnitCircle * 0.2f;
            if (sprite != null)
                sprite.color = (elapsed % 0.1f > 0.05f) ? Color.white : originalColor;

            yield return null;
        }

        if (hitEffect != null)
        {
            hitEffect.transform.parent = null;
            hitEffect.Play();
            Destroy(hitEffect.gameObject, 2f); // ทำลาย Particle ทิ้งด้วยหลังจากเล่นจบ
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        if (bossAttackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(bossAttackPoint.position, attackAreaRadius);
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}  