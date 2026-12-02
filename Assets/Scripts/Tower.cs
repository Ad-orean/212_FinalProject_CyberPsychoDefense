using UnityEngine;

public class Tower : MonoBehaviour
{
    public float range = 3f;
    public float fireRate = 1f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    private float shotPool = 0f;

    public void Initialize(TowerType type)
    {
        if (type == null) return;
        range = type.range;
        fireRate = type.fireRate;
        // damage is handled by the Projectile prefab
    }

    void Update()
    {
        Enemy target = GetTarget();

        if (target != null)
        {
            shotPool += Time.deltaTime;

            while (shotPool >= (1f / fireRate))
            {
                Shoot(target);
                shotPool -= 1f / fireRate;
            }
        }
    }

    Enemy GetTarget()
    {
        Enemy closest = null;
        float closestDist = Mathf.Infinity;

        Enemy[] enemies = FindObjectsOfType<Enemy>();
        foreach (Enemy enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist <= range && dist < closestDist)
            {
                closest = enemy;
                closestDist = dist;
            }
        }
        return closest;
    }

    void Shoot(Enemy target)
    {
        if (projectilePrefab == null || firePoint == null) return;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile projectile = proj.GetComponent<Projectile>();
        if (projectile != null)
            projectile.SetTarget(target);
    }
}
