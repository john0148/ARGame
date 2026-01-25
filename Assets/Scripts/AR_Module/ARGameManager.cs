using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LabAR.Vehicle;

namespace LabAR.AR
{
    public enum GamePhase
    {
        SetupMap, Scanning, PlacingObjects, Playing
    }

    [System.Serializable]
    public struct ItemDefinition
    {
        public string id;              
        public GameObject prefab;
    }

    public class ARGameManager : MonoBehaviour
    {
#region Singleton
        public static ARGameManager Instance { get; private set; }
#endregion

        #region UI References
        [Header("UI Controls")]
        [SerializeField] private Button setupButton;
        [SerializeField] private TextMeshProUGUI setupButtonText;
        [SerializeField] private Button startScanButton;
        [SerializeField] private GameObject dockContainer;
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private Button GoButton;
        [SerializeField] private GameObject bottomPanel;
        [SerializeField] private TextMeshProUGUI SpeedText;



        [SerializeField] private CarController car;

        #endregion

        #region AR Components
        [SerializeField] private Camera arCamera;
#endregion

        #region Prefabs
        [Header("Game Assets")]
        [SerializeField] private GameObject startPrefab;
        [SerializeField] private GameObject endPrefab;
        
        // --- DANH SÁCH ITEM ---
        [Header("Placeable Items Library")]
        [Tooltip("Khai báo tất cả các món đồ.")]
        [SerializeField] private List<ItemDefinition> availableItems; 

        // --- CẤU HÌNH TỰ ĐỘNG ---
        [Header("Auto Fit Settings")]
        [Tooltip("Bật tính năng tự động xoay và scale vật phẩm vào dock")]
        [SerializeField] private bool useAutoFit = true;
        [Tooltip("Tỉ lệ lấp đầy ô chứa (0.8 = 80%)")]
        [SerializeField] private float slotFillRatio = 0.8f;

        // --- Blade Model ---
        [Header("Obstacles")]
        [SerializeField] private GameObject bladeModelPrefab;
        [Header("Blade Settings")]
        [SerializeField] private Vector3 bladeCenterOffset = Vector3.zero;
        [SerializeField] private float bladeInitialRotationY = 0;
        #endregion

        #region Private Vars
        private GameObject gamePlaneAnchor;
        public GameObject GamePlane => gamePlaneAnchor;
        private GameObject hitPlane;
        public GameObject HitPlane => hitPlane;
        private GamePhase currentPhase = GamePhase.SetupMap;
        private GameObject startPointInstance;
        private GameObject endPointInstance;
        private GameObject waterInstance;
        private Vector3 calculatedObjectScale;
        #endregion
        private Collider hitPlaneCollider;

        private void CacheHitPlaneCollider()
        {
            if (hitPlane != null) hitPlaneCollider = hitPlane.GetComponent<Collider>();
        }

        public void SetHitPlaneForPlacement(bool enabled)
        {
            if (hitPlane == null) return;
            if (hitPlaneCollider == null) CacheHitPlaneCollider();
            if (hitPlaneCollider == null) return;

            // enabled=true: đặt đồ, cần raycast hit plane
            // enabled=false: chơi game, không cho xe collide với hitplane
            hitPlaneCollider.enabled = enabled;
        }


        public void StartPlaying()
        {
            if (car == null)
            {
                Debug.LogError("[ARGameManager] Missing CarController reference.");
                return;
            }

            if (startPointInstance == null || endPointInstance == null)
            {
                Debug.LogError("[ARGameManager] Start/End not created yet. Click Setup first.");
                return;
            }
            if (GoButton != null)
            {
                GoButton.gameObject.SetActive(false);
            }

            if (startScanButton != null)
            {
                startScanButton.gameObject.SetActive(false);
                startScanButton.GetComponentInChildren<TextMeshProUGUI>().text = "Choose Objects";
            }

            // Bắt buộc để CarController thắng đúng
            endPointInstance.tag = "EndPoint";

            currentPhase = GamePhase.Playing;
            SetHitPlaneForPlacement(false);

            car.StartGame(startPointInstance.transform.position,
                          endPointInstance.transform.position);
        }


        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }

