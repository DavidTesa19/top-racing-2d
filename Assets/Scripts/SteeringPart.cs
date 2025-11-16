using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class SteeringPart : MonoBehaviour
{

    [Header("Steering")]
    public float turnPower;
    public float turnPowerDecreaseFactor;
    public float breakingPower;
    public float minTurningVelocity;
    public float rotationAngle;
    public float noInputSteeringIncrease;
    public float brakingPowerMultiplier;

    public float steeringScore;

    [Header("Steering Geometry")]
    [Tooltip("Steering ratio: how many degrees of input = 1 degree of wheel turn (15 = realistic)")]
    [Range(10f, 25f)]
    public float steeringRatio = 15f;
    
    [Tooltip("Maximum steering angle at full lock (degrees)")]
    [Range(25f, 45f)]
    public float maxSteeringAngleDeg = 35f;
    
    [Tooltip("Front toe angle (degrees, + = toe-in, - = toe-out)")]
    [Range(-2f, 2f)]
    public float toeAngleFrontDeg = 0f;
    
    [Tooltip("Rear toe angle (degrees, + = toe-in, - = toe-out)")]
    [Range(-2f, 2f)]
    public float toeAngleRearDeg = 0.2f;
    
    [Tooltip("Self-aligning torque coefficient (0-1, affects steering feel/feedback)")]
    [Range(0f, 1f)]
    public float selfAlignTorqueCoef = 0.5f;
    
    [Tooltip("Speed-sensitive steering reduction (higher = less steering at high speed)")]
    [Range(0f, 1f)]
    public float speedSteeringReduction = 0.3f;

    [Tooltip("Enable speed-sensitive steering (reduces angle as speed increases)")]
    public bool enableSpeedSensitiveSteering = false;

    [Tooltip("Speed at which maximum steering reduction is applied (m/s)")]
    public float speedSteeringMaxSpeed = 50f;

    // Start is called once before the 
    // first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        steeringScore = 2f * turnPower * Mathf.Pow(turnPowerDecreaseFactor, 1.5f);
        
    }

    // Update is called once per frame
    void Update()
    {
    }
}
