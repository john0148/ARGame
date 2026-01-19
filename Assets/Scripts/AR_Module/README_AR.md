# 🌍 AR Module - AR Environment Manager Documentation

## 👤 Assigned to: MEMBER A

## 📋 Nhiệm vụ tổng quan

Phát triển AR environment: **Plane detection, Spawn Start/End points, Object placement system**

## 🎯 Mục tiêu

- ✅ Spawn Start Point và End Point tự động
- ✅ Hỗ trợ object placement cho Member C
- ✅ Tutorial system cho first-time users
- ✅ Restart game functionality

---

## 📂 Files cần làm việc

### Scripts
- `Scripts/AR_Module/ARGameManager.cs` (Main script - đã tạo)

### UI Components (Xem UI_SETUP_GUIDE.md)
- TopPanel/RestartButton
- TutorialPanel

---

## 🔧 Setup trong Unity

### 1. Tạo AR Foundation Scene

#### XR Origin
```
Hierarchy → Right-click → XR → XR Origin (Mobile AR)

This creates:
XR Origin
├── Camera Offset
│   └── Main Camera (tagged as MainCamera)
└── (AR Session Origin)
```

#### AR Session
```
Hierarchy → Right-click → XR → AR Session

This enables AR capabilities
```

#### AR Plane Manager
```
XR Origin GameObject
→ Add Component → AR Plane Manager

Inspector:
- Detection Mode: Horizontal (CHỈ detect sàn)
- Plane Prefab: (Leave empty or create custom plane visual)
```

#### AR Raycast Manager
```
XR Origin GameObject
→ Add Component → AR Raycast Manager

(No configuration needed)
```

### 2. Setup ARGameManager GameObject

```
Hierarchy:
=== MANAGERS ===
└── ARGameManager (Empty GameObject)
    → Add Component: ARGameManager.cs
```

### 3. Assign References trong Inspector

#### UI References - MEMBER A
```
Tutorial Panel: Canvas/TutorialPanel
Got It Button: TutorialPanel/GotItButton
Restart Button: TopPanel/RestartButton
Tutorial Text: TutorialPanel/TutorialText
```

#### AR Components - MEMBER A
```
AR Plane Manager: XR Origin (ARPlaneManager component)
AR Raycast Manager: XR Origin (ARRaycastManager component)
AR Camera: XR Origin/Camera Offset/Main Camera
```

#### Start/End Points - MEMBER A
```
Start Point Prefab: (Create - see below)
End Point Prefab: (Create - see below)
Min Distance Between Points: 2.0
Max Distance Between Points: 5.0
```

---

## 🎨 Creating Start/End Point Prefabs

### Start Point Prefab

```
1. Create Empty GameObject "StartPoint"

2. Add visual indicator:
   StartPoint → Create 3D Object → Cylinder
   - Scale: (0.3, 0.01, 0.3) // Flat circle
   - Material: Green color
   
3. Add label:
   StartPoint → UI → World Space Canvas
   └── Text - TextMeshPro "START"
   - Position above cylinder
   - Font Size: 0.5
   - Color: White

4. Save as Prefab:
   Drag StartPoint → Assets/_Game/AR/LAB_AR/Prefabs/StartPoint.prefab
   
5. Delete from Hierarchy
```

### End Point Prefab

```
Similar to Start Point but:
- Material: Red color
- Text: "FINISH"
- Save as: EndPoint.prefab
```

**NOTE**: Prefabs này chỉ là visual markers, không cần Colliders vì chỉ để hiển thị position

---

## 💻 Code Implementation Guide

### TODO List (Theo thứ tự ưu tiên)

#### ✅ TODO 1: Setup AR Plane Detection

```csharp
void OnPlanesChanged(ARPlanesChangedEventArgs args)
{
    // Handle new planes
    if (args.added.Count > 0 && !isPlaneDetected)
    {
        Debug.Log($"{args.added.Count} plane(s) detected");
        
        // Find largest plane
        ARPlane largestPlane = args.added[0];
        foreach (var plane in args.added)
        {
            float currentSize = plane.size.x * plane.size.y;
            float largestSize = largestPlane.size.x * largestPlane.size.y;
            
            if (currentSize > largestSize)
            {
                largestPlane = plane;
            }
        }
        
        OnPlaneDetected(largestPlane);
    }
}
```

**Test**: 
- Build APK
- Point camera at floor
- Move device slowly
- Console should log "X plane(s) detected"

#### ✅ TODO 2: Calculate Start/End Positions

