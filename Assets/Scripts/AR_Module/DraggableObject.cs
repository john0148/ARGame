using UnityEngine;
using LabAR.AR;

public class DraggableObject : MonoBehaviour
{
    // --- STATIC: QUẢN LÝ TRẠNG THÁI TOÀN CỤC ---
    // Biến này đảm bảo chỉ có 1 vật được xoay tại 1 thời điểm
    public static DraggableObject ActiveRotator = null;

    [Header("Status")]
    private bool isAnchored = false;
    private bool isDragging = false;
    private bool isValidPosition = true;

    // --- MODE CONTROL ---
    [Header("Interaction Settings")]
    [SerializeField] private bool isRotationMode = false;
    [SerializeField] private float rotationSpeed = 0.5f;
    [SerializeField] private float autoRotationSpeed = 50f;
    [SerializeField] private Color rotationModeColor = Color.yellow;
    [SerializeField] private Color errorColor = new Color(1f, 0f, 0f, 0.5f);

    // --- DOCK DATA ---
    private Vector3 originalDockPosition;
    private Quaternion originalDockRotation;
    private Vector3 originalDockScale;
    private Transform dockParent;

    private Vector2 lastMousePosition;
    private Vector3 draggingScale;
    private Vector3 gameScale = Vector3.one;

    private float lastTapTime = 0f;
    private float doubleTapDelay = 0.3f;

    private Camera cam;

    private Renderer[] renderers;
    private Color[] originalColors;

