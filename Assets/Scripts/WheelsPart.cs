using UnityEngine;

public class WheelsPart : MonoBehaviour
{
    [System.Serializable]
    public class WheelPrefabOverride
    {
        public WheelPhysics2D.WheelPosition position;
        public GameObject prefab;
    }

    [Header("Coefficient")]
    public float frictionCoefficient;

    [Header("Wheels")]
    public float tireAspectRatio;
    public float tireSideWallHeight;
    public float tireWidth;
    public float rimDiameter;
    public float rimDiameterMM;
    public float wheelDiameter;
    public float staticWheelRadius;
    public float dynamicWheelRadius;


    public GameObject[] tires;
    public float wheelRotation;

    [Header("Runtime Wheel Generation")]
    [Tooltip("If true, CarPhysics2D regenerates wheel transforms from BodyPart dimensions when this part is installed.")]
    public bool autoGenerateWheelGeometry = true;

    [Tooltip("If true, previously existing wheel GameObjects are destroyed and rebuilt using the prefabs below whenever this part is installed.")]
    public bool regenerateExistingWheels = true;

    [Tooltip("Default prefab instantiated for each wheel when regenerating geometry. Leave empty to spawn empty transforms with WheelPhysics2D.")]
    public GameObject defaultWheelPrefab;

    [Tooltip("Optional per-corner prefab overrides (e.g., different meshes front vs rear).")]
    public WheelPrefabOverride[] perWheelPrefabs;

    [Tooltip("Additional local offset applied after positioning each wheel (meters, before parent scaling). Useful for fine visual alignment.")]
    public Vector3 wheelVisualOffsetMeters = Vector3.zero;

    [Tooltip("Scale multiplier applied to spawned wheel prefabs. Useful when sprite/model units differ from car scale.")]
    public Vector3 wheelPrefabScale = Vector3.one;

    [Header("Tire Model Parameters")]
    [Tooltip("Slip angle where tire produces maximum lateral force (degrees, typically 8-12)")]
    [Range(5f, 15f)]
    public float peakSlipAngleDeg = 10f;
    
    [Tooltip("Slip ratio where tire produces maximum longitudinal force (0.1-0.15 typical)")]
    [Range(0.08f, 0.20f)]
    public float peakSlipRatio = 0.12f;
    
    [Tooltip("Peak friction coefficient for tire (1.0-1.2 for dry asphalt)")]
    [Range(0.7f, 1.5f)]
    public float tirePeakMu = 1.1f;
    
    [Tooltip("Sliding friction coefficient (lower than peak, 0.8-0.95 typical)")]
    [Range(0.6f, 1.2f)]
    public float tireSlideMu = 0.85f;
    
    [Tooltip("Load sensitivity: how much extra load reduces grip per Newton (0.1-0.2 typical)")]
    [Range(0.05f, 0.3f)]
    public float loadSensitivity = 0.15f;
    
    [Tooltip("Tire stiffness: how sharply tire responds to slip (N/deg, 10-20 typical)")]
    [Range(8f, 25f)]
    public float tireStiffness = 15f;
    
    [Tooltip("Rolling resistance coefficient (0.01-0.015 for car tires)")]
    [Range(0.008f, 0.020f)]
    public float rollingResistanceCoef = 0.012f;

    public CarPhysics2D carPhysics2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CalculateParameters();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CalculateParameters(){
        if (carPhysics2D == null)
        {
            carPhysics2D = GetComponentInParent<CarPhysics2D>();
        }

        float tireWidthMeters = tireWidth * 0.001f; // tireWidth provided in millimetres
        float aspectRatio = tireAspectRatio * 0.01f; // convert percentage to ratio
        tireSideWallHeight = aspectRatio * tireWidthMeters;

        rimDiameterMM = rimDiameter * 0.0254f; // rimDiameter stored in inches
        wheelDiameter = rimDiameterMM + 2f * tireSideWallHeight;
        staticWheelRadius = wheelDiameter * 0.5f;
        dynamicWheelRadius = staticWheelRadius;
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        CalculateParameters();
    }
#endif

    /// <summary>
    /// Resolve which prefab should be used for a specific wheel position.
    /// </summary>
    public GameObject GetPrefabForPosition(WheelPhysics2D.WheelPosition position)
    {
        if (perWheelPrefabs != null)
        {
            for (int i = 0; i < perWheelPrefabs.Length; i++)
            {
                var entry = perWheelPrefabs[i];
                if (entry != null && entry.prefab != null && entry.position == position)
                {
                    return entry.prefab;
                }
            }
        }

        return defaultWheelPrefab;
    }
}
