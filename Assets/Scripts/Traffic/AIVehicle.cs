using UnityEngine;

public class AIVehicle : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Waypoint currentWaypoint;
    [SerializeField] private float waypointReachedDistance = 3f;
    
    [Header("Movement")]
    [SerializeField] private float maxSpeed = 60f; // km/h
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float brakeForce = 10f;
    [SerializeField] private float steeringSensitivity = 2f;
    
    [Header("Detection")]
    [SerializeField] private float detectionDistance = 20f;
    [SerializeField] private float minFollowDistance = 10f;
    [SerializeField] private LayerMask detectionMask;
    
    private Rigidbody rb;
    private float currentSpeed = 0f;
    private bool isBraking = false;
    
   void Start()
{
    rb = GetComponent<Rigidbody>();
    
    // Better physics settings for AI
    if (rb != null)
    {
        rb.mass = 1000;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 2f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }
    
    if (currentWaypoint == null)
    {
        Debug.LogError($"{name}: No starting waypoint assigned!");
    }
}
    
    void FixedUpdate()
    {
        if (currentWaypoint == null) return;
        
        DetectObstacles();
        Navigate();
        Move();
    }
    
  void Navigate()
{
    if (currentWaypoint == null) return;
    
    // Get direction to waypoint
    Vector3 targetPosition = currentWaypoint.transform.position;
    Vector3 directionToTarget = (targetPosition - transform.position).normalized;
    
    // Only steer in horizontal plane (ignore Y)
    directionToTarget.y = 0;
    
    // Calculate angle to target
    float angleToTarget = Vector3.SignedAngle(transform.forward, directionToTarget, Vector3.up);
    
    // Smooth steering
    float steerInput = Mathf.Clamp(angleToTarget / 45f, -1f, 1f);
    
    // Apply rotation (smoother turning)
    float turnAmount = steerInput * steeringSensitivity * Time.fixedDeltaTime;
    transform.Rotate(0, turnAmount * 30f, 0); // Reduced from currentSpeed multiplier
    
    // Check if reached waypoint
    float distance = Vector3.Distance(
        new Vector3(transform.position.x, 0, transform.position.z),
        new Vector3(targetPosition.x, 0, targetPosition.z)
    );
    
    if (distance < waypointReachedDistance)
    {
        Waypoint nextWP = currentWaypoint.GetNextWaypoint();
        
        if (nextWP != null)
        {
            currentWaypoint = nextWP;
        }
        else
        {
            Debug.LogWarning($"{name}: Reached end of path, no next waypoint!");
        }
    }
}
    
    void DetectObstacles()
    {
        RaycastHit hit;
        Vector3 rayStart = transform.position + Vector3.up * 0.5f;
        
        if (Physics.Raycast(rayStart, transform.forward, out hit, detectionDistance, detectionMask))
        {
            float distanceToObstacle = hit.distance;
            
            if (distanceToObstacle < minFollowDistance)
            {
                // Brake hard
                isBraking = true;
            }
            else if (distanceToObstacle < detectionDistance * 0.5f)
            {
                // Slow down
                maxSpeed = Mathf.Lerp(maxSpeed, 30f, Time.fixedDeltaTime);
            }
            
            Debug.DrawRay(rayStart, transform.forward * hit.distance, Color.red);
        }
        else
        {
            isBraking = false;
            // Reset to lane speed limit
            if (currentWaypoint != null)
                maxSpeed = currentWaypoint.speedLimit;
            
            Debug.DrawRay(rayStart, transform.forward * detectionDistance, Color.green);
        }
    }
    
void Move()
{
    if (isBraking)
    {
        currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, brakeForce * Time.fixedDeltaTime);
    }
    else
    {
        // Accelerate to max speed
        float targetSpeed = maxSpeed / 3.6f; // Convert km/h to m/s
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);
    }
    
    // Apply movement using Rigidbody
    Vector3 newVelocity = transform.forward * currentSpeed;
    newVelocity.y = rb.linearVelocity.y; // Preserve gravity
    rb.linearVelocity = newVelocity;
    
    // Keep upright (prevent flipping)
    Quaternion targetRotation = Quaternion.Euler(0, transform.eulerAngles.y, 0);
    rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * 5f);
}
    
    public void SetStartingWaypoint(Waypoint waypoint)
    {
        currentWaypoint = waypoint;
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position + Vector3.up * 0.5f, transform.forward * detectionDistance);
        
        // Draw current target
        if (currentWaypoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, currentWaypoint.transform.position);
        }
    }
}