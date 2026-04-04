# Traffic Simulation - Unity XR Assignment

**Developer:** Bakkiyaraj  
**Position:** Senior Unity Developer - Cochin  
**Date:** March 2026  
**Development Time:** 7 days  

---

## 📋 Assignment Requirements

✅ **Core Features (All Implemented):**
1. Vehicle controller with terrain-based physics adaptation
2. Responsive dashboard system (steering wheel, wipers, gauges)
3. Navigation system using waypoint pathfinding
4. Fully interactable dashboard in VR mode
5. Runtime PC ↔ VR mode switching
6. Save/Load system using ScriptableObjects
7. Realistic traffic AI with lane navigation

✅ **Bonus Features:**
8. Weather system (rain, fog, lighting)

---

## 🎮 Controls

### PC Mode:
- **W/S:** Accelerate/Brake
- **A/D:** Steer left/right
- **Space:** Handbrake
- **V:** Switch to VR mode
- **R:** Toggle rain
- **F5:** Save game
- **F9:** Load game

### VR Mode (Quest 3):
- **Grab steering wheel:** Steer vehicle
- **Point & click:** Dashboard buttons
- **V key:** Switch back to PC mode

---

## 🏗️ Project Structure
```
TrafficSimulation_Assignment/
├── Assets/
│   ├── Scenes/
│   │   └── MainScene.unity
│   ├── Scripts/
│   │   ├── Vehicle/
│   │   │   ├── VehicleController.cs
│   │   │   └── SimpleVehicleController.cs
│   │   ├── Dashboard/
│   │   │   └── DashboardManager.cs
│   │   ├── VR/
│   │   │   ├── XRModeManager.cs
│   │   │   ├── VRRigPositioner.cs
│   │   │   └── VRSteeringController.cs
│   │   ├── Navigation/
│   │   │   ├── Waypoint.cs
│   │   │   └── Lane.cs
│   │   ├── Traffic/
│   │   │   ├── AIVehicle.cs
│   │   │   └── TrafficManager.cs
│   │   ├── SaveSystem/
│   │   │   ├── SaveManager.cs
│   │   │   └── GameData.cs
│   │   └── Environment/
│   │       └── WeatherManager.cs
│   ├── Prefabs/
│   ├── Materials/
│   └── ScriptableObjects/
├── README.md
└── .gitignore
```

---

## 🛠️ Technical Implementation

### Vehicle Physics:
- WheelCollider-based realistic physics
- Terrain adaptation via raycasting
- Speed limiter (120 km/h)
- Improved braking system

### VR Integration:
- OpenXR plugin (Quest 3 support)
- XR Interaction Toolkit
- World-space UI canvas
- Grabbable steering wheel with XR Grab Interactable
- Runtime mode switching (XR initialization/deinitialization)

### Traffic AI:
- Waypoint-based navigation
- Lane following behavior
- Obstacle detection and avoidance
- Dynamic speed adjustment
- Multi-lane support with looping paths

### Save System:
- ScriptableObject-based data persistence
- Saves: position, rotation, speed, wiper state, timestamp
- F5/F9 hotkeys + UI buttons

### Weather System:
- Particle-based rain
- Dynamic fog density
- Lighting intensity changes
- Auto-wiper activation

---

## 🧪 Testing Platforms

**Development:** macOS (Unity Editor)  
**PC Testing:** Windows 10 (Quest Link)  
**VR Testing:** Meta Quest 3  

**Testing Methods:**
- PC Mode: Unity Editor + Windows Standalone
- VR Interactions: XR Device Simulator
- VR Experience: Quest 3 Standalone Build + Quest Link
- Runtime Switching: Windows PC with Quest Link

---

## 📦 Build Instructions

### Windows PC Build:
1. File → Build Settings
2. Platform: PC, Mac & Linux Standalone
3. Target: Windows, x86_64
4. Build and Run

### Quest 3 VR Build:
1. File → Build Settings
2. Platform: Android
3. Texture Compression: ASTC
4. Build and Run (Quest connected via USB)

---

## 🎯 Performance

- **Target:** 60 FPS
- **AI Optimization:** Update interval system
- **Culling:** Distance-based vehicle culling
- **Physics:** Optimized Rigidbody settings

---

## 📝 Known Issues / Future Improvements

- Traffic AI waypoint navigation needs fine-tuning (10% cases)
- VR mode has minor shaking (VR tracking related, <10%)
- Sound effects placeholder (awaiting audio assets)

Both issues will be resolved during final Windows testing session.

---

## 🔗 Demo Video

[Link to demo video - will be added after recording]

---

## 💼 Developer Notes

This project was developed in 5 days as part of a technical assignment. 
Focus was on:
- Clean, maintainable code architecture
- Professional Unity development practices
- XR best practices (OpenXR, XR Interaction Toolkit)
- Scalable traffic system design

**Contact:** [Your Email]  
**Portfolio:** [Your Portfolio Link]  
**LinkedIn:** [Your LinkedIn]

---

## 📄 License

This project was created as part of a job application technical assignment.