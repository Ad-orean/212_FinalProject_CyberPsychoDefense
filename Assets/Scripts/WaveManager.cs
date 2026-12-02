using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public Wave[] waves;
    public Transform[] waypoints;
    public float timeBetweenWaves = 8f;
    public GameObject defaultEnemyPrefab;

    private int currentWaveIndex = 0;
    private bool running = false;

    void Start()
    {
        // Auto-start disabled so LevelManager or UI can control waves
        // StartCoroutine(RunWaves());
    }

    public void StartWave(int count = 10, float spawnInterval = 0.5f)
    {
        if (running) return;
        StartCoroutine(SpawnWave(count, spawnInterval));
    }

    public void StartNextConfiguredWave()
    {
        if (running || currentWaveIndex >= waves.Length) return;
        Wave wave = waves[currentWaveIndex];
        if (GameManager.Instance != null)
            GameManager.Instance.SetWave(currentWaveIndex + 1);
        StartCoroutine(SpawnConfiguredWave(wave));
        currentWaveIndex++;
    }

    IEnumerator SpawnWave(int count, float spawnInterval)
    {
        running = true;
        for (int i = 0; i < count; i++)
        {
            SpawnEnemy(defaultEnemyPrefab);
            yield return new WaitForSeconds(spawnInterval);
        }
        yield return new WaitUntil(() => FindObjectsOfType<Enemy>().Length == 0);
        running = false;
    }

    IEnumerator SpawnConfiguredWave(Wave wave)
    {
        running = true;
        for (int i = 0; i < wave.count; i++)
        {
            SpawnEnemy(wave.enemyPrefab != null ? wave.enemyPrefab : defaultEnemyPrefab);
            yield return new WaitForSeconds(wave.spawnDelay);
        }
        yield return new WaitUntil(() => FindObjectsOfType<Enemy>().Length == 0);
        running = false;
    }

    void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null || waypoints == null || waypoints.Length == 0) return;

        GameObject enemy = Instantiate(prefab, waypoints[0].position, Quaternion.identity);
        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
            movement.waypoints = waypoints;
    }
}
