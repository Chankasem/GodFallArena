using UnityEngine;
using System.Collections;

public class Boss_ThirdPhase : MonoBehaviour
{
    [Header("Boss Stats")]
    public float health = 150f;
    public float attackRange = 3.5f;
    public float timeBetweenActions = 3f;

    [Header("Obstacle Settings (C1-C3)")]
    public GameObject obstaclePrefab;
    public Transform spawnPoint;

    [Header("Melee Attack Settings (C_attack)")]
    public Transform bossAttackPoint;
    public float bossAttackRadius = 1.8f;
    public int damageAmount = 15;
    public LayerMask playerLayer;

    [Header("Visual Effects (VFX)")]
    public ParticleSystem hitEffect;
    public Color hitColor = Color.white;
    public float flashDuration = 0.1f;

    private SpriteRenderer sprite;
    private Color originalColor;
    private Animator anim;
    private Transform player;
    private bool isActing = false;
    private bool isDead = false;

    private WaitForSeconds flashWait;
    private WaitForSeconds actionWait;
    private readonly Collider2D[] hitResults = new Collider2D[1]; 

    [Header("Phase Settings")]
    public GameObject bossBarrier;

    [Header("Death Settings")]
    public float deathDelay = 2.0f;

    void Awake()
    {
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>() ?? GetComponentInChildren<SpriteRenderer>();
        if (sprite != null) originalColor = sprite.color;

        flashWait = new WaitForSeconds(flashDuration);
        actionWait = new WaitForSeconds(timeBetweenActions);
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        StartCoroutine(BossLogicLoop());
    }

    IEnumerator BossLogicLoop()
    {
        while (!isDead)
        {
            yield return actionWait;
            if (player == null || isActing) continue;

            float distance = Vector2.Distance(transform.position, player.position);

            if (distance <= attackRange)
            {
                yield return StartCoroutine(PlayBossAnimation("C_attack"));
            }
            else
            {
                int randomIndex = Random.Range(1, 4);
                yield return StartCoroutine(PlayBossAnimation("C_" + randomIndex));
            }
        }
    }

    IEnumerator PlayBossAnimation(string triggerName)
    {
        isActing = true;
        anim.SetTrigger(triggerName);
        yield return new WaitForSeconds(2.0f); 
        isActing = false;
    }

    public void CastObstacle(int type)
    {
        if (obstaclePrefab == null || player == null) return;

        switch (type)
        {
            case 1: 
                for (int i = 0; i < 2; i++)
                {
                    float side = (i == 0) ? -4f : 4f;
                    Vector3 spawnPos = new Vector3(player.position.x + side, player.position.y + 10f, 0);

                    GameObject mine = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
                    if (mine.TryGetComponent(out Obstacle obs))
                    {
                        obs.moveType = Obstacle.MoveType.Falling;
                        obs.speed = 10f;
                        obs.explosionDelay = 0.25f; 
                    }
                }
                break;

            case 2:
                   
                GameObject stalker = Instantiate(obstaclePrefab, spawnPoint.position, Quaternion.identity);
                if (stalker.TryGetComponent(out Obstacle obs2))
                {
                    obs2.moveType = Obstacle.MoveType.Homing;
                    obs2.speed = 4f; 
                    obs2.rotateSpeed = 300f;
                    obs2.lifetime = 1f; 
                }
                break;

            case 3: 
                int count = 10;
                for (int i = 0; i < count; i++)
                {
                    float angle = i * (360f / count);
                    Quaternion rot = Quaternion.Euler(0, 0, angle);
                    GameObject wave = Instantiate(obstaclePrefab, transform.position, rot);
                    if (wave.TryGetComponent(out Obstacle obs3))
                    {
                        obs3.moveType = Obstacle.MoveType.SineWave;
                        obs3.speed = 6f;
                        obs3.SetDirection(wave.transform.up);
                    }
                }
                break;
        }
    }

    public void DamagePlayer()
    {
        if (isDead) return;


        int numHits = Physics2D.OverlapCircleNonAlloc(bossAttackPoint.position, bossAttackRadius, hitResults, playerLayer);

        if (numHits > 0)
        {
            if (hitResults[0].TryGetComponent(out PlayerHealth health))
                health.TakeDamage(damageAmount);

            hitResults[0].GetComponent<PlayerController>()?.PlayHurtSound();
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        health -= amount;
        if (hitEffect != null) hitEffect.Play();
        StartCoroutine(FlashColor());
        if (health <= 0) Die();
    }

    IEnumerator FlashColor()
    {
        if (sprite != null)
        {
            sprite.color = hitColor;
            yield return flashWait;
            sprite.color = originalColor;
        }
    }

    void Die()
    {
        if (isDead) return; 
        isDead = true;

        StopAllCoroutines(); 
        anim.SetTrigger("C_death");

 
        if (bossBarrier != null) bossBarrier.SetActive(false);

        GetComponent<Collider2D>().enabled = false;

        if (TryGetComponent(out Rigidbody2D rb))
        {
            rb.velocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }


        StartCoroutine(DestroyAfterDeath());
    }

    IEnumerator DestroyAfterDeath()
    {

        yield return new WaitForSeconds(deathDelay);


        Destroy(gameObject);
    }

    void Update()
    {
        if (isDead || player == null || isActing) return;

        float dir = (player.position.x > transform.position.x) ? 1 : -1;
        Vector3 scale = transform.localScale;
        scale.x = dir * Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (bossAttackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(bossAttackPoint.position, bossAttackRadius);
        }
    }
}