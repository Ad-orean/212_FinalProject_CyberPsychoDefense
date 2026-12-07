using System.Collections;
using UnityEngine;

/// <summary>
/// Spawns enemies for the current wave and reports when the wave is cleared.
/// </summary>
public class WaveManager : MonoBehaviour
{
    public Transform[] waypoints;
    public GameObject defaultEnemyPrefab;

    [Header("Enemy Prefabs Per Level")]
    public GameObject enemyLevel1;
    public GameObject enemyLevel2;
    public GameObject enemyLevel3;

    private bool running = false;
    private LevelManager levelManager;

    public void StartWave(int count, float spawnInterval, float enemySpeed, LevelManager lm)
    {
        if (running) return;
        levelManager = lm;
        StartCoroutine(SpawnWave(count, spawnInterval, enemySpeed));
    }

    IEnumerator SpawnWave(int count, float spawnInterval, float enemySpeed)
    {
        running = true;
        for (int i = 0; i < count; i++)
        {
            SpawnEnemy(enemySpeed);
            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitUntil(() => FindObjectsOfType<Enemy>().Length == 0);
        running = false;
        levelManager?.OnWaveFinished();
    }

    void SpawnEnemy(float speed)
    {
        if (waypoints == null || waypoints.Length == 0) return;

        GameObject prefabToUse = defaultEnemyPrefab;

        // Pick level-specific enemy if assigned
        if (GameManager.Instance != null)
        {
            int level = GameManager.Instance.currentLevel;
            if (level == 1 && enemyLevel1 != null) prefabToUse = enemyLevel1;
            else if (level == 2 && enemyLevel2 != null) prefabToUse = enemyLevel2;
            else if (level == 3 && enemyLevel3 != null) prefabToUse = enemyLevel3;
        }

        if (prefabToUse == null) return;

        GameObject enemy = Instantiate(prefabToUse, waypoints[0].position, Quaternion.identity);
        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.waypoints = waypoints;
            movement.speed = speed;
        }
    }
}