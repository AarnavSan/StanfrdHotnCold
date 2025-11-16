using UnityEngine;
using SecureFab.Training;
using Unity.XR.PXR;

/// <summary>
/// Main controller for SecureFab training demo.
/// Replaces UFODemo.cs from the SecureMR sample.
/// Runs YOLO object detection and validates training steps.
/// 
/// INTEGRATION NOTES:
/// - This script follows the same structure as UFODemo.cs
/// - Reference YOLODemo.cs for SecureMR pipeline implementation
/// - TODO sections mark where you need to add actual SecureMR API calls
/// </summary>
public class TrainingDemo : MonoBehaviour
{
    #region Inspector Fields

    [Header("ML Models")]
    [Tooltip("YOLO model for object detection (yolov8n_fp16_qnn229.bytes)")]
    public TextAsset yoloModel;

    [Header("Pipeline Settings")]
    [Tooltip("Number of frames to run (-1 = infinite)")]
    public int numFramesToRun = -1;

    [Tooltip("Interval between pipeline runs (seconds)")]
    public float intervalBetweenPipelineRuns = 0.033f; // ~30 FPS

    [Header("References")]
    [Tooltip("Reference to StepManager in scene")]
    public StepManager stepManager;

    [Header("Zone Configuration")]
    [Tooltip("Zone detection thresholds (normalized 0-1)")]
    [Range(0f, 0.5f)]
    public float leftZoneX = 0.33f;

    [Range(0.5f, 1f)]
    public float rightZoneX = 0.66f;

    [Range(0f, 0.5f)]
    public float topZoneY = 0.33f;

    [Range(0.5f, 1f)]
    public float bottomZoneY = 0.66f;

    [Header("Detection Settings")]
    [Tooltip("YOLO confidence threshold")]
    [Range(0f, 1f)]
    public float confidenceThreshold = 0.5f;

    [Tooltip("Minimum frames with matching config before validation")]
    [Range(1, 30)]
    public int stabilityFrames = 5;

    [Header("Debug")]
    [Tooltip("Enable debug logging")]
    public bool debugLogging = true;

    [Tooltip("Show zone visualizations (editor only)")]
    public bool showZoneGizmos = true;

    #endregion

    #region Private Fields

    private PXR_Manager pxrManager;
    private float pipelineTimer = 0f;
    private int frameCount = 0;
    private bool isInitialized = false;

    // Stability tracking
    private ExpectedConfig lastDetectedConfig;
    private int stableFrameCount = 0;
    private bool lastValidationResult = false;

    // YOLO class names (adjust based on your trained model)
    // These should match the object detection classes in your YOLO model
    private readonly string[] classNames = new string[]
    {
        "bottle",   // class 0
        "cup",      // class 1
        "scissors", // class 2
        "book"      // class 3
    };

