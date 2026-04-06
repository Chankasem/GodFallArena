using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(Animator), typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 2.5f;
    public float runSpeed = 5.5f;
    public float crouchSpeed = 1.5f;
    public float jumpForce = 8f;

    [Header("Attack Settings")]
    public float attackRange = 1.5f;
    public LayerMask enemyLayers;
    public Transform attackPoint;
    public float attackDashForce = 1.5f; 
    private float attackCooldown = 0.5f; 
    private float nextAttackTime = 0f;

    [Header("Roll Settings")]
    public float rollForce = 7f;
    public float rollDuration = 0.5f;
    private bool isRolling = false;

    [Header("Custom Collider Settings")]
    public Vector2 rollColliderSize = new Vector2(0.53f, 0.6f);
    public Vector2 rollColliderOffset = new Vector2(0f, -0.45f);
    public Vector2 crouchColliderSize = new Vector2(0.53f, 0.8f);
    public Vector2 crouchColliderOffset = new Vector2(0f, -0.35f);

    [Header("Audio Settings")]
    public AudioClip attackSound; 
    private AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioMixerGroup sfxGroup; // เพิ่มช่องให้ลากกลุ่ม SFX มาใส่ใน Inspector

    private CapsuleCollider2D playerCollider;
    private Vector2 originalColliderSize;
    private Vector2 originalColliderOffset;
    private Animator anim;
    private Rigidbody2D rb;
    private bool isGrounded = true;
    private bool isSitting = false;
    private PauseManager pauseManager;



    // ตรวจสอบว่าอยู่ใน State โจมตีหรือไม่ (ต้องตั้ง Tag "Attack" ใน Animator ท่าตี)
    private bool IsAttacking => anim.GetCurrentAnimatorStateInfo(0).IsTag("Attack");

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        playerCollider = GetComponent<CapsuleCollider2D>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // เชื่อมต่อ Output เข้ากับ Mixer Group ที่เราลากมาใส่
        if (sfxGroup != null)
        {
            audioSource.outputAudioMixerGroup = sfxGroup;
        }


        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (playerCollider != null)
        {
            originalColliderSize = playerCollider.size;
            originalColliderOffset = playerCollider.offset;
        }
        if (attackPoint == null) attackPoint = transform;

        pauseManager = Object.FindFirstObjectByType<PauseManager>();
    }

    void Update()
    {
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Die_Player")) return;
        if (GetComponent<PlayerHealth>().isDead) return;

        // เช็คความปลอดภัย: ถ้า Dictionary ยังไม่พร้อม ให้ข้ามการทำงาน Input ไปก่อน
        if (KeyBindManager.Keys == null || KeyBindManager.Keys.Count == 0) return;

        if (!IsAttacking) anim.SetBool("isGrounded", isGrounded);
        else anim.SetBool("isGrounded", true);

        HandleMovement();
        HandleJump();
        HandleAttack();
        HandleActions();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePauseMenu(); 
        }
    }

    bool GetKeyDown(string actionName)
    {
        // ถ้า Dictionary มีข้อมูล ให้ใช้จาก Dictionary (เร็ว)
        if (KeyBindManager.Keys != null && KeyBindManager.Keys.ContainsKey(actionName))
        {
            return Input.GetKeyDown(KeyBindManager.Keys[actionName]);
        }

        // ถ้าไม่มี Dictionary (Manager ไม่รัน) ให้โหลดตรงจาก PlayerPrefs (ช้ากว่านิดหน่อยแต่ไม่ Error)
        string savedKey = PlayerPrefs.GetString(actionName, "");
        if (!string.IsNullOrEmpty(savedKey))
        {
            KeyCode kc = (KeyCode)System.Enum.Parse(typeof(KeyCode), savedKey);
            return Input.GetKeyDown(kc);
        }

        return false;
    }

    void HandleMovement()
    {
        if (isRolling) return;
        float moveX = Input.GetAxisRaw("Horizontal");

        float speedMultiplier = IsAttacking ? 0.3f : 1.0f;

        // แก้ไขบรรทัดนี้: เปลี่ยนจาก Input.GetKey(KeyCode.LeftShift) เป็น GetKey("Sprint")
        bool isRunning = GetKey("Sprint") && !isSitting && isGrounded;

        float currentSpeed = isSitting ? crouchSpeed : (isRunning ? runSpeed : walkSpeed);

        rb.velocity = new Vector2(moveX * currentSpeed * speedMultiplier, rb.velocity.y);

        // ปรับ Animation Speed: ถ้าวิ่งให้คูณ 2 (หรือตามความเหมาะสมของท่าวิ่ง)
        anim.SetFloat("Speed", IsAttacking ? 0 : Mathf.Abs(moveX) * (isRunning ? 2f : 1f));

        if (moveX != 0 && !IsAttacking)
            transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);
    }

    void HandleJump()
    {
        // ใช้ฟังก์ชัน GetKeyDown ที่สร้างไว้ด้านบน
        if (GetKeyDown("Jump") && isGrounded && !isSitting && !isRolling && !IsAttacking)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            anim.SetTrigger("Jump");
            isGrounded = false;
        }
    }


    void HandleAttack()
    {
        if (GetKeyDown("Attack") && Time.time >= nextAttackTime && !isRolling)
        {
            PerformAttack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void PerformAttack()
    {
        anim.SetTrigger("Attack");

        if (attackSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackSound);
        }

        if (isGrounded)
        {
            rb.velocity = new Vector2(transform.localScale.x * attackDashForce, rb.velocity.y);
        }

        if (isGrounded)
        {
            rb.velocity = new Vector2(transform.localScale.x * attackDashForce, rb.velocity.y);
        }
    }

// เรียกผ่าน Animation Event
    public void HitEnemy()
    {
        // ตรวจสอบศัตรูทั้งหมดในระยะโจมตี
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        
        foreach (Collider2D enemy in hitEnemies)
        {
            // 1. ตีศัตรูทั่วไป
            if (enemy.GetComponent<EnemyController>() != null)
            {
                enemy.GetComponent<EnemyController>().TakeDamage(10f);
            }

            // 2. ตีบอสหลัก (BossController)
            if (enemy.GetComponent<BossController>() != null)
            {
                enemy.GetComponent<BossController>().TakeDamage(10f);
            }

            // 3. ตีมินิบอส (Mino_Boss) <-- เพิ่มส่วนนี้เข้าไป
            if (enemy.GetComponent<Mino_Boss>() != null)
            {
                enemy.GetComponent<Mino_Boss>().TakeDamage(10f);
            }

            if (enemy.GetComponent<Boss_ThirdPhase>() != null)
            {
                enemy.GetComponent<Boss_ThirdPhase>().TakeDamage(10f);
            }
        }
    }

    void HandleActions()
    {
        if (GetKeyDown("Roll") && isGrounded && !isRolling && !IsAttacking)
            StartCoroutine(RollRoutine());

        if (GetKeyDown("Crouch") && isGrounded && !isRolling && !IsAttacking)
        {
            isSitting = !isSitting;
            anim.SetBool("isSitting", isSitting);
            UpdateColliderState();
        }
    }

    void UpdateColliderState()
    {
        if (playerCollider == null) return;
        playerCollider.size = isSitting ? crouchColliderSize : originalColliderSize;
        playerCollider.offset = isSitting ? crouchColliderOffset : originalColliderOffset;
    }

    IEnumerator RollRoutine()
    {
        isRolling = true;
        anim.SetTrigger("Roll");
        playerCollider.size = rollColliderSize;
        playerCollider.offset = rollColliderOffset;
        float rollDir = transform.localScale.x;
        float timer = 0;
        while (timer < rollDuration)
        {
            rb.velocity = new Vector2(rollDir * rollForce, rb.velocity.y);
            timer += Time.deltaTime;
            yield return null;
        }
        UpdateColliderState();
        isRolling = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint ? attackPoint.position : transform.position, attackRange);
    }
    // เพิ่มฟังก์ชันนี้ไว้ใน PlayerController.cs
    public void PlayHurtSound()
    {
        if (hurtSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }
    }

    bool GetKey(string actionName)
    {
        if (KeyBindManager.Keys != null && KeyBindManager.Keys.ContainsKey(actionName))
        {
            return Input.GetKey(KeyBindManager.Keys[actionName]);
        }

        string savedKey = PlayerPrefs.GetString(actionName, "");
        if (!string.IsNullOrEmpty(savedKey))
        {
            KeyCode kc = (KeyCode)System.Enum.Parse(typeof(KeyCode), savedKey);
            return Input.GetKey(kc);
        }
        return false;
    }

    void TogglePauseMenu()
    {
        if (pauseManager != null)
        {
            // เรียกฟังก์ชัน Pause จากสคริปต์ PauseManager ที่เราสร้างไว้
            pauseManager.Pause();
        }
        else
        {
            Debug.LogWarning("ไม่พบ PauseManager ในฉากนี้!");
        }
    }

}