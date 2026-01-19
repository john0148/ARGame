# 🎒 Inventory Module - Object Management & Building System Documentation

## 👤 Assigned to: MEMBER C

## 📋 Nhiệm vụ tổng quan

Phát triển Inventory & Building system: **Scan objects → Add to inventory → Drag & drop to AR world → Build path from Start to End**

## 🎯 Mục tiêu

- ✅ Receive scanned objects from AI Lead
- ✅ Add objects to inventory UI (ScrollView)
- ✅ Drag & drop objects from inventory
- ✅ Place objects on AR plane using raycasts
- ✅ Detect complete path (Start → Objects → End)
- ✅ Enable GO button khi path hoàn thành
- ✅ Start car khi player click GO

---

## 📂 Files cần làm việc

### Scripts
- `Scripts/Inventory_Module/InventoryManager.cs` (Main script - đã tạo)
- `Scripts/Inventory_Module/ScannedObjectSlot.cs` (UI slot - included in InventoryManager.cs)

### UI Components (Xem UI_SETUP_GUIDE.md)
- MiddlePanel/InventoryScrollView
- ScanOverlay/ScanButton
- BottomPanel/GOButton

### Prefabs (Cần tạo - see below)
- Cup prefab
- Book prefab
- Bottle prefab
- Phone prefab
- Keyboard prefab

---

## 🔧 Setup trong Unity

### 1. Create Object Prefabs (5 objects)

#### Cup Prefab
```
1. Create 3D Object → Cylinder
   Name: Cup
   Scale: (0.15, 0.2, 0.15) // Small cup size
   
2. Add Material:
   Create → Material → "CupMaterial"
   Color: White or Beige
   Assign to Cup
   
3. Add Collider:
   Add Component → Mesh Collider
   Convex: ✓ (checked - for physics)
   Is Trigger: ☐ (unchecked)
   
4. Add Tag:
   Inspector → Tag → Add Tag... → "BuildingObject"
   Assign to Cup
   
5. Save as Prefab:
   Drag Cup → Assets/_Game/AR/LAB_AR/Prefabs/Cup.prefab
   Delete from Hierarchy
```

#### Book Prefab
```
1. Create 3D Object → Cube
   Name: Book
   Scale: (0.3, 0.05, 0.4) // Thin rectangle
   
2. Material: Brown or Red
3. Mesh Collider (Convex ✓)
4. Tag: "BuildingObject"
5. Save as: Book.prefab
```

#### Bottle Prefab
```
1. Create 3D Object → Capsule
   Name: Bottle
   Scale: (0.1, 0.3, 0.1) // Tall thin
   
2. Material: Blue (water bottle)
3. Mesh Collider (Convex ✓)
4. Tag: "BuildingObject"
5. Save as: Bottle.prefab
```

#### Phone Prefab
```
1. Create 3D Object → Cube
   Name: Phone
   Scale: (0.15, 0.01, 0.25) // Thin rectangle
   
2. Material: Black
3. Mesh Collider (Convex ✓)
4. Tag: "BuildingObject"
5. Save as: Phone.prefab
```

#### Keyboard Prefab
```
1. Create 3D Object → Cube
   Name: Keyboard
   Scale: (0.45, 0.03, 0.15) // Wide flat
   
2. Material: Gray
3. Mesh Collider (Convex ✓)
4. Tag: "BuildingObject"
5. Save as: Keyboard.prefab
```

**Important**: All prefabs cần:
- Mesh Collider (Convex ✓) - for car collision
- Tag "BuildingObject" - for path detection
- Realistic scale (1 unit = 1 meter in AR)

### 2. Setup InventoryManager GameObject

```
Hierarchy:
=== MANAGERS ===
└── InventoryManager (Empty GameObject)
    → Add Component: InventoryManager.cs
```

### 3. Assign References trong Inspector

#### UI References - MEMBER C
```
Inventory ScrollView: Canvas/MiddlePanel/InventoryScrollView
Scroll Content: InventoryScrollView/Viewport/Content
Slot Prefab: (Create - see below)
GO Button: Canvas/BottomPanel/GOButton
Scan Button: Canvas/ScanOverlay/ScanButton
```