        void Start()
        {
            if (arCamera == null) arCamera = Camera.main;

            if (setupButton != null)
            {
                setupButton.onClick.AddListener(OnSetupButtonClicked);
                RectTransform rt = setupButton.GetComponent<RectTransform>();
                if (rt != null) rt.sizeDelta *= 1.5f;
            }

            if (startScanButton != null)
            {
                startScanButton.gameObject.SetActive(false);
                startScanButton.onClick.AddListener(OnScanButtonClicked);
                RectTransform rt = startScanButton.GetComponent<RectTransform>();
                if (rt != null) rt.sizeDelta *= 1.5f;
            }

            if (startScanButton != null) startScanButton.gameObject.SetActive(false);
            if (dockContainer != null) dockContainer.SetActive(false);
            if (instructionText != null) instructionText.gameObject.SetActive(false);
        }

        void Update()
        {
            if (currentPhase == GamePhase.PlacingObjects && gamePlaneAnchor != null)
            {
                CheckPlaneVisibility();
            }
        }

        private void CheckPlaneVisibility()
        {
            bool isStartVisible = startPointInstance != null && IsVisibleFrom(startPointInstance.GetComponent<Renderer>(), arCamera);
            bool isEndVisible = endPointInstance != null && IsVisibleFrom(endPointInstance.GetComponent<Renderer>(), arCamera);

            if (isStartVisible && isEndVisible)
            {
                if (!dockContainer.activeSelf) dockContainer.SetActive(true);
                if (instructionText.gameObject.activeSelf) instructionText.gameObject.SetActive(false);
            }
            else
            {
                if (dockContainer.activeSelf) dockContainer.SetActive(false);
                if (!instructionText.gameObject.activeSelf) instructionText.gameObject.SetActive(true);
                instructionText.text = GetDirectionHint(gamePlaneAnchor.transform.position);
            }
        }

        private bool IsVisibleFrom(Renderer renderer, Camera camera)
        {
            if (renderer == null) return false;
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
            return GeometryUtility.TestPlanesAABB(planes, renderer.bounds);
        }

        private string GetDirectionHint(Vector3 targetPosition)
        {
            Vector3 directionToTarget = targetPosition - arCamera.transform.position;
            Vector3 localDir = arCamera.transform.InverseTransformDirection(directionToTarget);

            if (localDir.z < 0) return "Turn Around ↻";
            if (localDir.x < -0.2f) return "Look Left ←";
            if (localDir.x > 0.2f) return "Look Right →";
            return "Find the Map";
        }

        public void OnSetupButtonClicked()
        {
            if (currentPhase != GamePhase.SetupMap) return;

            CreateGamePlane();
            CreateMapContent();
            CalculateTargetSizeInMeters();

            setupButton.gameObject.SetActive(false);
            currentPhase = GamePhase.Scanning;

            if (startScanButton != null)
            {
                startScanButton.gameObject.SetActive(true);
                startScanButton.GetComponentInChildren<TextMeshProUGUI>().text = "Scan Objects (AI)";
            }
            if(GoButton!= null)
            {
                GoButton.gameObject.SetActive(true);
            }
            if (bottomPanel != null)
            {
                bottomPanel.SetActive(true); // Khi cái này bật, SpeedText tự động hiện theo
            }
            if (SpeedText!= null)
            {
                SpeedText.gameObject.SetActive(true);
            }
        }

        private void CalculateTargetSizeInMeters()
        {
            if (startPointInstance == null || endPointInstance == null) return;
            float distance = Vector3.Distance(startPointInstance.transform.position, endPointInstance.transform.position);
            float totalLength = distance * 1.2f;
            float targetObjectSizeInMeters = totalLength / 5f;
            this.calculatedObjectScale = new Vector3(targetObjectSizeInMeters, 0, 0);
        }

        public void OnScanButtonClicked()
        {
            StartCoroutine(SimulateKhaiScanning());
        }

        private IEnumerator SimulateKhaiScanning()
        {
            if (startScanButton != null) startScanButton.interactable = false;
            yield return new WaitForSeconds(1.0f);
            
            // --- GIẢ LẬP DANH SÁCH ---
            List<string> detectedItems = new List<string>() { "cat", "surfboard", "ruler", "book", "tennis racket" };
            
            OnAIDetectionFinished(detectedItems);
        }

        public void OnAIDetectionFinished(List<string> items)
        {
            currentPhase = GamePhase.PlacingObjects;
            if (startScanButton != null) startScanButton.gameObject.SetActive(false);
            SetHitPlaneForPlacement(true);

            InitializePlacementPhase(items);
        }

        private void InitializePlacementPhase(List<string> itemsToPlace)
        {
            if (dockContainer != null)
            {
                dockContainer.transform.localPosition = new Vector3(0, -0.1f, 0.4f);
                SpawnDockObjects(itemsToPlace);
                dockContainer.SetActive(false);
            }
        }

