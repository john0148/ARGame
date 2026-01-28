using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

namespace LabAR.Vehicle
{
    /// <summary>
    /// Vehicle Module - Physics-based car controller
    /// Đã cập nhật: Hiển thị lý do thua cụ thể lên UI (Lose Reason Text).
    /// </summary>
    public class CarController : MonoBehaviour
    {
        #region UI References - MEMBER B
        [Header("UI References - MEMBER B")]
        [SerializeField] private Button leftButton;   // Optional
        [SerializeField] private Button rightButton;  // Optional
        [SerializeField] private TextMeshProUGUI speedText;
        [SerializeField] private GameObject bottomPanel;
        [SerializeField] private Button startScanButton;
        #endregion

        #region Car Components
        [Header("Car Components")]
        [SerializeField] private Rigidbody carRigidbody;
        [SerializeField] private Transform carModel;          // Optional visual tilt
        [SerializeField] private Collider carCollider;        // Optional
        #endregion

        #region Movement Settings (README)
        [Header("Movement Settings (README)")]
        [SerializeField] private float baseSpeed = 3.5f;              // constant speed on flat/uphill
        [SerializeField] private float downhillBoostSpeed = 2.5f;     // extra speed when downhill
        [SerializeField] private float turnSpeed = 80f;               // degrees per second
        #endregion

        #region Physics Settings
        [Header("Physics Settings")]
        [SerializeField] private float maxSlopeAngle = 45f;           // steeper => fall
        [SerializeField] private float groundRayDistance = 2f;        // raycast down
        [SerializeField] private float fallDistanceThreshold = 3f;    // meters below startPosition => fall
        [SerializeField] private LayerMask groundMask;

        [Header("Rigidbody Defaults")]
        [SerializeField] private float mass = 10f;
        [SerializeField] private float drag = 0.5f;
        [SerializeField] private float angularDrag = 0.5f;
        #endregion

        #region Optional VFX
        [Header("VFX (Optional)")]
        [SerializeField] private ParticleSystem dustEffect;
        [SerializeField] private ParticleSystem collisionEffect;
        #endregion

        [Header("Surface Change Lose Condition")]
        [SerializeField] private LayerMask drivableMask;        // tick layer Drivable/Ground
        [SerializeField] private float maxTransitionAngle = 45f;
        [SerializeField] private float transitionEpsilon = 0.5f; // tránh lỗi ranh giới
        [SerializeField] private float minUpDot = 0.4f;          // bỏ qua mặt gần đứng/cạnh

        private Collider lastGroundCollider = null;
        private Vector3 lastGroundNormal = Vector3.up;
        private bool hasLastGround = false;

        [Header("Surface Transition Rules")]
        [SerializeField] private float groundedGraceTime = 0.15f; // thời gian đứng ổn định trước khi xét chuyển mặt
        private bool isGrounded = false;
        private float groundedTimer = 0f;

        [Header("Air Drop Lose Condition")]
        [SerializeField] private float fallDropThreshold = 3f;   // rơi quá 3m trong 1 cú rơi => thua
        private bool wasGrounded = false;
        private bool isAirborne = false;
        private float peakY = 0f;

        #region State
        private bool isTurningLeft = false;
        private bool isTurningRight = false;
        private bool hasStartPosition = false;
        private Vector3 lastPosition;
        private float stuckTimer = 0f;

        [SerializeField] private float stuckSpeedThreshold = 0.05f; // m/s coi như đứng yên
        [SerializeField] private float stuckTimeToLose = 2.0f;       // đứng yên 2s => thua

        private bool isGameStarted = false;
        private bool hasReachedEnd = false;
        private bool hasFallen = false;

        private float currentSpeed = 0f;
        private Vector3 startPosition;
        #endregion

        #region Win/Lose UI + Restart
        [Header("Win/Lose UI + Restart")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;
        // --- MỚI THÊM: Biến Text để hiện lý do thua ---
        [SerializeField] private TextMeshProUGUI loseReasonText; 
        [SerializeField] private float restartDelay = 2.0f;
        [SerializeField] private string sceneToReload = "ARScene";
        private bool isEnding = false;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            InitializeCar();
        }

        private void FixedUpdate()
        {
            if (!isGameStarted || hasReachedEnd || hasFallen)
                return;

            CheckSurfaceTransitionAngle();
            if (hasFallen) return;

            // Only compute speed (boost), no lose here
            UpdateSpeedFromSlopeOnly();

            ApplyForwardMovement();
            ApplyTurning();

            CheckStuck();
            CheckAirDropFall();
        }

