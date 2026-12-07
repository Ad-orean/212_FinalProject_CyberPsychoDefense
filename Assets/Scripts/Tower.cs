using UnityEngine;

/// <summary>
/// Finds the nearest enemy and shoots projectiles. Plays a sound when firing.
/// </summary>
public class Tower : MonoBehaviour
{
    public float range = 3f;
    public float fireRate = 1f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Sound")]
    public AudioClip shootSound;      // Sound played when the tower shoots
    public AudioSource audioSource;   // AudioSource used to play the sound

    private float shotPool = 0f;

    /// <summary>Sets range and fire rate from the selected tower type.</summary>
    public void Initialize(TowerType type)
    {
        if (type == null) return;
        range = type.range;
        fireRate = type.fireRate;
    }

    void Update()
    {
        Enemy target = GetTarget();

        if (target != null)
        {
            shotPool += Time.deltaTime;

            // Fire as many shots as the fire rate allows
            while (shotPool >= (1f / fireRate))
            {
                Shoot(target);
                shotPool -= 1f / fireRate;
            }
        }
    }

    /// <summary>Returns the closest enemy within range.</summary>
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

    /// <summary>Instantiates a projectile and plays the shoot sound.</summary>
    void Shoot(Enemy target)
    {
        if (projectilePrefab == null || firePoint == null) return;

        // Play shoot sound if assigned
        if (shootSound != null && audioSource != null)
            audioSource.PlayOneShot(shootSound);

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile projectile = proj.GetComponent<Projectile>();
        if (projectile != null)
            projectile.SetTarget(target);
    }
}