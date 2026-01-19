# 🎨 LAB AR - UI Setup Guide

## ⚠️ LƯU Ý: UI Setup cho TẤT CẢ members (Android + iOS)

### ✅ UI setup làm HOÀN TOÀN trong Unity Editor - KHÔNG cần device

**Tất cả 4 members đều làm UI như nhau**:
- 🤖 **Member 1 (Android)**: AR Module UI (TopPanel + Tutorial)
- 🤖 **Member 2 (Android)**: AI Module UI (ScanningUI trong CenterPanel)  
- 📱 **Member 3 (iOS)**: Vehicle Module UI (BottomPanel + Controls)
- 📱 **Member 4 (iOS)**: Inventory Module UI (RightPanel + Inventory)

**Điểm quan trọng**:
- UI tạo trong Unity Editor → iOS team test được 100%
- KHÔNG cần build APK để test UI
- Chỉ cần Play Mode trong Unity Editor là đủ

---

## 📐 Canvas Structure Overview

```
Canvas (Screen Space - Overlay)
├── TopPanel (Anchor: Top Stretch)
│   └── RestartButton
│
├── RightPanel (Anchor: Right Stretch)
│   ├── ScanButton
│   ├── ScanCountText
│   ├── InventoryScrollView
│   │   └── Content
│   │       ├── InventorySlot (Prefab)
│   │       ├── InventorySlot
│   │       └── ...
│   └── GoButton
│
├── CenterPanel (Anchor: Center)
│   ├── ScanningUI
│   │   ├── ScanFrame
│   │   └── ScanInstructionText
│   └── TutorialPanel
│
└── BottomPanel (Anchor: Bottom Stretch)
    ├── ControlsGroup
    │   ├── LeftButton
    │   └── RightButton
    └── SpeedText
```

---

## 🎨 Base Panels Setup (TẤT CẢ MEMBERS - LÀM TRƯỚC)

### ⚠️ QUAN TRỌNG: Tạo các panel chính trước khi làm UI

#### 1. Tạo TopPanel
```
Canvas → UI → Panel → Rename: "TopPanel"
Rect Transform: Anchor Top Stretch, Height 80
```

#### 2. Tạo RightPanel  
```
Canvas → UI → Panel → Rename: "RightPanel"
Rect Transform: Anchor Right Stretch, Width 150
Image: Alpha = 0 (trong suốt)
```

#### 3. Tạo CenterPanel
```
Canvas → UI → Empty → Rename: "CenterPanel"
Rect Transform: Anchor Center, Width 800, Height 600
(Không cần Image component - chỉ là container)
```

#### 4. Tạo BottomPanel
```
Canvas → UI → Panel → Rename: "BottomPanel"  
Rect Transform: Anchor Bottom Stretch, Height 120
```

---

## 👤 [MEMBER 1 - Android] - AR Module UI

### 🎯 Nhiệm vụ: Top Panel + Tutorial
### ✅ Test: Unity Editor Play Mode (KHÔNG cần build)

### 1. Restart Button (Trong TopPanel)

#### 1.1. Tạo Restart Button
```
TopPanel → Right-click → UI → Button
→ Rename: "RestartButton"

Inspector → Rect Transform:
- Anchor: Top Left
- Pos X: 20, Pos Y: -20
- Width: 60, Height: 60

Image Component:
- Color: #FF5555 (Red)
- Sprite: (Circle sprite hoặc custom icon)

Add Icon (Child):
TopPanel/RestartButton → UI → Image
→ Rename: "Icon"
- Sprite: Restart icon (⟲)
- Raycast Target: OFF
```

#### 1.3. Script Attachment
```
Select RestartButton
→ Add Component → Button

On Click():
- Runtime Only
- Object: ARGameManager
- Function: ARGameManager.RestartGame()
```

### 2. Tutorial Panel (Trong CenterPanel)

#### 2.1. Tạo Tutorial Panel
```
CenterPanel → UI → Panel
→ Rename: "TutorialPanel"

Rect Transform:
- Anchor: Center
- Width: 600, Height: 400
- Pos X: 0, Pos Y: 0

Image:
- Color: #000000, Alpha: 200 (Semi-transparent black)
```

#### 2.2. Tutorial Text
```
TutorialPanel → UI → Text - TextMeshPro
→ Rename: "TutorialText"

Rect Transform:
- Anchor: Stretch All
- Left: 40, Top: 40, Right: 40, Bottom: 80

TextMeshPro:
- Text: "Point camera at floor\nMove slowly to detect surface"
- Font Size: 32
- Alignment: Center-Middle
- Color: White
```

