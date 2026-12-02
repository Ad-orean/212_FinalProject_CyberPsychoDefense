using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public Transform[] waypoints;
    public GameObject defaultEnemyPrefab;

    private bool running = false;

    public void StartWave(int count = 10, float spawnInterval = 0.5f, float enemySpeed = 2f)
    {
        if (running) return;
        StartCoroutine(SpawnWave(count, spawnInterval, enemySpeed));
    }

    IEnumerator SpawnWave(int count, float spawnInterval, float enemySpeed)
    {
        running = true;
        for (int i = 0; i < count; i++)
        {
            SpawnEnemy(defaultEnemyPrefab, enemySpeed);
            yield return new WaitForSeconds(spawnInterval);
        }
        yield return new WaitUntil(() => FindObjectsOfType<Enemy>().Length == 0);
        running = false;
    }

    void SpawnEnemy(GameObject prefab, float speed)
    {
        if (prefab == null || waypoints == null || waypoints.Length == 0) return;

        GameObject enemy = Instantiate(prefab, waypoints[0].position, Quaternion.identity);
        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.waypoints = waypoints;
            movement.speed = speed;
        }
    }
}
