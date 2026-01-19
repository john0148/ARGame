# 📱 Device Testing Workflow (Android + iOS Team)

## 🎯 Vấn đề

Team có **2 người có Android device** (có thể build & test AR) và **2 người có iOS device nhưng KHÔNG có Mac** (không thể build).

AR development **BẮT BUỘC phải test trên thiết bị thật** vì:
- AR Foundation không chạy trong Unity Editor
- Camera tracking chỉ hoạt động trên device
- Plane detection cần sensors thật

---

## ✅ Giải pháp: Phân chia theo khả năng test

### 🤖 Android Team → AR-Heavy Modules

**Member 1 (Android)**: AR Module
- **Lý do**: AR Foundation CẦN device testing
- **Work**: Plane detection, Start/End spawning, ARRaycast
- **Test**: Trực tiếp trên Android device

**Member 2 (Android)**: AI Module  
- **Lý do**: Object detection CẦN camera thật
- **Work**: ToyTrackingWrapper, camera feed, classification
- **Test**: Trực tiếp trên Android device

### 📱 iOS Team → Editor-Friendly Modules

**Member 3 (iOS)**: Vehicle Module
- **Lý do**: Physics có thể test trong Unity Editor
- **Work**: Rigidbody car, controls, collisions
- **Test**: Unity Editor (90%) + APK from Android team (10%)

**Member 4 (iOS)**: Inventory Module
- **Lý do**: UI/Logic test 100% trong Editor
- **Work**: UI panels, drag & drop, path building
- **Test**: Unity Editor (100%)

---

## 🔄 Daily Workflow

### Day 1-2: Independent Development

**Android Team**:
```
Morning:
├── Member 1: Setup ARPlaneManager, ARRaycastManager
└── Member 2: Setup ToyTrackingWrapper, camera permissions

Afternoon:
├── Member 1: Implement plane visualization
└── Member 2: Test object detection với real objects

Testing: Trên Android device riêng
```

**iOS Team**:
```
Morning:
├── Member 3: Setup CarController Rigidbody
└── Member 4: Setup UI panels (Top/Right/Center/Bottom)

Afternoon:
├── Member 3: Implement car physics
└── Member 4: Implement InventorySlot drag & drop

Testing: Unity Editor Play Mode
```

---

### Day 3: First Build & Handoff

**Android Team** (End of Day):
```bash
# Member 1 hoặc Member 2 build APK
1. File → Build Settings → Android
2. Build APK: LAB_AR_v0.1.apk
3. Upload lên Google Drive / Discord
4. Tag iOS team: "@iOS Team - APK v0.1 ready for testing"
```

**APK Checklist**:
- ✅ AR permissions (Camera, AR)
- ✅ All 4 modules included
- ✅ Test scene in Build Settings
- ✅ Orientation: Portrait

---

### Day 4: iOS Team Testing

**iOS Team** (cài APK lên Android device của họ nếu có, hoặc xin mượn):

**Testing Checklist**:
```
1. Launch app
   ├── Does tutorial show? (Member 4's UI)
   └── Does camera open? (Member 2's AI)

2. Scan object (cup, book, phone, keyboard, bottle)
   ├── Does ToyTrackingWrapper detect? (Member 2)
   └── Does inventory UI update? (Member 4)

3. Move phone to detect plane
   ├── Does grid appear? (Member 1)
   └── Can place Start point? (Member 1)

4. Build path & spawn car
   ├── Does car appear? (Member 3 + Member 1)
   └── Can control car? (Member 3)
```

**Bug Report Template** (GitHub Issues):
```markdown
**Module**: [AI / AR / Vehicle / Inventory]
**Assigned to**: @Member_X
**Severity**: [Critical / High / Medium / Low]

**Steps to Reproduce**:
1. 
2. 
3. 

**Expected**: ...
**Actual**: ...

**Screenshot/Video**: (attached)
```

---

### Day 5: Bug Fixes

**Android Team**:
```
Morning:
├── Review GitHub Issues
├── Prioritize Critical/High bugs
└── Fix AR/AI bugs

Afternoon:
└── Build APK v0.2
```

**iOS Team**:
```
Morning:
├── Fix Vehicle/Inventory bugs from own testing
└── Update UI based on feedback

Afternoon:
└── Test APK v0.2 when ready
```