        private void Update()
        {
            UpdateSpeedUI();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("EndPoint"))
            {
                OnReachedEnd();
                return;
            }
            HandleCollision(collision);
            Debug.Log("COLLIDE WITH: " + collision.gameObject.name +
                          " layer=" + LayerMask.LayerToName(collision.gameObject.layer));
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isGameStarted || hasFallen || hasReachedEnd) return;
            if (other == null) return;

            if (other.CompareTag("EndPoint"))
            {
                OnReachedEnd();
                return;
            }

            if (other.CompareTag("Obstacle"))
            {
                OnCarFell("Hit obstacle!");
                return;
            }
            if (other.CompareTag("Water"))
            {
                OnCarFell("Fell into water!");
                return;
            }
        }
        #endregion

        #region Initialization
        private void InitializeCar()
        {
            if (carRigidbody == null)
            {
                carRigidbody = GetComponent<Rigidbody>();
                if (carRigidbody == null)
                    carRigidbody = gameObject.AddComponent<Rigidbody>();
            }

            // Recommended settings
            carRigidbody.useGravity = true;
            carRigidbody.mass = mass;
            carRigidbody.drag = drag;
            carRigidbody.angularDrag = angularDrag;
            carRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            carRigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            // Prevent flipping
            carRigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            if (carCollider == null)
            {
                carCollider = GetComponentInChildren<Collider>();
            }
        }
        #endregion

        #region Public API (UI + Integration)
        public void TurnLeft(bool isPressed)
        {
            isTurningLeft = isPressed;
            if (isPressed) isTurningRight = false; // optional priority rule
        }

        public void TurnRight(bool isPressed)
        {
            isTurningRight = isPressed;
            if (isPressed) isTurningLeft = false; // optional priority rule
        }

        public void StartGame(Vector3 startPos, Vector3 endPos)
        {
            // 1. Đặt vị trí xuất phát (nâng lên 1 chút để không kẹt sàn)
            Vector3 spawnPos = startPos + Vector3.up * 0.05f;
            carRigidbody.position = spawnPos;
            transform.position = spawnPos;

            // 2. Tính hướng từ Start -> End
            Vector3 direction = (endPos - startPos);
            direction.y = 0f; // Chỉ lấy hướng ngang mặt đất

            // [DEBUG] Vẽ đường màu đỏ nối từ Start đến End để kiểm tra
            Debug.DrawLine(startPos, endPos, Color.red, 10f);

            // 3. Xoay xe hướng về đích
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
                carRigidbody.rotation = targetRotation;
                transform.rotation = targetRotation;
            }

            // 4. Lưu vị trí & Reset trạng thái
            startPosition = startPos;
            hasStartPosition = true;

            carRigidbody.isKinematic = false;
            carRigidbody.velocity = Vector3.zero;
            carRigidbody.angularVelocity = Vector3.zero;

            // Reset các biến trạng thái game
            currentSpeed = baseSpeed;
            isGameStarted = true;
            hasReachedEnd = false;
            hasFallen = false;

            // Reset các biến điều khiển
            isTurningLeft = false;
            isTurningRight = false;

            // Reset các biến check kẹt/rơi
            lastPosition = carRigidbody.position;
            stuckTimer = 0f;
            isAirborne = false;
            wasGrounded = false;
            peakY = transform.position.y;
            isGrounded = false;
            groundedTimer = 0f;

            if (dustEffect != null) dustEffect.Play();

            Debug.Log($"[CarController] StartGame! Dir: {direction.normalized} | Start: {startPos} | End: {endPos}");
        }

        public void StopGame()
        {
            isGameStarted = false;
            currentSpeed = 0f;
            isTurningLeft = false;
            isTurningRight = false;

            if (carRigidbody != null)
            {
                carRigidbody.velocity = Vector3.zero;
                carRigidbody.angularVelocity = Vector3.zero;
            }

            if (dustEffect != null) dustEffect.Stop();
        }

        public float GetCurrentSpeed() => currentSpeed;
        public bool IsGameStarted() => isGameStarted;
        public bool HasFallen() => hasFallen;
        public bool HasReachedEnd() => hasReachedEnd;
        #endregion

        #region Movement + Turning
        private void ApplyForwardMovement()
        {
            Vector3 fwd = transform.forward;
            fwd.y = 0f;                 // nếu bạn muốn xe chỉ chạy ngang
            fwd.Normalize();

            Vector3 forwardMovement = fwd * currentSpeed * Time.fixedDeltaTime;
            carRigidbody.MovePosition(carRigidbody.position + forwardMovement);
        }

        private void ApplyTurning()
        {
            if (isTurningLeft && isTurningRight)
                return;

            float turnDir = 0f;
            if (isTurningLeft) turnDir = -1f;
            if (isTurningRight) turnDir = 1f;

            if (Mathf.Abs(turnDir) < 0.001f)
            {
                // Return model tilt to neutral
                if (carModel != null)
                {
                    carModel.localRotation = Quaternion.Lerp(
                        carModel.localRotation,
                        Quaternion.identity,
                        Time.fixedDeltaTime * 8f
                    );
                }
                return;
            }

            float turnAmount = turnDir * turnSpeed * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
            carRigidbody.MoveRotation(carRigidbody.rotation * turnRotation);

            // Optional visual tilt
            if (carModel != null)
            {
                float tiltZ = -turnDir * 12f;
                carModel.localRotation = Quaternion.Lerp(
                    carModel.localRotation,
                    Quaternion.Euler(0f, 0f, tiltZ),
                    Time.fixedDeltaTime * 8f
                );
            }
        }
        #endregion

        #region Slope + Fall + Stuck

        private void CheckAirDropFall()
        {
            bool groundedNow = TryGetGround(out RaycastHit hit);

            if (groundedNow)
            {
                // Vừa đáp xuống đất sau khi bay/rơi
                if (isAirborne)
                {
                    float landingY = transform.position.y;
                    float drop = peakY - landingY;

                    if (drop > fallDropThreshold)
                    {
                        OnCarFell($"Hard drop: {drop:F2}m (limit {fallDropThreshold:F2}m)");
                        return;
                    }

                    isAirborne = false;
                }
                wasGrounded = true;
                return;
            }

            // Không grounded => đang bay/rơi
            if (!isAirborne)
            {
                isAirborne = true;
                peakY = transform.position.y; // bắt đầu cú rơi/bay
            }
            else
            {
                // cập nhật đỉnh cao nhất trong lúc bay
                if (transform.position.y > peakY)
                    peakY = transform.position.y;
            }

            wasGrounded = false;
        }

        private bool TryGetGround(out RaycastHit hit)
        {
            Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;
            if (!Physics.Raycast(rayOrigin, Vector3.down, out hit, groundRayDistance, drivableMask))
                return false;

            // Bỏ qua hit vào mặt cạnh/tường (normal không hướng lên đủ)
            if (Vector3.Dot(hit.normal, Vector3.up) < minUpDot)
                return false;

            return true;
        }

        private void CheckSurfaceTransitionAngle()
        {
            bool groundedNow = TryGetGround(out RaycastHit hit);

            // 1) Nếu KHÔNG grounded (đang bay/rơi) => bỏ qua check góc gãy
            if (!groundedNow)
            {
                isGrounded = false;
                groundedTimer = 0f;
                return;
            }

            // 2) Nếu VỪA mới grounded (vừa đáp xuống) => set mốc surface nhưng chưa xét
            if (!isGrounded)
            {
                isGrounded = true;
                groundedTimer = 0f;

                hasLastGround = true;
                lastGroundCollider = hit.collider;
                lastGroundNormal = hit.normal;
                return;
            }

            // 3) Đang grounded liên tục -> đếm thời gian ổn định
            groundedTimer += Time.fixedDeltaTime;

            // Trong grace time: cập nhật mốc theo surface hiện tại, nhưng không xét thua
            if (groundedTimer < groundedGraceTime)
            {
                lastGroundCollider = hit.collider;
                lastGroundNormal = hit.normal;
                return;
            }

            // 4) Sau khi ổn định, nếu bắt đầu chuyển sang object khác -> xét góc
            Collider currentCollider = hit.collider;
            Vector3 currentNormal = hit.normal;

            if (!hasLastGround)
            {
                hasLastGround = true;
                lastGroundCollider = currentCollider;
                lastGroundNormal = currentNormal;
                return;
            }

            if (currentCollider != lastGroundCollider)
            {
                float transitionAngle = Vector3.Angle(lastGroundNormal, currentNormal);

                if (transitionAngle > maxTransitionAngle + transitionEpsilon)
                {
                    OnCarFell($"Surface change too sharp: {transitionAngle:F1}°");
                    return;
                }

                // OK -> cập nhật mốc
                lastGroundCollider = currentCollider;
                lastGroundNormal = currentNormal;
            }
            else
            {
                lastGroundNormal = currentNormal;
            }
        }

        private void UpdateSpeedFromSlopeOnly()
        {
            if (!TryGetGround(out RaycastHit hit))
            {
                currentSpeed = baseSpeed;
                return;
            }

            Vector3 n = hit.normal;
            Vector3 slopeForward = Vector3.ProjectOnPlane(transform.forward, n).normalized;
            bool isDownhill = Vector3.Dot(slopeForward, Vector3.up) < -0.1f;

            currentSpeed = isDownhill ? (baseSpeed + downhillBoostSpeed) : baseSpeed;
        }

        private void CheckFallDistance()
        {
            if (!hasStartPosition) return;

            float fallDistance = startPosition.y - transform.position.y;
            if (fallDistance > fallDistanceThreshold)
            {
                OnCarFell($"Fall distance exceeded: {fallDistance:F2}m");
            }
        }

        [SerializeField] private float minForwardProgressPerSec = 0.10f; // m/s theo hướng forward coi như còn tiến được

        private void CheckStuck()
        {
            Vector3 delta = carRigidbody.position - lastPosition;

            // chỉ đo component tiến về phía trước (dọc hướng xe)
            float forwardProgress = Vector3.Dot(delta, transform.forward); // mét / tick
            float forwardSpeed = forwardProgress / Time.fixedDeltaTime;    // m/s

            if (forwardSpeed < minForwardProgressPerSec)
            {
                stuckTimer += Time.fixedDeltaTime;
                if (stuckTimer >= stuckTimeToLose)
                    OnCarFell($"Stuck for {stuckTimer:F1}s");
            }
            else
            {
                stuckTimer = 0f;
            }

            lastPosition = carRigidbody.position;
        }

        #endregion

        #region Game Over Logic

        // --- CẬP NHẬT: Nhận lý do thua và hiển thị ---
        private void OnCarFell(string reason)
        {
            if (hasFallen)
                return;

            hasFallen = true;
            isGameStarted = false;

            Debug.Log($"[CarController] Car fell! Game Over. Reason: {reason}");

            // Stop movement
            if (carRigidbody != null)
            {
                carRigidbody.velocity = Vector3.zero;
                carRigidbody.angularVelocity = Vector3.zero;
                carRigidbody.isKinematic = true;
            }

            if (dustEffect != null) dustEffect.Stop();
            
            // Truyền lý do vào hàm UI
            ShowLoseAndRestart(reason);
        }

        private void OnReachedEnd()
        {
            if (hasReachedEnd)
                return;

            hasReachedEnd = true;
            isGameStarted = false;

            Debug.Log("[CarController] Reached End Point! You Win!");

            if (carRigidbody != null)
            {
                carRigidbody.velocity = Vector3.zero;
                carRigidbody.angularVelocity = Vector3.zero;
            }

            if (dustEffect != null) dustEffect.Stop();
            ShowWinAndRestart();
        }

        private void ShowWinAndRestart()
        {
            if (isEnding) return;
            isEnding = true;
            
            if (bottomPanel != null) bottomPanel.SetActive(false);

            if (speedText != null) speedText.text = "Speed: 0.0 km/h";
            
            if (startScanButton != null) startScanButton.gameObject.SetActive(true);
            
            if (winPanel != null) winPanel.SetActive(true);
            if (losePanel != null) losePanel.SetActive(false);

            StartCoroutine(ReloadSceneAfterDelay());
        }

        // --- CẬP NHẬT: Hiển thị text lý do thua ---
        private void ShowLoseAndRestart(string reason)
        {
            if (isEnding) return;
            isEnding = true;
            
            if (bottomPanel != null) bottomPanel.SetActive(false);

            if (speedText != null) speedText.text = "Speed: 0.0 km/h";
            
            if (startScanButton != null) startScanButton.gameObject.SetActive(true);

            // Gán chữ lý do thua
            if (loseReasonText != null)
            {
                loseReasonText.text = "YOU LOSE!\n" + reason;
            }

            if (losePanel != null) losePanel.SetActive(true);
            if (winPanel != null) winPanel.SetActive(false);

            StartCoroutine(ReloadSceneAfterDelay());
        }

        private IEnumerator ReloadSceneAfterDelay()
        {
            yield return new WaitForSeconds(restartDelay);
            SceneManager.LoadScene(sceneToReload);
        }
        #endregion

        #region UI Update
        private void UpdateSpeedUI()
        {
            if (speedText == null)
                return;

            // currentSpeed đang là m/s (vì bạn nhân với Time.fixedDeltaTime khi MovePosition)
            float speedMs = isGameStarted ? currentSpeed : 0f;
            float speedKmh = speedMs * 3.6f;

            speedText.text = $"Speed: {speedKmh:F1} km/h";
        }
        #endregion

        #region Collision (Optional)
        private void HandleCollision(Collision collision)
        {
            if (collisionEffect != null && !collisionEffect.isPlaying)
                collisionEffect.Play();

            if (collision != null && collision.gameObject != null && collision.gameObject.CompareTag("Obstacle"))
            {
                currentSpeed = Mathf.Max(baseSpeed, currentSpeed - 1f);
                Debug.Log("[CarController] Hit obstacle (physic)!");
            }
        }
        #endregion
    }
}