using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DashboardManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private VehicleController vehicle;
    
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI rpmText;
    [SerializeField] private TextMeshProUGUI gearText;
    [SerializeField] private Transform steeringWheelImage;
    [SerializeField] private Button wiperButton;

    [Header("VR Dashboard Elements (Optional)")]
[SerializeField] private TextMeshProUGUI speedText_VR;
[SerializeField] private TextMeshProUGUI rpmText_VR;
[SerializeField] private TextMeshProUGUI gearText_VR;
[SerializeField] private Transform steeringWheelImage_VR;

    
    [Header("Settings")]
    [SerializeField] private float steeringRotationMultiplier = 3f;
    
    private bool wipersActive = false;
    
    void Start()
    {
        // Set up wiper button click
        if (wiperButton != null)
        {
            wiperButton.onClick.AddListener(ToggleWipers);
        }
    }
    
    void Update()
    {
        UpdateSpeed();
        UpdateRPM();
        UpdateSteeringWheel();
        UpdateGear();
    }
    
  void UpdateSpeed()
{
    if (vehicle != null)
    {
        float speed = vehicle.CurrentSpeed;
        string speedStr = Mathf.RoundToInt(speed) + " KM/H";
        
        // Update PC dashboard
        if (speedText != null) 
            speedText.text = speedStr;
        
        // Update VR dashboard
        if (speedText_VR != null) 
            speedText_VR.text = speedStr;
    }
}

    
  void UpdateRPM()
{
    if (vehicle != null)
    {
        float rpm = vehicle.CurrentRPM;
        string rpmStr = Mathf.RoundToInt(rpm) + " RPM";
        
        if (rpmText != null) 
            rpmText.text = rpmStr;
        
        if (rpmText_VR != null) 
            rpmText_VR.text = rpmStr;
    }
}

  void UpdateSteeringWheel()
{
    if (vehicle != null)
    {
        float steerAngle = vehicle.GetSteeringAngle();
        Quaternion rotation = Quaternion.Euler(0, 0, -steerAngle * steeringRotationMultiplier);
        
        if (steeringWheelImage != null)
            steeringWheelImage.localRotation = rotation;
        
        if (steeringWheelImage_VR != null)
            steeringWheelImage_VR.localRotation = rotation;
    }
}
    
   void UpdateGear()
{
    if (vehicle != null)
    {
        float speed = vehicle.CurrentSpeed;
        string gear = "N";
        
        if (speed < 0.5f) gear = "N";
        else if (speed < 20f) gear = "1";
        else if (speed < 40f) gear = "2";
        else if (speed < 60f) gear = "3";
        else if (speed < 80f) gear = "4";
        else gear = "5";
        
        if (gearText != null) 
            gearText.text = gear;
        
        if (gearText_VR != null) 
            gearText_VR.text = gear;
    }
}
    // Add at top with other references
[SerializeField] private WiperController wiperController;

// Update ToggleWipers():
void ToggleWipers()
{
    wipersActive = !wipersActive;
    
    // Control actual wipers
    if (wiperController != null)
    {
        wiperController.SetWipersActive(wipersActive);
    }
    
    if (wipersActive)
    {
        Debug.Log("🌂 Wipers ON");
        if (wiperButton != null)
        {
            wiperButton.GetComponentInChildren<TextMeshProUGUI>().text = "WIPERS ON";
        }
    }
    else
    {
        Debug.Log("🌂 Wipers OFF");
        if (wiperButton != null)
        {
            wiperButton.GetComponentInChildren<TextMeshProUGUI>().text = "WIPERS OFF";
        }
    }
}

// Update AreWipersActive():
public bool AreWipersActive()
{
    if (wiperController != null)
        return wiperController.AreWipersActive();
    return wipersActive;
}

    
}