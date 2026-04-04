using UnityEngine;

public class WiperController : MonoBehaviour
{
    [Header("Wiper Objects")]
    [SerializeField] private Transform leftWiper;
    [SerializeField] private Transform rightWiper;
    
    [Header("Animation")]
    [SerializeField] private float wiperSpeed = 2f;
    [SerializeField] private float wiperAngle = 45f;
    
    [Header("Auto-Wiper")]
    [SerializeField] private bool autoWiperInRain = true;
    
    private bool wipersActive = false;
    private float wiperPhase = 0f;
    private WeatherManager weatherManager;
    
    void Start()
    {
        weatherManager = FindObjectOfType<WeatherManager>();
    }
    
    void Update()
    {
        // Auto-enable in rain
        if (autoWiperInRain && weatherManager != null)
        {
            if (weatherManager.IsRaining() && !wipersActive)
            {
                SetWipersActive(true);
            }
        }
        
        // Animate wipers
        if (wipersActive)
        {
            AnimateWipers();
        }
    }
    
    void AnimateWipers()
    {
        wiperPhase += Time.deltaTime * wiperSpeed;
        
        // Oscillate back and forth
        float angle = Mathf.Sin(wiperPhase) * wiperAngle;
        
        if (leftWiper != null)
        {
            leftWiper.localRotation = Quaternion.Euler(0, 0, angle);
        }
        
        if (rightWiper != null)
        {
            rightWiper.localRotation = Quaternion.Euler(0, 0, -angle);
        }
    }
    
    public void SetWipersActive(bool active)
    {
        wipersActive = active;
        
        if (!active)
        {
            // Reset to rest position
            if (leftWiper != null)
                leftWiper.localRotation = Quaternion.identity;
            if (rightWiper != null)
                rightWiper.localRotation = Quaternion.identity;
        }
    }
    
    public bool AreWipersActive()
    {
        return wipersActive;
    }
}