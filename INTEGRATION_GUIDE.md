# 🔗 Integration Guide - LAB AR Team Collaboration

## 📋 Overview

Document này hướng dẫn cách **4 modules** (AI, AR, Vehicle, Inventory) làm việc cùng nhau để hoàn thành LAB AR project.

---

## 👥 Team Members & Responsibilities

### ⚠️ **CẬP NHẬT**: Chia task theo device availability

#### 🤖 Android Team (2 người - CÓ Android device)

| Member | Module | Main Responsibilities | Time | Why Android Needed |
|--------|--------|----------------------|------|---------------------|
| **Member 1** | **AR Module** | Plane detection, Start/End spawning, placement | 8h | AR Foundation CẦN test trên device |
| **Member 2** | **AI Module** | Object detection, camera, classification | 7h | ToyTrackingWrapper CẦN camera thật |

**Extra Tasks**:
- Build APK hàng ngày cho iOS team
- Debug AR issues trên device
- Verify tracking performance

#### 📱 iOS Team (2 người - KHÔNG build được, dùng Editor)

| Member | Module | Main Responsibilities | Time | Can Test in Editor? |
|--------|--------|----------------------|------|---------------------|
| **Member 3** | **Vehicle Module** | Car physics, controls, win/lose | 4.5h | ✅ YES - Physics works in Editor |
| **Member 4** | **Inventory Module** | UI, drag & drop, path building | 13h | ✅ YES - UI fully testable |

**Extra Tasks**:
- Test APK builds từ Android team
- Report bugs qua GitHub Issues
- Document test cases

---

### 📊 Timeline Breakdown

**TOTAL Individual Work**: ~32.5 hours  
**APK Builds**: ~1.5 hours (2 builds @ 45min each)  
**Integration & Testing**: ~6 hours  
**OVERALL TIMELINE**: ~40 hours

### ⚡ **2-DAY SPRINT** (4 người × 2 ngày × 10h = 80 hours)

**Feasibility**: ✅ **HOÀN TOÀN KHẢ THI** - Có gấp đôi thời gian cần thiết!

---

### 🔥 2-Day Sprint Schedule

#### **DAY 1** (10 hours/person = 40 total hours)

**Morning (4h): Core Development**
| Time | Android Team | iOS Team |
|------|--------------|----------|
| 8:00-9:00 | Setup AR Session, ARPlaneManager | Setup UI Panels (Top/Right/Center/Bottom) |
| 9:00-11:00 | Implement plane detection, Start/End spawning | Implement Inventory UI, drag & drop |
| 11:00-12:00 | Implement object detection with camera | Implement Car physics, Rigidbody setup |

**Lunch Break** (12:00-13:00)

**Afternoon (5h): Feature Complete**
| Time | Android Team | iOS Team |
|------|--------------|----------|
| 13:00-15:00 | ARRaycast, placement logic | Path building system, collision detection |
| 15:00-17:00 | Camera feed + ToyTrackingWrapper | Car controls (Left/Right), speed display |
| 17:00-18:00 | **Build APK v0.1** + Upload | Continue polishing UI/physics |

**End of Day 1 Sync** (18:00): 
- ✅ All modules 80% complete
- ✅ APK v0.1 ready for testing
- 🎯 iOS Team receives APK for testing tomorrow morning

---

#### **DAY 2** (10 hours/person = 40 total hours)

**Morning (4h): Testing & Bug Fixes**
| Time | Android Team | iOS Team |
|------|--------------|----------|
| 8:00-9:00 | Review GitHub Issues from yesterday | **Test APK v0.1**, report bugs |
| 9:00-11:00 | Fix AR/AI critical bugs | Fix Vehicle/Inventory bugs from testing |
| 11:00-12:00 | Test fixes on device | Prepare for integration |

**Lunch Break** (12:00-13:00)