#### Object Prefabs - MEMBER C
```
Cup Prefab: Prefabs/Cup.prefab
Book Prefab: Prefabs/Book.prefab
Bottle Prefab: Prefabs/Bottle.prefab
Phone Prefab: Prefabs/Phone.prefab
Keyboard Prefab: Prefabs/Keyboard.prefab
```

#### Manager References - MEMBER C
```
Object Scanner: ObjectScanner (from AI Lead)
AR Game Manager: ARGameManager (from Member A)
Car Controller: Car GameObject (from Member B)
```

#### Settings - MEMBER C
```
Ghost Material: (Create - see below)
Max Inventory Slots: 10
Min Path Length: 3 (minimum objects to build path)
```

### 4. Create Inventory Slot Prefab

```
1. Create UI → Image (in Canvas temporarily)
   Name: InventorySlot
   
2. Layout:
   - Width: 100
   - Height: 100
   - Background: Dark gray color
   
3. Add child:
   InventorySlot → UI → Image "ObjectIcon"
   - Stretch to parent (RectTransform anchors to corners)
   - Leave Source Image empty (will be set at runtime)
   
4. Add child:
   InventorySlot → UI → Text - TextMeshPro "CountText"
   - Position: Bottom-right corner
   - Text: "x1" (default)
   - Font Size: 24
   
5. Add components to InventorySlot:
   - Add Component → ScannedObjectSlot.cs (from InventoryManager.cs file)
   - Add Component → Event Trigger
   
6. Save as Prefab:
   Drag InventorySlot → Assets/_Game/AR/LAB_AR/Prefabs/InventorySlot.prefab
   Delete from Canvas
```

### 5. Create Ghost Material (For drag preview)

```
Create → Material → "GhostMaterial"

Settings:
Shader: Standard
Rendering Mode: Transparent
Albedo: White
Metallic: 0
Smoothness: 0.5
Alpha: 128 (semi-transparent)

Assign to InventoryManager → Ghost Material
```

---

## 💻 Code Implementation Guide

### TODO List (Theo thứ tự ưu tiên)

#### ✅ TODO 1: Add Object to Inventory

```csharp
public void AddScannedObject(string objectName)
{
    // Convert object name to prefab
    GameObject prefab = GetPrefabByName(objectName);
    
    if (prefab == null)
    {
        Debug.LogWarning($"No prefab found for {objectName}");
        return;
    }
    
    // Check if already in inventory
    ScannedObjectData existing = scannedObjects.Find(obj => obj.objectName == objectName);
    
    if (existing != null)
    {
        // Increase count
        existing.count++;
        UpdateInventoryUI();
    }
    else
    {
        // Add new
        ScannedObjectData newData = new ScannedObjectData
        {
            objectName = objectName,
            prefab = prefab,
            count = 1
        };
        scannedObjects.Add(newData);
        CreateInventorySlot(newData);
    }
    
    Debug.Log($"Added {objectName} to inventory. Total: {existing?.count ?? 1}");
}

GameObject GetPrefabByName(string name)
{
    // Map names to prefabs
    switch (name.ToLower())
    {
        case "cup": return cupPrefab;
        case "book": return bookPrefab;
        case "bottle": return bottlePrefab;
        case "phone": return phonePrefab;
        case "keyboard": return keyboardPrefab;
        default: return null;
    }
}
```

**Called by AI Lead**: `ObjectScanner.OnObjectDetected() → InventoryManager.AddScannedObject("cup")`

**Test**:
- Manually call: `inventoryManager.AddScannedObject("cup");`
- Check inventory UI → New slot appears with cup icon
- Call again → Count increases to "x2"

#### ✅ TODO 2: Create Inventory Slot UI

