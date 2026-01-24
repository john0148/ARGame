using UnityEngine;

namespace LabAR.Vehicle
{
    public class WheelVisualAnimator : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private CarController car;   // kéo CarController vào
        [SerializeField] private Transform wheelFL;
        [SerializeField] private Transform wheelFR;
        [SerializeField] private Transform wheelRL;
        [SerializeField] private Transform wheelRR;

        [Header("Wheel Settings")]
        [SerializeField] private float wheelRadius = 0.32f;   // ch?nh theo model (m)
        [SerializeField] private Vector3 localSpinAxis = Vector3.right; // th? right ho?c forward
        [SerializeField] private bool invertSpin = false;

        [Header("Front Steer Visual (optional)")]
        [SerializeField] private float maxSteerAngle = 25f; // ch? ?? nhìn ??p
        [SerializeField] private bool steerFrontWheels = true;

        private void Reset()
        {
            car = GetComponent<CarController>();
        }

        private void Update()
        {
            if (car == null) return;

            float speed = car.IsGameStarted() ? car.GetCurrentSpeed() : 0f; // m/s
            // omega (rad/s) = v / r; convert to deg/s: * (180/pi)
            float degPerSec = (wheelRadius > 0.0001f) ? (speed / wheelRadius) * Mathf.Rad2Deg : 0f;
            if (invertSpin) degPerSec *= -1f;

            float delta = degPerSec * Time.deltaTime;

            Spin(wheelFL, delta);
            Spin(wheelFR, delta);
            Spin(wheelRL, delta);
            Spin(wheelRR, delta);

            // N?u mu?n bánh tr??c “li?c” theo h??ng r?:
            // V?i controller c?a b?n hi?n ch?a expose steer input,
            // nên ph?n này ?? optional (làm ? b??c sau n?u b?n mu?n).
        }

        private void Spin(Transform wheel, float deltaDeg)
        {
            if (wheel == null) return;
            wheel.Rotate(localSpinAxis, deltaDeg, Space.Self);
        }
    }
}
