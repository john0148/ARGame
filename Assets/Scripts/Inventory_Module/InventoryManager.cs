// using UnityEngine;
// using UnityEngine.UI;
// using UnityEngine.EventSystems;
// using System.Collections.Generic;
// using TMPro;

// namespace LabAR.Inventory
// {
//     /// <summary>
//     /// [MEMBER C MODULE]
//     /// Quản lý inventory: Lưu trữ scanned objects, Drag & Drop, Building system
//     /// </summary>
//     public class InventoryManager : MonoBehaviour
//     {
//         #region Singleton
//         public static InventoryManager Instance { get; private set; }
//         #endregion

//         #region UI References - MEMBER C FILL THIS
//         [Header("UI References - MEMBER C")]
//         [SerializeField] private Transform inventoryContent; // ScrollView Content
//         [SerializeField] private GameObject inventorySlotPrefab;
//         [SerializeField] private Button goButton;
//         #endregion

//         #region Prefab Mapping - MEMBER C CONFIGURE
//         [Header("3D Prefabs Mapping - MEMBER C")]
//         [SerializeField] private GameObject cupPrefab;
//         [SerializeField] private GameObject bookPrefab;
//         [SerializeField] private GameObject bottlePrefab;
//         [SerializeField] private GameObject phonePrefab;
//         [SerializeField] private GameObject keyboardPrefab;
//         #endregion

//         #region Sprite Mapping - MEMBER C CONFIGURE
//         [Header("Icon Sprites - MEMBER C")]
//         [SerializeField] private Sprite cupIcon;
//         [SerializeField] private Sprite bookIcon;
//         [SerializeField] private Sprite bottleIcon;
//         [SerializeField] private Sprite phoneIcon;
//         [SerializeField] private Sprite keyboardIcon;
//         #endregion

//         #region Building Settings
//         [Header("Building Settings - MEMBER C")]
//         [SerializeField] private Material ghostMaterial; // Material cho preview
//         [SerializeField] private float placementHeight = 0.05f; // Độ cao đặt vật
//         #endregion

//         #region Private Variables
//         private Dictionary<string, GameObject> prefabMap = new Dictionary<string, GameObject>();
//         private Dictionary<string, Sprite> iconMap = new Dictionary<string, Sprite>();
//         private List<GameObject> placedObjects = new List<GameObject>();
//         private GameObject currentGhostObject;
//         private bool isDragging = false;
//         #endregion

//         #region Unity Lifecycle
//         void Awake()
//         {
//             if (Instance == null)
//                 Instance = this;
//             else
//                 Destroy(gameObject);
//         }

//         void Start()
//         {
//             InitializeInventory();
//             SetupGoButton();
//         }

//         void Update()
//         {
//             if (isDragging)
//             {
//                 UpdateGhostPosition();
//             }
//         }
//         #endregion

//         #region Initialization
//         void InitializeInventory()
//         {
//             // TODO [MEMBER C]: Map object names to prefabs
//             prefabMap.Add("cup", cupPrefab);
//             prefabMap.Add("book", bookPrefab);
//             prefabMap.Add("bottle", bottlePrefab);
//             prefabMap.Add("cell phone", phonePrefab);
//             prefabMap.Add("keyboard", keyboardPrefab);

//             // TODO [MEMBER C]: Map object names to icons
//             iconMap.Add("cup", cupIcon);
//             iconMap.Add("book", bookIcon);
//             iconMap.Add("bottle", bottleIcon);
//             iconMap.Add("cell phone", phoneIcon);
//             iconMap.Add("keyboard", keyboardIcon);

//             Debug.Log("[InventoryManager] Initialized with 5 objects");

//             // TODO [MEMBER C]: Verify mappings
//             foreach (var kvp in prefabMap)
//             {
//                 if (kvp.Value == null)
//                     Debug.LogWarning($"[MEMBER C]: Prefab for {kvp.Key} not assigned!");
//             }
//         }

//         void SetupGoButton()
//         {
//             // TODO [MEMBER C]: Setup GO button
//             if (goButton != null)
//             {
//                 goButton.onClick.AddListener(OnGoButtonClicked);
//                 goButton.interactable = false; // Disable until objects placed
//             }
//             else
//             {
//                 Debug.LogError("[MEMBER C]: GO button not assigned!");
//             }
//         }
//         #endregion

//         #region Add Scanned Object
//         public void AddScannedObject(string objectName)
//         {
//             // TODO [MEMBER C]: Called by ObjectScanner when object detected
//             Debug.Log($"[InventoryManager] Adding {objectName} to inventory");

//             // TODO [MEMBER C]: Verify object is supported
//             if (!prefabMap.ContainsKey(objectName))
//             {
//                 Debug.LogWarning($"[MEMBER C]: {objectName} not in prefab map!");
//                 return;
//             }

//             // TODO [MEMBER C]: Create UI slot
//             CreateInventorySlot(objectName);