**Afternoon (5h): Integration & Final Build**
| Time | Android Team | iOS Team |
|------|--------------|----------|
| 13:00-14:00 | Integrate all 4 modules | Help with integration testing |
| 14:00-15:00 | Test end-to-end flow on device | Document edge cases, write test plan |
| 15:00-16:00 | **Build APK v1.0 Final** | Polish UI, add win/lose animations |
| 16:00-17:00 | Final testing | Final testing |
| 17:00-18:00 | Demo preparation | Demo preparation |

**End of Day 2**: 
- ✅ Fully functional game
- ✅ All modules integrated
- ✅ APK v1.0 ready for submission

---

### 🎯 Milestones

| Milestone | Time | Who | Status |
|-----------|------|-----|--------|
| Scene setup complete | Day 1, 9:00 | All | Setup AR Session, Canvas, GameManager |
| UI fully created | Day 1, 12:00 | All | All panels, buttons, text elements |
| Core features done | Day 1, 17:00 | All | Detection, placement, physics, inventory |
| APK v0.1 built | Day 1, 18:00 | Android | First testable build |
| Bugs reported | Day 2, 9:00 | iOS | GitHub Issues with screenshots |
| Bugs fixed | Day 2, 11:00 | All | Critical bugs resolved |
| Integration complete | Day 2, 14:00 | All | All modules work together |
| APK v1.0 Final | Day 2, 16:00 | Android | Production-ready build |
| Demo ready | Day 2, 18:00 | All | Presentation materials |

---

## 🔄 Module Dependencies

```
┌─────────────┐
│  AI Module  │ Scans objects
│ (AI Lead)   │
└──────┬──────┘
       │ OnObjectDetected("cup")
       ▼
┌─────────────────┐
│ Inventory Module│ Manages objects, builds path
│   (Member C)    │
└────┬────────┬───┘
     │        │ TryPlaceObjectOnPlane()
     │        ▼
     │   ┌──────────┐
     │   │AR Module │ Detects planes, raycasts
     │   │(Member A)│
     │   └──────────┘
     │
     │ StartGame(start, end)
     ▼
┌──────────────┐
│Vehicle Module│ Drives car, detects win/lose
│  (Member B)  │
└──────────────┘
```

---

## 🔌 Integration Points

### 1. AI → Inventory (Object Detection)

**AI Lead's code**:
```csharp
// ObjectScanner.cs
void OnObjectDetected(string objectName, float confidence)
{
    if (confidence > 0.7f)
    {
        Debug.Log($"Detected: {objectName} ({confidence:P0})");
        
        // Send to Inventory
        inventoryManager.AddScannedObject(objectName);
        
        // Stop scanning temporarily
        StopScanning();
    }
}
```

**Member C receives**:
```csharp
// InventoryManager.cs
public void AddScannedObject(string objectName)
{
    // Find prefab
    GameObject prefab = GetPrefabByName(objectName);
    
    // Add to inventory
    ...
}
```

**Testing integration**:
1. AI Lead: Implement OnObjectDetected()
2. Member C: Implement AddScannedObject()
3. Test: AI calls method manually:
   ```csharp
   // In ObjectScanner Start() - temporary test
   Invoke("TestDetection", 2f);
   
   void TestDetection()
   {
       OnObjectDetected("cup", 0.95f);
   }
   ```
4. Verify: Inventory UI shows cup

---

### 2. Inventory → AR (Object Placement)

**Member C's code**:
```csharp
// InventoryManager.cs
public void OnSlotDrag(PointerEventData eventData)
{
    // Raycast to plane
    Vector3 worldPosition;
    if (arGameManager.TryPlaceObjectOnPlane(eventData.position, out worldPosition))
    {
        // Move ghost to position
        ghostObject.transform.position = worldPosition;
    }
}
```

