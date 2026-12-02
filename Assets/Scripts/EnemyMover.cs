using UnityEngine;

/// <summary>
/// Simple enemy that follows the Path (Bloons-style movement).
/// Attach to your enemy prefab or it gets added automatically.
/// </summary>
public class EnemyMover : MonoBehaviour
{
    public Path path;
    public float speed = 2f;
    private float progress = 0f;
    private float pathLengthEstimate = 20f; // rough, adjust or calculate properly later

    void Update()
    {
        if (path == null || path.waypoints.Count < 2) return;

        progress += (speed * Time.deltaTime) / pathLengthEstimate;
        if (progress >= 1f)
        {
            // Reached end - lose a life
            if (GameManager.Instance != null)
                GameManager.Instance.LoseLife();
            Destroy(gameObject);
            return;
        }

        transform.position = path.GetPoint(progress);
    }
}
