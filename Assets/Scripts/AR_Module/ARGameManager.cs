using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LabAR.Vehicle;
using LabAR.AI;
using UnityEngine.XR.ARFoundation;  // ← ADD THIS
using Unity.Collections.LowLevel.Unsafe;  // ← ADD THIS
using UnityEngine.XR.ARSubsystems;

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

    /// <summary>
    /// AR Game Manager - Safe Camera Capture
    /// Uses ARFoundation's official API to get camera frames
    /// No rendering conflicts, low-end device friendly
    /// </summary>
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
        [Header("AR System")]
        [SerializeField] private Camera arCamera;
        
        [Tooltip("ARCameraManager from AR Session Origin (REQUIRED!)")]
        [SerializeField] private ARCameraManager arCameraManager;  // ← NEW!
        #endregion

        #region AI Scanning Settings
        [Header("AI Scanning (On-Demand Mode)")]
        [Tooltip("Reference to ObjectScanner component")]
        [SerializeField] private ObjectScanner objectScanner;
        
        [Tooltip("Enable simulated scanning for testing")]
        [SerializeField] private bool useSimulatedScanning = true;
        
        [Tooltip("How many times to run detection per scan (1-10)")]
        [SerializeField] private int detectionsPerScan = 3;
        
        [Tooltip("Delay between detections (seconds)")]
        [SerializeField] private float delayBetweenDetections = 0.3f;
        
        [Tooltip("Minimum confidence threshold")]
        [SerializeField] private float confidenceThreshold = 0.5f;
        
        [Header("Button Visual Feedback")]
        [SerializeField] private Color readyColor = new Color(0.2f, 0.8f, 0.2f);
        [SerializeField] private Color scanningColor = new Color(0.5f, 0.5f, 0.5f);
        [SerializeField] private Color successColor = new Color(0.2f, 0.6f, 1f);
        #endregion

        #region Prefabs
        [Header("Game Assets")]
        [SerializeField] private GameObject startPrefab;
        [SerializeField] private GameObject endPrefab;
        
        [Header("Placeable Items Library")]
        [SerializeField] private List<ItemDefinition> availableItems;

        [Header("Auto Fit Settings")]
        [SerializeField] private bool useAutoFit = true;
        [SerializeField] private float slotFillRatio = 0.8f;

        [Header("Obstacles")]
        [SerializeField] private GameObject bladeModelPrefab;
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
        
        // Scanning state
        private bool isScanning = false;
        private HashSet<string> detectedLabels = new HashSet<string>();
        private Image scanButtonImage;
        private int totalScansCount = 0;
        
        // Safe camera capture (no RenderTexture needed!)
        private Texture2D cameraTexture;
        private bool isCameraTextureReady = false;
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
                Debug.LogError("[ARGameManager] Start/End not created yet.");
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

            // Validate ARCameraManager
            if (arCameraManager == null && !useSimulatedScanning)
            {
                arCameraManager = FindObjectOfType<ARCameraManager>();
                
                if (arCameraManager == null)
                {
                    Debug.LogError("[ARGameManager] ARCameraManager not found! Cannot capture camera frames.");
                    Debug.LogWarning("[ARGameManager] Falling back to simulated mode.");
                    useSimulatedScanning = true;
                }
                else
                {
                    Debug.Log("[ARGameManager] Found ARCameraManager automatically");
                }
            }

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
                
                scanButtonImage = startScanButton.GetComponent<Image>();
            }

            if (startScanButton != null) startScanButton.gameObject.SetActive(false);
            if (dockContainer != null) dockContainer.SetActive(false);
            if (instructionText != null) instructionText.gameObject.SetActive(false);
            
            if (!useSimulatedScanning && objectScanner == null)
            {
                Debug.LogWarning("[ARGameManager] ObjectScanner not assigned! Using simulated mode.");
                useSimulatedScanning = true;
            }
        }

        void Update()
        {
            if (currentPhase == GamePhase.PlacingObjects && gamePlaneAnchor != null)
            {
                CheckPlaneVisibility();
            }
        }

        void OnDestroy()
        {
            // Cleanup texture
            if (cameraTexture != null)
            {
                Destroy(cameraTexture);
                cameraTexture = null;
            }
        }

        #region Setup Phase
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
                UpdateButtonAppearance(ButtonState.Ready);
                
                var buttonText = startScanButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                    buttonText.text = "Scan Objects (AI)";
            }
        }

        private void CalculateTargetSizeInMeters()
        {
            if (startPointInstance == null || endPointInstance == null) return;

            Vector3 start = startPointInstance.transform.position;
            Vector3 end = endPointInstance.transform.position;
            float distance = Vector3.Distance(start, end);
            float targetObjectSize = distance / 10f;

            calculatedObjectScale = Vector3.one * targetObjectSize;
        }
        #endregion

        #region Safe On-Demand Scanning
        
        private enum ButtonState
        {
            Ready,
            Scanning,
            Success
        }

        public void OnScanButtonClicked()
        {
            if (isScanning)
            {
                Debug.Log("[ARGameManager] Already scanning!");
                return;
            }

            if (useSimulatedScanning)
            {
                StartCoroutine(SimulateSingleScan());
            }
            else
            {
                StartCoroutine(PerformSingleScan());
            }
        }

        /// <summary>
        /// SAFE camera capture using ARFoundation API
        /// No rendering conflicts, no RenderTexture allocation
        /// </summary>
        private IEnumerator PerformSingleScan()
        {
            if (objectScanner == null)
            {
                Debug.LogError("[ARGameManager] ObjectScanner not assigned!");
                StartCoroutine(SimulateSingleScan());
                yield break;
            }

            if (arCameraManager == null)
            {
                Debug.LogError("[ARGameManager] ARCameraManager not assigned!");
                UpdateStatusText("AR Camera not available!");
                yield return new WaitForSeconds(2f);
                if (instructionText != null) instructionText.gameObject.SetActive(false);
                yield break;
            }

            // === STEP 1: Disable button ===
            isScanning = true;
            totalScansCount++;
            
            UpdateButtonState(ButtonState.Scanning);
            UpdateStatusText($"Scanning... (Scan #{totalScansCount})");

            Debug.Log($"[ARGameManager] Starting scan #{totalScansCount}...");

            // === STEP 2: Run multiple detections ===
            int newObjectsFound = 0;
            int previousCount = detectedLabels.Count;

            for (int i = 0; i < detectionsPerScan; i++)
            {
                UpdateStatusText($"Scanning... ({i + 1}/{detectionsPerScan})");

                // SAFE: Get camera frame from ARFoundation
                Texture2D cameraFrame = CaptureARCameraFrame();

                if (cameraFrame != null)
                {
                    try
                    {
                        // Run YOLO detection
                        objectScanner.Invoke(cameraFrame);
                        var detections = objectScanner.GetDetections();

                        ProcessDetections(detections);

                        Debug.Log($"[ARGameManager] Detection {i + 1}/{detectionsPerScan}: {detections.Count} objects");
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"[ARGameManager] Detection error: {e.Message}");
                    }
                }
                else
                {
                    Debug.LogWarning($"[ARGameManager] Failed to capture camera frame {i + 1}");
                }

                // Delay between detections
                if (i < detectionsPerScan - 1)
                {
                    yield return new WaitForSeconds(delayBetweenDetections);
                }
            }

            newObjectsFound = detectedLabels.Count - previousCount;

            // === STEP 3: Show results ===
            if (newObjectsFound > 0)
            {
                UpdateButtonState(ButtonState.Success);
                UpdateStatusText($"Found {newObjectsFound} new object(s)!\n\nTotal: {detectedLabels.Count} objects\n\n{GetDetectedObjectsList()}");
                Debug.Log($"[ARGameManager] Found {newObjectsFound} new objects");
            }
            else if (detectedLabels.Count > 0)
            {
                UpdateButtonState(ButtonState.Success);
                UpdateStatusText($"No new objects found\n\nTotal: {detectedLabels.Count} objects\n\n{GetDetectedObjectsList()}");
                Debug.Log($"[ARGameManager] No new objects (Total: {detectedLabels.Count})");
            }
            else
            {
                UpdateButtonState(ButtonState.Ready);
                UpdateStatusText("No objects detected!\n\nPoint camera at objects and try again");
                Debug.Log($"[ARGameManager] No objects detected");
            }

            // === STEP 4: Re-enable button ===
            yield return new WaitForSeconds(1.5f);

            if (instructionText != null)
                instructionText.gameObject.SetActive(false);

            isScanning = false;
            
            List<string> validItems = FilterValidLabels(detectedLabels.ToList());

            if (validItems.Count > 0)
            {
                // Nếu có vật thể hợp lệ -> Chuyển sang phase đặt vật
                OnAIDetectionFinished(validItems);
            }
            else
            {
                // Nếu không detect được gì hoặc vật detect không có trong kho -> Cho phép scan lại
                UpdateButtonState(ButtonState.Ready);
                if (detectedLabels.Count > 0)
                {
                    UpdateStatusText("Objects detected but not supported in this map.");
                }
            }

            Debug.Log($"[ARGameManager] Button re-enabled");
        }

        /// <summary>
        /// SAFE: Capture AR camera frame using ARFoundation API
        /// No RenderTexture, no manual rendering, no conflicts!
        /// </summary>
        private Texture2D CaptureARCameraFrame()
        {
            if (arCameraManager == null)
            {
                Debug.LogError("[ARGameManager] ARCameraManager is null!");
                return null;
            }

            // Try to get latest camera image from ARFoundation
            if (!arCameraManager.TryAcquireLatestCpuImage(out var cpuImage))
            {
                Debug.LogWarning("[ARGameManager] Failed to acquire CPU image from ARFoundation");
                return null;
            }

            try
            {
                // Convert XRCpuImage to Texture2D
                var format = TextureFormat.RGB24;
                
                // Create texture if needed
                if (cameraTexture == null || 
                    cameraTexture.width != cpuImage.width || 
                    cameraTexture.height != cpuImage.height)
                {
                    if (cameraTexture != null)
                        Destroy(cameraTexture);
                    
                    cameraTexture = new Texture2D(cpuImage.width, cpuImage.height, format, false);
                }

                // Get conversion parameters
                var conversionParams = new XRCpuImage.ConversionParams
                {
                    inputRect = new RectInt(0, 0, cpuImage.width, cpuImage.height),
                    outputDimensions = new Vector2Int(cpuImage.width, cpuImage.height),
                    outputFormat = format,
                    transformation = XRCpuImage.Transformation.MirrorY  // Flip for correct orientation
                };

                // Perform conversion
                var rawTextureData = cameraTexture.GetRawTextureData<byte>();
                cpuImage.Convert(conversionParams, rawTextureData);
                
                // Apply changes
                cameraTexture.Apply();

                Debug.Log($"[ARGameManager] Captured frame: {cpuImage.width}x{cpuImage.height}");

                return cameraTexture;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[ARGameManager] Error converting camera image: {e.Message}");
                return null;
            }
            finally
            {
                // IMPORTANT: Always dispose the CPU image
                cpuImage.Dispose();
            }
        }

        private void UpdateButtonState(ButtonState state)
        {
            if (startScanButton == null) return;

            startScanButton.interactable = (state != ButtonState.Scanning);
            UpdateButtonAppearance(state);

            var buttonText = startScanButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                switch (state)
                {
                    case ButtonState.Ready:
                        buttonText.text = "Scan Objects (AI)";
                        break;
                    case ButtonState.Scanning:
                        buttonText.text = "Scanning...";
                        break;
                    case ButtonState.Success:
                        buttonText.text = $"Scan Again ({detectedLabels.Count} found)";
                        break;
                }
            }
        }

        private void UpdateButtonAppearance(ButtonState state)
        {
            if (scanButtonImage == null) return;

            Color targetColor = state == ButtonState.Ready ? readyColor :
                               state == ButtonState.Scanning ? scanningColor :
                               successColor;

            var colorBlock = startScanButton.colors;
            colorBlock.normalColor = targetColor;
            colorBlock.highlightedColor = targetColor * 1.2f;
            colorBlock.pressedColor = targetColor * 0.8f;
            colorBlock.disabledColor = scanningColor;
            startScanButton.colors = colorBlock;
        }

        private void ProcessDetections(List<YOLODetector.DetectionResult> detections)
        {
            if (detections == null || detections.Count == 0) return;

            foreach (var detection in detections)
            {
                if (detection.confidence < confidenceThreshold)
                    continue;

                string className = detection.className.ToLower().Trim();
                
                if (!detectedLabels.Contains(className))
                {
                    detectedLabels.Add(className);
                    Debug.Log($"[ARGameManager] NEW: {className} ({detection.confidence:P0})");
                }
            }
        }

        private string GetDetectedObjectsList()
        {
            if (detectedLabels.Count == 0) return "";
            return "• " + string.Join("\n• ", detectedLabels);
        }

        private void UpdateStatusText(string message)
        {
            if (instructionText != null)
            {
                instructionText.gameObject.SetActive(true);
                instructionText.text = message;
            }
        }

        private List<string> FilterValidLabels(List<string> labels)
        {
            List<string> validLabels = new List<string>();

            foreach (string label in labels)
            {
                string normalized = label.ToLower().Trim();

                var matchingItem = availableItems.FirstOrDefault(
                    item => item.id.ToLower() == normalized
                );

                if (!string.IsNullOrEmpty(matchingItem.id) && matchingItem.prefab != null)
                {
                    validLabels.Add(normalized);
                    Debug.Log($"[ARGameManager] Matched: '{label}'");
                }
                else
                {
                    Debug.LogWarning($"[ARGameManager] No prefab for: '{label}'");
                }
            }

            return validLabels;
        }

        // private IEnumerator SimulateSingleScan()
        // {
        //     isScanning = true;
        //     totalScansCount++;
            
        //     UpdateButtonState(ButtonState.Scanning);
        //     UpdateStatusText($"Simulating scan...");
            
        //     yield return new WaitForSeconds(1.5f);
            
        //     string[] fakeObjects = { "book", "ruler", "snowboard", "spoon", "surfboard" };
        //     int randomCount = Random.Range(1, 3);
            
        //     for (int i = 0; i < randomCount; i++)
        //     {
        //         string randomObject = fakeObjects[Random.Range(0, fakeObjects.Length)];
        //         detectedLabels.Add(randomObject);
        //     }
            
        //     UpdateButtonState(ButtonState.Success);
        //     UpdateStatusText($"Found {randomCount} objects\n\nTotal: {detectedLabels.Count}\n\n{GetDetectedObjectsList()}");
            
        //     yield return new WaitForSeconds(1.5f);
            
        //     if (instructionText != null)
        //         instructionText.gameObject.SetActive(false);
            
        //     isScanning = false;
        //     // UpdateButtonState(ButtonState.Success);
        //     List<string> validItems = FilterValidLabels(detectedLabels.ToList());

        //     if (validItems.Count > 0)
        //     {
        //         OnAIDetectionFinished(validItems);
        //     }
        //     else
        //     {
        //         UpdateStatusText("Simulated objects detected but no Prefabs assigned in Inspector!");
        //         Debug.LogWarning("[ARGameManager] Simulation found items but FilterValidLabels returned 0. Check 'Available Items' list.");
        //     }
        // }

        private IEnumerator SimulateSingleScan()
        {
            isScanning = true;
            totalScansCount++; // Lần 1: count = 1. Lần 2: count = 2...

            UpdateButtonState(ButtonState.Scanning);
            UpdateStatusText($"Scan...");

            yield return new WaitForSeconds(1.5f);

            // --- LOGIC MỚI: LẤY TUẦN TỰ THEO THỨ TỰ QUÉT ---
            string[] fakeObjects = { "book", "ruler", "spoon", "handbag", "suitcase" };

            // totalScansCount bắt đầu từ 1, nên trừ 1 để lấy index 0 cho lần đầu
            // Dùng toán tử % để quay vòng nếu số lần scan vượt quá độ dài mảng
            int index = (totalScansCount - 1) % fakeObjects.Length;
            
            string selectedObject = fakeObjects[index];

            // Chỉ thêm đúng 1 object này vào hashset
            if (!detectedLabels.Contains(selectedObject))
            {
                detectedLabels.Add(selectedObject);
            }
            // ------------------------------------------------

            UpdateButtonState(ButtonState.Success);
            UpdateStatusText($"Found: {selectedObject}\n\nTotal collection: {detectedLabels.Count}\n\n{GetDetectedObjectsList()}");

            yield return new WaitForSeconds(1.5f);

            if (instructionText != null)
                instructionText.gameObject.SetActive(false);

            isScanning = false;

            // --- LOGIC CHUYỂN SANG ĐẶT VẬT (GIỮ NGUYÊN) ---
            List<string> validItems = FilterValidLabels(detectedLabels.ToList());

            if (validItems.Count > 0)
            {
                OnAIDetectionFinished(validItems);
            }
            else
            {
                // Thông báo lỗi cụ thể hơn để dễ debug
                // UpdateStatusText($"Simulated '{selectedObject}' but no Prefab assigned for ID: {selectedObject}!");
                Debug.LogWarning($"[ARGameManager] Simulation found '{selectedObject}' but check 'Available Items' in Inspector. Make sure ID matches exactly.");
            }
        }

        private IEnumerator HideMessageAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (instructionText != null)
                instructionText.gameObject.SetActive(false);
        }

        public void OnAIDetectionFinished(List<string> validLabels)
        {
            if (validLabels == null || validLabels.Count == 0)
            {
                Debug.LogWarning("[ARGameManager] No valid objects!");
                return;
            }

            Debug.Log($"[ARGameManager] Loading {validLabels.Count} objects");

            currentPhase = GamePhase.PlacingObjects;
            
            if (startScanButton != null)
            {
                startScanButton.gameObject.SetActive(true);
                var btnText = startScanButton.GetComponentInChildren<TextMeshProUGUI>();
                if (btnText != null) btnText.text = "+ Scan More";
            }
            
            UpdateStatusText($"Collection: {validLabels.Count} items.\nDrag to map or Scan more.");
            
            InitializePlacementPhase(validLabels);
        }
        #endregion

        #region Placement Phase (Unchanged - keeping original code)
        private void InitializePlacementPhase(List<string> itemsToPlace)
        {
            if (dockContainer != null)
            {
                dockContainer.transform.localPosition = new Vector3(0, -0.1f, 0.4f);
                SpawnDockObjects(itemsToPlace);
                dockContainer.SetActive(false);
            }
        }

        private void SpawnDockObjects(List<string> itemIds)
        {
            foreach (Transform child in dockContainer.transform)
            {
                if (child.gameObject.name.StartsWith("DockSlot_"))
                    Destroy(child.gameObject);
            }

            int slotCount = itemIds.Count;
            float slotWidth = 0.1f;
            float slotSpacing = 0.12f;
            float totalWidth = (slotCount - 1) * slotSpacing;
            float startX = -totalWidth / 2f;

            for (int i = 0; i < slotCount; i++)
            {
                string itemId = itemIds[i];
                
                ItemDefinition? itemDef = availableItems.FirstOrDefault(
                    item => item.id.ToLower() == itemId.ToLower()
                );

                if (!itemDef.HasValue || itemDef.Value.prefab == null) continue;

                GameObject slot = new GameObject($"DockSlot_{i}_{itemId}");
                slot.transform.SetParent(dockContainer.transform, false);
                slot.transform.localPosition = new Vector3(startX + i * slotSpacing, 0, 0);

                GameObject obj = Instantiate(itemDef.Value.prefab, slot.transform);
                obj.name = itemId;
                obj.transform.localPosition = Vector3.zero;
                obj.transform.localRotation = Quaternion.identity;

                DraggableObject draggable = obj.GetComponent<DraggableObject>();
                if (draggable == null)
                    draggable = obj.AddComponent<DraggableObject>();

                float targetSize = calculatedObjectScale.x;
                draggable.SetTargetSizeInMeters(targetSize);

                if (useAutoFit)
                    AutoFitObjectToSlot(obj, slotWidth);
            }
        }

        private void AutoFitObjectToSlot(GameObject obj, float maxSlotSize)
        {
            Renderer[] rends = obj.GetComponentsInChildren<Renderer>();
            if (rends.Length == 0) return;

            Bounds totalBounds = rends[0].bounds;
            foreach (Renderer r in rends) totalBounds.Encapsulate(r.bounds);

            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;

            totalBounds = rends[0].bounds;
            foreach (Renderer r in rends) totalBounds.Encapsulate(r.bounds);

            Vector3 size = totalBounds.size;
            var dims = new[] {
                new { axis = 0, val = size.x },
                new { axis = 1, val = size.y },
                new { axis = 2, val = size.z }
            }.OrderByDescending(d => d.val).ToArray();

            Vector3 longestAxis = Vector3.zero;
            longestAxis[dims[0].axis] = 1f;
            Vector3 midAxis = Vector3.zero;
            midAxis[dims[1].axis] = 1f;

            Quaternion rotToUp = Quaternion.FromToRotation(longestAxis, Vector3.up);
            Vector3 midAxisAfterRot1 = rotToUp * midAxis;
            Quaternion rotToRight = Quaternion.FromToRotation(midAxisAfterRot1, Vector3.right);
            Quaternion finalRotation = rotToRight * rotToUp;
            obj.transform.localRotation = finalRotation;

            float maxDimensionLength = dims[0].val;
            if (maxDimensionLength > 0)
            {
                float targetSize = maxSlotSize * slotFillRatio;
                float factor = targetSize / maxDimensionLength;
                obj.transform.localScale = Vector3.one * factor;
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

            gamePlaneAnchor = new GameObject("GamePlane_Anchor");
            gamePlaneAnchor.transform.position = spawnPos;
            gamePlaneAnchor.transform.rotation = spawnRot;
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


            hitPlane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            hitPlane.name = "Hit_Plane";
            hitPlane.transform.SetParent(gamePlaneAnchor.transform, false);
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
            foreach (Transform t in obj.transform) SetLayerRecursively(t.gameObject, layer);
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

                GameObject bladeModel = Instantiate(bladeModelPrefab, bladeRoot.transform);
                bladeModel.name = "Model_AutoCentered";
                bladeModel.transform.localScale = new Vector3(0.006f, 0.006f, 0.006f);
                bladeModel.transform.localRotation = Quaternion.Euler(90f, 0, 0);

                MeshFilter mf = bladeModel.GetComponent<MeshFilter>();
                if (mf == null) mf = bladeModel.GetComponentInChildren<MeshFilter>();

                if (mf != null)
                {
                    Vector3 geometricCenter = mf.sharedMesh.bounds.center;
                    Vector3 finalOffset = bladeModel.transform.localRotation * 
                        Vector3.Scale(geometricCenter, bladeModel.transform.localScale);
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
        #endregion
    }
}