**Member A provides**:
```csharp
// ARGameManager.cs
public bool TryPlaceObjectOnPlane(Vector2 screenPosition, out Vector3 worldPosition)
{
    worldPosition = Vector3.zero;
    
    List<ARRaycastHit> hits = new List<ARRaycastHit>();
    if (arRaycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
    {
        worldPosition = hits[0].pose.position;
        return true;
    }
    return false;
}

public Vector3 GetStartPointPosition()
{
    return startPoint != null ? startPoint.transform.position : Vector3.zero;
}

public Vector3 GetEndPointPosition()
{
    return endPoint != null ? endPoint.transform.position : Vector3.zero;
}
```

**Testing integration**:
1. Member A: Implement TryPlaceObjectOnPlane()
2. Member C: Call method on drag
3. Test in Editor:
   ```csharp
   // Test raycasting
   Vector3 pos;
   bool hit = arGameManager.TryPlaceObjectOnPlane(Input.mousePosition, out pos);
   Debug.Log($"Raycast hit: {hit}, Position: {pos}");
   ```
4. Test on device: Drag object, verify ghost follows plane

---

### 3. Inventory → Vehicle (Game Start)

**Member C's code**:
```csharp
// InventoryManager.cs
public void OnGoButtonClicked()
{
    // Get Start/End from AR Manager
    Vector3 startPos = arGameManager.GetStartPointPosition();
    Vector3 endPos = arGameManager.GetEndPointPosition();
    
    // Start car
    carController.StartGame(startPos, endPos);
}
```

**Member B provides**:
```csharp
// CarController.cs
public void StartGame(Vector3 startPos, Vector3 endPos)
{
    // Position car
    transform.position = startPos + Vector3.up * 0.5f;
    
    // Face End Point
    Vector3 direction = (endPos - startPos).normalized;
    direction.y = 0;
    transform.forward = direction;
    
    // Enable movement
    isGameStarted = true;
}
```

**Testing integration**:
1. Member B: Implement StartGame()
2. Member C: Call method on GO button
3. Test:
   ```csharp
   // Manual test
   carController.StartGame(new Vector3(0,0,0), new Vector3(5,0,5));
   ```
4. Verify: Car spawns, faces correct direction, moves forward

---

### 4. AR → Vehicle (Win Condition)

**Member A's code**:
```csharp
// End Point prefab setup:
// - Tag: "EndPoint"
// - Box Collider: Is Trigger = true
```

**Member B's code**:
```csharp
// CarController.cs
void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("EndPoint"))
    {
        OnReachedEnd();
    }
}

void OnReachedEnd()
{
    hasReachedEnd = true;
    isGameStarted = false;
    Debug.Log("You Win!");
    
    // TODO: Show win UI (Member C coordinates)
}
```

**Testing integration**:
1. Member A: Ensure End Point has Tag and Trigger collider
2. Member B: Implement OnTriggerEnter
3. Test: Manually move car to End Point in Editor
4. Verify: Console logs "You Win!"

---

## 📅 Development Timeline (1 Week)

### Day 1-2: Individual Module Setup

**Day 1 (Monday)**
- All members: Setup Unity scene, install packages
- AI Lead: Setup ToyTrackingWrapper, camera texture
- Member A: Setup AR Foundation, create Start/End prefabs
- Member B: Create car prefab, configure Rigidbody
- Member C: Create object prefabs (5 objects), inventory slot prefab

**Day 2 (Tuesday)**
- AI Lead: Implement scanning logic (TODO 1-3)
- Member A: Implement plane detection (TODO 1-2)
- Member B: Implement movement & controls (TODO 1-2)
- Member C: Implement inventory UI (TODO 1-2)

### Day 3-4: Core Features

**Day 3 (Wednesday)**
- AI Lead: Complete object detection (TODO 4-6)
- Member A: Complete Start/End spawning (TODO 3-4)
- Member B: Complete slope detection & boost (TODO 3)
- Member C: Implement drag & drop (TODO 3-4)

**Day 4 (Thursday)**
- AI Lead: Testing & integration with Inventory
- Member A: Complete raycasting for placement (TODO 5)
- Member B: Implement fall & win detection (TODO 4-5)
- Member C: Complete path detection (TODO 5-6)