        private void SpawnDockObjects(List<string> items)
        {
            foreach (Transform child in dockContainer.transform) Destroy(child.gameObject);

            float slotWidth = 0.06f;
            float gap = 0.01f;
            float totalStep = slotWidth + gap;
            float startX = -((items.Count - 1) * totalStep) / 2;

            for (int i = 0; i < items.Count; i++)
            {
                string itemType = items[i];
                Vector3 slotPos = new Vector3(startX + (i * totalStep), 0, 0);

                // 1. Slot Background
                GameObject slotBg = GameObject.CreatePrimitive(PrimitiveType.Quad);
                slotBg.name = $"Slot_Bg_{i}";
                slotBg.transform.SetParent(dockContainer.transform);
                slotBg.transform.localPosition = slotPos;
                slotBg.transform.localScale = new Vector3(slotWidth, slotWidth, 1);

                if (slotBg.GetComponent<Collider>()) Destroy(slotBg.GetComponent<Collider>());

                Renderer bgRenderer = slotBg.GetComponent<Renderer>();
                if (bgRenderer != null)
                {
                    Material slotMat = new Material(Shader.Find("Sprites/Default"));
                    slotMat.color = new Color(0, 0, 0, 0.5f);
                    bgRenderer.material = slotMat;
                }

                // 2. Tìm Item & Spawn
                ItemDefinition foundItem = availableItems.Find(x => x.id == itemType);

                if (!string.IsNullOrEmpty(foundItem.id) && foundItem.prefab != null)
                {
                    GameObject obj = Instantiate(foundItem.prefab, dockContainer.transform);
                    SetLayerRecursively(obj, LayerMask.NameToLayer("Drivable"));
                    obj.transform.localPosition = slotPos + new Vector3(0, 0, -0.01f);
                    
                    // --- QUAN TRỌNG: Tự động tính toán Scale trước khi DraggableObject chạy ---
                    if (useAutoFit)
                    {
                        AutoOrientAndFit(obj, slotWidth);
                    }
                    else
                    {
                        obj.transform.localRotation = Quaternion.identity;
                    }
                    // -----------------------------

                    DraggableObject dragScript = obj.GetComponent<DraggableObject>();
                    if (dragScript != null)
                    {
                        dragScript.SetTargetSizeInMeters(calculatedObjectScale.x);
                    }
                }
                else
                {
                    Debug.LogWarning($"Không tìm thấy Prefab: {itemType}");
                }
            }
        }

        // --- HÀM THẦN THÁNH: AUTO ORIENT & SCALE (Đã nâng cấp) ---
        private void AutoOrientAndFit(GameObject obj, float maxSlotSize)
        {
            // B1. Reset về gốc để đo cho chuẩn
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;

            // B2. Lấy Bounds của toàn bộ object (bao gồm tất cả con cái)
            // Khởi tạo bounds tại vị trí của object
            Bounds b = new Bounds(obj.transform.position, Vector3.zero);
            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
            
            if (renderers.Length > 0)
            {
                b = renderers[0].bounds;
                foreach (var r in renderers) b.Encapsulate(r.bounds);
            }
            else
            {
                return; // Không có gì để render thì thôi
            }
            
            Vector3 size = b.size;

            // B3. Phân loại 3 cạnh: Dài nhất (Max), Trung bình (Mid), Ngắn nhất (Min)
            var dims = new List<(float val, Vector3 axis)>()
            {
                (size.x, Vector3.right),
                (size.y, Vector3.up),
                (size.z, Vector3.forward)
            };

            // Sắp xếp giảm dần
            dims.Sort((a, b) => b.val.CompareTo(a.val));

            Vector3 maxAxisLocal = dims[0].axis; 
            Vector3 midAxisLocal = dims[1].axis; 

            // B4. Tính toán góc xoay
            Quaternion rotToUp = Quaternion.FromToRotation(maxAxisLocal, Vector3.up);
            
            // Xoay vector mid theo rotToUp để biết hướng mới của nó
            Vector3 midAxisAfterRot1 = rotToUp * midAxisLocal;
            Quaternion rotToRight = Quaternion.FromToRotation(midAxisAfterRot1, Vector3.right);

            // Tổng hợp 2 lần xoay
            Quaternion finalRotation = rotToRight * rotToUp;
            obj.transform.localRotation = finalRotation;

            // B5. Scale cho vừa lỗ (Fit to Slot)
            // Lấy kích thước dài nhất của vật thể (bất kể nó đang quay hướng nào)
            float maxDimensionLength = dims[0].val; 
            
            if (maxDimensionLength > 0)
            {
                // Tính toán sao cho cạnh dài nhất của vật chỉ chiếm (slotFillRatio) của ô chứa
                float targetSize = maxSlotSize * slotFillRatio;
                float factor = targetSize / maxDimensionLength;
                
                // Áp dụng scale đồng nhất
                obj.transform.localScale = Vector3.one * factor;
            }
        }