```csharp
void CreateInventorySlot(ScannedObjectData objectData)
{
    if (slotPrefab == null || scrollContent == null)
    {
        Debug.LogError("Slot prefab or scroll content not assigned!");
        return;
    }
    
    // Instantiate slot
    GameObject slotObj = Instantiate(slotPrefab, scrollContent);
    ScannedObjectSlot slot = slotObj.GetComponent<ScannedObjectSlot>();
    
    if (slot == null)
    {
        Debug.LogError("Slot prefab missing ScannedObjectSlot component!");
        return;
    }
    
    // Initialize slot
    slot.Initialize(objectData, this);
    
    // Store reference
    objectData.uiSlot = slot;
}

void UpdateInventoryUI()
{
    // Update all slot counts
    foreach (var data in scannedObjects)
    {
        if (data.uiSlot != null)
        {
            data.uiSlot.UpdateCount(data.count);
        }
    }
}
```

**Test**:
- Add 3 different objects
- Inventory ScrollView should show 3 slots
- Each slot shows correct icon and count

#### ✅ TODO 3: Implement Drag & Drop

```csharp
// In ScannedObjectSlot.cs (nested class or separate file)

public void OnBeginDrag(PointerEventData eventData)
{
    if (objectData.count <= 0)
        return; // No objects to drag
    
    Debug.Log($"Started dragging {objectData.objectName}");
    
    // Notify manager
    inventoryManager.OnSlotBeginDrag(this, eventData);
}

public void OnDrag(PointerEventData eventData)
{
    // Update ghost position
    inventoryManager.OnSlotDrag(eventData);
}

public void OnEndDrag(PointerEventData eventData)
{
    Debug.Log($"Ended dragging {objectData.objectName}");
    
    // Try to place object
    inventoryManager.OnSlotEndDrag(eventData);
}

// In InventoryManager.cs

public void OnSlotBeginDrag(ScannedObjectSlot slot, PointerEventData eventData)
{
    currentDraggingSlot = slot;
    
    // Create ghost preview in AR
    if (slot.objectData.prefab != null)
    {
        ghostObject = Instantiate(slot.objectData.prefab);
        ghostObject.name = "Ghost_" + slot.objectData.objectName;
        
        // Apply ghost material
        if (ghostMaterial != null)
        {
            Renderer renderer = ghostObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = ghostMaterial;
            }
        }
        
        // Disable collider (ghost shouldn't collide)
        Collider col = ghostObject.GetComponent<Collider>();
        if (col != null)
            col.enabled = false;
    }
}

public void OnSlotDrag(PointerEventData eventData)
{
    if (ghostObject == null)
        return;
    
    // Raycast to AR plane
    Vector3 worldPosition;
    if (arGameManager.TryPlaceObjectOnPlane(eventData.position, out worldPosition))
    {
        // Move ghost to raycast position
        ghostObject.transform.position = worldPosition;
        isValidPlacement = true;
    }
    else
    {
        // Hide ghost if not on plane
        ghostObject.SetActive(false);
        isValidPlacement = false;
    }
}

public void OnSlotEndDrag(PointerEventData eventData)
{
    if (ghostObject != null)
    {
        Destroy(ghostObject);
        ghostObject = null;
    }
    
    if (!isValidPlacement)
    {
        Debug.Log("Invalid placement - not on AR plane");
        return;
    }
    
    // Place real object
    Vector3 worldPosition;
    if (arGameManager.TryPlaceObjectOnPlane(eventData.position, out worldPosition))
    {
        PlaceObjectInWorld(currentDraggingSlot.objectData, worldPosition);
    }
    
    currentDraggingSlot = null;
}
```

**Setup Event Trigger on Slot Prefab**:
```
InventorySlot → Event Trigger component:

Add Events:
- Begin Drag → ScannedObjectSlot.OnBeginDrag
- Drag → ScannedObjectSlot.OnDrag
- End Drag → ScannedObjectSlot.OnEndDrag
```

**Test**:
- Drag slot → Ghost object appears in AR
- Move finger → Ghost follows AR plane
- Release → Real object placed
- Count decreases: "x3" → "x2"

#### ✅ TODO 4: Place Object in AR World

