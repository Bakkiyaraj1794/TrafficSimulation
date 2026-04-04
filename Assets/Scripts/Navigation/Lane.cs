using UnityEngine;

public class Lane : MonoBehaviour
{
    [Header("Lane Info")]
    public string laneName = "Lane 1";
    public int laneNumber = 1;
    public float laneWidth = 3.5f;
    
    [Header("Speed Settings")]
    public float defaultSpeedLimit = 60f; // km/h
    
    private Waypoint[] waypoints;
    
    void Awake()
    {
        // Get all waypoints in this lane
        waypoints = GetComponentsInChildren<Waypoint>();
    }
    [Header("Path Behavior")]
public bool loopPath = true;

void Start()
{
    if (loopPath)
    {
        AutoConnectLoop();
    }
}

void AutoConnectLoop()
{
    Waypoint[] waypoints = GetComponentsInChildren<Waypoint>();
    
    if (waypoints != null && waypoints.Length > 1)
    {
        // Find last waypoint (one with no next)
        foreach (var wp in waypoints)
        {
            if (wp.nextWaypoint == null)
            {
                // Connect to first waypoint
                wp.nextWaypoint = waypoints[0];
                Debug.Log($"{laneName}: Auto-looped path");
                break;
            }
        }
    }
}
    public Waypoint GetFirstWaypoint()
    {
        if (waypoints != null && waypoints.Length > 0)
            return waypoints[0];
        return null;
    }
    
    public int GetWaypointCount()
    {
        return waypoints != null ? waypoints.Length : 0;
    }
    
    void OnDrawGizmos()
    {
        // Draw lane name
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position, laneName);
        #endif
    }
}
