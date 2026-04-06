using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Settings")]
    public GameObject enemyPrefab;
    public float firstSpawnDelay = 3f;  // เวลาที่จะให้ตัวแรกเกิด (วินาที)
    public float spawnInterval = 15f;   // เวลาสำหรับตัวต่อๆ ไป
    public Transform[] spawnPoints;

    private float timer;
    private bool spawnedFirstEnemy = false; // เช็คว่าตัวแรกเกิดไปหรือยัง

    void Start()
    {
        // เริ่มต้น timer ด้วยเวลาของตัวแรก
        timer = firstSpawnDelay;
    }

    void Update()
    {
        // 1. ถ้า DialogueManager บอกว่ากำลังคุยอยู่ ให้หยุดทำงานทันที
        if (DialogueManager.isTalking) return;

        // 2. ถ้า Time.timeScale เป็น 0 ให้หยุดนับเวลา
        if (Mathf.Approximately(Time.timeScale, 0)) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnEnemy();

            // 3. หลังจากตัวแรกเกิดแล้ว ให้เปลี่ยนไปใช้เวลา spawnInterval ปกติ
            if (!spawnedFirstEnemy)
            {
                spawnedFirstEnemy = true;
            }

            timer = spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoints.Length == 0) return;

        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];

        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }
}