    // TODO: Add SecureMR pipeline reference
    // private SecureMRPipeline pipeline;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        InitializeDemo();
    }

    private void Update()
    {
        if (!isInitialized) return;

        // Check if we've reached frame limit
        if (numFramesToRun >= 0 && frameCount >= numFramesToRun)
        {
            LogDebug("Frame limit reached, stopping.");
            enabled = false;
            return;
        }

        // Run pipeline at specified interval
        pipelineTimer += Time.deltaTime;
        if (pipelineTimer >= intervalBetweenPipelineRuns)
        {
            pipelineTimer = 0f;
            RunDetectionPipeline();
            frameCount++;
        }
    }

    private void OnDrawGizmos()
    {
#if UNITY_EDITOR
        if (!showZoneGizmos) return;

        // Draw zone boundaries (editor visualization)
        DrawZoneBoundaries();
#endif
    }

    #endregion

    #region Initialization

    private void InitializeDemo()
    {
        LogDebug("Initializing TrainingDemo...");

        // Find PXR_Manager (should be on XR Origin)
        pxrManager = FindObjectOfType<PXR_Manager>();
        if (pxrManager == null)
        {
            Debug.LogError("[TrainingDemo] PXR_Manager not found! Make sure XR Origin is in scene.");
            enabled = false;
            return;
        }

        // Verify StepManager reference
        if (stepManager == null)
        {
            Debug.LogError("[TrainingDemo] StepManager reference missing! Drag TrainingManager GameObject to inspector.");
            enabled = false;
            return;
        }

        if (!stepManager.IsInitialized)
        {
            Debug.LogError("[TrainingDemo] StepManager failed to initialize!");
            enabled = false;
            return;
        }

        // Verify YOLO model is assigned
        if (yoloModel == null)
        {
            Debug.LogError("[TrainingDemo] YOLO model not assigned! Drag yolov8n_fp16_qnn229.bytes to inspector.");
            enabled = false;
            return;
        }

        // Subscribe to step changes
        stepManager.onStepChanged.AddListener(OnStepChanged);
        stepManager.onConfigurationValidated.AddListener(OnConfigValidated);

        // Initialize SecureMR pipeline
        InitializeSecureMRPipeline();

        isInitialized = true;
        LogDebug($"Initialized successfully. Starting with {stepManager.CurrentStep.title}");
    }

    /// <summary>
    /// Initialize the SecureMR YOLO pipeline.
    /// TODO: Implement actual SecureMR pipeline setup based on YOLODemo.cs
    /// </summary>
    private void InitializeSecureMRPipeline()
    {
        LogDebug("Initializing SecureMR YOLO pipeline...");
        
        // TODO: Replace with actual SecureMR API calls
        // Reference: YOLODemo.cs from SecureMR-Unity-Sample
        
        /* EXAMPLE PSEUDO-CODE (from YOLODemo.cs structure):
         * 
         * 1. Create pipeline
         * pipeline = new SecureMRPipeline();
         * 
         * 2. Add camera operator
         * var cameraOp = new RectifiedVstAccessOperator();
         * pipeline.AddOperator(cameraOp);
         * 
         * 3. Add YOLO inference operator
         * var yoloOp = new RunModelInferenceOperator(yoloModel.bytes);
         * pipeline.AddOperator(yoloOp);
         * 
         * 4. Add post-processing for bounding boxes
         * var postProcessOp = new YOLOPostProcessOperator();
         * pipeline.AddOperator(postProcessOp);
         * 
         * 5. Build and initialize
         * pipeline.Build();
         * pipeline.Initialize();
         */

        LogDebug("SecureMR pipeline initialized (TODO: complete implementation)");
    }

    #endregion

    #region Detection Pipeline

    /// <summary>
    /// Run the YOLO detection pipeline and validate configuration.
    /// </summary>
    private void RunDetectionPipeline()
    {
        // TODO: Replace with actual SecureMR pipeline execution
        // Reference: YOLODemo.cs for implementation details
        
        /* EXAMPLE PSEUDO-CODE:
         * 
         * 1. Run pipeline
         * pipeline.Run();
         * 
         * 2. Get detection results
         * var detectionsTensor = pipeline.GetOutputTensor("detections");
         * 
         * 3. Parse detections
         * var detections = ParseYOLODetections(detectionsTensor);
         * 
         * 4. Map to zones and validate
         * ProcessDetections(detections);
         */

        // For development/testing, you can uncomment this to simulate detections:
        // SimulateDetections();
    }

    /// <summary>
    /// Process YOLO detections and update configuration.
    /// </summary>
    private void ProcessDetections(YOLODetection[] detections)
    {
        if (detections == null || detections.Length == 0)
        {
            // No objects detected - empty configuration
            ProcessConfiguration(new ExpectedConfig());
            return;
        }

        // Filter by confidence
        int validCount = 0;
        foreach (var detection in detections)
        {
            if (detection.confidence >= confidenceThreshold)
                validCount++;
        }

        LogDebug($"Frame {frameCount}: {validCount}/{detections.Length} detections above threshold");

        // Map detections to zones
        ExpectedConfig detected = MapDetectionsToZones(detections);
        ProcessConfiguration(detected);
    }

    /// <summary>
    /// Process detected configuration with stability checking.
    /// </summary>
    private void ProcessConfiguration(ExpectedConfig detected)
    {
        // Check if configuration is stable
        if (lastDetectedConfig != null && lastDetectedConfig.Matches(detected))
        {
            stableFrameCount++;
        }
        else
        {
            stableFrameCount = 0;
            lastDetectedConfig = detected;
        }

        // Only validate if configuration has been stable
        if (stableFrameCount >= stabilityFrames)
        {
            // Validate with StepManager
            bool isValid = stepManager.ValidateConfiguration(detected);
            
            // Log only on state change
            if (isValid != lastValidationResult)
            {
                LogDebug($"Config validation changed: {(isValid ? "VALID" : "INVALID")} - {detected}");
                lastValidationResult = isValid;
            }
        }
    }

    #endregion

    #region Zone Mapping

    /// <summary>
    /// Map YOLO detections to board zones.
    /// </summary>
    private ExpectedConfig MapDetectionsToZones(YOLODetection[] detections)
    {
        ExpectedConfig config = new ExpectedConfig();

        foreach (var detection in detections)
        {
            // Skip low-confidence detections
            if (detection.confidence < confidenceThreshold)
                continue;

            // Get object name from class ID
            string objectName = GetObjectName(detection.classId);
            if (string.IsNullOrEmpty(objectName))
            {
                LogDebug($"Unknown class ID: {detection.classId}");
                continue;
            }

            // Determine zone from bounding box center
            string zone = GetZoneFromPosition(detection.centerX, detection.centerY);
            if (string.IsNullOrEmpty(zone))
            {
                LogDebug($"{objectName} is in undefined zone (center)");
                continue;
            }

            // Assign to config (first detection per zone wins)
            AssignToZone(config, zone, objectName);
        }

        return config;
    }

    /// <summary>
    /// Determine which zone a point belongs to based on normalized coordinates.
    /// </summary>
    private string GetZoneFromPosition(float x, float y)
    {
        // Check horizontal zones first (LEFT/RIGHT)
        if (x < leftZoneX)
            return "left";
        
        if (x > rightZoneX)
            return "right";

        // Check vertical zones (TOP/BOTTOM)
        if (y < topZoneY)
            return "top";
        
        if (y > bottomZoneY)
            return "bottom";

        // Object in center/undefined zone
        return null;
    }

    /// <summary>
    /// Assign object to zone in configuration.
    /// First detection per zone wins to avoid conflicts.
    /// </summary>
    private void AssignToZone(ExpectedConfig config, string zone, string objectName)
    {
        switch (zone.ToLower())
        {
            case "left":
                if (string.IsNullOrEmpty(config.left))
                {
                    config.left = objectName;
                    LogDebug($"Assigned {objectName} to LEFT zone");
                }
                break;

            case "right":
                if (string.IsNullOrEmpty(config.right))
                {
                    config.right = objectName;
                    LogDebug($"Assigned {objectName} to RIGHT zone");
                }
                break;

            case "top":
                if (string.IsNullOrEmpty(config.top))
                {
                    config.top = objectName;
                    LogDebug($"Assigned {objectName} to TOP zone");
                }
                break;

            case "bottom":
                if (string.IsNullOrEmpty(config.bottom))
                {
                    config.bottom = objectName;
                    LogDebug($"Assigned {objectName} to BOTTOM zone");
                }
                break;
        }
    }

    /// <summary>
    /// Get object name from YOLO class ID.
    /// </summary>
    private string GetObjectName(int classId)
    {
        if (classId >= 0 && classId < classNames.Length)
            return classNames[classId];
        return null;
    }

    #endregion

    #region Event Handlers

    /// <summary>
    /// Called when the training step changes.
    /// </summary>
    private void OnStepChanged(Step newStep)
    {
        LogDebug($"Step changed: {newStep.GetSummary()}");
        
        // Reset stability tracking when step changes
        stableFrameCount = 0;
        lastDetectedConfig = null;
        lastValidationResult = false;
    }

    /// <summary>
    /// Called when configuration is validated.
    /// </summary>
    private void OnConfigValidated(bool isValid)
    {
        // Optional: Add visual/audio feedback here
        // For example: haptic feedback, UI color change, sound effect
    }

    #endregion

    #region Debug & Visualization

    private void LogDebug(string message)
    {
        if (debugLogging)
        {
            Debug.Log($"[TrainingDemo] {message}");
        }
    }