#### 2.3. Got It Button
```
TutorialPanel → UI → Button
→ Rename: "GotItButton"

Rect Transform:
- Anchor: Bottom Center
- Pos X: 0, Pos Y: 30
- Width: 200, Height: 60

Text (Child):
- Text: "Got It!"
- Font Size: 24
```

### 📝 Member A TODO trong Code:

File: `ARGameManager.cs`
```csharp
// TODO [MEMBER A]: Kết nối UI references
[Header("UI References - MEMBER A")]
[SerializeField] private GameObject tutorialPanel;
[SerializeField] private Button restartButton;

void Start()
{
    // TODO [MEMBER A]: Hiện tutorial lần đầu
    ShowTutorialIfFirstTime();
}

void ShowTutorialIfFirstTime()
{
    // TODO [MEMBER A]: Implement
    // Check PlayerPrefs, nếu lần đầu thì show tutorial
}

public void RestartGame()
{
    // TODO [MEMBER A]: Implement
    // Reset scene hoặc reload
}
```

---

## 🤖 [MEMBER 2 - Android] - AI Module UI

### 🎯 Nhiệm vụ: Scanning UI (Camera Feed + Detection Feedback)
### ✅ Test: Unity Editor Play Mode (UI), Device (Camera detection)

### 🎯 Nhiệm vụ: Scan Button + Scan Overlay

### 1. Scan Button (Right Panel)

#### 1.1. Right Panel Base
```
Canvas → UI → Panel
→ Rename: "RightPanel"

Rect Transform:
- Anchor: Right Stretch
- Left: -150, Top: 100, Right: 0, Bottom: 200
- Pivot X: 1, Y: 0.5
```

#### 1.2. Scan Button
```
RightPanel → UI → Button
→ Rename: "ScanButton"

Rect Transform:
- Anchor: Top Center
- Pos X: 0, Pos Y: -30
- Width: 120, Height: 120

Image:
- Color: #4CAF50 (Green)
- Sprite: Camera icon hoặc Scan icon

Add Component: Add Shadow (optional)
- Effect Color: Black
- Effect Distance: (2, -2)
```

#### 1.3. Scan Count Text
```
RightPanel → UI → Text - TextMeshPro
→ Rename: "ScanCountText"

Rect Transform:
- Anchor: Top Center
- Pos X: 0, Pos Y: -160
- Width: 120, Height: 30

TextMeshPro:
- Text: "5/5 scans"
- Font Size: 18
- Alignment: Center
- Color: White with outline
```

### 2. Scanning Overlay (Trong CenterPanel)

#### 2.1. Scanning UI Group
```
CenterPanel → UI → Panel
→ Rename: "ScanningUI"
→ Active: FALSE (ẩn mặc định)

Rect Transform:
- Anchor: Stretch All
- Left: 0, Top: 0, Right: 0, Bottom: 0

Image:
- Color: #000000, Alpha: 150
```

#### 2.2. Scan Frame
```
ScanningUI → UI → Image
→ Rename: "ScanFrame"

Rect Transform:
- Anchor: Center
- Width: 500, Height: 500

Image:
- Sprite: Square frame outline
- Color: #00FF00 (Green)
- Material: (Optional) UI/Default với glow effect
```

#### 2.3. Scan Instruction
```
ScanningUI → UI → Text - TextMeshPro
→ Rename: "ScanInstructionText"

Rect Transform:
- Anchor: Top Center
- Pos X: 0, Pos Y: -100
- Width: 600, Height: 60

TextMeshPro:
- Text: "Scan an object: cup, book, bottle, phone, keyboard"
- Font Size: 24
- Alignment: Center
- Color: Yellow
```

#### 2.4. Cancel Button
```
ScanningUI → UI → Button
→ Rename: "CancelScanButton"

Rect Transform:
- Anchor: Bottom Center
- Pos X: 0, Pos Y: 50
- Width: 150, Height: 50

Text: "Cancel"
```

### 📝 Bạn (AI) TODO trong Code:

File: `ObjectScanner.cs`
```csharp
// TODO [AI LEAD]: Kết nối UI references
[Header("UI References - AI LEAD")]
[SerializeField] private Button scanButton;
[SerializeField] private TextMeshProUGUI scanCountText;
[SerializeField] private GameObject scanningUI;
[SerializeField] private Image scanFrame;
[SerializeField] private TextMeshProUGUI scanInstructionText;
[SerializeField] private Button cancelScanButton;

void Start()
{
    // TODO [AI LEAD]: Setup button listeners
    scanButton.onClick.AddListener(OnScanButtonClicked);
    cancelScanButton.onClick.AddListener(OnCancelScan);
}

void OnScanButtonClicked()
{
    // TODO [AI LEAD]: Implement
    // 1. Check số lần scan còn lại
    // 2. Hiện scanningUI
    // 3. Bắt đầu scan
}

void UpdateScanCountUI(int remaining, int total)
{
    // TODO [AI LEAD]: Implement
    scanCountText.text = $"{remaining}/{total} scans";
}
```

