# 🎮 LAB AR - Object Scanning & Path Building Game
## ⚠️ STANDALONE PROJECT - Independent Unity Project

**LAB_AR là project Unity hoàn toàn độc lập, KHÔNG phụ thuộc vào APPLAYDU workspace.**

---

## 📋 Tổng quan dự án

Game AR kết hợp Computer Vision và Physics-based Gameplay:
- **Scan** vật thể thực tế → Biến thành tài nguyên game
- **Xây đường** bằng các vật thể đã scan
- **Lái xe** từ Start → End theo đường đã xây
- **Win/Lose** dựa trên vật lý (leo dốc, rơi hố)

---

## 🚀 Cách mở Project

### Option 1: Unity Hub (Recommended)
```
1. Mở Unity Hub
2. Click "Add" → "Add project from disk"
3. Navigate đến folder LAB_AR (chứa Assets/, ProjectSettings/, Packages/)
4. Click "Open"
5. Unity Hub sẽ mở project LAB_AR
```

### Option 2: Drag & Drop
```
Drag folder LAB_AR vào Unity Hub
```

**Unity Version**: 2021.3.16f1 (hoặc compatible 2021.3.x)
Duy: "Cứ tải bản 2021.3.xxxx, latest version Unity báo, chạy ok"
---

## 🗂️ Cấu trúc Project

```
LAB_AR/  (Project Root)
├── Assets/
│   ├── Scenes/
│   │   └── LABARScene.unity        ✅ Main Scene
│   │
│   ├── Scripts/
│   │   ├── AI_Module/              # [Member 2 - Android] Object Detection
│   │   │   ├── ObjectScanner.cs    # ✅ Mock detection ready
│   │   │   └── README_AI.md
│   │   │
│   │   ├── AR_Module/              # [Member 1 - Android] AR Environment
│   │   │   ├── ARGameManager.cs
│   │   │   └── README_AR.md
│   │   │
│   │   ├── Vehicle_Module/         # [Member 3 - iOS] Vehicle Physics
│   │   │   ├── CarController.cs
│   │   │   └── README_VEHICLE.md
│   │   │
│   │   └── Inventory_Module/       # [Member 4 - iOS] Inventory & Builder
│   │       ├── InventoryManager.cs
│   │       └── README_INVENTORY.md
│   │
│   ├── Prefabs/                    # Empty - tạo prefabs trong Unity
│   ├── Materials/                  # Empty - tạo materials trong Unity
│   ├── Resources/                  # Empty - cho runtime loading
│   │
│   └── Documentation/
│       ├── SETUP_GUIDE.md          # Unity & AR Foundation setup
│       ├── UI_SETUP_GUIDE.md       # UI setup cho 4 members
│       └── DEVICE_TESTING_WORKFLOW.md  # Android/iOS workflow
│
├── ProjectSettings/                # Unity project settings
│   ├── ProjectVersion.txt
│   └── ProjectSettings.asset
│
├── Packages/                       # Package Manager dependencies
│   └── manifest.json               # AR Foundation 5.0.3
│
├── INTEGRATION_GUIDE.md            # Module integration timeline
└── README.md                       # This file
```

---

## ⚠️ Về Object Detection

**LAB_AR KHÔNG sử dụng ToyTrackingWrapper** (workspace code).

Thay vào đó, có 3 options:

### Option 1: Mock Detection (Đã implement - để test)
```csharp
// ObjectScanner.cs đã có mock detection
// Set useMockDetection = true trong Inspector
// Tự động detect objects sau 2 giây
```

### Option 2: Unity Barracuda (Recommended cho production)
```csharp
// Install: com.unity.barracuda
// Download YOLO/MobileNet .onnx model
// Feed camera texture vào model
```

### Option 3: External API
```csharp
// Google Vision API
// Azure Computer Vision
// Custom ML service
```

**Hiện tại**: Mock detection đang hoạt động, UI/workflow test được 100%.

---

## 👥 Phân công nhiệm vụ (Theo device availability)

### ✅ **QUAN TRỌNG**: Chia task dựa trên khả năng build & test

#### 🤖 **Android Team** (2 người - CÓ thiết bị Android để build)

| Member | Module | Lý do | Tài liệu |
|--------|--------|-------|----------|
| **Member 1 (Android)** | **AR Module** | CẦN test AR trên device thật | [README_AR.md](Scripts/AR_Module/README_AR.md) |
| **Member 2 (Android)** | **AI Module** | CẦN test camera + object detection | [README_AI.md](Scripts/AI_Module/README_AI.md) |

**Nhiệm vụ bổ sung**: Build APK cho iOS team test

