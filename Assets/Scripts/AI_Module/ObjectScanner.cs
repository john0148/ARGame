using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TensorFlowLite;
using System.IO;
using UnityEngine.Networking;

namespace LabAR.AI
{
    /// <summary>
    ///  CLEANED VERSION: Passive Object Scanner
    /// Chỉ chịu trách nhiệm load Model và chạy AI.
    /// Mọi quyền điều khiển Camera và UI thuộc về ARGameManager.
    /// </summary>
    public class ObjectScanner : MonoBehaviour
    {
        #region YOLO Model Settings
        [Header("YOLO Model Settings")]
        [SerializeField] private string modelFileName = "yolo26n_float16.tflite";
        [SerializeField] private float detectionConfidenceThreshold = 0.50f;
        [SerializeField] private float iouThreshold = 0.45f;
        [SerializeField] private bool useGPU = false;
        
        // Core Detector
        private YOLODetector yoloDetector;
        public bool IsModelReady => yoloDetector != null;
        #endregion

        void Start()
        {
            StartCoroutine(LoadYOLOModel());
        }

        void OnDestroy()
        {
            if (yoloDetector != null)
            {
                yoloDetector.Dispose();
                yoloDetector = null;
            }
        }

        /// <summary>
        /// 1. Load Model (Giữ nguyên logic load cho Android/PC)
        /// </summary>
        IEnumerator LoadYOLOModel()
        {
            string modelPath = Path.Combine(Application.streamingAssetsPath, modelFileName);
            byte[] modelData = null;

            if (Application.platform == RuntimePlatform.Android)
            {
                using (UnityWebRequest www = UnityWebRequest.Get(modelPath))
                {
                    yield return www.SendWebRequest();
                    if (www.result != UnityWebRequest.Result.Success)
                    {
                        Debug.LogError($"[ObjectScanner] Load Error: {www.error}");
                        yield break;
                    }
                    modelData = www.downloadHandler.data;
                }
            }
            else
            {
                modelData = File.ReadAllBytes(modelPath);
            }

            try
            {
                // Fix lỗi GPU trên một số dòng máy cụ thể
                bool shouldUseGPU = useGPU;
                string deviceModel = SystemInfo.deviceModel.ToLower();
                if (deviceModel.Contains("redmi") || deviceModel.Contains("spes"))
                {
                    shouldUseGPU = false;
                }

                yoloDetector = new YOLODetector(modelData, detectionConfidenceThreshold, iouThreshold, shouldUseGPU);
                Debug.Log("[ObjectScanner]  Model Loaded Successfully!");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[ObjectScanner] Init Error: {e.Message}");
            }
        }

        // =========================================================
        //  API PUBLIC CHO ARGameManager GỌI
        // =========================================================

        /// <summary>
        /// Nhận Texture từ ARGameManager và chạy AI
        /// </summary>
        public void Invoke(Texture texture)
        {
            if (yoloDetector == null) return;
            yoloDetector.Invoke(texture);
        }

        /// <summary>
        /// Trả kết quả về cho ARGameManager
        /// </summary>
        public List<YOLODetector.DetectionResult> GetDetections()
        {
            if (yoloDetector == null) return new List<YOLODetector.DetectionResult>();
            return yoloDetector.GetDetections();
        }
    }
}