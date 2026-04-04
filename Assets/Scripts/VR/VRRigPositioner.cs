using UnityEngine;

public class VRRigPositioner : MonoBehaviour
{
    [SerializeField] private Transform vehicleTransform;
    [SerializeField] private Vector3 seatOffset = new Vector3(0, 0.5f, 0.3f);
    [SerializeField] private bool followVehicle = true;
    
    void LateUpdate()
    {
        if (followVehicle && vehicleTransform != null)
        {
            // Position VR rig at driver seat
            transform.position = vehicleTransform.position + 
                                 vehicleTransform.TransformDirection(seatOffset);
            transform.rotation = vehicleTransform.rotation;
        }
    }
}