```csharp
void PlaceObjectInWorld(ScannedObjectData objectData, Vector3 position)
{
    if (objectData.prefab == null)
        return;
    
    // Instantiate real object
    GameObject placedObject = Instantiate(objectData.prefab, position, Quaternion.identity);
    placedObject.name = objectData.objectName + "_Placed";
    
    // Enable collider (for car collision)
    Collider col = placedObject.GetComponent<Collider>();
    if (col != null)
        col.enabled = true;
    
    // Add to placed objects list
    placedObjects.Add(placedObject);
    
    // Decrease inventory count
    objectData.count--;
    if (objectData.count <= 0)
    {
        // Remove from inventory
        scannedObjects.Remove(objectData);
        if (objectData.uiSlot != null)
        {
            Destroy(objectData.uiSlot.gameObject);
        }
    }
    else
    {
        UpdateInventoryUI();
    }
    
    Debug.Log($"Placed {objectData.objectName} at {position}");
    
    // Check if path is complete
    CheckPathCompletion();
}
```

**Test**:
- Place 3 objects in AR
- Objects should have colliders (car can hit them)
- Objects positioned correctly on AR plane
- Inventory count updates

#### ✅ TODO 5: Detect Path Completion

```csharp
void CheckPathCompletion()
{
    // Simple check: có đủ objects không?
    if (placedObjects.Count < minPathLength)
    {
        Debug.Log($"Need {minPathLength - placedObjects.Count} more objects");
        return;
    }
    
    // Advanced check: Objects tạo thành path từ Start → End?
    // (Optional - có thể skip nếu quá phức tạp)
    
    // For now, simple check: đủ số lượng = can start
    OnPathCompleted();
}

void OnPathCompleted()
{
    if (isPathComplete)
        return;
    
    isPathComplete = true;
    
    Debug.Log("Path completed! GO button enabled.");
    
    // Enable GO button
    if (goButton != null)
    {
        goButton.interactable = true;
        
        // Visual feedback
        ColorBlock colors = goButton.colors;
        colors.normalColor = Color.green;
        goButton.colors = colors;
    }
}
```

**Advanced Path Detection** (Optional - nếu có thời gian):
```csharp
bool IsPathConnected(Vector3 startPos, Vector3 endPos, List<GameObject> objects)
{
    // Use pathfinding (A*) to check if can reach End from Start
    // via placed objects
    
    // Simplified: Check if objects are placed between Start and End
    float pathDistance = Vector3.Distance(startPos, endPos);
    
    int objectsInPath = 0;
    foreach (var obj in objects)
    {
        float distToStart = Vector3.Distance(obj.transform.position, startPos);
        float distToEnd = Vector3.Distance(obj.transform.position, endPos);
        
        // Object is "between" Start and End
        if (distToStart < pathDistance && distToEnd < pathDistance)
        {
            objectsInPath++;
        }
    }
    
    return objectsInPath >= minPathLength;
}
```

**Test**:
- Place 0 objects → GO button disabled (gray)
- Place 3 objects → GO button enabled (green)
- Console: "Path completed!"

#### ✅ TODO 6: Start Game on GO Button

```csharp
public void OnGoButtonClicked()
{
    if (!isPathComplete)
    {
        Debug.Log("Path not complete yet!");
        return;
    }
    
    Debug.Log("Starting game...");
    
    // Get Start and End positions from AR Manager
    Vector3 startPos = arGameManager.GetStartPointPosition();
    Vector3 endPos = arGameManager.GetEndPointPosition();
    
    // Start car (Member B's method)
    carController.StartGame(startPos, endPos);
    
    // Hide inventory UI
    if (inventoryScrollView != null)
        inventoryScrollView.SetActive(false);
    
    // Disable scan button
    if (scanButton != null)
        scanButton.interactable = false;
    
    // Disable GO button
    goButton.interactable = false;
    
    Debug.Log("Game started! Drive to End Point.");
}
```

**Connect to UI**:
```
GO Button → OnClick() → InventoryManager.OnGoButtonClicked()
```

**Test**:
- Complete path → Click GO
- Car spawns at Start Point
- Car faces End Point
- Inventory UI hides
- Car controls become active

#### ✅ TODO 7: Scan Button Integration

```csharp
public void OnScanButtonClicked()
{
    // Delegate to AI Lead's ObjectScanner
    if (objectScanner != null)
    {
        objectScanner.StartScanning();
    }
    else
    {
        Debug.LogError("ObjectScanner not assigned!");
    }
}
```

