using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class VRSteeringController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private VehicleController vehicle;
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    
    [Header("Steering Settings")]
    [SerializeField] private float steeringSensitivity = 1.5f;
    [SerializeField] private float maxRotation = 450f; // Total rotation degrees
    [SerializeField] private float returnSpeed = 2f; // Auto-return to center
    
    private bool isGrabbed = false;
    private Vector3 grabStartPosition;
    private float currentRotation = 0f;
    private Transform grabbingHand;
    
    void Start()
    {
        if (grabInteractable == null)
            grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        
        // Subscribe to grab events
        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);
    }
    
    void OnGrabbed(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        grabbingHand = args.interactorObject.transform;
        grabStartPosition = grabbingHand.position;
        
        Debug.Log("🎮 Steering wheel grabbed!");
    }
    
    void OnReleased(SelectExitEventArgs args)
    {
        isGrabbed = false;
        grabbingHand = null;
        
        Debug.Log("🎮 Steering wheel released!");
    }
    
    void Update()
    {
        if (isGrabbed && grabbingHand != null)
        {
            HandleVRSteering();
        }
        else
        {
            // Auto-return to center when not grabbed
            ReturnToCenter();
        }
        
        // Apply rotation to visual
        transform.localRotation = Quaternion.Euler(0, 0, currentRotation);
        
        // Send steering input to vehicle
        if (vehicle != null)
        {
            float normalizedInput = Mathf.Clamp(currentRotation / maxRotation, -1f, 1f);
            vehicle.SetSteeringInput(normalizedInput);
            
        }
    }
    
    void HandleVRSteering()
    {
        // Calculate hand movement delta
        Vector3 currentHandPos = grabbingHand.position;
        Vector3 delta = currentHandPos - grabStartPosition;
        
        // Convert to local space relative to steering wheel
        Vector3 localDelta = transform.InverseTransformDirection(delta);
        
        // Use horizontal movement to rotate wheel
        float rotationDelta = localDelta.x * steeringSensitivity * 100f;
        currentRotation += rotationDelta * Time.deltaTime * 60f;
        
        // Clamp rotation
        currentRotation = Mathf.Clamp(currentRotation, -maxRotation, maxRotation);
        
        // Update grab start position for next frame
        grabStartPosition = currentHandPos;
    }
    
    void ReturnToCenter()
    {
        // Smoothly return to neutral position
        if (Mathf.Abs(currentRotation) > 0.1f)
        {
            currentRotation = Mathf.Lerp(currentRotation, 0f, returnSpeed * Time.deltaTime);
        }
        else
        {
            currentRotation = 0f;
        }
    }
    
    void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnReleased);
        }
    }
}