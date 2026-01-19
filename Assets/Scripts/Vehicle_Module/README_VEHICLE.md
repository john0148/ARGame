# 🚗 Vehicle Module - Car Physics Controller Documentation

## 👤 Assigned to: MEMBER B

## 📋 Nhiệm vụ tổng quan

Phát triển xe điều khiển physics-based: **Move forward tự động, Turn left/right controls, Downhill boost, Lose condition**

## 🎯 Mục tiêu

- ✅ Constant speed: 3-5 m/s (không cần tăng tốc manual)
- ✅ Downhill boost: +2-3 m/s khi đi xuống dốc
- ✅ Turn controls: Left/Right buttons
- ✅ Slope detection: Max 45° angle
- ✅ Fall detection → Lose game
- ✅ Reach End Point → Win game

---

## 📂 Files cần làm việc

### Scripts
- `Scripts/Vehicle_Module/CarController.cs` (Main script - đã tạo)

### UI Components (Xem UI_SETUP_GUIDE.md)
- BottomPanel/LeftButton
- BottomPanel/RightButton

### Models
- Car prefab (Create or use simple 3D model)

---

## 🔧 Setup trong Unity

### 1. Create Car Prefab

#### Basic Car GameObject
```
Hierarchy → Create Empty → "Car"

Car
├── Body (3D Model - Cube hoặc import model)
├── Wheels (4 Cylinders or Spheres)
└── Camera Follow Point (Empty GameObject)
```

#### Add Rigidbody Component
```
Car GameObject
→ Add Component → Rigidbody

Inspector Settings:
Mass: 10 (realistic car weight)
Drag: 0.5 (air resistance)
Angular Drag: 0.5
Use Gravity: ✓ (CHECKED - important for slopes)
Is Kinematic: ☐ (unchecked)
Interpolate: Interpolate (smooth movement)
Collision Detection: Continuous
Constraints: 
  - Freeze Position: None
  - Freeze Rotation: X, Z (Lock để xe không lật ngang)
```

#### Add Collider
```
Car/Body GameObject
→ Add Component → Box Collider

Size: Match your car model size
Is Trigger: ☐ (unchecked - need collision)
Material: (Leave None for now)
```

#### Add CarController Script
```
Car GameObject
→ Add Component → CarController.cs
```

### 2. Create Car Visual

#### Option 1: Simple Cube Car (Quick)
```
Car/Body → 3D Object → Cube
Scale: (1, 0.5, 2) // Wide, short, long
Material: Any color

Car/Wheels → Create 4 Spheres
- FrontLeft: Position (-0.4, -0.3, 0.6)
- FrontRight: Position (0.4, -0.3, 0.6)
- BackLeft: Position (-0.4, -0.3, -0.6)
- BackRight: Position (0.4, -0.3, -0.6)
- Scale all: (0.3, 0.3, 0.3)
```

#### Option 2: Import Model (Better visual)
```
Drag your .fbx car model into Car/Body
Adjust position so car sits on wheels
```

### 3. Setup References trong Inspector

#### Required References - MEMBER B
```
Car Rigidbody: Car (Rigidbody component)
Left Button: Canvas/BottomPanel/LeftButton
Right Button: Canvas/BottomPanel/RightButton
AR Game Manager: ARGameManager (in scene)
```

#### Physics Settings - MEMBER B
```
Base Speed: 3.5 (m/s - constant speed)
Downhill Boost Speed: 2.5 (extra speed on slopes)
Turn Speed: 80 (degrees per second)
Max Slope Angle: 45 (steeper = fall)
Fall Distance Threshold: 3 (meters below Start Point)
```

#### Visual References (Optional)
```
Car Body Transform: Car/Body (for visual rotation)
```

---

## 💻 Code Implementation Guide

### TODO List (Theo thứ tự ưu tiên)

#### ✅ TODO 1: Setup Movement Physics

```csharp
void FixedUpdate()
{
    if (!isGameStarted || hasReachedEnd || hasFallen)
        return;
    
    // Always move forward
    Vector3 forwardMovement = transform.forward * currentSpeed * Time.fixedDeltaTime;
    carRigidbody.MovePosition(carRigidbody.position + forwardMovement);
    
    // Or use velocity (alternative):
    // carRigidbody.velocity = transform.forward * currentSpeed;
}
```

**Why FixedUpdate?**
- FixedUpdate runs at fixed timesteps (0.02s) → consistent physics
- Update runs every frame → variable timesteps → jittery movement