        // --- SINGLE PLANE SETUP (HIT PLANE & VISUAL PLANE) ---
        private void CreateGamePlane()
        {
            Vector3 spawnPos = arCamera.transform.position + arCamera.transform.forward * 1.5f;
            Vector3 cameraEuler = arCamera.transform.rotation.eulerAngles;
            Quaternion spawnRot = Quaternion.Euler(0, cameraEuler.y, 0);

            // 1. ANCHOR
            gamePlaneAnchor = new GameObject("GamePlane_Anchor");
            gamePlaneAnchor.transform.position = spawnPos;
            gamePlaneAnchor.transform.rotation = spawnRot;
            gamePlaneAnchor.transform.localScale = Vector3.one;
            gamePlaneAnchor.layer = LayerMask.NameToLayer("Default");

            /*// 2. HIT PLANE (GROUND for placement, XZ plane)
            hitPlane = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hitPlane.name = "Hit_Plane";
            hitPlane.transform.SetParent(gamePlaneAnchor.transform, false);
            hitPlane.transform.localPosition = Vector3.zero;

            // Nằm ngang: XZ là mặt phẳng, Y là độ dày
            hitPlane.transform.localScale = new Vector3(2f, 0.02f, 1f);

            // HitPlane chỉ dùng để raycast kéo thả, không cần render
            var hitRenderer_1 = hitPlane.GetComponent<MeshRenderer>();
            if (hitRenderer_1 != null) hitRenderer_1.enabled = false;

            // Giữ collider để raycast được
            var hitCol = hitPlane.GetComponent<Collider>();
            if (hitCol != null) hitCol.isTrigger = false; // để raycast hit bình thường*/


            // 2. HIT PLANE
            hitPlane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            hitPlane.name = "Hit_Plane";
            hitPlane.transform.SetParent(gamePlaneAnchor.transform, false);
            hitPlane.transform.localPosition = Vector3.zero;
            hitPlane.transform.localScale = new Vector3(2f, 1f, 1f);
            /*hitPlane.layer = LayerMask.NameToLayer("Ignore Raycast");
            var col = hitPlane.GetComponent<Collider>();
            if (col != null) col.isTrigger = true; // hoặc tắt luôn collider nếu không cần physics*/


            MeshRenderer hitRenderer = hitPlane.GetComponent<MeshRenderer>();
            if (hitRenderer != null)
            {
                Material m = new Material(Shader.Find("Sprites/Default"));
                m.color = new Color(0.5f, 0.5f, 0.5f, 0.05f);
                hitRenderer.material = m;
            }

            // 3. VISUAL PLANE
            GameObject visualPlane = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visualPlane.name = "Visual_Background";
            visualPlane.transform.SetParent(gamePlaneAnchor.transform, false);
            visualPlane.transform.localPosition = new Vector3(0, 0, 0.06f);
            visualPlane.transform.localScale = new Vector3(2f, 1f, 0.1f);

            if (visualPlane.GetComponent<Collider>()) Destroy(visualPlane.GetComponent<Collider>());

            MeshRenderer visualRenderer = visualPlane.GetComponent<MeshRenderer>();
            if (visualRenderer != null)
            {
                Material m = new Material(Shader.Find("Sprites/Default"));
                m.color = new Color(0.2f, 0.2f, 0.2f, 0.2f);
                visualRenderer.material = m;
            }
        }

        private void SetLayerRecursively(GameObject obj, int layer)
        {
            if (obj == null) return;
            obj.layer = layer;
            foreach (Transform t in obj.transform)
                SetLayerRecursively(t.gameObject, layer);
        }

