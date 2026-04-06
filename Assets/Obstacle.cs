using UnityEngine;
using System.Collections;

public class Obstacle : MonoBehaviour
{
    public enum MoveType { Stationary, Homing, SineWave, Falling, Shrapnel }
    public MoveType moveType = MoveType.Stationary;

    [Header("Settings")]
    public float speed = 5f;
    public float lifetime = 5f;
    public float explosionDelay = 1.5f;// เวลา "ห่าง" ก่อนระเบิด
    public float rotateSpeed = 250f;

    [Header("VFX")]
    public GameObject explosionEffectPrefab; // ลาก Prefab เอฟเฟคระเบิดมาใส่ที่นี่

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Transform player;
    private Vector2 moveDir;
    private bool isReady = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        Invoke(nameof(Activate), 0.2f);
        Destroy(gameObject, lifetime + 2f);
    }

    void Activate() => isReady = true;

    void FixedUpdate()
    {
        if (!isReady || player == null) return;

        switch (moveType)
        {
            case MoveType.Falling:
                rb.velocity = Vector2.down * speed;
                break;

            case MoveType.Homing: // ท่า C2: เลี้ยวตามผู้เล่น
                Vector2 direction = (Vector2)player.position - rb.position;
                direction.Normalize();
                float rotateAmount = Vector3.Cross(direction, transform.up).z;
                rb.angularVelocity = -rotateAmount * rotateSpeed;
                rb.velocity = transform.up * speed;
                break;

            case MoveType.SineWave: // ท่า C3: พุ่งเป็นคลื่น
                // ใช้ค่าที่สุ่มมาตอนเริ่ม (spawnTime) เพื่อให้คลื่นแต่ละลูกไม่ซ้อนกัน
                float wave = Mathf.Sin((Time.time - 0) * 10f) * 2.5f;
                rb.velocity = (moveDir * speed) + (Vector2)(transform.right * wave);
                break;

            case MoveType.Shrapnel: // เศษระเบิดจาก C1
                rb.velocity = moveDir * speed;
                break;

            case MoveType.Stationary: // หยุดนิ่งรอระเบิด
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0;
                break;
        }
    }

    public void SetDirection(Vector2 dir) => moveDir = dir.normalized;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground") && moveType == MoveType.Falling)
        {
            StartCoroutine(ExplosionSequence());
        }
    }

    IEnumerator ExplosionSequence()
    {
        moveType = MoveType.Stationary;

        // 1. จังหวะรอระเบิด (เตือนผู้เล่น)
        float timer = 0;
        while (timer < explosionDelay)
        {
            if (sr != null) // กะพริบเร็วขึ้นเรื่อยๆ ตามเวลาที่เหลือ
                sr.color = (Mathf.Round(Time.time * 10f) % 2 == 0) ? Color.red : Color.white;

            timer += Time.deltaTime;
            yield return null;
        }

        // 2. ปล่อยเอฟเฟคระเบิด (VFX)
        if (explosionEffectPrefab != null)
        {
            GameObject fx = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 1f); // ทำลายเอฟเฟคทิ้งหลัง 1 วิ
        }

        // 3. กระจายกระสุนลูกหลง (Shrapnel)
        for (int i = 0; i < 8; i++)
        {
            float angle = i * 45f;
            Quaternion rot = Quaternion.Euler(0, 0, angle);
            GameObject s = Instantiate(gameObject, transform.position, rot);
            if (s.TryGetComponent(out Obstacle so))
            {
                so.moveType = MoveType.Shrapnel;
                so.speed = 7f;
                so.lifetime = 1f;
                so.transform.localScale = transform.localScale * 0.4f;
                so.SetDirection(s.transform.up);
            }
        }

        Destroy(gameObject);
    }
}