**Test**:
- Press Play
- Car should move forward smoothly
- Speed should be constant ~3.5 m/s

#### ✅ TODO 2: Implement Turn Controls

```csharp
public void OnLeftButtonPressed()
{
    isTurningLeft = true;
}

public void OnLeftButtonReleased()
{
    isTurningLeft = false;
}

public void OnRightButtonPressed()
{
    isTurningRight = true;
}

public void OnRightButtonReleased()
{
    isTurningRight = false;
}

void FixedUpdate()
{
    // ... forward movement code ...
    
    // Handle turning
    float turnAmount = 0f;
    
    if (isTurningLeft)
        turnAmount = -turnSpeed * Time.fixedDeltaTime;
    
    if (isTurningRight)
        turnAmount = turnSpeed * Time.fixedDeltaTime;
    
    if (turnAmount != 0f)
    {
        Quaternion turnRotation = Quaternion.Euler(0, turnAmount, 0);
        carRigidbody.MoveRotation(carRigidbody.rotation * turnRotation);
    }
}
```

**Connect to UI**:
```
Left Button → Event Trigger:
  - Pointer Down → CarController.OnLeftButtonPressed()
  - Pointer Up → CarController.OnLeftButtonReleased()

Right Button → Event Trigger:
  - Pointer Down → CarController.OnRightButtonPressed()
  - Pointer Up → CarController.OnRightButtonReleased()
```

See [UI_SETUP_GUIDE.md](../../Documentation/UI_SETUP_GUIDE.md) Section 4.4

**Test**:
- Press Left button → Car turns left
- Release → Car stops turning
- Same for Right button
- Turn speed should be ~80 degrees/sec

#### ✅ TODO 3: Slope Detection & Downhill Boost

```csharp
void CheckSlope()
{
    // Raycast downward to detect slope
    RaycastHit hit;
    Vector3 rayOrigin = transform.position;
    
    if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 2f))
    {
        // Calculate slope angle
        Vector3 groundNormal = hit.normal;
        float slopeAngle = Vector3.Angle(groundNormal, Vector3.up);
        
        // Check if too steep
        if (slopeAngle > maxSlopeAngle)
        {
            OnCarFell();
            return;
        }
        
        // Check if going downhill
        Vector3 forward = transform.forward;
        Vector3 slopeDirection = Vector3.ProjectOnPlane(forward, groundNormal).normalized;
        
        // If slope direction.y < 0, going downhill
        bool isDownhill = slopeDirection.y < -0.1f;
        
        if (isDownhill)
        {
            // Apply boost
            currentSpeed = baseSpeed + downhillBoostSpeed;
        }
        else
        {
            // Normal speed
            currentSpeed = baseSpeed;
        }
    }
}

void FixedUpdate()
{
    // ... movement & turning code ...
    
    CheckSlope();
}
```

**Test**:
- Place car on flat surface → Speed = 3.5 m/s
- Place on downhill ramp → Speed = 6.0 m/s (3.5 + 2.5)
- Place on 50° slope → Car falls (triggers OnCarFell)

#### ✅ TODO 4: Fall Detection

```csharp
void CheckFallDistance()
{
    if (startPosition == Vector3.zero)
        return; // Not initialized yet
    
    float currentHeight = transform.position.y;
    float startHeight = startPosition.y;
    
    float fallDistance = startHeight - currentHeight;
    
    if (fallDistance > fallDistanceThreshold)
    {
        OnCarFell();
    }
}

void OnCarFell()
{
    if (hasFallen)
        return; // Already fell
    
    hasFallen = true;
    isGameStarted = false;
    
    Debug.Log("Car fell! Game Over.");
    
    // Stop movement
    carRigidbody.velocity = Vector3.zero;
    carRigidbody.isKinematic = true;
    
    // TODO: Show lose UI (coordinate with Member C)
    // Example: GameOverPanel.SetActive(true);
}

void FixedUpdate()
{
    // ... other code ...
    
    CheckFallDistance();
}
```

**Test**:
- Move car 3m below start point → OnCarFell() triggers
- Check Console: "Car fell! Game Over."
- Car should stop moving

#### ✅ TODO 5: Win Condition - Reach End Point

```csharp
void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("EndPoint"))
    {
        OnReachedEnd();
    }
}

void OnReachedEnd()
{
    if (hasReachedEnd)
        return;
    
    hasReachedEnd = true;
    isGameStarted = false;
    
    Debug.Log("Reached End Point! You Win!");
    
    // Stop movement
    carRigidbody.velocity = Vector3.zero;
    
    // TODO: Show win UI (coordinate with Member C)
    // Example: WinPanel.SetActive(true);
}
```