### Day 5: Integration Day ⚡

**Morning (9AM - 12PM)**
- **Test Integration 1**: AI → Inventory
  - AI Lead & Member C pair together
  - Test object detection → inventory update
  - Fix any null references or missing prefabs

**Afternoon (1PM - 4PM)**
- **Test Integration 2**: Inventory → AR
  - Member C & Member A pair together
  - Test drag & drop → object placement
  - Verify raycasting works on real device

**Evening (4PM - 6PM)**
- **Test Integration 3**: Full Game Flow
  - All members test together on 1-2 devices
  - Scan → Inventory → Place → GO → Drive → Win
  - Document all bugs found

### Day 6-7: Bug Fixes & Polish

**Day 6 (Saturday)**
- Fix critical bugs from integration testing
- Optimize performance (FPS, detection speed)
- Add visual polish (animations, sounds - optional)

**Day 7 (Sunday)**
- Final testing on multiple devices
- Create build for submission
- Prepare documentation/demo video
- Submit project

---

## 🧪 Integration Testing Checklist

### Pre-Integration Tests (Individual)

**AI Module** (AI Lead)
- [ ] Camera texture shows correctly
- [ ] ToyTrackingWrapper initialized
- [ ] Detection works (manual object test)
- [ ] Console logs detected object names

**AR Module** (Member A)
- [ ] Planes detected on floor
- [ ] Start/End points spawn
- [ ] Distance 2-5m between points
- [ ] TryPlaceObjectOnPlane() returns valid positions

**Vehicle Module** (Member B)
- [ ] Car moves forward at constant speed
- [ ] Turn controls work (left/right)
- [ ] Falls on steep slopes
- [ ] Detects End Point collision
- [ ] StartGame() positions car correctly

**Inventory Module** (Member C)
- [ ] Inventory UI shows slots
- [ ] Drag creates ghost object
- [ ] Objects placed in scene
- [ ] GO button enables after 3+ objects
- [ ] OnGoButtonClicked() calls CarController

### Integration Tests (All Members)

**Test 1: AI → Inventory** (AI Lead + Member C)
- [ ] Hold object to camera
- [ ] AI detects object (check Console)
- [ ] Inventory UI updates immediately
- [ ] Count increases on re-scan
- [ ] All 5 object types work (cup, book, etc.)

**Test 2: Inventory → AR** (Member C + Member A)
- [ ] Drag object from inventory
- [ ] Ghost appears in AR view
- [ ] Ghost follows plane correctly
- [ ] Release places real object
- [ ] Object stays in position
- [ ] Multiple objects can be placed

**Test 3: Inventory → Vehicle** (Member C + Member B)
- [ ] Place 3+ objects
- [ ] GO button turns green
- [ ] Click GO
- [ ] Car spawns at Start Point
- [ ] Car faces End Point
- [ ] Controls work immediately

**Test 4: Full Game Flow** (All Members)
1. [ ] Start app → Tutorial shows
2. [ ] Point at floor → Planes detected
3. [ ] Start/End points spawn automatically
4. [ ] Click Scan button → Camera activates
5. [ ] Hold cup → Detected, added to inventory
6. [ ] Scan 2 more objects (book, bottle)
7. [ ] Drag cup → Place on AR plane
8. [ ] Drag book → Place creating path
9. [ ] Drag bottle → Place connecting to End
10. [ ] GO button enables
11. [ ] Click GO → Car spawns and moves
12. [ ] Use controls to navigate path
13. [ ] Reach End Point → Win message
14. [ ] Click Restart → Everything resets

---

## 🐛 Common Integration Issues

### Issue 1: "InventoryManager can't find ObjectScanner"

**Symptom**: NullReferenceException when AI tries to call inventory

**Cause**: References not assigned in Inspector

**Solution**:
```
1. Check InventoryManager GameObject → Inspector
2. Verify "Object Scanner" field = ObjectScanner in scene
3. Check ObjectScanner GameObject → Inspector
4. Verify "Inventory Manager" field = InventoryManager in scene
```