---

### Day 6: Integration

**Android Team**:
```
├── Integrate all modules
├── Test end-to-end flow on device
└── Build APK v0.3 (near-final)
```

**iOS Team**:
```
├── Intensive testing of APK v0.3
├── Edge cases (what if scan fails? path too short?)
└── Report final bugs
```

---

### Day 7: Final Build

**Android Team**:
```
Morning:
├── Fix final bugs
└── Build APK v1.0 Final

Afternoon:
└── All 4 members test together
```

---

## 🛠️ Tools & Tips

### 1. **Shared Google Drive Folder**
```
LAB_AR_Builds/
├── APK/
│   ├── LAB_AR_v0.1.apk
│   ├── LAB_AR_v0.2.apk
│   └── LAB_AR_v1.0.apk
├── Screenshots/
└── Bug_Reports/
```

### 2. **Screen Recording cho iOS Team**
iOS team có thể dùng **scrcpy** (mirroring Android qua USB):
```bash
# Install scrcpy
scrcpy

# iOS members có thể stream Android device của bạn
scrcpy --tcpip=192.168.1.X
```

### 3. **Unity Remote** (Phụ trợ - KHÔNG thay thế device testing)
- iOS team CÓ THỂ dùng Unity Remote để test physics/UI
- NHƯNG không test được AR (AR Foundation không support Unity Remote)

### 4. **Git Branch Strategy**
```
main
├── feature/ar-module (Member 1)
├── feature/ai-module (Member 2)
├── feature/vehicle-module (Member 3)
└── feature/inventory-module (Member 4)
```

---

## 🚨 Common Issues & Solutions

### Issue 1: "iOS team không test được AR"
**Solution**: 
- Android team build APK sớm (Day 3)
- iOS team test trên Android device mượn, hoặc remote test qua screen share

### Issue 2: "Conflicts khi merge"
**Solution**:
- Modules độc lập → ít conflict
- Daily sync: Pull `main` trước khi commit
- Integration person: Member 1 (AR) làm integration lead

### Issue 3: "Build APK mất nhiều thời gian"
**Solution**:
- Export .gradle cache lần đầu
- Incremental builds: ~5-10 phút thay vì 40 phút
- Development Build (faster) cho testing, Release Build cho final

---

## 📊 Testing Coverage

| Module | Editor Test | Device Test | Owner |
|--------|-------------|-------------|-------|
| **AI** | ⚠️ Partial (UI only) | ✅ Full | Member 2 (Android) |
| **AR** | ❌ Cannot test | ✅ Full | Member 1 (Android) |
| **Vehicle** | ✅ 90% (physics) | ✅ 10% (AR integration) | Member 3 (iOS) |
| **Inventory** | ✅ 100% (UI/logic) | ✅ Validation | Member 4 (iOS) |

---

## 🎯 Success Criteria

✅ **By End of Week**:
- [ ] Android Team built 3 APK versions (v0.1, v0.2, v1.0)
- [ ] iOS Team tested each APK, reported bugs
- [ ] All modules integrated successfully
- [ ] End-to-end flow works: Scan → Build path → Drive car → Win/Lose
- [ ] All 4 members contributed equally (~10 hours each)

---

## 📞 Daily Sync (15 phút mỗi ngày)

**Agenda**:
1. **Android Team**: AR/AI progress, blockers
2. **iOS Team**: Vehicle/Inventory progress, testing feedback
3. **Today's Goal**: Ai build APK? Ai test?
4. **Blockers**: Cần hỗ trợ gì?

**Time**: End of day (5:00 PM)

---

## 🎓 Learning Outcomes

Sau lab này, iOS team (không build được) vẫn học được:
- ✅ Unity physics & Rigidbody
- ✅ UI system & Event Triggers
- ✅ C# scripting patterns
- ✅ Testing & QA workflow
- ✅ Git collaboration
- ⚠️ AR Foundation (concept only, qua testing)

Android team học thêm:
- ✅ AR Foundation deep dive
- ✅ Object detection với ML
- ✅ Build & deployment
- ✅ Performance optimization

---

**Kết luận**: Team vẫn hoàn thành lab hiệu quả dù không đều có device. Key là **phân chia task thông minh** và **build APK sớm & thường xuyên**.