---

## 🎁 [MEMBER 4 - iOS] - Inventory Module UI

### 🎯 Nhiệm vụ: Inventory List + Go Button  
### ✅ Test: Unity Editor Play Mode 100% (KHÔNG cần device)

### 1. Inventory Scroll View

#### 1.1. ScrollView Setup
```
RightPanel → UI → Scroll View
→ Rename: "InventoryScrollView"

Rect Transform:
- Anchor: Middle Stretch
- Left: 10, Top: -200, Right: 10, Bottom: 150

Scroll Rect Component:
- Horizontal: OFF
- Vertical: ON
- Movement Type: Elastic
```

#### 1.2. Content Container
```
InventoryScrollView → Viewport → Content

Rect Transform:
- Anchor: Top Stretch
- Left: 0, Top: 0, Right: 0
- Height: 600 (sẽ auto expand)

Content Size Fitter:
- Vertical Fit: Preferred Size

Vertical Layout Group:
- Spacing: 10
- Child Force Expand: Width = ON, Height = OFF
- Child Control Size: Height = ON
```

### 2. Inventory Slot Prefab

#### 2.1. Tạo Slot Prefab
```
Hierarchy → UI → Panel (Tạo tạm)
→ Rename: "InventorySlot"

Rect Transform:
- Width: 120, Height: 120

Image:
- Color: #333333
- Border: Add Outline component
```

#### 2.2. Object Icon
```
InventorySlot → UI → Image
→ Rename: "ObjectIcon"

Rect Transform:
- Anchor: Center
- Width: 80, Height: 80

Image:
- Sprite: (Sẽ set runtime)
- Preserve Aspect: ON
```

#### 2.3. Object Name
```
InventorySlot → UI → Text - TextMeshPro
→ Rename: "ObjectNameText"

Rect Transform:
- Anchor: Bottom Stretch
- Height: 25
- Left: 5, Bottom: 5, Right: 5

TextMeshPro:
- Font Size: 14
- Alignment: Center
- Color: White
```

#### 2.4. Drag Handler
```
Select InventorySlot
→ Add Component: Event Trigger

Events:
- Pointer Down
- Begin Drag
- Drag
- End Drag

(Script sẽ handle trong code)
```

#### 2.5. Save as Prefab
```
Drag InventorySlot từ Hierarchy vào folder:
Assets/_Game/AR/LAB_AR/Prefabs/UI/InventorySlot.prefab

→ Delete từ Hierarchy (chỉ giữ prefab)
```

### 3. Go Button

#### 3.1. Button Setup
```
RightPanel → UI → Button
→ Rename: "GoButton"

Rect Transform:
- Anchor: Bottom Center
- Pos X: 0, Pos Y: 50
- Width: 120, Height: 50

Image:
- Color: #2196F3 (Blue)
```

#### 3.2. Button Text
```
GoButton → Text (TMP)
- Text: "GO!"
- Font Size: 28
- Bold: ON
- Color: White
```

### 📝 Member C TODO trong Code:

File: `InventoryManager.cs`
```csharp
// TODO [MEMBER C]: Kết nối UI references
[Header("UI References - MEMBER C")]
[SerializeField] private Transform inventoryContent;
[SerializeField] private GameObject inventorySlotPrefab;
[SerializeField] private Button goButton;

public void AddItemToInventory(string objectName, Sprite icon, GameObject prefab3D)
{
    // TODO [MEMBER C]: Implement
    // 1. Tạo UI slot từ prefab
    // 2. Set icon và name
    // 3. Attach drag handler
    // 4. Lưu reference prefab3D để spawn sau
}

void OnGoButtonClicked()
{
    // TODO [MEMBER C]: Implement
    // Spawn xe tại StartPoint
}
```

---

## 🚗 [MEMBER 3 - iOS] - Vehicle Module UI

### 🎯 Nhiệm vụ: Control Buttons + Speed Display
### ✅ Test: Unity Editor Play Mode 90% (KHÔNG cần device cho UI test)

### 1. Bottom Control Panel

#### 1.1. Bottom Panel Base
```
Canvas → UI → Panel
→ Rename: "BottomPanel"

Rect Transform:
- Anchor: Bottom Stretch
- Left: 0, Bottom: 0, Right: 0
- Height: 150
```

