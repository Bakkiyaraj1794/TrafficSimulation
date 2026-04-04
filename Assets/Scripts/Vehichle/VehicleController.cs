using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Vehicle Settings")]
    [SerializeField] private float motorForce = 1500f;
    [SerializeField] private float brakeForce = 3000f;
    [SerializeField] private float maxSteerAngle = 30f;
    
    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider wheelFL;
    [SerializeField] private WheelCollider wheelFR;
    [SerializeField] private WheelCollider wheelRL;
    [SerializeField] private WheelCollider wheelRR;
    
    [Header("Wheel Transforms")]
    [SerializeField] private Transform wheelFLTransform;
    [SerializeField] private Transform wheelFRTransform;
    [SerializeField] private Transform wheelRLTransform;
    [SerializeField] private Transform wheelRRTransform;
    
    [Header("Terrain Adaptation")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float terrainCheckDistance = 1.5f;
    
    private float horizontalInput;
    private float verticalInput;
    private float currentSteerAngle;
    private float currentBrakeForce;
    private bool isBraking;
    
    // Current speed (for dashboard)
    public float CurrentSpeed { get; private set; }
    public float CurrentRPM { get; private set; }

    private float manualSteeringInput = 0f;
private bool useManualSteering = false;
    
    [Header("Center of Mass")]
[SerializeField] private Transform centerOfMass;

void Start()
{
    // Lower center of mass for stability
    Rigidbody rb = GetComponent<Rigidbody>();
    if (centerOfMass != null)
    {
        rb.centerOfMass = centerOfMass.localPosition;
    }
    else
    {
        rb.centerOfMass = new Vector3(0, -0.5f, 0);
    }
}
    void Update()
    {
        GetInput();
        UpdateSpeed();
    }
    
    void FixedUpdate()
    {
        HandleMotor();
        HandleSteering();
        UpdateWheels();
        AdaptToTerrain();
    }
    
  // ADD these variables at the top with other variables


// ADD this public method
public void SetSteeringInput(float input)
{
    manualSteeringInput = input;
    useManualSteering = true;
}

// MODIFY GetInput() method to this:
void GetInput()
{
    if (useManualSteering)
    {
        // VR steering wheel input
        horizontalInput = manualSteeringInput;
        verticalInput = Input.GetAxis("Vertical"); // Still keyboard for gas
        isBraking = Input.GetKey(KeyCode.Space);
        
        // Reset flag (will be set again next frame if still in VR)
        useManualSteering = false;
    }
    else
    {
        // Normal keyboard input
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        isBraking = Input.GetKey(KeyCode.Space);
    }
}
    
    void HandleMotor()
    {
        // Apply motor force to rear wheels
        wheelRL.motorTorque = verticalInput * motorForce;
        wheelRR.motorTorque = verticalInput * motorForce;
        
        // Apply brakes
        currentBrakeForce = isBraking ? brakeForce : 0f;
        ApplyBraking();
    }
    
    void ApplyBraking()
    {
        wheelFL.brakeTorque = currentBrakeForce;
        wheelFR.brakeTorque = currentBrakeForce;
        wheelRL.brakeTorque = currentBrakeForce;
        wheelRR.brakeTorque = currentBrakeForce;
    }
    
    void HandleSteering()
    {
        currentSteerAngle = maxSteerAngle * horizontalInput;
        wheelFL.steerAngle = currentSteerAngle;
        wheelFR.steerAngle = currentSteerAngle;
    }
    
    void UpdateWheels()
    {
        UpdateSingleWheel(wheelFL, wheelFLTransform);
        UpdateSingleWheel(wheelFR, wheelFRTransform);
        UpdateSingleWheel(wheelRL, wheelRLTransform);
        UpdateSingleWheel(wheelRR, wheelRRTransform);
    }
    
  void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform)
{
    Vector3 pos;
    Quaternion rot;
    wheelCollider.GetWorldPose(out pos, out rot);
    
    wheelTransform.position = pos;
    
    // Add 90-degree rotation offset for cylinder orientation
    wheelTransform.rotation = rot * Quaternion.Euler(0, 0, 90);
}
    
    void UpdateSpeed()
    {
        // Calculate speed in km/h
        CurrentSpeed = wheelRL.radius * wheelRL.rpm * Mathf.PI * 2f * 60f / 1000f;
        CurrentSpeed = Mathf.Abs(CurrentSpeed);
        
        // Calculate RPM (simplified)
        CurrentRPM = Mathf.Abs(wheelRL.rpm) * 10f; // Simplified gear ratio
    }
    
    void AdaptToTerrain()
    {
        // Raycast to detect terrain type
        RaycastHit hit;
        if (Physics.Raycast(transform.position, -transform.up, out hit, terrainCheckDistance, groundLayer))
        {
            // Check terrain tag and adjust physics
            if (hit.collider.CompareTag("Rough"))
            {
                // Reduce motor force on rough terrain
                motorForce = 1200f;
            }
            else if (hit.collider.CompareTag("Smooth"))
            {
                // Normal motor force on smooth road
                motorForce = 1500f;
            }
        }
    }
    
    // Public method to get steering angle for dashboard
    public float GetSteeringAngle()
    {
        return currentSteerAngle;
    }

    
}