### Issue 2: "Drag & drop raycasting not working"

**Symptom**: Ghost object doesn't appear or doesn't follow plane

**Cause**: ARRaycastManager not assigned or no planes detected

**Solution**:
```csharp
// Debug in InventoryManager.OnSlotDrag()
Vector3 worldPosition;
bool hit = arGameManager.TryPlaceObjectOnPlane(eventData.position, out worldPosition);

Debug.Log($"Raycast hit: {hit}"); // Should be true

if (!hit)
{
    // Check AR Manager
    Debug.Log($"AR Manager null? {arGameManager == null}");
    
    // Check planes detected
    Debug.Log($"Planes detected: {ARPlaneManager planes}");
}
```

Verify:
- ARGameManager reference assigned
- Planes detected before dragging (move device first)

### Issue 3: "Car doesn't start when clicking GO"

**Symptom**: Click GO button, nothing happens

**Cause**: CarController reference missing or StartGame() not called

**Solution**:
```csharp
// Debug in InventoryManager.OnGoButtonClicked()
public void OnGoButtonClicked()
{
    Debug.Log("GO clicked!");
    
    if (carController == null)
    {
        Debug.LogError("CarController is NULL!");
        return;
    }
    
    Vector3 start = arGameManager.GetStartPointPosition();
    Vector3 end = arGameManager.GetEndPointPosition();
    
    Debug.Log($"Start: {start}, End: {end}");
    
    carController.StartGame(start, end);
}
```

Check:
- CarController reference assigned
- Start/End points have been spawned (not Vector3.zero)

### Issue 4: "Win condition not triggering"

**Symptom**: Car reaches End Point, nothing happens

**Cause**: End Point missing Tag or Trigger collider

**Solution**:
```
1. Select End Point prefab
2. Inspector → Tag → Verify "EndPoint"
3. Box Collider → Is Trigger: ✓ CHECKED
4. Verify car has Rigidbody (required for OnTriggerEnter)
```

Also check car collider:
```
Car → Box Collider → Is Trigger: ☐ UNCHECKED
(Car collider should NOT be trigger)
```

### Issue 5: "Objects placed underground"

**Symptom**: Objects disappear after placement or appear below plane

**Cause**: Raycast returns plane surface, but pivot is at center

**Solution**:
```csharp
// In InventoryManager.PlaceObjectInWorld()
void PlaceObjectInWorld(...)
{
    // Add height offset based on object size
    Bounds bounds = objectData.prefab.GetComponent<Renderer>().bounds;
    float heightOffset = bounds.extents.y; // Half of object height
    
    Vector3 adjustedPosition = position + Vector3.up * heightOffset;
    
    GameObject placedObject = Instantiate(prefab, adjustedPosition, Quaternion.identity);
}
```

---

## 💬 Communication Protocol

### Daily Standups (15 min)

**Questions each member answers:**
1. What did you complete yesterday?
2. What are you working on today?
3. Any blockers?

**Example**:
```
AI Lead: "Completed TODO 1-3 (scanning). Today working on TODO 4 (detection callback). 
          Need Member C to implement AddScannedObject() to test integration."

Member C: "Will do! I'll have AddScannedObject() ready by noon."
```

### Issue Reporting

**Template**:
```
Module: [AI/AR/Vehicle/Inventory]
Issue: [Brief description]
Steps to Reproduce:
1. ...
2. ...
Expected: ...
Actual: ...
Error Message: [Console log]
```

**Example**:
```
Module: Inventory
Issue: Ghost object not appearing on drag
Steps to Reproduce:
1. Add cup to inventory
2. Drag cup slot
Expected: Semi-transparent cup appears in AR
Actual: Nothing appears
Error Message: NullReferenceException: Object reference not set to an instance of an object
InventoryManager.OnSlotBeginDrag (Line 45)
```