### 2. Left/Right Buttons

#### 2.1. Controls Group
```
BottomPanel → Empty GameObject
→ Rename: "ControlsGroup"

Rect Transform:
- Anchor: Bottom Center
- Pos Y: 20
- Width: 400, Height: 100
```

#### 2.2. Left Button
```
ControlsGroup → UI → Button
→ Rename: "LeftButton"

Rect Transform:
- Anchor: Middle Left
- Pos X: 50, Pos Y: 0
- Width: 100, Height: 100

Image:
- Color: #FFFFFF50 (Semi-transparent white)
- Sprite: Arrow pointing left ←

Add Component: Event Trigger
Events:
- Pointer Down → CarController.TurnLeft(true)
- Pointer Up → CarController.TurnLeft(false)
```

#### 2.3. Right Button
```
ControlsGroup → UI → Button
→ Rename: "RightButton"

Rect Transform:
- Anchor: Middle Right
- Pos X: -50, Pos Y: 0
- Width: 100, Height: 100

Image:
- Color: #FFFFFF50
- Sprite: Arrow pointing right →

Events:
- Pointer Down → CarController.TurnRight(true)
- Pointer Up → CarController.TurnRight(false)
```

### 3. Speed Display

#### 3.1. Speed Text
```
BottomPanel → UI → Text - TextMeshPro
→ Rename: "SpeedText"

Rect Transform:
- Anchor: Top Center
- Pos X: 0, Pos Y: -20
- Width: 200, Height: 40

TextMeshPro:
- Text: "Speed: 0 km/h"
- Font Size: 24
- Alignment: Center
- Color: Yellow with outline
```

### 📝 Member B TODO trong Code:

File: `CarController.cs`
```csharp
// TODO [MEMBER B]: Kết nối UI references
[Header("UI References - MEMBER B")]
[SerializeField] private TextMeshProUGUI speedText;

private bool isTurningLeft = false;
private bool isTurningRight = false;

public void TurnLeft(bool isPressed)
{
    // TODO [MEMBER B]: Implement
    isTurningLeft = isPressed;
}

public void TurnRight(bool isPressed)
{
    // TODO [MEMBER B]: Implement
    isTurningRight = isPressed;
}

void Update()
{
    // TODO [MEMBER B]: Update speed display
    UpdateSpeedUI();
    
    // TODO [MEMBER B]: Apply turning
    if (isTurningLeft) ApplyTurn(-1);
    if (isTurningRight) ApplyTurn(1);
}

void UpdateSpeedUI()
{
    // TODO [MEMBER B]: Implement
    float speed = GetComponent<Rigidbody>().velocity.magnitude;
    speedText.text = $"Speed: {speed:F1} m/s";
}
```

---

## 🎨 Common UI Styling (All Members)

### Color Palette
```csharp
// Primary Colors
Primary Green (Scan): #4CAF50
Primary Blue (Go): #2196F3
Primary Red (Restart): #FF5555
Warning Yellow: #FFC107
Background Dark: #212121
Panel Gray: #333333
Text White: #FFFFFF
```

### Text Styles
```
Heading: TMP, Size 32, Bold
Body: TMP, Size 18-24
Small: TMP, Size 14-16
All text: Add Outline for readability
```

### Button Styles
```
All Buttons:
- Add "Button" component
- Transition: Color Tint
- Normal Color: As specified
- Highlighted: +20% brightness
- Pressed: -20% brightness
- Disabled: 50% alpha
```

---

## ✅ UI Setup Checklist

### Member A (AR)
- [ ] TopPanel với RestartButton
- [ ] TutorialPanel với instructions
- [ ] Script references connected

### Bạn (AI)
- [ ] ScanButton trong RightPanel
- [ ] ScanCountText
- [ ] ScanningUI overlay
- [ ] CancelButton
- [ ] Script references connected

### Member C (Inventory)
- [ ] InventoryScrollView setup
- [ ] InventorySlot prefab tạo xong
- [ ] GoButton
- [ ] Drag handler setup
- [ ] Script references connected

### Member B (Vehicle)
- [ ] BottomPanel với LeftButton, RightButton
- [ ] SpeedText
- [ ] Event Triggers configured
- [ ] Script references connected

---

## 🎯 Next Steps

Sau khi setup UI xong:
1. Test từng button có trigger event không
2. Member A → Đọc code trong `ARGameManager.cs`
3. AI Lead → Đọc code trong `ObjectScanner.cs`
4. Member C → Đọc code trong `InventoryManager.cs`
5. Member B → Đọc code trong `CarController.cs`
6. Integration testing theo [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md)