#if UNITY_EDITOR
    /// <summary>
    /// Draw zone boundaries in editor (Scene view only).
    /// </summary>
    private void DrawZoneBoundaries()
    {
        // This is a visual aid for the editor
        // In reality, zones are defined in normalized image space (0-1)
        // Here we just show a representative visualization

        Vector3 center = transform.position + Vector3.forward * 2f;
        float size = 2f;

        // LEFT zone (red)
        Gizmos.color = Color.red;
        Vector3 leftCenter = center + Vector3.left * size * 0.33f;
        Gizmos.DrawWireCube(leftCenter, Vector3.one * 0.5f);

        // RIGHT zone (blue)
        Gizmos.color = Color.blue;
        Vector3 rightCenter = center + Vector3.right * size * 0.33f;
        Gizmos.DrawWireCube(rightCenter, Vector3.one * 0.5f);

        // TOP zone (green)
        Gizmos.color = Color.green;
        Vector3 topCenter = center + Vector3.up * size * 0.33f;
        Gizmos.DrawWireCube(topCenter, Vector3.one * 0.5f);

        // BOTTOM zone (yellow)
        Gizmos.color = Color.yellow;
        Vector3 bottomCenter = center + Vector3.down * size * 0.33f;
        Gizmos.DrawWireCube(bottomCenter, Vector3.one * 0.5f);
    }
#endif

    /// <summary>
    /// Simulate detections for testing without SecureMR.
    /// Remove this in production.
    /// </summary>
    private void SimulateDetections()
    {
        // Example: Simulate Step 1 (bottle in left)
        if (stepManager.CurrentStepIndex == 1)
        {
            var detections = new YOLODetection[]
            {
                new YOLODetection(0.2f, 0.5f, 0.1f, 0.1f, 0, 0.9f) // bottle at left
            };
            ProcessDetections(detections);
        }
    }

    #endregion

    #region Helper Structures

    /// <summary>
    /// Structure representing a YOLO detection result.
    /// Adjust fields to match your actual YOLO model output format.
    /// </summary>
    public struct YOLODetection
    {
        public float centerX;      // Normalized x coordinate (0-1)
        public float centerY;      // Normalized y coordinate (0-1)
        public float width;        // Normalized width (0-1)
        public float height;       // Normalized height (0-1)
        public int classId;        // Object class ID
        public float confidence;   // Detection confidence (0-1)

        public YOLODetection(float x, float y, float w, float h, int cls, float conf)
        {
            centerX = x;
            centerY = y;
            width = w;
            height = h;
            classId = cls;
            confidence = conf;
        }

        public override string ToString()
        {
            return $"Detection(class:{classId}, conf:{confidence:F2}, pos:({centerX:F2},{centerY:F2}))";
        }
    }

    #endregion
}
