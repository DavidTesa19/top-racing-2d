using UnityEngine;

/// <summary>
/// Differential component that handles torque distribution to wheels.
/// Supports RWD, FWD, and AWD configurations with different differential types.
/// </summary>
public class DifferentialPart : MonoBehaviour
{
    public enum DriveType 
    { 
        RWD,  // Rear-wheel drive
        FWD,  // Front-wheel drive
        AWD   // All-wheel drive
    }

    public enum DifferentialType 
    { 
        Open,         // Standard open differential (torque goes to wheel with less resistance)
        LimitedSlip,  // LSD - biases torque to wheel with more grip
        Locked        // Locked differential (equal torque always)
    }

    [Header("Drivetrain Configuration")]
    [Tooltip("Which wheels receive power from the engine")]
    public DriveType driveType = DriveType.RWD;
    
    [Tooltip("Type of differential for torque distribution")]
    public DifferentialType differentialType = DifferentialType.Open;

    [Header("Limited Slip Differential (LSD) Settings")]
    [Tooltip("How much the LSD tries to lock (0 = acts like open, 1 = acts like locked)")]
    [Range(0f, 1f)]
    public float lockingCoefficient = 0.3f;
    
    [Tooltip("LSD preload torque (N·m) - initial bias even with no speed difference")]
    public float preloadTorque = 50f;
    
    [Tooltip("How quickly LSD responds to wheel speed differences")]
    public float lsdResponseRate = 2f;

    [Header("AWD Settings")]
    [Tooltip("Percentage of torque sent to front axle in AWD (0 = RWD, 1 = FWD, 0.5 = 50/50)")]
    [Range(0f, 1f)]
    public float awdFrontBias = 0.4f;
    
    [Tooltip("Can AWD bias shift dynamically based on slip?")]
    public bool dynamicAWDBias = false;
    
    [Tooltip("How much bias shifts toward axle with more grip")]
    [Range(0f, 0.3f)]
    public float awdBiasRange = 0.1f;

    [Header("Runtime Info")]
    [Tooltip("Current torque split: [FL, FR, RL, RR]")]
    public float[] wheelTorques = new float[4];
    
    [Tooltip("Current torque split percentage for debug")]
    public float frontAxlePercent;
    public float rearAxlePercent;

    /// <summary>
    /// Distribute engine torque to all four wheels based on drivetrain configuration.
    /// Returns array of torques: [FrontLeft, FrontRight, RearLeft, RearRight]
    /// </summary>
    /// <param name="engineTorque">Total torque from engine (N·m)</param>
    /// <param name="wheels">Array of all four wheel physics components</param>
    /// <returns>Torque for each wheel</returns>
    public float[] DistributeTorque(float engineTorque, WheelPhysics2D[] wheels)
    {
        if (wheels == null || wheels.Length != 4)
        {
            Debug.LogError("DifferentialPart: Need exactly 4 wheels!");
            return new float[4];
        }

        // Reset torques
        wheelTorques = new float[4];

        // Distribute based on drive type
        switch (driveType)
        {
            case DriveType.RWD:
                DistributeToRearAxle(engineTorque, wheels);
                frontAxlePercent = 0f;
                rearAxlePercent = 100f;
                break;

            case DriveType.FWD:
                DistributeToFrontAxle(engineTorque, wheels);
                frontAxlePercent = 100f;
                rearAxlePercent = 0f;
                break;

            case DriveType.AWD:
                DistributeAWD(engineTorque, wheels);
                break;
        }

        return wheelTorques;
    }

    /// <summary>
    /// Distribute torque to rear wheels only (RWD)
    /// </summary>
    private void DistributeToRearAxle(float engineTorque, WheelPhysics2D[] wheels)
    {
        WheelPhysics2D rearLeft = wheels[2];
        WheelPhysics2D rearRight = wheels[3];

        float[] rearTorques = DistributeToTwoWheels(
            engineTorque,
            rearLeft.wheelSpeedMs,
            rearRight.wheelSpeedMs,
            rearLeft.normalLoad,
            rearRight.normalLoad
        );

        wheelTorques[2] = rearTorques[0]; // Rear left
        wheelTorques[3] = rearTorques[1]; // Rear right
    }

    /// <summary>
    /// Distribute torque to front wheels only (FWD)
    /// </summary>
    private void DistributeToFrontAxle(float engineTorque, WheelPhysics2D[] wheels)
    {
        WheelPhysics2D frontLeft = wheels[0];
        WheelPhysics2D frontRight = wheels[1];

        float[] frontTorques = DistributeToTwoWheels(
            engineTorque,
            frontLeft.wheelSpeedMs,
            frontRight.wheelSpeedMs,
            frontLeft.normalLoad,
            frontRight.normalLoad
        );

        wheelTorques[0] = frontTorques[0]; // Front left
        wheelTorques[1] = frontTorques[1]; // Front right
    }

