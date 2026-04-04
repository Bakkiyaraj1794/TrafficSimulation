using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;

public class XRModeManager : MonoBehaviour
{
    [Header("Camera References")]
    [SerializeField] private GameObject pcCamera;
    [SerializeField] private GameObject vrRig;
    
    [Header("Dashboard References")]
    [SerializeField] private GameObject pcDashboard;
    [SerializeField] private GameObject vrDashboard;
    
    [Header("VR-Only Objects")]
    [SerializeField] private GameObject vrSteeringWheel;
    
    [Header("Settings")]
    [SerializeField] private KeyCode toggleKey = KeyCode.V;
    [SerializeField] private bool startInPCMode = true;
    
    private bool isVRMode = false;
    private bool isTransitioning = false;
    
    void Start()
    {
        // Platform-specific startup
        #if UNITY_ANDROID && !UNITY_EDITOR
        // Quest standalone - start in VR mode
        StartCoroutine(EnableVROnStart());
        #else
        // Desktop - start in PC mode
        if (startInPCMode)
        {
            SetPCMode();
        }
        else
        {
            StartCoroutine(EnableVROnStart());
        }
        #endif
    }
    
    void Update()
    {
        // Toggle with V key (only on desktop)
        #if !UNITY_ANDROID || UNITY_EDITOR
        if (Input.GetKeyDown(toggleKey) && !isTransitioning)
        {
            ToggleVRMode();
        }
        #endif
    }
    
    public void ToggleVRMode()
    {
        if (isTransitioning) return;
        
        if (isVRMode)
        {
            StartCoroutine(SwitchToPCMode());
        }
        else
        {
            StartCoroutine(SwitchToVRMode());
        }
    }
    
    IEnumerator EnableVROnStart()
    {
        yield return InitializeXR();
        SetVRMode();
    }
    
    IEnumerator SwitchToVRMode()
    {
        isTransitioning = true;
        Debug.Log("🥽 Switching to VR mode...");
        
        yield return InitializeXR();
        
        if (XRGeneralSettings.Instance.Manager.activeLoader != null)
        {
            SetVRMode();
            Debug.Log("✅ VR Mode Active - Put on headset!");
        }
        else
        {
            Debug.LogError("❌ Failed to initialize VR!");
        }
        
        isTransitioning = false;
    }
    
    IEnumerator SwitchToPCMode()
    {
        isTransitioning = true;
        Debug.Log("🖥️ Switching to PC mode...");
        
        yield return DeinitializeXR();
        
        SetPCMode();
        Debug.Log("✅ PC Mode Active");
        
        isTransitioning = false;
    }
    
    IEnumerator InitializeXR()
    {
        if (XRGeneralSettings.Instance == null || 
            XRGeneralSettings.Instance.Manager == null)
        {
            Debug.LogError("XR Manager not found!");
            yield break;
        }
        
        // Initialize XR if not already
        if (XRGeneralSettings.Instance.Manager.activeLoader == null)
        {
            yield return XRGeneralSettings.Instance.Manager.InitializeLoader();
        }
        
        // Start subsystems
        if (XRGeneralSettings.Instance.Manager.activeLoader != null)
        {
            XRGeneralSettings.Instance.Manager.StartSubsystems();
        }
        
        yield return new WaitForSeconds(0.5f); // Give XR time to initialize
    }
    
    IEnumerator DeinitializeXR()
    {
        if (XRGeneralSettings.Instance != null && 
            XRGeneralSettings.Instance.Manager != null)
        {
            XRGeneralSettings.Instance.Manager.StopSubsystems();
            XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        }
        
        yield return new WaitForSeconds(0.5f);
    }
    
    void SetPCMode()
    {
        isVRMode = false;
        
        // Cameras
        if (pcCamera != null) pcCamera.SetActive(true);
        if (vrRig != null) vrRig.SetActive(false);
        
        // Dashboards
        if (pcDashboard != null) pcDashboard.SetActive(true);
        if (vrDashboard != null) vrDashboard.SetActive(false);
        
        // VR objects
        if (vrSteeringWheel != null) vrSteeringWheel.SetActive(false);
    }
    
    void SetVRMode()
    {
        isVRMode = true;
        
        // Cameras
        if (pcCamera != null) pcCamera.SetActive(false);
        if (vrRig != null) vrRig.SetActive(true);
        
        // Dashboards
        if (pcDashboard != null) pcDashboard.SetActive(false);
        if (vrDashboard != null) 
        {
            vrDashboard.SetActive(true);
            // Assign VR camera to canvas
            Canvas canvas = vrDashboard.GetComponent<Canvas>();
            if (canvas != null && vrRig != null)
            {
                Camera vrCam = vrRig.GetComponentInChildren<Camera>();
                if (vrCam != null) canvas.worldCamera = vrCam;
            }
        }
        
        // VR objects
        if (vrSteeringWheel != null) vrSteeringWheel.SetActive(true);
    }
    
    public bool IsVRMode()
    {
        return isVRMode;
    }
}