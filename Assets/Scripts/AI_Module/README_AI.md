# 🤖 AI Module - Object Scanner Documentation

## 👤 Assigned to: BẠN (AI LEAD)

## 📋 Nhiệm vụ tổng quan

Phát triển hệ thống scan objects sử dụng **ToyTrackingWrapper** (thay vì YOLO) để detect 5 objects: **cup, book, bottle, cell phone, keyboard**

## 🎯 Mục tiêu

- ✅ Scan tối đa 5 lần/màn
- ✅ Detect chính xác 5 loại vật thể
- ✅ Hiển thị UI scanning overlay
- ✅ Thông báo cho InventoryManager khi scan thành công

---

## 📂 Files cần làm việc

### Scripts
- `Scripts/AI_Module/ObjectScanner.cs` (Main script)
- ~~`Scripts/AI_Module/ScanUIController.cs`~~ (Optional - có thể merge vào ObjectScanner)

### Dependencies (Đã có sẵn)
- `_ToyTrackingWrapper/ToyTrackingWrapper.cs`
- `_ToyTrackingWrapper/ToyClassifierInhouse.cs`
- OpenCV for Unity
- TensorFlow Lite (EfficientDet model)

---

## 🔧 Setup trong Unity

### 1. Tạo GameObject "ScanManager"

```
Hierarchy:
=== MANAGERS ===
└── ScanManager (Empty GameObject)
```

### 2. Attach Script

```
ScanManager GameObject
→ Add Component → ObjectScanner.cs
```

### 3. Assign UI References (Quan trọng!)

Trong Inspector của ScanManager:

#### UI References - AI LEAD
```
Scan Button: RightPanel/ScanButton
Scan Count Text: RightPanel/ScanCountText
Scanning UI: Canvas/ScanningUI (GameObject)
Scan Frame: ScanningUI/ScanFrame (Image)
Scan Instruction Text: ScanningUI/ScanInstructionText
Cancel Scan Button: ScanningUI/CancelScanButton
```

#### Toy Tracking System
```
Toy Tracking Wrapper: (Tạo GameObject mới "ToyTrackingWrapper")
  → Add Component: ToyTrackingWrapper (từ dependency)
AR Camera: XR Origin/Camera Offset/Main Camera
```

#### Scan Settings
```
Max Scans Per Level: 5
Scan Cooldown: 1.0
```

### 4. Setup ToyTrackingWrapper GameObject

```
Hierarchy:
Create Empty GameObject "ToyTrackingWrapper"
→ Add Component: ToyTrackingWrapper.cs
→ Add Component: ToyClassifierInhouse.cs

Inspector → ToyTrackingWrapper:
- Toy Classifier SDK: Inhouse
- (Các settings khác để default)
```

---

## 💻 Code Implementation Guide

### TODO List (Theo thứ tự ưu tiên)

#### ✅ TODO 1: Setup Camera Texture
```csharp
void SetupCameraTexture()
{
    // NOTE: ToyTrackingWrapper cần texture từ camera để detect

    // Tạo RenderTexture
    cameraTexture = new RenderTexture(1280, 720, 24);
    
    // KHÔNG set targetTexture cho AR Camera (sẽ làm mất hình)
    // Thay vào đó, copy texture mỗi frame
    
    // Hoặc dùng cách khác: Get camera texture trực tiếp
    // Xem example trong ToyPositionScanner.cs
}
```

**Tham khảo**: 
```
Workspace: Assets/_Game/AR/VisenzeToyTracking/Scripts/Activity/ToyPositionScanner.cs
Line: ~343-370
```

#### ✅ TODO 2: Implement OnScanButtonClicked
```csharp
public void OnScanButtonClicked()
{
    // 1. Check conditions
    if (!canScan)
    {
        Debug.Log("Scan on cooldown!");
        return;
    }

    if (scansRemaining <= 0)
    {
        Debug.Log("No scans remaining!");
        ShowMessage("No scans left!");
        return;
    }

    // 2. Start scanning
    StartScanning();
}
```

