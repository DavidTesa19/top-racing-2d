using UnityEngine;

/// <summary>
/// Represents a single wheel with physics calculations for a 2D top-down racing game.
/// Handles slip angle, slip ratio, tire forces, and force application.
/// </summary>
public class WheelPhysics2D : MonoBehaviour
{
    public enum WheelPosition 
    { 
        FrontLeft = 0, 
        FrontRight = 1, 
        RearLeft = 2, 
        RearRight = 3 
    }

    [Header("Identification")]
    [Tooltip("Which corner of the vehicle this wheel is located")]
    public WheelPosition position;
    
    [Tooltip("Is this wheel receiving power from the engine?")]
    public bool isDrivenWheel;
    
    [Tooltip("Is this wheel steered by driver input?")]
    public bool isSteeringWheel;

    [Header("Steering")]
    [Tooltip("Current steering angle in degrees")]
    public float steeringAngleDeg;

    [Header("Runtime Physics Data")]
    [Tooltip("Velocity of the car at this wheel's position (world space)")]
    public Vector2 velocityAtWheel;
    
    [Tooltip("Velocity of the wheel in its local coordinate system")]
    public Vector2 velocityLocal;
    
    [Tooltip("Angular velocity of the wheel in rad/s")]
    public float wheelAngularVelocityRad;
    
    [Tooltip("Linear speed of wheel contact patch (m/s)")]
    public float wheelSpeedMs;
    
    [Tooltip("Slip angle: angle between wheel heading and velocity direction (degrees)")]
    public float slipAngleDeg;
    
    [Tooltip("Slip ratio: difference between wheel speed and ground speed (0-1+)")]
    public float slipRatio;
    
    [Tooltip("Normal load on this wheel (Newtons)")]
    public float normalLoad;
    
    [Tooltip("Torque applied to this wheel from drivetrain (N·m)")]
    public float appliedTorque;
    
    [Tooltip("Brake torque applied (N·m)")]
    public float brakeTorque;

    [Header("Output Forces")]
    [Tooltip("Total tire force in world space (N)")]
    public Vector2 tireForceWorld;
    
    [Tooltip("Longitudinal force (forward/back in wheel coords) (N)")]
    public float longitudinalForce;
    
    [Tooltip("Lateral force (sideways in wheel coords) (N)")]
    public float lateralForce;
    
    [Tooltip("Is this wheel currently locked (sliding)?")]
    public bool isLocked;

    [Header("Debug Visualization")]
    [Tooltip("Show force vectors in scene view")]
    public bool showForceGizmos = true;
    
    [Tooltip("Show velocity and slip angle visualization")]
    public bool showVelocityGizmos = true;
    
    [Tooltip("Show load as circle radius")]
    public bool showLoadGizmo = true;

    // Private references
    private Rigidbody2D rb;
    private Transform wheelTransform;
    private float previousLongitudinalForce;

    /// <summary>
    /// Initialize the wheel with references
    /// </summary>
    public void Initialize(Rigidbody2D carRigidbody)
    {
        rb = carRigidbody;
        wheelTransform = transform;
        
        // Set initial load (will be updated by load transfer)
        normalLoad = 2500f; // ~250kg per wheel for 1000kg car
    previousLongitudinalForce = 0f;
    }

    /// <summary>
    /// Calculate the velocity at this wheel's position
    /// Takes into account both linear and angular velocity of the car
    /// </summary>
    public void CalculateWheelVelocity()
    {
        if (rb == null) return;
        
        // Get velocity at this wheel's position (includes rotation)
        velocityAtWheel = rb.GetPointVelocity(wheelTransform.position);
        
        // Transform to wheel's local space
        velocityLocal = wheelTransform.InverseTransformDirection(velocityAtWheel);
    }

