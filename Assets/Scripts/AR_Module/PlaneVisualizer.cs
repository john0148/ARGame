using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// ⚠️ Adapted from _Common/Scripts/PlaneVisualizer.cs
// Simplified standalone version

namespace LabAR.AR
{
    [RequireComponent(typeof(ARPlane))]
    public class PlaneVisualizer : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool autoHide = true;
        
        private ARPlane arPlane;
        private MeshRenderer meshRenderer;
        private MeshFilter meshFilter;
        private MeshCollider meshCollider;
        private Mesh planeMesh;

        void Awake()
        {
            planeMesh = new Mesh();
            arPlane = GetComponent<ARPlane>();
            meshRenderer = GetComponent<MeshRenderer>();
            meshFilter = GetComponent<MeshFilter>();
            meshCollider = GetComponent<MeshCollider>();
        }

        void OnEnable()
        {
            arPlane.boundaryChanged += OnBoundaryChanged;
            UpdateVisibility();
            OnBoundaryChanged(default(ARPlaneBoundaryChangedEventArgs));
        }

        void OnDisable()
        {
            arPlane.boundaryChanged -= OnBoundaryChanged;
            UpdateVisibility();
        }

        void Update()
        {
            if (transform.hasChanged)
            {
                transform.hasChanged = false;
            }

            if (arPlane.subsumedBy != null)
            {
                DisableComponents();
            }
            else
            {
                UpdateVisibility();
            }
        }

        void OnBoundaryChanged(ARPlaneBoundaryChangedEventArgs eventArgs)
        {
            var boundary = arPlane.boundary;
            if (!ARPlaneMeshGenerators.GenerateMesh(planeMesh, new Pose(transform.localPosition, transform.localRotation), boundary))
                return;
                
            if (meshFilter != null)
                meshFilter.sharedMesh = planeMesh;
                
            if (meshCollider != null)
                meshCollider.sharedMesh = planeMesh;
        }

        void DisableComponents()
        {
            if (!autoHide)
                return;
                
            enabled = false;
            
            if (meshCollider != null)
                meshCollider.enabled = false;
                
            UpdateVisibility();
        }

        void UpdateVisibility()
        {
            bool visible = enabled 
                && arPlane.trackingState == TrackingState.Tracking 
                && ARSession.state == ARSessionState.SessionTracking 
                && arPlane.subsumedBy == null;

            SetVisible(visible);
        }

        void SetVisible(bool visible)
        {
            if (!autoHide)
                return;
                
            if (meshRenderer != null)
                meshRenderer.enabled = visible;
        }

        public Mesh GetMesh() => planeMesh;
    }
}