#### ✅ TODO 3: Process Scanning (Core Logic!)
```csharp
void ProcessScanning()
{
    // 1. Get camera texture
    if (cameraTexture == null) return;

    // 2. Feed to ToyTrackingWrapper
    toyTrackingWrapper.PredictMultiAsync(cameraTexture);

    // 3. Check tracking state
    var trackingState = toyTrackingWrapper.GetStatus();
    
    switch (trackingState)
    {
        case ToyTrackingWrapper.eToyTrackingState.SCANNING:
            // Update scan frame animation
            UpdateScanningAnimation();
            break;

        case ToyTrackingWrapper.eToyTrackingState.TRACKING:
            // Object detected!
            OnObjectDetected();
            break;

        case ToyTrackingWrapper.eToyTrackingState.LOST:
            // Continue scanning
            break;
    }
}
```

**Tham khảo**:
```
Workspace: Assets/_Game/AR/VisenzeToyTracking/Scripts/Activity/ToyPositionScanner.cs
Function: ProcessInhouseToyTracking()
Line: ~407-470
```

#### ✅ TODO 4: Handle Object Detection
```csharp
void OnObjectDetected()
{
    // 1. Get detection results
    var results = toyTrackingWrapper.GetTrackingResultMultiToys();
    
    if (results == null || results.Count == 0)
        return;

    // 2. Get first valid result
    var detectedObject = results[0];
    string objectName = detectedObject.labelClassification; // "cup", "bottle", etc.
    float confidence = detectedObject.score; // 0.0 - 1.0

    // 3. Validate object
    if (!supportedObjects.Contains(objectName))
    {
        Debug.Log($"{objectName} is not supported");
        return;
    }

    // 4. Check confidence threshold
    if (confidence < 0.7f) // 70% confidence minimum
    {
        Debug.Log($"Low confidence: {confidence}");
        return;
    }

    // 5. Valid scan!
    OnValidObjectScanned(objectName);
}
```

#### ✅ TODO 5: Scanning Animation
```csharp
void UpdateScanningAnimation()
{
    // Option 1: Rotate scan frame
    if (scanFrame != null)
    {
        scanFrame.transform.Rotate(0, 0, 90 * Time.deltaTime);
    }

    // Option 2: Pulse effect
    float pulse = Mathf.PingPong(Time.time * 2, 1);
    scanFrame.color = Color.Lerp(Color.green, Color.white, pulse);

    // Option 3: DOTween (nếu có)
    // scanFrame.transform.DOScale(1.1f, 0.5f).SetLoops(-1, LoopType.Yoyo);
}
```

#### ✅ TODO 6: Notify Inventory
```csharp
void OnValidObjectScanned(string objectName)
{
    Debug.Log($"Valid scan: {objectName}");

    // 1. Stop scanning
    StopScanning();

    // 2. Update UI
    scansRemaining--;
    UpdateScanCountUI();

    // 3. Notify InventoryManager
    InventoryManager.Instance.AddScannedObject(objectName);

    // 4. Play success effect
    PlayScanSuccessEffect();

    // 5. Start cooldown
    StartCooldown();
}
```

---

## 🎨 UI Implementation (Đã làm trong UI_SETUP_GUIDE.md)

### Scanning Overlay States

#### State 1: Idle (scanningUI = inactive)
- Chỉ hiện ScanButton

#### State 2: Scanning (scanningUI = active)
```
- Background: Semi-transparent black
- Scan Frame: Rotating green square
- Instruction: "Scan an object: cup, book, bottle, phone, keyboard"
- Cancel Button: Visible
```

#### State 3: Success
```
- Flash màu xanh
- Hide scanningUI
- Show toast message: "Cup detected!"
```

#### State 4: Failed/Low confidence
```
- Show message: "Object not recognized, try again"
- Continue scanning
```

---

## 📊 Testing Checklist

### Basic Tests
- [ ] Click Scan button → scanningUI shows
- [ ] Scan frame animates (rotating hoặc pulsing)
- [ ] Click Cancel → scanningUI hides
- [ ] Scan count updates correctly (5 → 4 → 3...)

### Integration Tests
- [ ] Scan cup → InventoryManager adds cup
- [ ] Scan book → InventoryManager adds book
- [ ] Scan 5 times → Scan button disabled
- [ ] Cooldown works (1 second between scans)