**Connect to UI**:
```
Scan Button → OnClick() → InventoryManager.OnScanButtonClicked()
```

This links UI to AI module.

---

## 📊 Testing Checklist

### Inventory UI Tests
- [ ] Add object → New slot appears
- [ ] Add same object → Count increases
- [ ] Inventory shows up to 10 slots (max)
- [ ] ScrollView scrolls when >5 objects

### Drag & Drop Tests
- [ ] Drag slot → Ghost object appears
- [ ] Move finger → Ghost follows plane
- [ ] Drag off-plane → Ghost hides
- [ ] Release on plane → Real object placed
- [ ] Release off-plane → Nothing placed

### Object Placement Tests
- [ ] Objects positioned on AR plane
- [ ] Objects have colliders enabled
- [ ] Objects stay in world (not moving)
- [ ] Multiple objects can be placed
- [ ] Inventory count decreases correctly

### Path Completion Tests
- [ ] 0-2 objects → GO button disabled
- [ ] 3+ objects → GO button enabled
- [ ] GO button turns green when enabled
- [ ] Console logs "Path completed!"

### Game Start Tests
- [ ] Click GO → Car spawns
- [ ] Inventory UI hides
- [ ] Scan button disabled
- [ ] Car controls work

### Integration Tests
- [ ] AI Lead scans object → Added to inventory
- [ ] Place objects → AR Manager raycasts work
- [ ] Click GO → Car Controller starts

---

## 🐛 Common Issues & Solutions

### Issue 1: "Drag not working"
**Solution**:
```
1. Check Event Trigger on InventorySlot prefab:
   - Begin Drag ✓
   - Drag ✓
   - End Drag ✓
   
2. Check Canvas:
   - Graphic Raycaster component exists
   
3. Check EventSystem:
   - Exists in scene (auto-created with Canvas)
```

### Issue 2: "Ghost object not appearing"
**Solution**:
```csharp
public void OnSlotBeginDrag(...)
{
    // ADD DEBUG:
    Debug.Log($"Creating ghost for {slot.objectData.objectName}");
    
    ghostObject = Instantiate(slot.objectData.prefab);
    
    if (ghostObject == null)
    {
        Debug.LogError("Failed to instantiate ghost!");
        return;
    }
    
    Debug.Log($"Ghost created: {ghostObject.name}");
}
```

Check:
- Prefab assigned in Inspector
- Ghost Material assigned
- Ghost object in Hierarchy during drag

### Issue 3: "Objects placed underground"
**Solution**:
```csharp
void PlaceObjectInWorld(...)
{
    // ADD HEIGHT OFFSET:
    Vector3 adjustedPosition = position + Vector3.up * 0.5f; // 0.5m above plane
    
    GameObject placedObject = Instantiate(objectData.prefab, adjustedPosition, Quaternion.identity);
}
```

Or adjust prefab pivot point in modeling software.

### Issue 4: "GO button never enables"
**Solution**:
```csharp
void CheckPathCompletion()
{
    // ADD DEBUG:
    Debug.Log($"Placed objects: {placedObjects.Count}, Min required: {minPathLength}");
    
    if (placedObjects.Count >= minPathLength)
    {
        Debug.Log("Calling OnPathCompleted");
        OnPathCompleted();
    }
}

void OnPathCompleted()
{
    // ADD DEBUG:
    Debug.Log($"GO Button: {(goButton != null ? "Found" : "NULL")}");
    Debug.Log($"GO Button interactable: {goButton?.interactable}");
}
```

Check:
- GO Button reference assigned
- Min Path Length = 3 (reasonable)
- CheckPathCompletion() is called

---

## 📚 Reference Code Examples

### Example từ Workspace: NatoonsItem.cs

```
Location: Assets/_Game/AR/Pokemon/Scripts/NatoonsItem.cs

Key patterns:
- Item data structure: Line 10-30
- Inventory management: Line 50-100
```

