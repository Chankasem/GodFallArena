using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;

    private static int currentHealth = -1;

    [Header("References")]
    public HealthDisplay healthUI;
    public GameOverManager gameOverManager;

    [Header("Invincible Settings")]
    public float invincibilityDuration = 1.5f;
    private bool isInvincible = false;

    [HideInInspector] public bool isDead = false;

    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    public int GetCurrentHealth() { return currentHealth; }

    void Awake()
    {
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
        healthUI?.RefreshHealth();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        healthUI?.RefreshHealth();

        var pc = GetComponent<PlayerController>();
        if (pc != null) pc.PlayHurtSound();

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

        currentHealth = maxHealth;

        if (gameOverManager != null)
            gameOverManager.SetupGameOver();

        anim.SetTrigger("Die");
        anim.Play("Die_Player");

        CapsuleCollider2D col = GetComponent<CapsuleCollider2D>();
        if (col != null)
        {
            col.size = new Vector2(col.size.y, 0.4f);
            col.offset = new Vector2(0, 0f);
            col.direction = CapsuleDirection2D.Horizontal;
        }


        if (TryGetComponent(out PlayerController pc))
            pc.enabled = false;


        StartCoroutine(FreezePositionAfterLanding());
    }

    IEnumerator FreezePositionAfterLanding()
    {

        yield return new WaitForSeconds(1.0f);
        rb.velocity = new Vector2(0, rb.velocity.y);
        rb.bodyType = RigidbodyType2D.Static;
    }

    IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        float timer = 0;
        while (timer < invincibilityDuration)
        {
            sprite.color = new Color(1f, 0.4f, 0.4f, 0.5f);
            yield return new WaitForSeconds(0.1f);
            sprite.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            timer += 0.2f;
        }
        sprite.color = Color.white;
        isInvincible = false;
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        healthUI?.RefreshHealth();
    }
}