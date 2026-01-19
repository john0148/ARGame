using UnityEngine;

namespace LabAR.Vehicle
{
    public class VehicleTestLauncher : MonoBehaviour
    {
        public CarController car;
        public Transform startPoint;
        public Transform endPoint;

        public void StartGame()
        {
            if (car == null || startPoint == null || endPoint == null)
            {
                Debug.LogError("[VehicleTestLauncher] Missing references.");
                return;
            }
            car.StartGame(startPoint.position, endPoint.position);
        }
    }
}
