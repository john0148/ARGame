# 🎮 LAB AR - Scene Setup

## 📋 Hướng dẫn tạo Scene trong Unity

### Bước 1: Tạo Scene mới

1. Mở Unity Editor
2. `File → New Scene → Universal Render Pipeline → 2D/3D` (tùy project)
3. Hoặc: `Ctrl+N` → Chọn template

### Bước 2: Setup AR Foundation

#### 2.1. Xóa Main Camera
```
Hierarchy → Main Camera → Delete
```

#### 2.2. Tạo AR Session
```
Hierarchy → Right-click → XR → AR Session
```

#### 2.3. Tạo AR Session Origin
```
Hierarchy → Right-click → XR → AR Session Origin

Trong AR Session Origin, sẽ có:
└── AR Camera (thay thế Main Camera)
```

#### 2.4. Thêm AR Plane Manager
```
AR Session Origin → Add Component → AR Plane Manager

Settings:
- Detection Mode: Horizontal
- Plane Prefab: (sẽ tạo sau trong Prefabs/)
```

#### 2.5. Thêm AR Raycast Manager
```
AR Session Origin → Add Component → AR Raycast Manager
```

---

### Bước 3: Tạo Canvas UI

#### 3.1. Tạo Canvas
```
Hierarchy → Right-click → UI → Canvas

Canvas Settings:
- Render Mode: Screen Space - Overlay
- UI Scale Mode: Scale With Screen Size
- Reference Resolution: 1080x1920 (Portrait)
```

#### 3.2. Tạo 4 Panel chính (theo UI_SETUP_GUIDE.md)
```
Canvas
├── TopPanel (Height: 80)
├── RightPanel (Width: 150)
├── CenterPanel (Width: 800, Height: 600)
└── BottomPanel (Height: 120)
```

**Chi tiết**: Xem [UI_SETUP_GUIDE.md](../Documentation/UI_SETUP_GUIDE.md)

---

### Bước 4: Tạo GameManager GameObject

```
Hierarchy → Right-click → Create Empty
→ Rename: "GameManager"

Add Components:
1. Scripts/AR_Module/ARGameManager.cs (Member 1 - Android)
2. Scripts/AI_Module/ObjectScanner.cs (Member 2 - Android)
3. Scripts/Vehicle_Module/CarController.cs (Member 3 - iOS)
4. Scripts/Inventory_Module/InventoryManager.cs (Member 4 - iOS)
```

**Kết nối UI References**:
- Drag & drop UI elements từ Canvas vào script fields
- Xem TODO comments trong từng script

---

### Bước 5: Save Scene

```
File → Save As...
→ Chọn folder: Assets/_Game/AR/LAB_AR/Scenes/
→ Tên: LABARScene.unity
```

---

### Bước 6: Add Scene vào Build Settings

```
File → Build Settings
→ Scenes In Build:
   ├── [0] LABARScene
   
Platform: Android
→ Switch Platform (nếu chưa)
```

---

## 🎯 Scene Structure Tổng kết

```
LABARScene
├── AR Session
├── AR Session Origin
│   ├── AR Camera
│   └── [Components: ARPlaneManager, ARRaycastManager]
│
├── Canvas (UI)
│   ├── TopPanel → RestartButton, TutorialPanel
│   ├── RightPanel → ScanButton, Inventory, GoButton
│   ├── CenterPanel → ScanningUI
│   └── BottomPanel → LeftButton, RightButton, SpeedText
│
├── GameManager
│   ├── ARGameManager.cs
│   ├── ObjectScanner.cs
│   ├── CarController.cs
│   └── InventoryManager.cs
│
└── Directional Light
```

---

## ⚙️ Project Settings (Quan trọng!)

### 1. XR Plugin Management
```
Edit → Project Settings → XR Plug-in Management
→ Android tab:
   ✅ ARCore
```

### 2. Player Settings
```
Edit → Project Settings → Player → Android

Other Settings:
- Package Name: com.yourcompany.labar
- Minimum API Level: Android 7.0 (API 24)
- Target API Level: API 30 hoặc mới hơn

XR Settings:
✅ ARCore Supported
```

### 3. Quality Settings (Optional - để chạy mượt hơn)
```
Edit → Project Settings → Quality
→ Android:
   - Anti Aliasing: Disabled
   - Shadows: Disable Shadows
```

---

## 📱 Testing

### Unity Editor (iOS Team có thể test)
```
Play Mode (▶️)
→ Test UI, logic, physics (KHÔNG test được AR)
```

### Android Device (Android Team build & test)
```
File → Build And Run
→ Chọn device đã kết nối
→ Test AR, camera, tracking
```

---

## 🔗 Tài liệu liên quan

- [SETUP_GUIDE.md](../Documentation/SETUP_GUIDE.md) - Unity & AR Foundation setup
- [UI_SETUP_GUIDE.md](../Documentation/UI_SETUP_GUIDE.md) - Chi tiết UI setup
- [INTEGRATION_GUIDE.md](../INTEGRATION_GUIDE.md) - Module integration
- [DEVICE_TESTING_WORKFLOW.md](../Documentation/DEVICE_TESTING_WORKFLOW.md) - Android + iOS workflow

---

## ❓ Troubleshooting

### Lỗi: "AR Session Origin not found"
→ Đảm bảo đã tạo AR Session Origin trong Hierarchy

### Lỗi: "ARCore not supported"
→ Check XR Plug-in Management → Android → ARCore ✅

### Lỗi: "Camera permission denied"
→ Manifest sẽ tự động thêm, hoặc thêm manual:
```xml
<uses-permission android:name="android.permission.CAMERA" />
<uses-feature android:name="android.hardware.camera.ar" android:required="true"/>
```

### UI không hiển thị
→ Check Canvas → Render Mode = Screen Space - Overlay
→ Check EventSystem có trong scene (tự động tạo khi tạo Canvas)