    void Start()
    {
        cam = Camera.main;
        dockParent = transform.parent;

        CenterMeshPivot();

        originalDockPosition = transform.localPosition;
        originalDockScale = transform.localScale;

        // Fix lỗi siêu nhỏ khi kéo
        draggingScale = originalDockScale * 4.0f;

        // --- BƯỚC 1: TĂNG KÍCH THƯỚC VA CHẠM (FIX KHÓ BẤM) ---
        EnsureClickableCollider();

        // --- BƯỚC 2: ĐIỀU CHỈNH GÓC XOAY TRÊN DOCK ---
        transform.localRotation = Quaternion.Euler(0, 0, 45f) * transform.localRotation * Quaternion.Euler(0, 180f, 0);
        originalDockRotation = transform.localRotation;

        renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            originalColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].material.HasProperty("_Color"))
                    originalColors[i] = renderers[i].material.color;
                else
                    originalColors[i] = Color.white;
            }
        }
    }

    void OnDisable()
    {
        // Nếu vật bị tắt hoặc hủy, trả lại quyền điều khiển cho hệ thống
        if (ActiveRotator == this) ActiveRotator = null;
    }

    // --- HÀM MỚI: TỰ ĐỘNG BƠM COLLIDER CHO DỄ BẤM ---
    private void EnsureClickableCollider()
    {
        Quaternion currentRot = transform.localRotation;
        Vector3 currentScale = transform.localScale;

        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        Bounds bounds = new Bounds(transform.position, Vector3.zero);
        Renderer[] rends = GetComponentsInChildren<Renderer>();
        if (rends.Length > 0)
        {
            bounds = rends[0].bounds;
            foreach (Renderer r in rends) bounds.Encapsulate(r.bounds);
        }

        BoxCollider boxCol = GetComponent<BoxCollider>();
        if (boxCol == null)
        {
            boxCol = gameObject.AddComponent<BoxCollider>();
        }

        boxCol.center = transform.InverseTransformPoint(bounds.center);
        boxCol.size = bounds.size;

        // --- CHỈNH SỬA QUAN TRỌNG: TĂNG VÙNG BẤM ---
        // Tăng độ dày tối thiểu lên 0.08 (8cm) - Gần bằng kích thước ô Dock
        // Điều này giúp người dùng bấm vào khoảng không xung quanh vật (trong dock) vẫn ăn.
        Vector3 s = boxCol.size;
        float clickPadding = 0.01f;
        if (s.x < clickPadding) s.x = clickPadding;
        if (s.y < clickPadding) s.y = clickPadding;
        if (s.z < clickPadding) s.z = clickPadding;
        boxCol.size = s;

        transform.localRotation = currentRot;
        transform.localScale = currentScale;
    }

    private void CenterMeshPivot()
    {
        Renderer[] rends = GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return;

        Bounds bounds = rends[0].bounds;
        foreach (Renderer r in rends) bounds.Encapsulate(r.bounds);

        Vector3 centerOffset = transform.position - bounds.center;
        foreach (Transform child in transform)
        {
            child.position += centerOffset;
        }
    }

    public void SetTargetSizeInMeters(float sizeInMeters)
    {
        Bounds totalBounds = new Bounds(transform.position, Vector3.zero);
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>();

        if (allRenderers.Length > 0)
        {
            totalBounds = allRenderers[0].bounds;
            for (int i = 1; i < allRenderers.Length; i++) totalBounds.Encapsulate(allRenderers[i].bounds);
        }

        if (transform.localScale.x == 0) return;

        float currentMaxDim = Mathf.Max(totalBounds.size.x, totalBounds.size.y, totalBounds.size.z);
        float rawSize = currentMaxDim / transform.localScale.x;

        if (rawSize > 0)
        {
            float factor = sizeInMeters / rawSize;
            this.gameScale = new Vector3(factor, factor, factor);
        }
        else
        {
            this.gameScale = new Vector3(0.2f, 0.2f, 0.2f);
        }
    }

    void Update()
    {
        HandleInput();
        HandleAutoRotation();
    }

    private void HandleAutoRotation()
    {
        // Tự động xoay khi ở trên Dock và không có ai đang chiếm quyền xoay
        if (!isAnchored && !isDragging && ActiveRotator == null)
        {
            transform.localRotation = Quaternion.AngleAxis(autoRotationSpeed * Time.deltaTime, Vector3.up) * transform.localRotation;
        }
    }

    private void HandleInput()
    {
        // 1. KHAI BÁO BIẾN CHUNG (Sẽ chứa dữ liệu dù là Touch hay Mouse)
        TouchPhase phase = TouchPhase.Canceled;
        Vector2 inputPosition = Vector2.zero;
        Vector2 inputDelta = Vector2.zero;

        // 2. LOGIC NHẬN DIỆN INPUT
        if (Input.touchCount > 0)
        {
            // --- TRƯỜNG HỢP: ĐIỆN THOẠI (TOUCH) ---
            Touch touch = Input.GetTouch(0);
            phase = touch.phase;
            inputPosition = touch.position;
            inputDelta = touch.deltaPosition;
        }
        else if (Input.GetMouseButton(0) || Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0))
        {
            // --- TRƯỜNG HỢP: MÁY TÍNH (MOUSE) ---
            inputPosition = Input.mousePosition;

            // Tự tính Delta (Hiện tại - Quá khứ)
            if (Input.GetMouseButtonDown(0))
            {
                phase = TouchPhase.Began;
                lastMousePosition = inputPosition; // Reset vị trí cũ khi mới bấm
                inputDelta = Vector2.zero;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                phase = TouchPhase.Ended;
                inputDelta = inputPosition - lastMousePosition;
            }
            else // Đang giữ chuột (GetMouseButton)
            {
                phase = TouchPhase.Moved;
                inputDelta = inputPosition - lastMousePosition;
                // Nếu chuột ko di chuyển thì delta = 0 -> coi như đứng yên
                if (inputDelta.sqrMagnitude < 0.1f) phase = TouchPhase.Stationary;
            }

            // Cập nhật vị trí cũ cho frame sau
            lastMousePosition = inputPosition;
        }
        else
        {
            // Không có input nào -> Thoát
            return;
        }

        // ---------------------------------------------------------
        // TỪ ĐÂY TRỞ XUỐNG: LOGIC XỬ LÝ KHÔNG ĐỔI
        // (Chỉ thay 'touch' bằng các biến 'phase', 'inputPosition', 'inputDelta')
        // ---------------------------------------------------------

        // --- LOGIC 1: NẾU ĐANG CÓ VẬT XOAY (Global Rotation) ---
        if (ActiveRotator != null)
        {
            if (ActiveRotator == this)
            {
                if (phase == TouchPhase.Moved)
                {
                    HandleRotationDrag(inputDelta); // Dùng biến inputDelta
                }
                else if (phase == TouchPhase.Began)
                {
                    Ray rayCheck = cam.ScreenPointToRay(inputPosition); // Dùng inputPosition
                    RaycastHit hitCheck;
                    if (Physics.Raycast(rayCheck, out hitCheck))
                    {
                        if (hitCheck.transform == this.transform || hitCheck.transform.IsChildOf(this.transform))
                        {
                            CheckDoubleTapForExit();
                        }
                    }
                }
                else if (phase == TouchPhase.Ended)
                {
                    CheckCollision();
                }
            }
            return;
        }

        // --- LOGIC 2: KÉO THẢ BÌNH THƯỜNG ---
        Ray ray = cam.ScreenPointToRay(inputPosition); // Dùng inputPosition

        if (phase == TouchPhase.Began)
        {
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == this.transform || hit.transform.IsChildOf(this.transform))
                {
                    if (isAnchored)
                    {
                        CheckDoubleTapForExit();
                        if (!isRotationMode)
                        {
                            isDragging = true;
                            OnPickUp();
                        }
                    }
                    else
                    {
                        isDragging = true;
                        OnPickUp();
                        DragOnPlane(ray);
                    }
                }
            }
        }
        else if (phase == TouchPhase.Moved && isDragging)
        {
            DragOnPlane(ray);
        }
        else if ((phase == TouchPhase.Ended || phase == TouchPhase.Canceled) && isDragging)
        {
            isDragging = false;
            OnDrop();
        }
    }
    private void CheckDoubleTapForExit()
    {
        if (Time.time - lastTapTime < doubleTapDelay)
        {
            ToggleRotationMode();
            lastTapTime = 0;
        }
        else
        {
            lastTapTime = Time.time;
        }
    }

    private void ToggleRotationMode()
    {
        isRotationMode = !isRotationMode;

        if (isRotationMode)
        {
            // Bật chế độ xoay -> Chiếm quyền điều khiển
            ActiveRotator = this;
            SetColorOverlayCustom(rotationModeColor);
        }
        else
        {
            // Tắt chế độ xoay -> Trả quyền
            if (ActiveRotator == this) ActiveRotator = null;
            CheckCollision();
        }
    }

    private void HandleRotationDrag(Vector2 delta)
    {
        // Xoay toàn màn hình: Không cần check Raycast
        float yRot = -delta.x * rotationSpeed;
        float xRot = delta.y * rotationSpeed;
        transform.Rotate(xRot, yRot, 0, Space.World);
        CheckCollision();
    }

    private void OnPickUp()
    {
        transform.SetParent(null);

        if (!isAnchored)
        {
            transform.localScale = draggingScale;
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }

        CheckCollision();
    }

    private void DragOnPlane(Ray ray)
    {
        RaycastHit[] hits = Physics.RaycastAll(ray, 100f);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.gameObject.name == "Hit_Plane")
            {
                Transform anchorTrans = hit.collider.transform.parent;
                Vector3 localPoint = anchorTrans.InverseTransformPoint(hit.point);

                localPoint.z = -0.1f;

                transform.position = anchorTrans.TransformPoint(localPoint);
                /* Vector3 localPoint = anchorTrans.InverseTransformPoint(hit.point);

                 // Khóa Y để object nằm trên mặt sàn (tùy độ dày HitPlane)
                 localPoint.y = 0.01f; // = 0.5 * thickness (0.02) để nằm đúng trên mặt

                 transform.position = anchorTrans.TransformPoint(localPoint);*/


                CheckCollision();
                return;
            }
        }
    }

    private void CheckCollision()
    {
        isValidPosition = true;
        Collider myCol = GetComponentInChildren<Collider>();

        if (myCol != null)
        {
            Collider[] hits = Physics.OverlapBox(myCol.bounds.center, myCol.bounds.extents * 0.95f, Quaternion.identity);

            foreach (var h in hits)
            {
                if (h.transform.IsChildOf(transform)) continue;

                if (h.CompareTag("StartPoint"))
                {
                    isValidPosition = false;
                    break;
                }
            }
        }

        UpdateVisualColor();
    }

    private void UpdateVisualColor()
    {
        if (!isValidPosition) SetColorOverlayCustom(errorColor);
        else if (isRotationMode) SetColorOverlayCustom(rotationModeColor);
        else ResetColorOriginal();
    }

    private void SetColorOverlayCustom(Color color)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            renderers[i].material.color = color;
        }
    }

    private void ResetColorOriginal()
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            renderers[i].material.color = originalColors[i];
        }
    }

    private void OnDrop()
    {
        if (isValidPosition) AnchorObject();
        else ReturnToDock();
        UpdateVisualColor();
    }

    private void SetLayerRecursively(GameObject root, int layer)
    {
        if (root == null) return;
        root.layer = layer;
        foreach (Transform child in root.transform)
            SetLayerRecursively(child.gameObject, layer);
    }


    private void AnchorObject()
    {
        isAnchored = true;
        if (ARGameManager.Instance != null && ARGameManager.Instance.GamePlane != null)
        {
            transform.SetParent(ARGameManager.Instance.GamePlane.transform, true);
            transform.localScale = gameScale;

            Vector3 pos = transform.localPosition;
            pos.z = -0.1f;
            transform.localPosition = pos;

            /*Vector3 pos = transform.localPosition;
            pos.y = 0.01f; // nằm trên sàn (tương ứng HitPlane thickness 0.02)
            transform.localPosition = pos;
            */

            SetLayerRecursively(gameObject, LayerMask.NameToLayer("Drivable"));

            var cols = GetComponentsInChildren<Collider>(true);
            foreach (var c in cols)
            {
                c.isTrigger = false;   // trở thành collider vật lý thật
                c.enabled = true;
            }


            if (transform.localRotation == Quaternion.identity)
            {
                transform.localRotation = Quaternion.Euler(0, 180, 0);
            }
            
        }
    }

    /*private void AnchorObject()
    {
        isAnchored = true;
        if (ARGameManager.Instance != null && ARGameManager.Instance.GamePlane != null)
        {
            transform.SetParent(ARGameManager.Instance.GamePlane.transform, true);
            transform.localScale = gameScale;

            // Ép road-piece nằm ngang
            Vector3 e = transform.localEulerAngles;
            e.x = 0f;
            e.z = 0f;
            transform.localEulerAngles = e;

            Vector3 pos = transform.localPosition;
            pos.z = -0.1f;
            transform.localPosition = pos;

            SetLayerRecursively(gameObject, LayerMask.NameToLayer("Drivable"));

            // Tắt trigger và bật collider
            var cols = GetComponentsInChildren<Collider>(true);
            foreach (var c in cols)
            {
                c.isTrigger = false;
                c.enabled = true;
            }
            // Bảo đảm scale không âm
            Vector3 ls = transform.localScale;
            ls.x = Mathf.Abs(ls.x);
            ls.y = Mathf.Abs(ls.y);
            ls.z = Mathf.Abs(ls.z);
            transform.localScale = ls;


            Renderer[] rends = GetComponentsInChildren<Renderer>();
            if (rends.Length > 0)
            {
                Bounds b = rends[0].bounds;
                foreach (var r in rends) b.Encapsulate(r.bounds);

                BoxCollider bc = GetComponent<BoxCollider>();
                if (bc == null) bc = gameObject.AddComponent<BoxCollider>();

                Vector3 localCenter = transform.InverseTransformPoint(b.center);
                Vector3 localSize = transform.InverseTransformVector(b.size);

                // Ép mọi trục về dương để tránh collider méo
                localSize = new Vector3(
                    Mathf.Abs(localSize.x),
                    Mathf.Abs(localSize.y),
                    Mathf.Abs(localSize.z)
                );

                // Biến thành mặt đường mỏng
                localSize.y = 0.05f;

                bc.center = localCenter + Vector3.up * (localSize.y * 0.5f);
                bc.size = localSize;
            }




            if (transform.localRotation == Quaternion.identity)
            {
                transform.localRotation = Quaternion.Euler(0, 180, 0);
            }

        }
    }*/


    private void ReturnToDock()
    {
        isValidPosition = true;
        isAnchored = false;
        isRotationMode = false;
        if (ActiveRotator == this) ActiveRotator = null; // Reset nếu đang xoay mà bị trả về

        if (dockParent != null) transform.SetParent(dockParent);

        transform.localPosition = originalDockPosition;
        transform.localRotation = originalDockRotation;
        transform.localScale = originalDockScale;
        // Bật lại trigger khi ở dock (chỉ để click, không va chạm vật lý)
        var cols = GetComponentsInChildren<Collider>(true);
        foreach (var c in cols)
        {
            c.isTrigger = true;
        }

        ResetColorOriginal();
    }
}