### Code Review Before Integration

**Checklist**:
- [ ] Code compiles without errors
- [ ] All public methods have summary comments
- [ ] All Inspector fields assigned
- [ ] Tested individually (not just "it should work")
- [ ] Console logs for debugging removed (or use Debug.LogWarning/Error only)

---

## 📝 Handoff Checklist

### AI Lead → Member C (Day 4)

**AI Lead provides**:
- [ ] ObjectScanner.cs fully implemented
- [ ] OnObjectDetected() method ready
- [ ] Test: Manual trigger works
  ```csharp
  // Test button
  void OnTestButtonClick()
  {
      OnObjectDetected("cup", 0.95f);
  }
  ```

**Member C receives**:
- [ ] Verify InventoryManager.AddScannedObject() ready
- [ ] Test integration with manual trigger
- [ ] Confirm all 5 object names match ("cup", "book", "bottle", "phone", "keyboard")

### Member A → Member C (Day 4)

**Member A provides**:
- [ ] ARGameManager.cs fully implemented
- [ ] TryPlaceObjectOnPlane() method ready
- [ ] GetStartPointPosition() / GetEndPointPosition() methods ready
- [ ] Test: Log positions in Console

**Member C receives**:
- [ ] Verify raycasting works on drag
- [ ] Test Start/End position retrieval
- [ ] Confirm coordinates make sense (not zero, correct distance)

### Member B ← Member C (Day 5)

**Member B provides**:
- [ ] CarController.cs fully implemented
- [ ] StartGame(Vector3, Vector3) method ready
- [ ] OnReachedEnd() triggers on collision
- [ ] Test: Manual StartGame() call works

**Member C receives**:
- [ ] Call StartGame() on GO button click
- [ ] Verify car spawns and moves correctly
- [ ] Test win condition after reaching End

---

## 🎯 Definition of Done (Project Complete)

### Must-Have Features ✅
- [ ] AR plane detection works
- [ ] Start/End points spawn automatically (2-5m apart)
- [ ] Scan button activates object detection
- [ ] 5 objects can be scanned (cup, book, bottle, phone, keyboard)
- [ ] Objects added to inventory with count
- [ ] Drag & drop places objects on AR plane
- [ ] Path completion detected (3+ objects)
- [ ] GO button enables when path ready
- [ ] Car spawns at Start Point facing End
- [ ] Car moves forward automatically
- [ ] Turn controls work (left/right buttons)
- [ ] Downhill boost works
- [ ] Car falls on steep slopes → Lose
- [ ] Car reaches End Point → Win
- [ ] Restart button reloads game

### Nice-to-Have (If time permits)
- [ ] Sound effects (scan beep, car engine, win sound)
- [ ] Particle effects (scan glow, win celebration)
- [ ] Advanced path validation (check connectivity)
- [ ] Leaderboard (fastest time)
- [ ] Multiple car models to choose from

---

## 📚 Resources

### Git Workflow (If using version control)
```bash
# Each member works on own branch
git checkout -b feature/ai-module
git checkout -b feature/ar-module
git checkout -b feature/vehicle-module
git checkout -b feature/inventory-module

# Daily push
git add .
git commit -m "AI Module: Implemented TODO 1-3"
git push origin feature/ai-module

# Integration day: Merge to main
git checkout main
git merge feature/ai-module
git merge feature/ar-module
...
```

### Debugging Tools
- Unity Console (filter by Error/Warning)
- Scene View gizmos (use Debug.DrawRay)
- Unity Profiler (performance issues)
- ADB Logcat (Android device logs)

---

## 🏁 Success Criteria

Project is **COMPLETE** when:
1. ✅ All 4 modules implemented individually
2. ✅ All integration points tested
3. ✅ Full game flow works start-to-finish
4. ✅ No critical bugs
5. ✅ Tested on real Android device
6. ✅ Build APK successfully created
7. ✅ Code is documented and clean

**Good luck team! 🚀**
