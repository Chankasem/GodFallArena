using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Settings")]
    public GameObject enemyPrefab;
    public float firstSpawnDelay = 3f;  
    public float spawnInterval = 15f;   
    public Transform[] spawnPoints;

    private float timer;
    private bool spawnedFirstEnemy = false; 

    void Start()
    {
        timer = firstSpawnDelay;
    }

    void Update()
    {
        if (DialogueManager.isTalking) return;

        if (Mathf.Approximately(Time.timeScale, 0)) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnEnemy();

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