    /// <summary>
    /// Calculate slip angle: the angle between wheel heading and velocity direction
    /// Positive = wheel pointing more toward outside of turn
    /// </summary>
    public void CalculateSlipAngle()
    {
        // If wheel is barely moving, no meaningful slip angle
        if (velocityAtWheel.magnitude < 0.1f)
        {
            slipAngleDeg = 0f;
            return;
        }

        // Get wheel heading direction (just use the wheel's UP direction in 2D)
        // The wheel transform already accounts for steering angle
        Vector2 wheelHeading = wheelTransform.up;

        // Get velocity direction
        Vector2 velocityDir = velocityAtWheel.normalized;

        // Calculate signed angle between wheel heading and velocity
        // Positive = wheel points more to the right of velocity (slip to left)
        // Negative = wheel points more to the left of velocity (slip to right)
        slipAngleDeg = Vector2.SignedAngle(wheelHeading, velocityDir);
        
        // Clamp to reasonable range
        slipAngleDeg = Mathf.Clamp(slipAngleDeg, -90f, 90f);
    }

    /// <summary>
    /// Calculate slip ratio: difference between wheel rotation speed and ground speed
    /// 0 = no slip, >0 = wheel spinning faster (acceleration), <0 = wheel locked (braking)
    /// Uses proper wheel angular velocity integration with inertia
    /// </summary>
    public void CalculateSlipRatio(float wheelRadius, float deltaTime)
    {
        if (wheelRadius <= 0f || deltaTime <= 0f)
        {
            slipRatio = 0f;
            return;
        }

        // Ground speed component along wheel forward (can be negative when reversing)
        float groundSpeed = velocityLocal.y;

        // Wheel inertia (typical for car wheel + tire: 1-2 kg·m²)
        // Using simplified formula: I = 0.5 * mass * radius²
        // For a 20kg wheel with 0.3m radius: I ≈ 0.9 kg·m²
        float wheelInertia = 1.5f; // kg·m²

        // Net torque on wheel = applied torque - tire resistance - brake torque
        // Tire resistance torque = longitudinalForce * wheelRadius
        float tireResistanceTorque = previousLongitudinalForce * wheelRadius;

        // Brake torque always opposes rotation (fall back to vehicle velocity if wheel almost stopped)
        float referenceSpeed = Mathf.Abs(wheelAngularVelocityRad) > 0.1f
            ? wheelAngularVelocityRad
            : (Mathf.Abs(groundSpeed) > 0.1f ? groundSpeed / Mathf.Max(wheelRadius, 0.01f) : Mathf.Sign(appliedTorque));
        float brakeOpposingTorque = brakeTorque * Mathf.Sign(referenceSpeed);

        float netTorque = appliedTorque - tireResistanceTorque - brakeOpposingTorque;

        // Angular acceleration: α = τ / I
        float angularAcceleration = netTorque / wheelInertia;

        // Update wheel angular velocity: ω_new = ω_old + α * Δt
        wheelAngularVelocityRad += angularAcceleration * deltaTime;

        // Apply damping to prevent unrealistic oscillations (5% per frame)
        wheelAngularVelocityRad *= 0.95f;

        // Calculate wheel linear speed at contact patch: v_wheel = ω * r
        float wheelLinearSpeed = wheelAngularVelocityRad * wheelRadius;
        wheelSpeedMs = Mathf.Abs(wheelLinearSpeed);

        // Calculate slip ratio
        if (Mathf.Abs(groundSpeed) > 0.1f)
        {
            // Standard slip ratio formula: λ = (v_wheel - v_ground) / v_ground
            float denom = Mathf.Abs(groundSpeed);
            slipRatio = (wheelLinearSpeed - groundSpeed) / denom;
        }
        else if (Mathf.Abs(wheelLinearSpeed) > 0.1f)
        {
            slipRatio = Mathf.Sign(wheelLinearSpeed); // Full slip if wheel spinning but not moving
        }
        else
        {
            slipRatio = 0f;
        }

    // Clamp to realistic range (Box2D wheels rarely exceed ~200% slip before fully free-spinning)
    slipRatio = Mathf.Clamp(slipRatio, -1f, 2f);
        
        // Check if wheel is locked
        isLocked = slipRatio < -0.95f || (brakeTorque > normalLoad * wheelRadius * 2f);
    }