### Edge Cases
- [ ] Scan không hợp lệ (vd: scan điện thoại không phải 5 loại)
- [ ] Scan khi còn 0 scans → Show error message
- [ ] Multiple objects trong frame → Chọn object đầu tiên
- [ ] Low confidence detection (< 70%) → Reject

---

## 🐛 Common Issues & Solutions

### Issue 1: "ToyTrackingWrapper not initialized"
**Solution**: 
```csharp
// Ensure Init() is called with correct supported objects
toyTrackingWrapper.Init(supportedObjects, maximumTrackerAllow: 1);
```

### Issue 2: "No texture to process"
**Solution**:
```csharp
// Check camera texture setup
if (arCamera != null)
{
    // Option A: RenderTexture
    cameraTexture = new RenderTexture(1280, 720, 24);
    
    // Option B: Get from WebCamTexture
    // See ToyPositionScanner example
}
```

### Issue 3: "Detection very slow"
**Solution**:
```csharp
// Don't run detection every frame
float timeSinceLastDetection = 0;
const float detectionInterval = 0.5f; // 2 FPS

void Update()
{
    if (isScanning)
    {
        timeSinceLastDetection += Time.deltaTime;
        if (timeSinceLastDetection >= detectionInterval)
        {
            ProcessScanning();
            timeSinceLastDetection = 0;
        }
    }
}
```

### Issue 4: "Wrong object detected"
**Solution**:
```csharp
// Increase confidence threshold
if (confidence < 0.8f) // 80% instead of 70%
    return;

// Check if in supported list
if (!supportedObjects.Contains(objectName))
    return;
```

---

## 📚 Reference Code Examples

### Example từ Workspace

#### 1. ToyPositionScanner.cs
```
Location: Assets/_Game/AR/VisenzeToyTracking/Scripts/Activity/ToyPositionScanner.cs

Key Functions:
- InitToyTrackingG4B() → Line 362
- ProcessInhouseToyTracking() → Line 407
- OnObjectDetected pattern → Line 429-460
```

#### 2. ToyTrackingWrapper.cs
```
Location: Assets/_Game/AR/_ToyTrackingWrapper/ToyTrackingWrapper.cs

Key Functions:
- Init() → Line 175
- PredictMultiAsync() → Line 277
- GetTrackingResultMultiToys() → Line 304
- GetStatus() → Line 302
```

---

## ⏱️ Timeline ước tính

| Task | Time | Status |
|------|------|--------|
| Setup GameObject & References | 30min | ⬜ |
| TODO 1: Camera Texture | 1h | ⬜ |
| TODO 2-3: Scanning Logic | 2h | ⬜ |
| TODO 4: Detection Handling | 1h | ⬜ |
| TODO 5: Animation | 30min | ⬜ |
| TODO 6: Integration | 30min | ⬜ |
| Testing & Debug | 1.5h | ⬜ |
| **TOTAL** | **7h** | ⬜ |

---

## 🎓 Learning Resources

### COCO Dataset Labels
```
cup = class_id 41
book = class_id 73
bottle = class_id 39
cell phone = class_id 67
keyboard = class_id 66
```

### ToyTrackingWrapper States
```
INIT → SCANNING → FOUND → TRACKING → LOST
```

---

## ✅ Definition of Done

Module hoàn thành khi:
- [ ] Scan button hoạt động, hiện scanning UI
- [ ] Detect được 5 objects chính xác
- [ ] Scan count giảm dần từ 5 → 0
- [ ] InventoryManager nhận được object name
- [ ] Cooldown system hoạt động
- [ ] Cancel button works
- [ ] UI animation mượt mà
- [ ] No errors trong Console
- [ ] Code có comments đầy đủ
- [ ] Tested trên thiết bị thật

---

## 🆘 Need Help?

Nếu gặp vấn đề:
1. Check Console logs
2. Verify all references are assigned
3. Đọc reference code trong workspace
4. Ask team members
5. Check [INTEGRATION_GUIDE.md](../../Documentation/INTEGRATION_GUIDE.md)
