using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Stores waypoints and draws the path in the editor.
/// </summary>
public class Path : MonoBehaviour
{
    public List<Transform> waypoints = new List<Transform>();

    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Count < 2) return;
        Gizmos.color = Color.cyan;
        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i + 1] != null)
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
        }
    }

    public Vector3 GetPoint(float t)
    {
        if (waypoints.Count < 2) return transform.position;
        float scaled = t * (waypoints.Count - 1);
        int index = Mathf.FloorToInt(scaled);
        float frac = scaled - index;
        index = Mathf.Clamp(index, 0, waypoints.Count - 2);
        return Vector3.Lerp(waypoints[index].position, waypoints[index + 1].position, frac);
    }
}