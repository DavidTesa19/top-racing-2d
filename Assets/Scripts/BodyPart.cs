using UnityEngine;

public class BodyPart : MonoBehaviour
{


    [Header("Body")]
    public float carMass;
    public float driverMass;
    public float massFactor;
    public float totalMass;
    public float carLength;
    public float carWidth;
    public float carHeight;
    public float roadLoadCoefficient;
    public float rearAxleLoadCoefficient;
    public float turningRadius = 6f;

    [Header("Drag")]
    public float airDragCoefficient;
    public float lateralDragCoefficient;
    public float frontalArea;
    public float lateralArea;

    [Header("Axles")]
    public Transform rearPivot;
    public Transform frontPivot;

    [Header("Wheel Geometry (mm)")]
    [Tooltip("Wheelbase measured between axle centers in millimetres")]
    public float wheelbase;

    [Tooltip("Front track width (distance between left/right wheel centers) in millimetres. If zero, falls back to car width.")]
    public float frontTrackWidth;

    [Tooltip("Rear track width (distance between left/right wheel centers) in millimetres. If zero, falls back to front track width.")]
    public float rearTrackWidth;

    [Tooltip("Percentage (0-100) of wheelbase measured from the rear axle to locate the front axle. 50 = centered relative to car pivot.")]
    [Range(30f, 70f)]
    public float frontAxlePositionPercent = 42f;

    [Header("Drifting")]
    public float weightDistributionRear;
    public float rearAxleDistance;

    [Header("2D Physics Properties")]
    [Tooltip("Rotational inertia around Z-axis (kg·m²) - affects how quickly car rotates")]
    public float momentOfInertia = 1500f;
    
    [Tooltip("Center of gravity X offset from car center (meters, 0 = centered)")]
    public float centerOfGravityX = 0f;
    
    [Tooltip("Center of gravity Y offset from car center (meters, negative = toward rear)")]
    public float centerOfGravityY = -0.1f;
    
    [Tooltip("Front weight distribution (0-1, where 0.5 = 50% front / 50% rear)")]
    [Range(0.3f, 0.7f)]
    public float frontWeightDistribution = 0.5f;
    
    [Tooltip("Effective CG height for load transfer calculations (meters, ~0.3-0.5 for cars)")]
    [Range(0.2f, 0.8f)]
    public float cgHeightForLoadTransfer = 0.35f;

    [Header("Ackermann Geometry Override")]
    [Tooltip("Override automatic calculations with manual values")]
    public bool overrideAckermannGeometry = false;
    
    [Tooltip("Wheelbase in meters (auto-calculated if not overridden)")]
    public float ackermannWheelbaseMeters = 2.5f;
    
    [Tooltip("Front track width in meters (auto-calculated if not overridden)")]
    public float ackermannFrontTrackMeters = 1.5f;
    
    [Tooltip("Minimum turning radius in meters (auto-calculated if not overridden)")]
    public float ackermannMinTurningRadiusMeters = 5.4f;

    [Tooltip("Keep Ackermann override values synced with current body dimensions")] 
    public bool autoSyncAckermannGeometry = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // Calculate total mass first (needed for other calculations)
        totalMass = carMass * massFactor + driverMass;
        
        rearAxleDistance = wheelbase * weightDistributionRear / 100;
        lateralArea = carHeight * carLength;

        // Auto-calculate moment of inertia if not manually set
        if (Mathf.Approximately(momentOfInertia, 1500f))
        {
            // Rough approximation: I = m * r²
            // For a car, we use approximate radius of gyration
            float radiusOfGyration = Mathf.Max(carLength, carWidth) / 1000f * 0.4f; // ~40% of max dimension
            momentOfInertia = totalMass * radiusOfGyration * radiusOfGyration;
        }

        SyncAckermannFromBodyDimensions();
        
