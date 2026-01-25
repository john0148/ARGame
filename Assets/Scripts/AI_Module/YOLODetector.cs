using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using TensorFlowLite;

namespace LabAR.AI
{
    /// <summary>
    /// YOLO Object Detector - Adapted from APPLAYDU's FaceDetect.cs pattern
    /// Detects 5 objects: cup, book, bottle, cell phone, keyboard
    /// </summary>
    public class YOLODetector : BaseVisionTask
    {
        #region Detection Result
        public class DetectionResult
        {
            public string className;
            public int classId;
            public float confidence;
            public Rect boundingBox; // Normalized [0,1]
            
            public override string ToString()
            {
                return $"{className} ({confidence:P0}) at {boundingBox}";
            }
        }
        #endregion

        #region COCO Class Mapping (5 target objects)
        private static readonly Dictionary<int, string> targetClasses = new Dictionary<int, string>
        {
            { 44, "spoon" },
            { 41, "surfboard" },
            { 66, "keyboard" },
            { 67, "cell phone" },
            { 73, "book" }
        };
        #endregion

        #region Model I/O
        // YOLO Post-Processed Output: [300, 6]
        // 300 = number of detections (NMS already applied by model)
        // 6 = [x1, y1, x2, y2, score, classId]
        private const int NUM_DETECTIONS = 300;
        private const int ATTRIBUTES_PER_DETECTION = 6;
        
        private float[,] output0 = new float[NUM_DETECTIONS, ATTRIBUTES_PER_DETECTION];
        #endregion

        #region Detection Settings
        private float scoreThreshold = 0.5f;
        private float iouThreshold = 0.45f;
        private int maxDetections = 10;
        #endregion

        #region Results
        private List<DetectionResult> allDetections = new List<DetectionResult>();
        private List<DetectionResult> filteredDetections = new List<DetectionResult>();
        #endregion

        #region Initialization
        public YOLODetector(byte[] modelData, float scoreThreshold = 0.5f, float iouThreshold = 0.45f, bool useGPU = false)
        {
            this.scoreThreshold = scoreThreshold;
            this.iouThreshold = iouThreshold;
            
            // Setup TFLite interpreter - CPU ONLY for stability
            var options = new InterpreterOptions();
            options.threads = 4; // Use 4 CPU threads for better performance
            
            Debug.Log("[YOLODetector] Using CPU-only mode (4 threads)");

            // Load model from byte array
            try
            {
                Load(modelData, options);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[YOLODetector] Failed to load model: {e.Message}");
                throw; // Re-throw to let caller handle
            }
            
            // Verify model input/output shapes
            var inputShape = interpreter.GetInputTensorInfo(0).shape;
            var outputShape = interpreter.GetOutputTensorInfo(0).shape;
            
            Debug.Log($"[YOLODetector] Model loaded: Input={string.Join("x", inputShape)}, Output={string.Join("x", outputShape)}");
            
            // Output buffer already initialized: [300, 6]
            // Note: Model already applies NMS, so we get pre-filtered detections
            
            AspectMode = AspectMode.Fill;
        }
        #endregion

        #region Processing Pipeline
        protected override void PreProcess(Texture texture)
        {
            // Convert texture to tensor (normalized [0,1])
            var input = textureToTensor.Transform(texture, textureToTensor.GetAspectScaledMatrix(texture, AspectMode));
            interpreter.SetInputTensorData(inputTensorIndex, input);
        }

        protected override void PostProcess()
        {
            // Get raw output from model
            interpreter.GetOutputTensorData(0, output0);
        }
        
        /// <summary>
        /// Run detection on input texture
        /// </summary>
        public void Invoke(Texture inputTexture)
        {
            // Run inference pipeline: PreProcess -> Invoke -> PostProcess
            PreProcess(inputTexture);
            interpreter.Invoke();
            PostProcess();
        }
        
        public List<DetectionResult> GetDetections()
        {
            return GetDetections(scoreThreshold, iouThreshold);
        }

        public List<DetectionResult> GetDetections(float scoreThreshold, float iouThreshold)
        {
            allDetections.Clear();
            
            // Parse post-processed YOLO output
            // Format: [x1, y1, x2, y2, score, classId]
            // Model already applied NMS, so we just filter by threshold
            for (int i = 0; i < NUM_DETECTIONS; i++)
            {
                float x1    = output0[i, 0];
                float y1    = output0[i, 1];
                float x2    = output0[i, 2];
                float y2    = output0[i, 3];
                float score = output0[i, 4];
                int classId = (int)output0[i, 5];
                
                // Filter by confidence threshold
                if (score < scoreThreshold)
                    continue;
                
                // Only process our 5 target classes
                if (!targetClasses.ContainsKey(classId))
                    continue;
                
                // Create detection result
                // Note: Coordinates should be normalized [0,1] or pixel values
                // If pixel values, divide by image dimensions (e.g., 640)
                allDetections.Add(new DetectionResult
                {
                    className = targetClasses[classId],
                    classId = classId,
                    confidence = score,
                    boundingBox = new Rect(x1, y1, x2 - x1, y2 - y1)
                });
            }
            
            // No NMS needed - model already did it!
            // Just return filtered detections
            return allDetections;
        }
        #endregion

        #region Helper Methods
        // IoU calculation kept for reference/debugging
        private float CalculateIoU(Rect a, Rect b)
        {
            float intersectionArea = Mathf.Max(0, Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin)) *
                                    Mathf.Max(0, Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin));
            
            float unionArea = a.width * a.height + b.width * b.height - intersectionArea;
            
            return unionArea > 0 ? intersectionArea / unionArea : 0;
        }
        #endregion

        #region Public API
        public DetectionResult GetBestDetection()
        {
            var detections = GetDetections();
            return detections.Count > 0 ? detections[0] : null;
        }
        
        public bool HasDetection(string className)
        {
            var detections = GetDetections();
            return detections.Any(d => d.className == className);
        }
        
        public void SetThresholds(float score, float iou)
        {
            scoreThreshold = score;
            iouThreshold = iou;
        }
        #endregion
    }
}