    /// <summary>
    /// Calculate tire forces using the tire model
    /// This is called after slip angle and slip ratio are computed
    /// </summary>
    public void CalculateTireForces(WheelsPart wheelData)
    {
        if (wheelData == null)
        {
            longitudinalForce = 0f;
            lateralForce = 0f;
            tireForceWorld = Vector2.zero;
            return;
        }

        // Calculate lateral force from slip angle
        lateralForce = TireModel2D.CalculateLateralForce(
            slipAngleDeg,
            normalLoad,
            wheelData.tirePeakMu,
            wheelData.peakSlipAngleDeg,
            wheelData.loadSensitivity,
            wheelData.tireStiffness
        );

        // Calculate longitudinal force from slip ratio
        longitudinalForce = TireModel2D.CalculateLongitudinalForce(
            slipRatio,
            normalLoad,
            wheelData.tirePeakMu,
            wheelData.peakSlipRatio,
            wheelData.loadSensitivity
        );

        // Apply friction circle to limit combined forces
        Vector2 combinedForces = TireModel2D.ApplyFrictionCircle(
            longitudinalForce,
            lateralForce,
            wheelData.tirePeakMu * normalLoad
        );

        longitudinalForce = combinedForces.x;
        lateralForce = combinedForces.y;

        // Convert from wheel local space to world space
        Vector2 forward = wheelTransform.up; // In Unity 2D, "up" is forward
        Vector2 right = wheelTransform.right;

        tireForceWorld = forward * longitudinalForce + right * lateralForce;
    }

    /// <summary>
    /// Apply the calculated tire force to the car's rigidbody at this wheel's position
    /// </summary>
    public void ApplyForceToRigidbody()
    {
        if (rb == null) return;
        
        rb.AddForceAtPosition(tireForceWorld, wheelTransform.position);
    }

    /// <summary>
    /// Reset all forces and torques (called at start of physics frame)
    /// </summary>
    public void ResetForFrame()
    {
        previousLongitudinalForce = longitudinalForce;
        appliedTorque = 0f;
        brakeTorque = 0f;
        longitudinalForce = 0f;
        lateralForce = 0f;
        tireForceWorld = Vector2.zero;
    }

    /// <summary>
    /// Debug visualization in Scene view
    /// </summary>
    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        // Force vector (red)
        if (showForceGizmos && tireForceWorld.magnitude > 0.1f)
        {
            Gizmos.color = Color.red;
            float forceMagnitude = tireForceWorld.magnitude;
            float forceScale = Mathf.Min(forceMagnitude / 1000f, 3f); // Scale for visibility
            Vector3 forceEnd = transform.position + (Vector3)tireForceWorld.normalized * forceScale;
            Gizmos.DrawLine(transform.position, forceEnd);
            Gizmos.DrawSphere(forceEnd, 0.05f);
        }

        // Velocity direction (blue)
        if (showVelocityGizmos && velocityAtWheel.magnitude > 0.1f)
        {
            Gizmos.color = Color.blue;
            Vector3 velEnd = transform.position + (Vector3)velocityAtWheel.normalized * 0.5f;
            Gizmos.DrawLine(transform.position, velEnd);
        }

        // Wheel heading (green)
        if (showVelocityGizmos)
        {
            Gizmos.color = Color.green;
            Vector3 headingEnd = transform.position + transform.up * 0.5f;
            Gizmos.DrawLine(transform.position, headingEnd);
        }

        // Load indicator (yellow circle - larger = more load)
        if (showLoadGizmo)
        {
            Gizmos.color = Color.yellow;
            float loadRadius = Mathf.Clamp(normalLoad / 5000f, 0.05f, 0.4f);
            Gizmos.DrawWireSphere(transform.position, loadRadius);
        }

        // Slip angle indicator (cyan line perpendicular to wheel)
        if (showVelocityGizmos && Mathf.Abs(slipAngleDeg) > 0.5f)
        {
            Gizmos.color = Color.cyan;
            float slipScale = Mathf.Abs(slipAngleDeg) / 20f; // Scale for visibility
            Vector3 slipDir = transform.right * Mathf.Sign(slipAngleDeg);
            Gizmos.DrawLine(transform.position, transform.position + slipDir * slipScale);
        }
    }
}