**Setup End Point for collision**:
```
End Point prefab → Add Component → Box Collider
- Is Trigger: ✓ (CHECKED)
- Size: (1, 1, 1)

End Point GameObject → Tag: "EndPoint"
  (Create tag if doesn't exist: Tags & Layers → Add Tag)
```

**Test**:
- Drive car to End Point
- Collision detected → "Reached End Point!" in Console
- Car stops

#### ✅ TODO 6: Start Game Method

```csharp
public void StartGame(Vector3 startPos, Vector3 endPos)
{
    // Position car at Start Point
    transform.position = startPos + Vector3.up * 0.5f; // Slightly above ground
    transform.rotation = Quaternion.identity;
    
    // Face towards End Point
    Vector3 direction = (endPos - startPos).normalized;
    direction.y = 0; // Keep horizontal
    transform.forward = direction;
    
    // Store start position for fall detection
    startPosition = startPos;
    
    // Initialize physics
    carRigidbody.velocity = Vector3.zero;
    carRigidbody.angularVelocity = Vector3.zero;
    carRigidbody.isKinematic = false;
    
    // Reset state
    currentSpeed = baseSpeed;
    isGameStarted = true;
    hasFallen = false;
    hasReachedEnd = false;
    
    Debug.Log("Game started! Drive to End Point.");
}
```

**Called by Member C** khi player click GO button

#### ✅ TODO 7: Camera Follow (BONUS - Optional)

```csharp
// Separate script: CameraFollow.cs

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Car
    public Vector3 offset = new Vector3(0, 5, -10); // Above and behind
    public float smoothSpeed = 0.125f;
    
    void LateUpdate()
    {
        if (target == null)
            return;
        
        Vector3 desiredPosition = target.position + target.rotation * offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
        
        // Look at car
        transform.LookAt(target);
    }
}
```

**Setup**:
```
Main Camera → Add Component → CameraFollow.cs
Target: Car GameObject
Offset: (0, 5, -10)
```

---

## 📊 Testing Checklist

### Basic Movement Tests
- [ ] Car moves forward automatically
- [ ] Speed is constant ~3.5 m/s
- [ ] No jittering or stuttering
- [ ] Physics feels smooth

### Control Tests
- [ ] Press Left → Car turns left smoothly
- [ ] Release Left → Car stops turning
- [ ] Press Right → Car turns right smoothly
- [ ] Hold both → Car doesn't turn (or prioritize one)

### Slope Tests
- [ ] Flat surface → Speed = 3.5 m/s
- [ ] Downhill ramp → Speed = 6.0 m/s (boost)
- [ ] Uphill ramp → Speed = 3.5 m/s (no boost)
- [ ] 50° slope → Car falls (OnCarFell)

### Fall Tests
- [ ] Car 3m below start → OnCarFell() triggered
- [ ] Console logs "Car fell!"
- [ ] Car stops moving
- [ ] Lose UI shows (if implemented)

### Win Tests
- [ ] Drive to End Point → OnReachedEnd()
- [ ] Console logs "Reached End Point!"
- [ ] Car stops
- [ ] Win UI shows (if implemented)

### Integration Tests
- [ ] Member C can call StartGame()
- [ ] Car spawns at Start Point
- [ ] Car faces End Point direction
- [ ] Controls work immediately after start

---

## 🐛 Common Issues & Solutions

### Issue 1: "Car sliding/drifting too much"
**Solution**:
```csharp
// Add Physics Material
Create → Physics Material → "CarPhysicsMaterial"

Settings:
Dynamic Friction: 1.0 (high friction)
Static Friction: 1.0
Bounciness: 0 (no bounce)
Friction Combine: Maximum
Bounce Combine: Minimum

// Apply to car collider
Car/Body → Box Collider → Material: CarPhysicsMaterial
```

### Issue 2: "Car flips over or rotates weirdly"
**Solution**:
```
Check Rigidbody constraints:
Freeze Rotation X: ✓ CHECKED
Freeze Rotation Z: ✓ CHECKED

Also increase mass:
Mass: 10 → 20 (heavier = more stable)
```

### Issue 3: "Downhill boost not working"
**Solution**:
```csharp
// Debug slope detection
void CheckSlope()
{
    if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 2f))
    {
        Vector3 slopeDirection = ...;
        
        // ADD DEBUG:
        Debug.Log($"Slope Y: {slopeDirection.y}"); // Should be negative for downhill
        Debug.DrawRay(transform.position, slopeDirection * 2f, Color.red); // Visualize in Scene
    }
}
```