//             // TODO [MEMBER C]: Enable GO button if enough objects
//             UpdateGoButtonState();
//         }

//         void CreateInventorySlot(string objectName)
//         {
//             // TODO [MEMBER C]: Instantiate slot from prefab
//             if (inventorySlotPrefab == null)
//             {
//                 Debug.LogError("[MEMBER C]: Inventory slot prefab not assigned!");
//                 return;
//             }

//             GameObject slot = Instantiate(inventorySlotPrefab, inventoryContent);
            
//             // TODO [MEMBER C]: Setup slot data
//             ScannedObjectSlot slotScript = slot.GetComponent<ScannedObjectSlot>();
//             if (slotScript == null)
//             {
//                 slotScript = slot.AddComponent<ScannedObjectSlot>();
//             }

//             // TODO [MEMBER C]: Set icon and name
//             Image iconImage = slot.transform.Find("ObjectIcon")?.GetComponent<Image>();
//             if (iconImage != null && iconMap.ContainsKey(objectName))
//             {
//                 iconImage.sprite = iconMap[objectName];
//             }

//             TextMeshProUGUI nameText = slot.transform.Find("ObjectNameText")?.GetComponent<TextMeshProUGUI>();
//             if (nameText != null)
//             {
//                 nameText.text = objectName.ToUpper();
//             }

//             // TODO [MEMBER C]: Setup drag handler
//             slotScript.Initialize(objectName, prefabMap[objectName], this);

//             Debug.Log($"[InventoryManager] Created slot for {objectName}");
//         }
//         #endregion

//         #region Drag & Drop System
//         public void OnBeginDrag(string objectName, GameObject prefab)
//         {
//             // TODO [MEMBER C]: Start dragging
//             Debug.Log($"[InventoryManager] Begin drag: {objectName}");
            
//             isDragging = true;

//             // TODO [MEMBER C]: Create ghost object (preview)
//             CreateGhostObject(prefab);
//         }

//         public void OnDrag(Vector2 screenPosition)
//         {
//             // TODO [MEMBER C]: Update ghost position while dragging
//             // Ghost object sẽ follow finger/mouse
//         }

//         public void OnEndDrag(Vector2 screenPosition)
//         {
//             // TODO [MEMBER C]: Drop object
//             Debug.Log($"[InventoryManager] End drag at: {screenPosition}");

//             isDragging = false;

//             // TODO [MEMBER C]: Raycast to AR plane
//             Vector3 worldPosition;
//             if (LabAR.AR.ARGameManager.Instance.TryPlaceObjectOnPlane(screenPosition, out worldPosition))
//             {
//                 // TODO [MEMBER C]: Place object at position
//                 PlaceObject(worldPosition);
//             }
//             else
//             {
//                 Debug.Log("[InventoryManager] Failed to find valid placement position");
//                 DestroyGhostObject();
//             }
//         }

//         void CreateGhostObject(GameObject prefab)
//         {
//             // TODO [MEMBER C]: Create semi-transparent preview object
//             if (prefab == null)
//             {
//                 Debug.LogError("[MEMBER C]: Prefab is null!");
//                 return;
//             }

//             currentGhostObject = Instantiate(prefab);
//             currentGhostObject.name = "GhostObject";

//             // TODO [MEMBER C]: Make it transparent
//             SetGhostMaterial(currentGhostObject);

//             // TODO [MEMBER C]: Disable colliders (không va chạm khi drag)
//             foreach (var collider in currentGhostObject.GetComponentsInChildren<Collider>())
//             {
//                 collider.enabled = false;
//             }

//             Debug.Log("[InventoryManager] Ghost object created");
//         }

//         void SetGhostMaterial(GameObject obj)
//         {
//             // TODO [MEMBER C]: Apply ghost material (transparent)
//             if (ghostMaterial != null)
//             {
//                 foreach (var renderer in obj.GetComponentsInChildren<Renderer>())
//                 {
//                     renderer.material = ghostMaterial;
//                 }
//             }
//             else
//             {
//                 Debug.LogWarning("[MEMBER C]: Ghost material not assigned!");
//                 // Fallback: Set alpha to 0.5
//                 foreach (var renderer in obj.GetComponentsInChildren<Renderer>())
//                 {
//                     Color color = renderer.material.color;
//                     color.a = 0.5f;
//                     renderer.material.color = color;
//                 }
//             }
//         }

//         void UpdateGhostPosition()
//         {
//             // TODO [MEMBER C]: Update ghost object position following touch/mouse
//             if (currentGhostObject == null)
//                 return;

//             Vector2 screenPos = Input.mousePosition;
//             #if UNITY_ANDROID || UNITY_IOS
//             if (Input.touchCount > 0)
//                 screenPos = Input.GetTouch(0).position;
//             #endif

