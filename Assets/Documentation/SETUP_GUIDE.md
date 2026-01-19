# 🔧 LAB AR - Setup Guide

## 📦 Bước 1: Setup Unity Project

### 1.1. Unity Version
- **Yêu cầu**: Unity 2021.3 LTS hoặc cao hơn
- **Build Target**: Android (iOS optional)

### 1.2. Install Required Packages

Mở **Window → Package Manager**, install các package sau:

#### AR Foundation
```
Window → Package Manager → Unity Registry
→ Tìm "AR Foundation" → Install (version 5.0+)
```

#### ARCore XR Plugin (Android)
```
Window → Package Manager → Unity Registry
→ Tìm "ARCore XR Plugin" → Install
```

#### ARKit XR Plugin (iOS - Optional)
```
Window → Package Manager → Unity Registry
→ Tìm "ARKit XR Plugin" → Install
```

### 1.3. Project Settings

#### Android Settings
```
File → Build Settings
→ Chọn Android → Switch Platform

Edit → Project Settings → Player → Android
→ Other Settings:
  - Minimum API Level: Android 7.0 (API 24)
  - Target API Level: Automatic (highest installed)
  - Scripting Backend: IL2CPP
  - Target Architectures: ✓ ARM64
  - Internet Access: Require

→ XR Plug-in Management:
  - ✓ ARCore
```

#### Camera Permission
```
Edit → Project Settings → Player → Android
→ Publishing Settings:
  - Custom Main Manifest: Create/Edit
```

Thêm vào `AndroidManifest.xml`:
```xml
<uses-permission android:name="android.permission.CAMERA" />
<uses-feature android:name="android.hardware.camera.ar" android:required="true"/>
```

---

## 📂 Bước 2: Setup LAB_AR Folder

### 2.1. Copy Dependencies

Từ workspace hiện tại, copy các folder sau vào project:

```
Từ: Assets/_Game/AR/_ToyTrackingWrapper/
→ Copy toàn bộ folder

Đến: Assets/_Game/AR/LAB_AR/Dependencies/ToyTrackingWrapper/
```

```
Từ: Assets/_Game/AR/_Common/Scripts/Managers/
→ Copy: ARSceneManager.cs (base reference)

Đến: Assets/_Game/AR/LAB_AR/Dependencies/
```

### 2.2. Verify Dependencies

Check trong Project window:
- ✓ `LAB_AR/Dependencies/ToyTrackingWrapper/` có sẵn
- ✓ Không có lỗi compile

---

## 🎨 Bước 3: Scene Setup

### 3.1. Tạo Scene mới

```
File → New Scene → Empty
File → Save As → Assets/_Game/AR/LAB_AR/Scenes/LabARGame.unity
```

### 3.2. AR Foundation Hierarchy

Tạo các GameObject sau:

```
Hierarchy:
├── XR Origin
│   ├── Camera Offset
│   │   └── Main Camera (AR Camera)
│   └── AR Session Origin
│
├── AR Session
├── AR Plane Manager
└── AR Raycast Manager
```

#### Cách tạo:
```
Right-click Hierarchy → XR → AR Session
Right-click Hierarchy → XR → XR Origin (Mobile AR)
```

#### Configure AR Plane Manager:
```
Select AR Plane Manager GameObject
→ Inspector:
  - Detection Mode: Horizontal
  - Plane Prefab: (Để trống, sẽ tạo sau)
```

### 3.3. Game Managers Hierarchy

Thêm vào scene:
```
Hierarchy:
├── === MANAGERS ===
│   ├── ARGameManager (Empty GameObject)
│   ├── ScanManager (Empty GameObject)
│   ├── InventoryManager (Empty GameObject)
│   └── VehicleManager (Empty GameObject)
│
├── === UI ===
│   └── Canvas (UI Canvas)
│
└── === GAME OBJECTS ===
    ├── StartPoint (Empty, tạo sau)
    └── EndPoint (Empty, tạo sau)
```

---

## 🧪 Bước 4: Test AR

### 4.1. Tạo Simple Test Script

Tạo file `TestAR.cs`:
```csharp
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class TestAR : MonoBehaviour
{
    ARPlaneManager planeManager;
    
    void Start()
    {
        planeManager = FindObjectOfType<ARPlaneManager>();
        planeManager.planesChanged += OnPlanesChanged;
    }
    
    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        foreach (var plane in args.added)
            Debug.Log($"Plane detected: {plane.trackableId}");
    }
}
```

Attach vào `ARGameManager`

### 4.2. Build & Test

```
File → Build Settings
→ Add Open Scenes
→ Build (tạo APK)
→ Install vào thiết bị Android
→ Chạy app, di chuyển camera quét sàn nhà
→ Check Console log: Phải thấy "Plane detected"
```

✅ Nếu thấy log → AR hoạt động OK!

---

## 📱 Bước 5: Setup Remote Testing (Optional nhưng RECOMMEND!)

Để test nhanh mà không cần build APK mỗi lần:

### 5.1. AR Remote (Unity Editor)
```
Window → Package Manager
→ Tìm "AR Foundation Remote 2.0" (hoặc dùng Unity AR Companion App)
→ Install
```

### 5.2. Sử dụng:
- Cài app AR Companion lên điện thoại
- Cắm dây USB
- Trong Unity Editor, chọn device
- Play trong Editor → Stream từ điện thoại

**Tiết kiệm 80% thời gian build!**

---

## ✅ Checklist Setup Hoàn Thành

- [ ] Unity 2021.3+ đã cài đặt
- [ ] AR Foundation + ARCore Plugin đã install
- [ ] Android Build Settings đã configure
- [ ] Camera permission đã thêm
- [ ] ToyTrackingWrapper đã copy
- [ ] Scene LabARGame đã tạo
- [ ] XR Origin + AR Session có trong scene
- [ ] Test AR script chạy OK
- [ ] Build APK thành công
- [ ] AR Plane detection hoạt động

---

## 🆘 Troubleshooting

### Lỗi: "AR Subsystem not found"
```
Edit → Project Settings → XR Plug-in Management
→ Chọn tab Android
→ Bật ARCore
```

### Lỗi: "Camera Permission Denied"
```
Check AndroidManifest.xml có CAMERA permission
Hoặc Settings → Apps → [Your App] → Permissions → Camera → Allow
```

### Lỗi: "Build Failed - IL2CPP"
```
Edit → Project Settings → Player → Android
→ Scripting Backend: IL2CPP
→ Target Architectures: ARM64 ONLY (uncheck ARMv7)
```

### AR Plane không detect
```
- Thử di chuyển thiết bị chậm hơn
- Cần vùng có texture rõ ràng (không phải sàn trắng láng)
- Ánh sáng đủ sáng
```

---

## 🎯 Next Steps

Sau khi setup xong:
1. Đọc [UI_SETUP_GUIDE.md](UI_SETUP_GUIDE.md)
2. Member A → Đọc [README_AR.md](../Scripts/AR_Module/README_AR.md)
3. Member B → Đọc [README_VEHICLE.md](../Scripts/Vehicle_Module/README_VEHICLE.md)
4. Member C → Đọc [README_INVENTORY.md](../Scripts/Inventory_Module/README_INVENTORY.md)
5. Bạn (AI) → Đọc [README_AI.md](../Scripts/AI_Module/README_AI.md)