        private void CreateMapContent()
        {
            Transform parent = gamePlaneAnchor.transform;

            float startY = Random.Range(-0.15f, 0.4f);
            Vector3 startLocalPos = new Vector3(-0.7f, startY, -0.1f);
            Vector3 startWorldPos = parent.TransformPoint(startLocalPos);

            if (startPrefab != null)
            {
                startPointInstance = Instantiate(startPrefab, startWorldPos, parent.rotation);
                startPointInstance.transform.SetParent(parent, true);
                startPointInstance.name = "StartPoint_Car";
                startPointInstance.tag = "StartPoint";
                SphereCollider sc = startPointInstance.GetComponent<SphereCollider>();
                if (sc == null) sc = startPointInstance.AddComponent<SphereCollider>();
                sc.radius = 0.5f;
                sc.isTrigger = true;
                SetLayerRecursively(startPointInstance, LayerMask.NameToLayer("Drivable"));

            }

            float endY = 0;
            int safety = 0;
            do
            {
                endY = Random.Range(-0.2f, 0.4f);
                safety++;
            } while (Mathf.Abs(endY - startY) < 0.2f && safety < 10);

            Vector3 endLocalPos = new Vector3(0.7f, endY, -0.1f);
            Vector3 endWorldPos = parent.TransformPoint(endLocalPos);

            if (endPrefab != null)
            {
                endPointInstance = Instantiate(endPrefab, endWorldPos, parent.rotation);
                endPointInstance.transform.SetParent(parent, true);
                endPointInstance.name = "EndPoint_Flag";
            }

            SpawnSpinningBlades(parent, startY, endY);
            CreateWater(parent);
        }

        private void SpawnSpinningBlades(Transform parent, float yStart, float yEnd)
        {
            if (bladeModelPrefab == null) return;

            float minY = Mathf.Min(yStart, yEnd);
            float maxY = Mathf.Max(yStart, yEnd);

            float[] xMinLimit = { -0.4f, 0.15f };
            float[] xMaxLimit = { -0.1f, 0.5f };

            for (int i = 0; i < 2; i++)
            {
                float randomX = Random.Range(xMinLimit[i], xMaxLimit[i]);
                float randomY = Random.Range(minY, maxY);
                Vector3 rootPos = new Vector3(randomX, randomY, -0.1f);

                GameObject bladeRoot = new GameObject($"Spinning_Blade_Root_{i}");
                bladeRoot.transform.SetParent(parent, false);
                bladeRoot.transform.localPosition = rootPos;
                bladeRoot.transform.localRotation = Quaternion.identity;

                GameObject bladeModel = Instantiate(bladeModelPrefab, bladeRoot.transform);
                bladeModel.name = "Model_AutoCentered";

                bladeModel.transform.localScale = new Vector3(0.006f, 0.006f, 0.006f);
                bladeModel.transform.localRotation = Quaternion.Euler(90f, 0, 0); 

                MeshFilter mf = bladeModel.GetComponent<MeshFilter>();
                if (mf == null) mf = bladeModel.GetComponentInChildren<MeshFilter>();

                if (mf != null)
                {
                    Vector3 geometricCenter = mf.sharedMesh.bounds.center;
                    Vector3 finalOffset = bladeModel.transform.localRotation * Vector3.Scale(geometricCenter, bladeModel.transform.localScale);
                    bladeModel.transform.localPosition = -finalOffset;
                }
                else
                {
                    bladeModel.transform.localPosition = bladeCenterOffset;
                }

                Collider col = bladeModel.GetComponent<Collider>();
                if (col == null)
                {
                    SphereCollider sc = bladeModel.AddComponent<SphereCollider>();
                    sc.radius = 0.5f;
                    sc.isTrigger = true;
                }
                else col.isTrigger = true;

                bladeModel.tag = "Obstacle";

                SpinningObstacle spinScript = bladeRoot.GetComponent<SpinningObstacle>();
                if (spinScript == null) spinScript = bladeRoot.AddComponent<SpinningObstacle>();
            }
        }
        
        private void CreateWater(Transform parent)
        {
            waterInstance = GameObject.CreatePrimitive(PrimitiveType.Cube);
            waterInstance.name = "Water_Zone";
            waterInstance.tag = "Water";
            waterInstance.transform.SetParent(parent, false);

            waterInstance.transform.localPosition = new Vector3(0, -0.3f, -0.1f);
            waterInstance.transform.localScale = new Vector3(1.8f, 0.2f, 0.2f);

            if (waterInstance.GetComponent<Collider>())
                waterInstance.GetComponent<Collider>().isTrigger = true;

            MeshRenderer r = waterInstance.GetComponent<MeshRenderer>();
            if (r != null)
            {
                Material m = new Material(Shader.Find("Sprites/Default"));
                m.color = new Color(0f, 0.6f, 1f, 0.4f);
                r.material = m;
            }
        }
    }
}