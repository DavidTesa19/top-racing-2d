using UnityEngine;

/// <summary>
/// Simplified tire force model for 2D top-down racing simulation.
/// Based on simplified Pacejka "Magic Formula" concepts adapted for simcade gameplay.
/// </summary>
public static class TireModel2D
{
    /// <summary>
    /// Calculate lateral (sideways) force from slip angle using simplified tire model.
    /// Returns force in Newtons.
    /// </summary>
    /// <param name="slipAngleDeg">Slip angle in degrees (angle between wheel heading and velocity)</param>
    /// <param name="normalLoad">Normal load on tire in Newtons</param>
    /// <param name="peakMu">Peak friction coefficient (typically 1.0-1.2 for dry asphalt)</param>
    /// <param name="peakSlipAngleDeg">Slip angle where peak force occurs (typically 8-12 degrees)</param>
    /// <param name="loadSensitivity">How much load affects peak friction (0.1-0.2 typical)</param>
    /// <param name="tireStiffness">Cornering stiffness - how sharply tire responds (10-20 typical)</param>
    public static float CalculateLateralForce(
        float slipAngleDeg,
        float normalLoad,
        float peakMu,
        float peakSlipAngleDeg,
        float loadSensitivity,
        float tireStiffness)
    {
        // Handle edge cases
        if (normalLoad < 10f) return 0f;
        if (Mathf.Abs(slipAngleDeg) < 0.01f) return 0f;

        // Load sensitivity: more load = slightly less grip per Newton (tire saturation)
        // Using normalized load around typical ~2500N per wheel
        float normalizedLoad = normalLoad / 2500f;
        float loadFactor = 1f - loadSensitivity * Mathf.Max(0f, normalizedLoad - 1f);
        loadFactor = Mathf.Clamp(loadFactor, 0.7f, 1.3f); // Prevent extreme values

        // Peak force this tire can produce
        float peakForce = peakMu * normalLoad * loadFactor;

        // Convert slip angle to radians for calculation
        float slipAngleRad = slipAngleDeg * Mathf.Deg2Rad;
        float peakSlipRad = peakSlipAngleDeg * Mathf.Deg2Rad;

        // Simplified Pacejka-like formula using sine function
        // This creates a curve that:
        // - Rises linearly at small slip angles (responsive)
        // - Peaks at the specified slip angle
        // - Gradually decreases after peak (sliding)
        
        float B = tireStiffness;  // Stiffness factor (affects initial slope)
        float C = 1.3f;           // Shape factor (affects peak sharpness)
        
        // Normalized slip input
        float normalizedSlip = slipAngleRad / peakSlipRad;
        
        // Magic formula simplified
        float force = peakForce * Mathf.Sin(C * Mathf.Atan(B * normalizedSlip));

        return force;
    }

    /// <summary>
    /// Calculate longitudinal (forward/backward) force from slip ratio.
    /// Positive slip = wheel spinning faster than ground (acceleration/wheelspin).
    /// Negative slip = wheel slower than ground (braking/locked wheel).
    /// </summary>
    /// <param name="slipRatio">Slip ratio (0 = no slip, 1 = wheel spinning 100% faster than ground)</param>
    /// <param name="normalLoad">Normal load on tire in Newtons</param>
    /// <param name="peakMu">Peak friction coefficient</param>
    /// <param name="peakSlipRatio">Slip ratio where peak force occurs (typically 0.1-0.15)</param>
    /// <param name="loadSensitivity">How much load affects peak friction</param>
    public static float CalculateLongitudinalForce(
        float slipRatio,
        float normalLoad,
        float peakMu,
        float peakSlipRatio,
        float loadSensitivity)
    {
        // Handle edge cases
        if (normalLoad < 10f) return 0f;
        if (Mathf.Abs(slipRatio) < 0.001f) return 0f;

        // Load sensitivity
        float normalizedLoad = normalLoad / 2500f;
        float loadFactor = 1f - loadSensitivity * Mathf.Max(0f, normalizedLoad - 1f);
        loadFactor = Mathf.Clamp(loadFactor, 0.7f, 1.3f);

        // Peak force
        float peakForce = peakMu * normalLoad * loadFactor;

        // For longitudinal, use slightly different curve shape
        // Braking typically has steeper initial response than acceleration
        float B = 12f; // Slightly stiffer than lateral
        float C = 1.25f;

        // Normalized slip
        float normalizedSlip = slipRatio / peakSlipRatio;

        // Calculate force (can be positive or negative)
        float force = peakForce * Mathf.Sin(C * Mathf.Atan(B * normalizedSlip));

        // Clamp to peak force (prevent excessive forces at extreme slip)
        force = Mathf.Clamp(force, -peakForce, peakForce);

        return force;
    }

