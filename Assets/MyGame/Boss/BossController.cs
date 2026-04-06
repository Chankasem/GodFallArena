using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("Visual Effects")]
    public ParticleSystem hitEffect;     
    public Color hitColor = Color.red;    
    public float flashDuration = 0.1f;    
    private SpriteRenderer sprite;
    private Color originalColor;

    [Header("Attack Settings (Gizmos)")]
    public Transform bossAttackPoint;     
    public float attackAreaRadius = 1.0f; 
    public float attackRange = 2.5f;      
    public LayerMask playerLayer;         
    public int attackDamage = 1;

    [Header("Stats & Status")]
    public float health = 100f;
    public float moveSpeed = 2f;
    public float detectionRange = 15f;
    public float knockbackForce = 3f;

    [SerializeField] private GameObject barrier;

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

    [Header("Contact Damage")]
    public float contactDamage = 1f;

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

        Physics2D.IgnoreLayerCollision(7, 6, true);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (isDead || player == null || isAttacking || isKnockback) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            StartCoroutine(PerformAttack());
        }
        else if (distance <= detectionRange)
        {
            MoveTowardsPlayer();
        }
        else
        {
            Idle();
        }
    }

    public void PlayBossAttackSwing()
    {
        if (attackSwingSound != null && audioSource != null)
            audioSource.PlayOneShot(attackSwingSound);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || isInvincible) return;

        health -= amount;

        if (hitEffect != null)
        {
            hitEffect.Play();
        }

        StopCoroutine("FlashColorRoutine");
        StartCoroutine(FlashColorRoutine());

        ApplyKnockback();

        if (health <= 0)
        {
            Die();
        }
        else
        {
            if (!isAttacking) anim.SetTrigger("TakeHit");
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
        Vector2 punchDir = (transform.position - player.position).normalized;
        rb.velocity = Vector2.zero;
        rb.AddForce(new Vector2(punchDir.x * knockbackForce, 0.7f), ForceMode2D.Impulse);
        Invoke("StopKnockback", 0.2f);
    }

    void StopKnockback() => isKnockback = false;

    IEnumerator PerformAttack()
    {
        isAttacking = true;
        anim.SetBool("isAttacking", true);

        
        rb.velocity = Vector2.zero;
        anim.SetTrigger("Attack");

        yield return new WaitForSeconds(1.5f);  

        isAttacking = false;
        anim.SetBool("isAttacking", false);

    }

    public void BossHitPlayer() 
    {
        if (isDead || bossAttackPoint == null) return;

        Collider2D hitPlayer = Physics2D.OverlapCircle(bossAttackPoint.position, attackAreaRadius, playerLayer);

        if (hitPlayer != null)
        {
            hitPlayer.GetComponent<PlayerHealth>()?.TakeDamage(attackDamage);
        }
    }


    void MoveTowardsPlayer()
    {
        anim.SetBool("isWalking", true);
        float dir = Mathf.Sign(player.position.x - transform.position.x);
        rb.velocity = new Vector2(dir * moveSpeed, rb.velocity.y);
        transform.localScale = new Vector3(dir * Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
    }

    void Idle()
    {
        anim.SetBool("isWalking", false);
        rb.velocity = new Vector2(0, rb.velocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>()?.TakeDamage((int)contactDamage);
        }
    }
    void Die()
    {

        if (barrier != null)
        {
            barrier.SetActive(false); 
        }
        isDead = true;
        anim.SetTrigger("Die");
        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 2.5f);
        this.enabled = false;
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