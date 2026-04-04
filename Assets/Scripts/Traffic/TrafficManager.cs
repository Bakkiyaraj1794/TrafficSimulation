using UnityEngine;
using System.Collections.Generic;

public class TrafficManager : MonoBehaviour
{
    [Header("Spawning")]
    [SerializeField] private GameObject aiVehiclePrefab;
    [SerializeField] private int numberOfVehicles = 5;
    [SerializeField] private float spawnDelay = 2f;
    
    [Header("Lanes")]
    [SerializeField] private Lane[] lanes;
    
    [Header("Pooling")]
    [SerializeField] private Transform vehicleContainer;
    
    private List<GameObject> activeVehicles = new List<GameObject>();
    private float spawnTimer = 0f;
    
    void Start()
    {
        // Find all lanes if not assigned
        if (lanes == null || lanes.Length == 0)
        {
            lanes = FindObjectsOfType<Lane>();
        }
        
        // Create container for spawned vehicles
        if (vehicleContainer == null)
        {
            vehicleContainer = new GameObject("Active Vehicles").transform;
        }
        
        // Initial spawn
        SpawnInitialVehicles();
    }
    
    void Update()
    {
        // Continuous spawning (optional)
        spawnTimer += Time.deltaTime;
        
        if (spawnTimer >= spawnDelay && activeVehicles.Count < numberOfVehicles)
        {
            SpawnVehicle();
            spawnTimer = 0f;
        }
    }
    
    void SpawnInitialVehicles()
    {
        for (int i = 0; i < numberOfVehicles; i++)
        {
            SpawnVehicle();
        }
    }
    
   void SpawnVehicle()
{
    if (lanes == null || lanes.Length == 0)
    {
        Debug.LogError("No lanes available for spawning!");
        return;
    }
    
    if (aiVehiclePrefab == null)
    {
        Debug.LogError("No AI vehicle prefab assigned!");
        return;
    }
    
    // Pick random lane
    Lane randomLane = lanes[Random.Range(0, lanes.Length)];
    
    // Get all waypoints in lane
    Waypoint[] waypoints = randomLane.GetComponentsInChildren<Waypoint>();
    
    if (waypoints == null || waypoints.Length == 0)
    {
        Debug.LogError($"Lane {randomLane.laneName} has no waypoints!");
        return;
    }
    
    // Pick RANDOM waypoint (not always first one!)
    int randomWaypointIndex = Random.Range(0, waypoints.Length);
    Waypoint spawnWaypoint = waypoints[randomWaypointIndex];
    
    // Spawn position
    Vector3 spawnPosition = spawnWaypoint.transform.position;
    
    // Add random offset to avoid exact overlap
    spawnPosition += new Vector3(
        Random.Range(-1f, 1f), 
        0, 
        Random.Range(-2f, 2f)
    );
    
    // Calculate rotation to face next waypoint
    Waypoint nextWP = spawnWaypoint.GetNextWaypoint();
    Vector3 lookDirection = nextWP != null ? 
        (nextWP.transform.position - spawnPosition).normalized : 
        spawnWaypoint.transform.forward;
    
    Quaternion spawnRotation = Quaternion.LookRotation(lookDirection);
    
    // Instantiate vehicle
    GameObject vehicle = Instantiate(aiVehiclePrefab, spawnPosition, spawnRotation, vehicleContainer);
    vehicle.name = $"AIVehicle_{activeVehicles.Count}";
    
    // Set starting waypoint
    AIVehicle aiVehicle = vehicle.GetComponent<AIVehicle>();
    if (aiVehicle != null)
    {
        aiVehicle.SetStartingWaypoint(spawnWaypoint);
    }
    
    activeVehicles.Add(vehicle);
    
    Debug.Log($"Spawned {vehicle.name} at waypoint {randomWaypointIndex} on {randomLane.laneName}");
}
    public void RemoveVehicle(GameObject vehicle)
    {
        if (activeVehicles.Contains(vehicle))
        {
            activeVehicles.Remove(vehicle);
            Destroy(vehicle);
        }
    }
    
    public int GetActiveVehicleCount()
    {
        return activeVehicles.Count;
    }
}