    /// <summary>
    /// Apply friction circle/ellipse limitation to combined tire forces.
    /// When both lateral and longitudinal forces act together, total force is limited
    /// by the tire's total grip capacity (friction circle).
    /// </summary>
    /// <param name="longitudinalForce">Forward/backward force</param>
    /// <param name="lateralForce">Sideways force</param>
    /// <param name="maxTotalForce">Maximum combined force tire can produce</param>
    /// <returns>Limited force vector (x=longitudinal, y=lateral)</returns>
    public static Vector2 ApplyFrictionCircle(
        float longitudinalForce,
        float lateralForce,
        float maxTotalForce)
    {
        Vector2 combinedForce = new Vector2(longitudinalForce, lateralForce);
        float totalForceMagnitude = combinedForce.magnitude;

        // If combined forces exceed tire's total capacity, scale them down
        // This simulates the physics reality that tire grip is shared between
        // longitudinal and lateral directions
        if (totalForceMagnitude > maxTotalForce && totalForceMagnitude > 0.1f)
        {
            // Scale down proportionally to stay within friction circle
            float scaleFactor = maxTotalForce / totalForceMagnitude;
            combinedForce *= scaleFactor;
        }

        return combinedForce;
    }

    /// <summary>
    /// Calculate self-aligning torque (SAT) for steering feel.
    /// This is the torque that tries to straighten the wheel based on slip angle.
    /// Can be used for force-feedback or steering resistance.
    /// </summary>
    /// <param name="slipAngleDeg">Current slip angle</param>
    /// <param name="lateralForce">Current lateral force being generated</param>
    /// <param name="pneumaticTrail">Distance from contact patch center to force application (meters, typically ~0.02-0.04)</param>
    /// <returns>Torque in N·m (positive = wants to reduce slip angle)</returns>
    public static float CalculateSelfAligningTorque(
        float slipAngleDeg,
        float lateralForce,
        float pneumaticTrail = 0.03f)
    {
        // SAT is approximately lateral force times pneumatic trail
        // It peaks at moderate slip angles and decreases as tire saturates
        
        // Reduce pneumatic trail as slip angle increases (tire deforms more)
        float slipFactor = Mathf.Abs(slipAngleDeg) / 15f; // Normalize around typical max
        float effectiveTrail = pneumaticTrail * (1f - Mathf.Clamp01(slipFactor));
        
        // Torque opposes the slip angle direction
        float torque = -Mathf.Sign(slipAngleDeg) * Mathf.Abs(lateralForce) * effectiveTrail;
        
        return torque;
    }

    /// <summary>
    /// Get tire temperature effect on grip (optional feature for advanced sim).
    /// Tires have optimal operating temperature - too cold or too hot reduces grip.
    /// </summary>
    /// <param name="tireTemp">Current tire temperature (Celsius)</param>
    /// <param name="optimalTemp">Optimal tire temperature (typically 80-100°C for racing)</param>
    /// <param name="tempSensitivity">How much temperature affects grip (0.0-1.0)</param>
    /// <returns>Grip multiplier (1.0 = optimal, <1.0 = reduced grip)</returns>
    public static float GetTemperatureGripMultiplier(
        float tireTemp,
        float optimalTemp = 90f,
        float tempSensitivity = 0.3f)
    {
        // Distance from optimal temperature
        float tempDiff = Mathf.Abs(tireTemp - optimalTemp);
        
        // Grip reduction based on temperature difference
        // Cold tires: gradual reduction
        // Hot tires: faster reduction (overheating is worse)
        float tempFactor = tireTemp < optimalTemp 
            ? tempDiff / 40f          // Cold: lose grip over 40°C range
            : tempDiff / 20f;         // Hot: lose grip over 20°C range
        
        float gripMultiplier = 1f - (tempSensitivity * Mathf.Clamp01(tempFactor));
        
        return Mathf.Clamp(gripMultiplier, 0.6f, 1.0f);
    }

    /// <summary>
    /// Calculate rolling resistance force (opposes motion even without braking).
    /// This is the force needed to overcome tire deformation and friction.
    /// </summary>
    /// <param name="normalLoad">Load on tire (N)</param>
    /// <param name="rollingResistanceCoef">Rolling resistance coefficient (typically 0.01-0.015 for car tires)</param>
    /// <param name="velocity">Current velocity magnitude (m/s)</param>
    /// <returns>Rolling resistance force (N)</returns>
    public static float CalculateRollingResistance(
        float normalLoad,
        float rollingResistanceCoef = 0.012f,
        float velocity = 0f)
    {
        // Basic rolling resistance (velocity-independent component)
        float baseResistance = rollingResistanceCoef * normalLoad;
        
        // Optional: add slight velocity-dependent component
        // (at very high speeds, tire deformation increases)
        float velocityFactor = 1f + (velocity / 100f) * 0.1f; // 10% increase at 100 m/s
        
        return baseResistance * velocityFactor;
    }
}
