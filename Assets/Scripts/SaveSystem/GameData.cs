using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Save System/Game Data")]
public class GameData : ScriptableObject
{
    [Header("Vehicle Data")]
    public Vector3 vehiclePosition;
    public Quaternion vehicleRotation;
    public float vehicleSpeed;
    
    [Header("Game Settings")]
    public bool wipersEnabled;
    public float gameTime;
    
    [Header("Timestamp")]
    public string lastSaveTime;
    
    public void SaveVehicleState(Transform vehicleTransform, float speed, bool wipers)
    {
        vehiclePosition = vehicleTransform.position;
        vehicleRotation = vehicleTransform.rotation;
        vehicleSpeed = speed;
        wipersEnabled = wipers;
        gameTime = Time.time;
        lastSaveTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        
        Debug.Log($"Game Saved at {lastSaveTime}");
    }
}