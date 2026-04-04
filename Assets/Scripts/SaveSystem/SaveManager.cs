using UnityEngine;

public class SaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameData gameData;
    [SerializeField] private VehicleController vehicle;
    [SerializeField] private DashboardManager dashboard;
    
    [Header("Auto-Load Settings")]
    [SerializeField] private bool loadOnStart = false;
    
    void Start()
    {
        if (loadOnStart)
        {
            LoadGame();
        }
    }
    
    void Update()
    {
        // Quick save/load with F5/F9
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SaveGame();
        }
        
        if (Input.GetKeyDown(KeyCode.F9))
        {
            LoadGame();
        }
    }
    
    public void SaveGame()
    {
        if (gameData == null || vehicle == null)
        {
            Debug.LogError("Cannot save: Missing references!");
            return;
        }
        
        // Save vehicle state
        bool wipersActive = dashboard != null ? dashboard.AreWipersActive() : false;
        gameData.SaveVehicleState(vehicle.transform, vehicle.CurrentSpeed, wipersActive);
        
        Debug.Log("✅ Game Saved! Press F9 to load.");
    }
    
    public void LoadGame()
    {
        if (gameData == null || vehicle == null)
        {
            Debug.LogError("Cannot load: Missing references!");
            return;
        }
        
        // Load vehicle state
        vehicle.transform.position = gameData.vehiclePosition;
        vehicle.transform.rotation = gameData.vehicleRotation;
        
        // Reset physics
        Rigidbody rb = vehicle.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        Debug.Log($"✅ Game Loaded from {gameData.lastSaveTime}");
    }
}