    /// <summary>
    /// Distribute torque to all four wheels (AWD)
    /// </summary>
    private void DistributeAWD(float engineTorque, WheelPhysics2D[] wheels)
    {
        float frontBias = awdFrontBias;

        // Dynamic bias based on slip (optional)
        if (dynamicAWDBias)
        {
            // Calculate average slip on each axle
            float frontSlipAvg = (Mathf.Abs(wheels[0].slipRatio) + Mathf.Abs(wheels[1].slipRatio)) / 2f;
            float rearSlipAvg = (Mathf.Abs(wheels[2].slipRatio) + Mathf.Abs(wheels[3].slipRatio)) / 2f;

            // Shift bias toward axle with less slip (more grip)
            float slipDifference = rearSlipAvg - frontSlipAvg;
            float biasShift = Mathf.Clamp(slipDifference * awdBiasRange, -awdBiasRange, awdBiasRange);
            frontBias = Mathf.Clamp01(awdFrontBias + biasShift);
        }

        // Split torque between front and rear axles
        float frontAxleTorque = engineTorque * frontBias;
        float rearAxleTorque = engineTorque * (1f - frontBias);

        // Distribute to individual wheels on each axle
        float[] frontTorques = DistributeToTwoWheels(
            frontAxleTorque,
            wheels[0].wheelSpeedMs,
            wheels[1].wheelSpeedMs,
            wheels[0].normalLoad,
            wheels[1].normalLoad
        );

        float[] rearTorques = DistributeToTwoWheels(
            rearAxleTorque,
            wheels[2].wheelSpeedMs,
            wheels[3].wheelSpeedMs,
            wheels[2].normalLoad,
            wheels[3].normalLoad
        );

        wheelTorques[0] = frontTorques[0];
        wheelTorques[1] = frontTorques[1];
        wheelTorques[2] = rearTorques[0];
        wheelTorques[3] = rearTorques[1];

        // Update debug info
        frontAxlePercent = frontBias * 100f;
        rearAxlePercent = (1f - frontBias) * 100f;
    }

    /// <summary>
    /// Distribute torque between two wheels (left/right on an axle)
    /// Accounts for differential type
    /// </summary>
    /// <param name="axleTorque">Total torque for this axle</param>
    /// <param name="leftSpeed">Left wheel speed (m/s)</param>
    /// <param name="rightSpeed">Right wheel speed (m/s)</param>
    /// <param name="leftLoad">Left wheel normal load (N)</param>
    /// <param name="rightLoad">Right wheel normal load (N)</param>
    /// <returns>Array: [leftTorque, rightTorque]</returns>
    private float[] DistributeToTwoWheels(
        float axleTorque,
        float leftSpeed,
        float rightSpeed,
        float leftLoad,
        float rightLoad)
    {
        float[] torques = new float[2];

        switch (differentialType)
        {
            case DifferentialType.Open:
                // Open differential: equal torque to both wheels
                // In reality, torque goes to wheel with less resistance (wheelspan)
                // For simcade, we'll use simple 50/50 split with slight load bias
                float loadFactor = leftLoad / (leftLoad + rightLoad + 0.01f);
                torques[0] = axleTorque * 0.5f; // Left
                torques[1] = axleTorque * 0.5f; // Right
                break;

            case DifferentialType.LimitedSlip:
                // LSD: biases torque toward slower wheel (more grip)
                float speedDiff = Mathf.Abs(leftSpeed - rightSpeed);
                
                // Calculate locking effect (more lock with more speed difference)
                float lockEffect = Mathf.Clamp01(speedDiff / 5f) * lockingCoefficient;
                
                // Base split (50/50) modified by locking
                float baseSplit = 0.5f;
                float lockingBias = 0.4f; // How much LSD can bias (40% max)
                
                // Determine which wheel gets more torque
                if (leftSpeed < rightSpeed - 0.1f)
                {
                    // Left wheel slower = more grip = more torque
                    float leftBias = baseSplit + (lockingBias * lockEffect);
                    torques[0] = axleTorque * leftBias;
                    torques[1] = axleTorque * (1f - leftBias);
                }
                else if (rightSpeed < leftSpeed - 0.1f)
                {
                    // Right wheel slower = more grip = more torque
                    float rightBias = baseSplit + (lockingBias * lockEffect);
                    torques[0] = axleTorque * (1f - rightBias);
                    torques[1] = axleTorque * rightBias;
                }
                else
                {
                    // Similar speeds = equal split
                    torques[0] = axleTorque * 0.5f;
                    torques[1] = axleTorque * 0.5f;
                }
                
                // Add preload effect (minimum bias even with no speed diff)
                if (preloadTorque > 0f)
                {
                    float preloadEffect = Mathf.Min(preloadTorque / axleTorque, 0.1f);
                    torques[0] += preloadEffect * axleTorque * 0.5f;
                    torques[1] += preloadEffect * axleTorque * 0.5f;
                }
                break;

            case DifferentialType.Locked:
                // Locked differential: always equal torque
                // Both wheels forced to rotate at same speed
                torques[0] = axleTorque * 0.5f;
                torques[1] = axleTorque * 0.5f;
                break;
        }

        return torques;
    }

    /// <summary>
    /// Apply brake torque evenly to all wheels
    /// (Simplification: real cars have front bias, but for simcade this works well)
    /// </summary>
    /// <param name="brakeTorque">Total brake torque to distribute (N·m)</param>
    /// <param name="wheels">Array of all wheels</param>
    /// <param name="frontBrakeBias">Percentage of braking on front (typically 0.6-0.7)</param>
    public void ApplyBraking(float brakeTorque, WheelPhysics2D[] wheels, float frontBrakeBias = 0.65f)
    {
        if (wheels == null || wheels.Length != 4) return;

        float frontBrakeTorque = brakeTorque * frontBrakeBias;
        float rearBrakeTorque = brakeTorque * (1f - frontBrakeBias);

        // Distribute to wheels
        wheels[0].brakeTorque = frontBrakeTorque / 2f; // Front left
        wheels[1].brakeTorque = frontBrakeTorque / 2f; // Front right
        wheels[2].brakeTorque = rearBrakeTorque / 2f;  // Rear left
        wheels[3].brakeTorque = rearBrakeTorque / 2f;  // Rear right
    }
}