        Debug.Log($"<color=cyan>BodyPart Initialized: totalMass = {totalMass}kg, momentOfInertia = {momentOfInertia}</color>");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SyncAckermannFromBodyDimensions()
    {
        if (!autoSyncAckermannGeometry)
        {
            return;
        }

    float wheelbaseMeters = GetWheelbaseMetersInternal();
    float trackWidthMeters = GetFrontTrackMetersInternal();

        CarPhysics2D car = GetComponentInParent<CarPhysics2D>();
        if (car != null)
        {
            float computedWheelbase = TryComputeWheelbaseFromCar(car);
            if (computedWheelbase > 0.5f)
            {
                wheelbaseMeters = computedWheelbase;
            }

            float computedTrack = TryComputeFrontTrackFromCar(car);
            if (computedTrack > 0.5f)
            {
                trackWidthMeters = computedTrack;
            }
        }

        if (wheelbaseMeters > 0.5f)
        {
            ackermannWheelbaseMeters = wheelbaseMeters;
        }

        if (trackWidthMeters > 0.5f)
        {
            ackermannFrontTrackMeters = trackWidthMeters;
        }

        if (turningRadius > 0f)
        {
            ackermannMinTurningRadiusMeters = Mathf.Max(1f, turningRadius);
        }
    }

    float TryComputeWheelbaseFromCar(CarPhysics2D car)
    {
        if (car == null)
        {
            return 0f;
        }

        Transform frontLeft = car.wheelFrontLeft;
        Transform rearLeft = car.wheelRearLeft;

        if (frontLeft == null || rearLeft == null)
        {
            return 0f;
        }

        Vector3 flLocal = car.transform.InverseTransformPoint(frontLeft.position);
        Vector3 rlLocal = car.transform.InverseTransformPoint(rearLeft.position);
        return Mathf.Abs(flLocal.y - rlLocal.y);
    }

    float TryComputeFrontTrackFromCar(CarPhysics2D car)
    {
        if (car == null)
        {
            return 0f;
        }

        Transform frontLeft = car.wheelFrontLeft;
        Transform frontRight = car.wheelFrontRight;

        if (frontLeft == null || frontRight == null)
        {
            return 0f;
        }

        Vector3 flLocal = car.transform.InverseTransformPoint(frontLeft.position);
        Vector3 frLocal = car.transform.InverseTransformPoint(frontRight.position);
        return Mathf.Abs(flLocal.x - frLocal.x);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (!UnityEditor.EditorApplication.isPlaying)
        {
            SyncAckermannFromBodyDimensions();
        }
    }
#endif

    float GetWheelbaseMetersInternal()
    {
        if (wheelbase > 0f)
        {
            return Mathf.Max(0.5f, wheelbase / 1000f);
        }

        if (ackermannWheelbaseMeters > 0f)
        {
            return Mathf.Max(0.5f, ackermannWheelbaseMeters);
        }

        return 2.48f;
    }

    float GetFrontTrackMetersInternal()
    {
        if (frontTrackWidth > 0f)
        {
            return Mathf.Max(0.5f, frontTrackWidth / 1000f);
        }

        if (carWidth > 0f)
        {
            return Mathf.Max(0.5f, carWidth / 1000f);
        }

        if (ackermannFrontTrackMeters > 0f)
        {
            return Mathf.Max(0.5f, ackermannFrontTrackMeters);
        }

        return 1.46f;
    }

    public float GetWheelbaseMeters()
    {
        return GetWheelbaseMetersInternal();
    }

    public float GetFrontTrackMeters()
    {
        return GetFrontTrackMetersInternal();
    }

    public float GetRearTrackMeters()
    {
        if (rearTrackWidth > 0f)
        {
            return Mathf.Max(0.5f, rearTrackWidth / 1000f);
        }

        // Fall back to front track if rear not provided
        return GetFrontTrackMetersInternal();
    }

    public float GetFrontAxlePercent01()
    {
        return Mathf.Clamp01(frontAxlePositionPercent / 100f);
    }
}