```csharp
Vector3 CalculateStartPosition(Vector3 center, Vector2 size)
{
    // Goal: Spawn ở 1 góc của plane, không quá gần edge
    
    // Random offset trong 30% kích thước plane
    float offsetX = Random.Range(-size.x * 0.3f, size.x * 0.3f);
    float offsetZ = -size.y * 0.3f; // Phía dưới plane
    
    Vector3 startPos = center + new Vector3(offsetX, 0, offsetZ);
    return startPos;
}

Vector3 CalculateEndPosition(Vector3 center, Vector2 size, Vector3 startPos)
{
    // Goal: Spawn đối diện Start, distance 2-5m
    
    float offsetX = Random.Range(-size.x * 0.3f, size.x * 0.3f);
    float offsetZ = size.y * 0.3f; // Phía trên plane
    
    Vector3 endPos = center + new Vector3(offsetX, 0, offsetZ);
    
    // Verify distance
    float distance = Vector3.Distance(startPos, endPos);
    
    if (distance < minDistanceBetweenPoints)
    {
        // Too close, adjust endPos further away
        Vector3 direction = (endPos - startPos).normalized;
        endPos = startPos + direction * minDistanceBetweenPoints;
    }
    else if (distance > maxDistanceBetweenPoints)
    {
        // Too far, bring closer
        Vector3 direction = (endPos - startPos).normalized;
        endPos = startPos + direction * maxDistanceBetweenPoints;
    }
    
    return endPos;
}
```

**Test**:
- Spawn Start/End points
- Measure distance in Scene view
- Should be 2-5m apart

#### ✅ TODO 3: Spawn Prefabs

```csharp
void SpawnStartPoint(Vector3 position, Quaternion rotation)
{
    if (startPointPrefab == null)
    {
        Debug.LogError("Start point prefab not assigned!");
        return;
    }
    
    // Instantiate
    startPoint = Instantiate(startPointPrefab, position, rotation);
    startPoint.name = "StartPoint";
    
    // Optional: Add glow effect
    // StartGlowAnimation(startPoint);
    
    Debug.Log($"Start point spawned at {position}");
}
```

#### ✅ TODO 4: Raycast for Object Placement

```csharp
public bool TryPlaceObjectOnPlane(Vector2 screenPosition, out Vector3 worldPosition)
{
    worldPosition = Vector3.zero;
    
    if (arRaycastManager == null)
        return false;
    
    List<ARRaycastHit> hits = new List<ARRaycastHit>();
    
    // Raycast to plane
    if (arRaycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
    {
        if (hits.Count > 0)
        {
            // Get first hit
            ARRaycastHit hit = hits[0];
            worldPosition = hit.pose.position;
            return true;
        }
    }
    
    return false;
}
```

**This method sẽ được gọi bởi Member C khi drag object**

#### ✅ TODO 5: Tutorial System

```csharp
void ShowTutorialIfFirstTime()
{
    const string TUTORIAL_KEY = "LAB_AR_Tutorial_Shown";
    
    bool hasShownTutorial = PlayerPrefs.GetInt(TUTORIAL_KEY, 0) == 1;
    
    if (!hasShownTutorial)
    {
        // First time
        ShowTutorial();
        PlayerPrefs.SetInt(TUTORIAL_KEY, 1);
        PlayerPrefs.Save();
    }
    else
    {
        HideTutorial();
    }
}

void ShowTutorial()
{
    if (tutorialPanel != null)
    {
        tutorialPanel.SetActive(true);
        
        if (tutorialText != null)
        {
            tutorialText.text = 
                "Welcome to LAB AR!\n\n" +
                "1. Point camera at floor\n" +
                "2. Move slowly to detect surface\n" +
                "3. Wait for Start and End points\n" +
                "4. Scan objects to build path\n" +
                "5. Press GO to race!";
        }
    }
}
```

#### ✅ TODO 6: Restart Game

```csharp
public void RestartGame()
{
    Debug.Log("Restarting game...");
    
    // Destroy Start/End points
    if (startPoint != null)
        Destroy(startPoint);
    if (endPoint != null)
        Destroy(endPoint);
    
    // Reset state
    isPlaneDetected = false;
    isGameStarted = false;
    detectedPlane = null;
    
    // Reload scene
    UnityEngine.SceneManagement.SceneManager.LoadScene(
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
    );
}
```

**Connect to UI**: RestartButton → OnClick() → ARGameManager.RestartGame()

---

## 📊 Testing Checklist

### Basic AR Tests
- [ ] Build APK successfully
- [ ] AR Camera shows real-world view
- [ ] Point at floor → Planes detected (check Console)
- [ ] Start/End points spawn automatically
- [ ] Distance between points is 2-5m

