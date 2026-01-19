using UnityEngine;

namespace LabAR.AR
{
    public class SpinningObstacle : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 300f; // Tốc độ xoay

        void Start()
        {
            // Đảm bảo object có Tag là "Obstacle" để Car script nhận diện (bạn cần tạo Tag này trong Unity)
            if (gameObject.tag == "Untagged")
            {
                gameObject.tag = "Obstacle";
            }
        }

        void Update()
        {
            // Xoay quanh trục Z, chiều dương là ngược kim đồng hồ (Counter-Clockwise)
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime, Space.Self);
        }

        // Logic va chạm
        private void OnTriggerEnter(Collider other)
        {
            Debug.Log("Car hit the blade! Game Over.");
            // Gọi hàm Die của xe ở đây nếu có reference, 
            // hoặc Car script tự xử lý khi va vào tag "Obstacle"
        }
    }
}