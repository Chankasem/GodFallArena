using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("Visual Effects")]
    public Material whiteMaterial;
    private Material originalMaterial;
    private SpriteRenderer sprite;
    public ParticleSystem hitEffect;

    [Header("Stats & Knockback")]
    public float health = 50f;
    public float moveSpeed = 1.5f;
    public float attackRange = 1.2f;
    public float attackCooldown = 2f;
    public float knockbackForce = 4f;

    private Transform player;
    private Animator anim;
    private Rigidbody2D rb;
    private Vector3 initialScale;
    private float lastAttackTime;
    private bool isDead = false;
    private bool isKnockback = false;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        originalMaterial = sprite.material;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        initialScale = transform.localScale;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {

        if (DialogueManager.isTalking)
        {
            if (GetComponent<Rigidbody2D>() != null)
                GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            return;
        }

        if (Time.timeScale == 0) return;
        if (isDead || player == null || isKnockback) return;

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= attackRange)
        {
            // หยุดเดินเมื่อถึงระยะตบ
            rb.velocity = new Vector2(0, rb.velocity.y);
            anim.SetFloat("Speed", 0);

            // เช็ค Cooldown: เวลาปัจจุบัน - เวลาที่ตีล่าสุด ต้องมากกว่า Cooldown ที่ตั้งไว้
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                AttackPlayer();
            }
        }
        else
        {
            Move();
        }
    }

    void Move()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        rb.velocity = new Vector2(dir.x * moveSpeed, rb.velocity.y);
        transform.localScale = new Vector3(Mathf.Sign(dir.x) * initialScale.x, initialScale.y, initialScale.z);
        anim.SetFloat("Speed", 1);
    }

    void AttackPlayer()
    {
        lastAttackTime = Time.time; // อัปเดตเวลาที่ตีล่าสุดทันที!
        anim.SetTrigger("Attack");
    }

    public void DealDamageToPlayer() // เรียกจาก Animation Event ของ Demon
    {
        if (Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            player.GetComponent<PlayerHealth>()?.TakeDamage(1);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        health -= amount;
        if (hitEffect != null) hitEffect.Play();
        StopCoroutine("FlashRoutine");
        StartCoroutine(FlashRoutine());
        ApplyKnockback();
        if (health <= 0) Die();
    }

    IEnumerator FlashRoutine()
    {
        sprite.material = whiteMaterial;
        yield return new WaitForSeconds(0.1f);
        sprite.material = originalMaterial;
    }

    void ApplyKnockback()
    {
        isKnockback = true;
        Vector2 punchDir = (transform.position - player.position).normalized;
        rb.velocity = Vector2.zero;
        rb.AddForce(new Vector2(punchDir.x * knockbackForce, 2f), ForceMode2D.Impulse);
        Invoke("StopKnockback", 0.2f);
    }

    void StopKnockback() => isKnockback = false;

    void Die()
    {
        if (isDead) return;
        isDead = true;
        anim.SetTrigger("Die");
        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
    }

    public void DestroyObject()
    {
        Destroy(gameObject);
    }
}