using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [Header("Waypoint Settings")]
    public Waypoint nextWaypoint;
    public float speedLimit = 50f; // km/h
    
    [Header("Branching (Optional)")]
    public Waypoint[] branches; // For intersections
    
    [Header("Waypoint Type")]
    public bool isIntersection = false;
    public bool isStopPoint = false;
    
    [Header("Gizmo Settings")]
    public Color gizmoColor = Color.green;
    public float gizmoSize = 0.5f;
    
    void OnDrawGizmos()
    {
        // Draw waypoint sphere
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, gizmoSize);
        
        // Draw line to next waypoint
        if (nextWaypoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, nextWaypoint.transform.position);
        }
        
        // Draw lines to branches
        if (branches != null && branches.Length > 0)
        {
            Gizmos.color = Color.cyan;
            foreach (var branch in branches)
            {
                if (branch != null)
                    Gizmos.DrawLine(transform.position, branch.transform.position);
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw larger sphere when selected
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, gizmoSize * 1.5f);
    }
    
    public Waypoint GetNextWaypoint()
    {
        // Random branch selection if multiple paths
        if (branches != null && branches.Length > 0)
        {
            int randomIndex = Random.Range(0, branches.Length + 1);
            if (randomIndex < branches.Length)
                return branches[randomIndex];
        }
        
        return nextWaypoint;
    }
}