Check:
- Raycast distance (2f) reaches ground
- slopeDirection.y < -0.1 for downhill
- Scene view shows red ray pointing down

### Issue 4: "Car falls through floor"
**Solution**:
```
1. Check collision detection:
   Rigidbody → Collision Detection: Continuous Dynamic
   
2. Check ground has collider:
   AR Plane or custom floor → Add Mesh Collider or Box Collider
   
3. Increase Rigidbody mass:
   Mass: 10 → 15
```

---

## 📚 Reference Code Examples

### Example từ Workspace: CarPlayer.cs

```
Location: Assets/_Game/AR/Team Racing Game/Scripts/CarPlayer.cs

Key sections:
- Movement: Line 50-120 (ApplyMovement method)
- Boost system: Line 150-200 (OnBoostTriggered)
- Physics setup: Line 30-50 (Rigidbody config)
```

**Patterns to learn**:
```csharp
// Constant speed movement
void FixedUpdate()
{
    carRigidbody.velocity = transform.forward * speed;
}

// Turn rotation
void ApplyTurn(float turnInput)
{
    Quaternion turnRotation = Quaternion.Euler(0, turnInput * turnSpeed * Time.deltaTime, 0);
    carRigidbody.MoveRotation(carRigidbody.rotation * turnRotation);
}

// Boost mechanism
void ApplyBoost()
{
    currentSpeed += boostSpeed;
    // Reset after time
    Invoke("ResetSpeed", boostDuration);
}
```

**NOTE**: Đừng copy toàn bộ CarPlayer.cs (quá phức tạp với nhiều features không cần). Chỉ tham khảo movement patterns.

---

## ⏱️ Timeline ước tính

| Task | Time | Status |
|------|------|--------|
| Create car prefab & setup Rigidbody | 30min | ⬜ |
| TODO 1: Forward movement | 30min | ⬜ |
| TODO 2: Turn controls | 45min | ⬜ |
| TODO 3: Slope detection & boost | 1h | ⬜ |
| TODO 4: Fall detection | 30min | ⬜ |
| TODO 5: Win condition | 30min | ⬜ |
| TODO 6: Start game method | 15min | ⬜ |
| Testing & Tuning physics | 45min | ⬜ |
| **TOTAL** | **4.5h** | ⬜ |

**BONUS**:
- TODO 7: Camera follow - 30min (optional)

---

## 🎓 Learning Resources

### Unity Physics
- Rigidbody: https://docs.unity3d.com/ScriptReference/Rigidbody.html
- Physics.Raycast: https://docs.unity3d.com/ScriptReference/Physics.Raycast.html
- FixedUpdate: https://docs.unity3d.com/ScriptReference/MonoBehaviour.FixedUpdate.html

### Physics Best Practices
```
1. ALWAYS use FixedUpdate for physics (not Update)
2. Use MovePosition/MoveRotation for Rigidbody movement
3. Freeze unused rotation axes to prevent flipping
4. Use Continuous collision detection for fast objects
5. Tune physics settings in scene view first, then test on device
```

### Vector Math for Slopes
```csharp
// Normal vector (perpendicular to surface)
Vector3 groundNormal = hit.normal;

// Angle between normal and up (0° = flat, 90° = vertical)
float angle = Vector3.Angle(groundNormal, Vector3.up);

// Project forward vector onto slope
Vector3 slopeForward = Vector3.ProjectOnPlane(transform.forward, groundNormal);

// Check if downhill: slopeForward.y < 0
```

---

## ✅ Definition of Done

Module hoàn thành khi:
- [ ] Car prefab created with Rigidbody
- [ ] Moves forward automatically at constant speed
- [ ] Left/Right buttons control turning
- [ ] Downhill boost works (+2-3 m/s)
- [ ] Falls on steep slopes (>45°)
- [ ] Detects fall distance (>3m below start)
- [ ] Win condition when reach End Point
- [ ] StartGame() method works for integration
- [ ] No physics glitches (flipping, sliding)
- [ ] Tested on device, smooth performance
- [ ] Code có comments đầy đủ

---

## 🆘 Need Help?

Nếu gặp vấn đề:
1. Check Rigidbody settings (constraints, mass, drag)
2. Verify colliders on car and ground
3. Test in Scene view first (easier debugging)
4. Use Debug.Log for slope angles and speeds
5. Check Physics Material if sliding too much
6. Ask team members hoặc reference CarPlayer.cs patterns
