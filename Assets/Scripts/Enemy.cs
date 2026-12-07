using UnityEngine;

/// <summary>
/// Handles enemy health, reward, and plays a sound on death.
/// </summary>
public class Enemy : MonoBehaviour
{
    public float maxHealth = 10f;
    public float health;
    public int reward = 10;

    [Header("Sound")]
    public AudioClip deathSound;      // Sound played when the enemy dies
    public AudioSource audioSource;   // AudioSource used to play the sound

    private bool isDead = false;

    void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        if (health <= 0f)
            Die();
    }

    /// <summary>Gives money, plays death sound, and destroys the enemy.</summary>
    void Die()
    {
        if (isDead) return;
        isDead = true;

        // Play death sound if assigned
        if (deathSound != null && audioSource != null)
            audioSource.PlayOneShot(deathSound);

        if (GameManager.Instance != null)
            GameManager.Instance.AddMoney(reward);

        Destroy(gameObject);
    }
}