//             // TODO [MEMBER C]: Raycast to AR plane
//             Vector3 worldPosition;
//             if (LabAR.AR.ARGameManager.Instance.TryPlaceObjectOnPlane(screenPos, out worldPosition))
//             {
//                 currentGhostObject.transform.position = worldPosition + Vector3.up * placementHeight;
//             }
//         }

//         void PlaceObject(Vector3 position)
//         {
//             // TODO [MEMBER C]: Convert ghost to real object
//             if (currentGhostObject == null)
//                 return;

//             // TODO [MEMBER C]: Enable colliders
//             foreach (var collider in currentGhostObject.GetComponentsInChildren<Collider>())
//             {
//                 collider.enabled = true;
//             }

//             // TODO [MEMBER C]: Restore normal material
//             // (Optional: Load original materials)
            
//             // TODO [MEMBER C]: Set final position
//             currentGhostObject.transform.position = position + Vector3.up * placementHeight;
//             currentGhostObject.name = "PlacedObject";

//             // TODO [MEMBER C]: Add to placed objects list
//             placedObjects.Add(currentGhostObject);
//             currentGhostObject = null;

//             Debug.Log($"[InventoryManager] Object placed at {position}");

//             // TODO [MEMBER C]: Update GO button
//             UpdateGoButtonState();
//         }

//         void DestroyGhostObject()
//         {
//             // TODO [MEMBER C]: Remove ghost if placement failed
//             if (currentGhostObject != null)
//             {
//                 Destroy(currentGhostObject);
//                 currentGhostObject = null;
//             }
//         }
//         #endregion

//         #region GO Button
//         void UpdateGoButtonState()
//         {
//             // TODO [MEMBER C]: Enable GO button if path exists
//             // Criteria: Có ít nhất 2-3 objects đã đặt
            
//             if (goButton != null)
//             {
//                 bool canGo = placedObjects.Count >= 2; // Cần ít nhất 2 objects
//                 goButton.interactable = canGo;
                
//                 if (canGo)
//                 {
//                     Debug.Log("[InventoryManager] GO button enabled!");
//                 }
//             }
//         }

//         void OnGoButtonClicked()
//         {
//             // TODO [MEMBER C]: Spawn vehicle at Start point
//             Debug.Log("[InventoryManager] GO button clicked!");

//             // TODO [MEMBER C]: Get car controller
//             var carController = FindObjectOfType<LabAR.Vehicle.CarController>();
//             if (carController == null)
//             {
//                 Debug.LogError("[MEMBER C]: CarController not found!");
//                 return;
//             }

//             // TODO [MEMBER C]: Get start position
//             Vector3 startPos = LabAR.AR.ARGameManager.Instance.GetStartPosition();
            
//             // TODO [MEMBER C]: Start car
//             carController.StartCar(startPos);

//             // TODO [MEMBER C]: Disable GO button and inventory UI
//             goButton.interactable = false;
//             // Optional: Hide inventory panel
//         }
//         #endregion

//         #region Helpers
//         public List<GameObject> GetPlacedObjects() => placedObjects;
        
//         public void ClearPlacedObjects()
//         {
//             // TODO [MEMBER C]: Remove all placed objects
//             foreach (var obj in placedObjects)
//             {
//                 if (obj != null)
//                     Destroy(obj);
//             }
//             placedObjects.Clear();
            
//             UpdateGoButtonState();
//         }
//         #endregion
//     }

//     /// <summary>
//     /// [MEMBER C] 
//     /// Component cho mỗi inventory slot - Handle drag events
//     /// </summary>
//     public class ScannedObjectSlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
//     {
//         private string objectName;
//         private GameObject prefab3D;
//         private InventoryManager inventoryManager;

//         public void Initialize(string name, GameObject prefab, InventoryManager manager)
//         {
//             this.objectName = name;
//             this.prefab3D = prefab;
//             this.inventoryManager = manager;
//         }

//         public void OnBeginDrag(PointerEventData eventData)
//         {
//             // TODO [MEMBER C]: Called when drag starts
//             Debug.Log($"[ScannedObjectSlot] Begin drag: {objectName}");
//             inventoryManager?.OnBeginDrag(objectName, prefab3D);
//         }

//         public void OnDrag(PointerEventData eventData)
//         {
//             // TODO [MEMBER C]: Called during drag
//             inventoryManager?.OnDrag(eventData.position);
//         }

//         public void OnEndDrag(PointerEventData eventData)
//         {
//             // TODO [MEMBER C]: Called when drag ends
//             Debug.Log($"[ScannedObjectSlot] End drag: {objectName}");
//             inventoryManager?.OnEndDrag(eventData.position);
//         }
//     }
// }
using UnityEngine;

namespace LabAR.Inventory
{
    // [MEMBER 1 NOTE] 
    // File này đã được làm rỗng để không gây lỗi khi bạn test AR.
    // Bạn cứ mặc kệ file này, không cần quan tâm đến nó nữa.
    
    public class InventoryManager : MonoBehaviour
    {
        // Để trống hoàn toàn.
    }
}