#### 📱 **iOS Team** (2 người - KHÔNG có Mac, dùng Editor)

| Member | Module | Lý do | Tài liệu |
|--------|--------|-------|----------|
| **Member 3 (iOS)** | **Vehicle Module** | Test được trong Editor (physics) | [README_VEHICLE.md](Scripts/Vehicle_Module/README_VEHICLE.md) |
| **Member 4 (iOS)** | **Inventory Module** | Test được trong Editor (UI/logic) | [README_INVENTORY.md](Scripts/Inventory_Module/README_INVENTORY.md) |

**Nhiệm vụ bổ sung**: Test APK builds từ Android team

---

### 🔧 Workflow giữa Android & iOS Teams

```
DAY 1 (10h): Core Development
├── Morning (4h): Setup + Core features
│   ├── Android: AR Session, plane detection, object detection
│   └── iOS: UI panels, inventory system, car physics
│
├── Afternoon (5h): Feature complete
│   ├── Android: Placement, camera integration
│   └── iOS: Path building, car controls
│
└── End of Day: Build APK v0.1

DAY 2 (10h): Testing & Integration
├── Morning (4h): Bug fixes
│   ├── iOS: Test APK v0.1, report bugs
│   └── Android: Fix critical bugs
│
├── Afternoon (5h): Integration & Final
│   ├── All: Integrate 4 modules
│   ├── Android: Build APK v1.0 Final
│   └── All: Final testing & demo prep
│
└── End of Day: Production ready!
```

**⏱️ Timeline**: 
- 4 người × 2 ngày × 10h/ngày = 80 total hours
- Project estimate: ~40 hours
- **Result**: ✅ HOÀN TOÀN KHẢ THI với buffer time dư!

## 🚀 Quick Start

### 0. **MỞ UNITY** ✅
```
1. Mở Unity Hub
2. Add → Chọn folder: Assets/_Game/AR/LAB_AR/
3. Mở project
4. Scene tự động mở: Scenes/LABARScene.unity
```

**Nếu scene không tự mở**:
```
Project tab → Assets/_Game/AR/LAB_AR/Scenes/LABARScene.unity
→ Double click
```

### 1. Setup môi trường
Xem: [SETUP_GUIDE.md](Documentation/SETUP_GUIDE.md)

### 2. Setup Scene (QUAN TRỌNG!)
Xem: [Scenes/README.md](Scenes/README.md) - Hướng dẫn setup AR Session, Canvas, GameManager

### 3. Setup UI
Xem: [UI_SETUP_GUIDE.md](Documentation/UI_SETUP_GUIDE.md)

### 4. Integration
Xem: [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md)

---

## 📅 Timeline (2-DAY SPRINT)

### ⚡ Quick Facts:
- **Total time needed**: ~40 hours
- **Your capacity**: 4 người × 2 ngày × 10h = **80 hours**
- **Conclusion**: ✅ **HOÀN TOÀN KHẢ THI!** (gấp đôi thời gian cần)

### 📊 Hour Breakdown per Member:

| Member | Module | Hours | What to do |
|--------|--------|-------|------------|
| Member 1 (Android) | AR Module | 8h | Plane detection, Start/End spawn, placement |
| Member 2 (Android) | AI Module | 7h | Camera, object detection, ToyTrackingWrapper |
| Member 3 (iOS) | Vehicle Module | 4.5h | Car physics, controls, win/lose |
| Member 4 (iOS) | Inventory Module | 13h | UI panels, drag & drop, path building |

**Total individual work**: 32.5 hours  
**Integration work**: 6 hours (all together)  
**APK builds**: 1.5 hours (Android team)  
**Buffer time**: 40 hours (để xử lý bugs, polish)

### 🎯 Daily Plan:

**DAY 1** (10h): Core features → APK v0.1  
**DAY 2** (10h): Testing → Integration → APK v1.0 Final

Chi tiết: [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md) - 2-Day Sprint Schedule

---

## 🎓 Learning Outcomes
- Polish & bug fixing
- Build APK

## ⚙️ Dependencies

- Unity 2021.3+
- AR Foundation 5.0+
- ToyTrackingWrapper (Có sẵn)
- OpenCV for Unity
- UniTask
- DOTween

## 📝 Notes

- Scale chuẩn: 1 unit Unity = 1 mét thực tế
- Xe: 0.1 unit (10cm)
- Objects: 0.05-0.1 unit (5-10cm)
- FOV camera: 30-40 độ cho gameplay tốt nhất

## 🆘 Support

Nếu gặp vấn đề, kiểm tra:
1. README của module tương ứng
2. INTEGRATION_GUIDE.md
3. Code comments (TODO và NOTE)