**Simplified pattern**:
```csharp
[System.Serializable]
public class ItemData
{
    public string itemName;
    public GameObject prefab;
    public int count;
}

List<ItemData> inventory = new List<ItemData>();

void AddItem(string name, GameObject prefab)
{
    ItemData existing = inventory.Find(item => item.itemName == name);
    
    if (existing != null)
    {
        existing.count++;
    }
    else
    {
        inventory.Add(new ItemData { itemName = name, prefab = prefab, count = 1 });
    }
}
```

### Drag & Drop Reference

```
Unity Docs: IBeginDragHandler, IDragHandler, IEndDragHandler
https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/SupportedEvents.html
```

**Standard pattern**:
```csharp
using UnityEngine.EventSystems;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Start drag
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // Update position
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        // Finish drag, check drop position
    }
}
```

---

## ⏱️ Timeline ước tính

| Task | Time | Status |
|------|------|--------|
| Create 5 object prefabs | 1h | ⬜ |
| Create InventorySlot prefab | 30min | ⬜ |
| Create Ghost Material | 15min | ⬜ |
| TODO 1: Add to inventory | 1h | ⬜ |
| TODO 2: Create UI slots | 1h | ⬜ |
| TODO 3: Drag & drop | 3h | ⬜ |
| TODO 4: Place objects | 1.5h | ⬜ |
| TODO 5: Path detection | 2h | ⬜ |
| TODO 6: Start game | 1h | ⬜ |
| TODO 7: Scan button | 30min | ⬜ |
| Testing & Debug | 1.5h | ⬜ |
| **TOTAL** | **13h** | ⬜ |

**NOTE**: Module C là nhiều nhất vì involve UI, AR, và integration với cả 3 members khác.

---

## 🎓 Learning Resources

### Unity UI
- ScrollView: https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/script-ScrollRect.html
- Event Trigger: https://docs.unity3d.com/Packages/com.unity.ugui@1.0/manual/script-EventTrigger.html

### Drag & Drop
- Tutorial: "Unity Drag and Drop UI Tutorial" (YouTube)
- Docs: IPointerHandler interfaces

### AR Placement
- Already handled by Member A's ARGameManager.TryPlaceObjectOnPlane()
- Just call that method with touch position

---

## ✅ Definition of Done

Module hoàn thành khi:
- [ ] 5 object prefabs created (Cup, Book, Bottle, Phone, Keyboard)
- [ ] InventorySlot prefab with ScannedObjectSlot script
- [ ] Ghost Material created
- [ ] AddScannedObject() receives from AI Lead
- [ ] Inventory UI updates dynamically
- [ ] Drag & drop works smoothly
- [ ] Objects placed on AR plane correctly
- [ ] Path completion detected (3+ objects)
- [ ] GO button enables when path complete
- [ ] Click GO → Car starts game
- [ ] Scan button calls ObjectScanner
- [ ] All integrations working with other modules
- [ ] Code có comments đầy đủ

---

## 🔗 Integration Points

### With AI Lead (AI Module)
```csharp
// AI Lead calls this method khi scan xong
InventoryManager.AddScannedObject(string objectName)

// Example:
objectScanner.OnObjectDetected("cup");
// → InventoryManager.AddScannedObject("cup");
```

### With Member A (AR Module)
```csharp
// Member C calls this method khi drag object
bool success = arGameManager.TryPlaceObjectOnPlane(screenPosition, out worldPosition);

// Also get Start/End positions:
Vector3 start = arGameManager.GetStartPointPosition();
Vector3 end = arGameManager.GetEndPointPosition();
```

### With Member B (Vehicle Module)
```csharp
// Member C calls this method khi click GO
carController.StartGame(startPosition, endPosition);
```

---

## 🆘 Need Help?

Nếu gặp vấn đề:
1. Check all references assigned in Inspector
2. Verify Event Trigger setup on InventorySlot
3. Test drag & drop in Editor first (with mouse)
4. Use Debug.Log extensively for each step
5. Check Console for null reference errors
6. Ask team members for integration help
7. Reference NatoonsItem.cs for inventory patterns

**Most complex part**: Drag & drop integration with AR raycasts. Take time to test this thoroughly!
