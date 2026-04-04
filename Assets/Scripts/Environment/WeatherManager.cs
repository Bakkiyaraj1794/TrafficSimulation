using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    [Header("Weather Effects")]
    [SerializeField] private ParticleSystem rainSystem;
    [SerializeField] private Light directionalLight;
    
    [Header("Weather States")]
    [SerializeField] private bool isRaining = false;
    [SerializeField] private float rainIntensity = 1f;
    
    [Header("Fog Settings")]
    [SerializeField] private bool useFog = true;
    [SerializeField] private float clearFogDensity = 0.001f;
    [SerializeField] private float rainyFogDensity = 0.02f;
    
    [Header("Lighting")]
    [SerializeField] private float clearLightIntensity = 1f;
    [SerializeField] private float rainyLightIntensity = 0.5f;
    
    [Header("Follow Target")]
    [SerializeField] private Transform followTarget; // Player car
    [SerializeField] private Vector3 rainOffset = new Vector3(0, 20, 0);
    
    private float currentFogDensity;
    private float currentLightIntensity;
    
    void Start()
    {
        // Start with clear weather
        SetWeather(false);
    }
    
    void Update()
    {
        // Follow player with rain
        if (rainSystem != null && followTarget != null)
        {
            rainSystem.transform.position = followTarget.position + rainOffset;
        }
        
        // Toggle rain with R key (for testing)
        if (Input.GetKeyDown(KeyCode.R))
        {
            ToggleRain();
        }
        
        // Smooth transitions
        UpdateWeatherTransitions();
    }
    
    public void ToggleRain()
    {
        SetWeather(!isRaining);
    }
    
    public void SetWeather(bool raining)
    {
        isRaining = raining;
        
        Debug.Log(isRaining ? "🌧️ Rain started" : "☀️ Rain stopped");
        
        // Enable/disable rain particles
        if (rainSystem != null)
        {
            if (isRaining)
            {
                rainSystem.Play();
                var emission = rainSystem.emission;
                emission.rateOverTime = 500 * rainIntensity;
            }
            else
            {
                rainSystem.Stop();
            }
        }
    }
    
    void UpdateWeatherTransitions()
    {
        // Target values
        float targetFog = isRaining ? rainyFogDensity : clearFogDensity;
        float targetLight = isRaining ? rainyLightIntensity : clearLightIntensity;
        
        // Smooth transition
        currentFogDensity = Mathf.Lerp(currentFogDensity, targetFog, Time.deltaTime * 0.5f);
        currentLightIntensity = Mathf.Lerp(currentLightIntensity, targetLight, Time.deltaTime * 0.5f);
        
        // Apply
        if (useFog)
        {
            RenderSettings.fog = true;
            RenderSettings.fogDensity = currentFogDensity;
        }
        
        if (directionalLight != null)
        {
            directionalLight.intensity = currentLightIntensity;
        }
    }
    
    public bool IsRaining()
    {
        return isRaining;
    }
}