### Plane Detection Tests
- [ ] Works on different surfaces (floor, table, carpet)
- [ ] Selects largest plane if multiple detected
- [ ] Doesn't spawn on walls (Horizontal detection only)

### Tutorial Tests
- [ ] First launch → Tutorial shows
- [ ] Click "Got It" → Tutorial hides
- [ ] Second launch → Tutorial doesn't show
- [ ] Delete PlayerPrefs → Tutorial shows again

### Restart Tests
- [ ] Click Restart → Scene reloads
- [ ] Start/End points destroyed
- [ ] Can detect planes again

### Integration Tests
- [ ] Member C can call TryPlaceObjectOnPlane()
- [ ] Returns correct world position
- [ ] Works with touch input

---

## 🐛 Common Issues & Solutions

### Issue 1: "AR not working on device"
**Solution**:
```
1. Check Build Settings:
   - Platform: Android
   - Minimum API Level: 24 (Android 7.0)
   - Target API Level: Auto (highest)
   
2. Check Project Settings:
   - XR Plug-in Management → ARCore enabled
   
3. Check AndroidManifest.xml:
   - CAMERA permission added
   - ar.REQUIRED feature added
```

### Issue 2: "No planes detected"
**Solution**:
```
- Move device SLOWLY
- Ensure good lighting
- Point at textured surface (not plain white)
- Check ARPlaneManager Detection Mode = Horizontal
```

### Issue 3: "Start/End too close or too far"
**Solution**:
```csharp
// Adjust in Inspector
Min Distance Between Points: 2.0
Max Distance Between Points: 5.0

// Or adjust calculation logic
Vector3 CalculateEndPosition(...)
{
    // Clamp distance
    float distance = Vector3.Distance(startPos, endPos);
    distance = Mathf.Clamp(distance, minDistance, maxDistance);
    ...
}
```

### Issue 4: "Prefabs not spawning"
**Solution**:
```
1. Verify prefabs assigned in Inspector
2. Check prefabs are in Prefabs folder
3. Check Console for errors
4. Verify plane is detected (isPlaneDetected = true)
```

---

## 📚 Reference Code Examples

### Example từ Workspace

#### ARSceneManager.cs (Reference only - complex)
```
Location: Assets/_Game/AR/_Common/Scripts/Managers/ARSceneManager.cs

Note: Very complex (3757 lines), chỉ tham khảo patterns:
- Plane detection → Line 150-300
- Object placement → Search for "ARRaycastManager"
```

**Recommendation**: Đừng copy code từ ARSceneManager.cs vì quá phức tạp. Script template đã đơn giản hóa rồi.

---

## ⏱️ Timeline ước tính

| Task | Time | Status |
|------|------|--------|
| Setup AR Foundation scene | 1h | ⬜ |
| Create Start/End prefabs | 30min | ⬜ |
| TODO 1: Plane detection | 1h | ⬜ |
| TODO 2-3: Spawn points | 1.5h | ⬜ |
| TODO 4: Raycast placement | 1h | ⬜ |
| TODO 5: Tutorial | 1h | ⬜ |
| TODO 6: Restart | 30min | ⬜ |
| Testing & Debug | 1.5h | ⬜ |
| **TOTAL** | **8h** | ⬜ |

---

## 🎓 Learning Resources

### AR Foundation Basics
- Unity Manual: https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@5.0/manual/index.html
- Plane Detection: Search "ARPlaneManager"
- Raycasting: Search "ARRaycastManager"

### Coordinate Systems
```
Unity AR:
- Y-up (vertical)
- 1 unit = 1 meter in real world
- Origin (0,0,0) is camera start position
```

---

## ✅ Definition of Done

Module hoàn thành khi:
- [ ] AR scene setup correctly
- [ ] Plane detection works
- [ ] Start/End points spawn automatically
- [ ] Distance 2-5m between points
- [ ] Prefabs have clear visual indicators
- [ ] TryPlaceObjectOnPlane() works for Member C
- [ ] Tutorial shows on first launch only
- [ ] Restart button works
- [ ] No errors in Console
- [ ] Tested on real Android device
- [ ] Code có comments đầy đủ

---

## 🆘 Need Help?

Nếu gặp vấn đề:
1. Check AR Foundation setup guide
2. Verify all references assigned
3. Test on REAL device (not Editor)
4. Check Console logs
5. Ask team members
6. Check [SETUP_GUIDE.md](../../Documentation/SETUP_GUIDE.md)
