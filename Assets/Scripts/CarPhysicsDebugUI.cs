using UnityEngine;
using TMPro;
using System.Text;

/// <summary>
/// Debug UI panel for displaying real-time car physics telemetry.
/// Shows wheel loads, slip angles, forces, and vehicle dynamics.
/// </summary>
public class CarPhysicsDebugUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The car to display debug info for")]
    public CarPhysics2D car;
    
    [Tooltip("TextMeshPro component to display debug text")]
    public TextMeshProUGUI debugText;
    
    [Tooltip("Optional canvas to show/hide")]
    public GameObject debugCanvas;

    [Header("Settings")]
    [Tooltip("Show the debug panel")]
    public bool showDebug = true;
    
    [Tooltip("Update rate in seconds (lower = more frequent updates, higher CPU cost)")]
    [Range(0.02f, 0.5f)]
    public float updateRate = 0.1f;
    
    [Tooltip("Show detailed per-wheel information")]
    public bool showWheelDetails = true;
    
    [Tooltip("Show tire model details (slip angles, forces)")]
    public bool showTireDetails = true;
    
    [Tooltip("Show drivetrain info (gear, RPM, torque)")]
    public bool showDrivetrainInfo = true;
    [Tooltip("Show steering/force diagnostics (useful for semi-realistic tuning)")]
    public bool showSteeringAndForces = true;

    [Header("Capture")]
    [Tooltip("Key to dump the current telemetry snapshot to the console (and clipboard if enabled)")]
    public KeyCode snapshotKey = KeyCode.O;

    [Tooltip("Copy the snapshot text to the system clipboard when captured")]
    public bool copySnapshotToClipboard = true;

    [Header("Toggle Key")]
    [Tooltip("Key to toggle debug display on/off")]
    public KeyCode toggleKey = KeyCode.F3;

    private float updateTimer;

    void Start()
    {
        if (car == null)
        {
            car = FindAnyObjectByType<CarPhysics2D>();
        }

        if (debugCanvas != null)
        {
            debugCanvas.SetActive(showDebug);
        }

        UpdateDebugDisplay();
    }

    void Update()
    {
        // Toggle with key
        if (Input.GetKeyDown(toggleKey))
        {
            showDebug = !showDebug;
            if (debugCanvas != null)
            {
                debugCanvas.SetActive(showDebug);
            }
        }

        if (Input.GetKeyDown(snapshotKey))
        {
            CaptureSnapshot();
        }

        if (!showDebug || car == null || debugText == null) return;

        // Update at specified rate
        updateTimer += Time.deltaTime;
        if (updateTimer >= updateRate)
        {
            updateTimer = 0f;
            UpdateDebugDisplay();
        }
    }

    void UpdateDebugDisplay()
    {
        if (car == null || debugText == null) return;

        string debug = "";

        // Header
        debug += "<b><size=18>═══ CAR PHYSICS DEBUG ═══</size></b>\n";
        debug += $"<color=yellow>Mode: {(car.usePerWheelPhysics ? "PER-WHEEL PHYSICS" : "CLASSIC PHYSICS")}</color>\n\n";

        // Basic vehicle info
        debug += "<b><color=#00FF00>VEHICLE STATUS</color></b>\n";
        debug += $"Speed: <b>{car.carVelocityKm:F1}</b> km/h ({car.carVelocityMetres:F1} m/s)\n";
        
        if (showDrivetrainInfo)
        {
            debug += $"Engine: <b>{car.actualEngineRPM:F0}</b> RPM | ";
            debug += $"Gear: <b>{car.actualGear + 1}</b> | ";
            debug += $"Torque: <b>{car.actualEngineNM:F0}</b> N·m\n";
            debug += $"Wheel Speed: <b>{car.wheelSpeed:F1}</b> rad/s | Accel (prev step): <b>{car.telemetryVehicleAcceleration:F2}</b> m/s²\n";
        }
        if (showSteeringAndForces)
        {
            float steeringMultiplier = 1f;
            if (car.sceneController != null && !Mathf.Approximately(car.sceneController.steeringMultiplier, 0f))
            {
                steeringMultiplier = car.sceneController.steeringMultiplier;
            }
            float targetAngle = car.steeringPart != null ? car.steeringPart.rotationAngle * steeringMultiplier : 0f;

            debug += "\n<b><color=#FFA500>STEERING / FORCES</color></b>\n";
            debug += $"Input: <b>{car.steeringInput:F2}</b> | Target Angle: <b>{targetAngle:F1}°</b>\n";
            debug += $"Commanded Angle: <b>{car.commandedSteeringAngleDeg:F1}°</b> | Heading: <b>{car.rigidbodyHeadingDeg:F1}°</b>\n";
            debug += $"Ackermann L/R: <b>{car.ackermannLeftWheelAngle:F1}° / {car.ackermannRightWheelAngle:F1}°</b>\n";
            debug += $"Traction: <b>{car.telemetryTractionForce:F0}</b> N | Net: <b>{car.telemetryNetForce:F0}</b> N\n";
            debug += $"Drag: <b>{car.aerodynamicDragForce:F0}</b> N | Road Load: <b>{car.roadLoadForce:F0}</b> N | Brake: <b>{car.brakingForce:F0}</b> N\n";
            debug += $"Yaw Rate: <b>{car.rigidbodyYawRateDegPerSec:F1}°/s</b> | Yaw Accel: <b>{car.rigidbodyYawAccelerationDegPerSec2:F1}°/s²</b>\n";
            debug += $"Measured Accel (m/s²): Long <b>{car.measuredLongitudinalAcceleration:F2}</b> | Lat <b>{car.measuredLateralAcceleration:F2}</b>\n";
        }

        if (car.usePerWheelPhysics)
        {
            debug += $"Sideslip: <b>{car.sideslipAngleDeg:F1}°</b>\n";
            debug += $"Accel (calc): Long <b>{car.telemetryLongitudinalAccelerationG:F2}G</b> | ";
            debug += $"Lat <b>{car.telemetryLateralAccelerationG:F2}G</b>\n";
            debug += $"Accel (measured): Long <b>{car.measuredLongitudinalAcceleration:F2}</b> m/s² | ";
            debug += $"Lat <b>{car.measuredLateralAcceleration:F2}</b> m/s²\n";
            debug += $"Grip Usage: <b>{(car.combinedGripUsage * 100f):F0}%</b>\n";
        }
        else
        {
            debug += $"Grip Factor: <b>{car.gripFactorActual:F2}</b> | ";
            debug += $"Drift: <b>{(car.driftApplied ? "YES" : "NO")}</b>\n";
        }

        // Per-wheel physics details
        if (car.usePerWheelPhysics && car.wheelsPart != null && car.AreWheelsAssigned())
        {
            debug += "\n<b><color=#00FFFF>WHEEL PHYSICS</color></b>\n";
            
            WheelPhysics2D[] wheels = car.GetAllWheels();
            
            if (showWheelDetails)
            {
                debug += "<b>Loads (N):</b>\n";
                debug += $"  FL: {wheels[0].normalLoad:F0} | FR: {wheels[1].normalLoad:F0}\n";
                debug += $"  RL: {wheels[2].normalLoad:F0} | RR: {wheels[3].normalLoad:F0}\n";
                debug += $"  Total: {car.totalWheelLoadN:F0} (Front {car.frontAxleLoadN:F0} / Rear {car.rearAxleLoadN:F0})\n";

                debug += "<b>Steer Angles (°):</b>\n";
                debug += $"  FL: {wheels[0].steeringAngleDeg:F1} | FR: {wheels[1].steeringAngleDeg:F1}\n";
                debug += $"  RL: {wheels[2].steeringAngleDeg:F1} | RR: {wheels[3].steeringAngleDeg:F1}\n";

                debug += "<b>Drive Torque (N·m):</b>\n";
                debug += $"  FL: {wheels[0].appliedTorque:F0} | FR: {wheels[1].appliedTorque:F0}\n";
                debug += $"  RL: {wheels[2].appliedTorque:F0} | RR: {wheels[3].appliedTorque:F0}\n";
            }

            if (showTireDetails)
            {
                debug += "<b>Slip Angles (°):</b>\n";
                debug += $"  FL: {FormatValue(wheels[0].slipAngleDeg, 1)} | ";
                debug += $"FR: {FormatValue(wheels[1].slipAngleDeg, 1)}\n";
                debug += $"  RL: {FormatValue(wheels[2].slipAngleDeg, 1)} | ";
                debug += $"RR: {FormatValue(wheels[3].slipAngleDeg, 1)}\n";

                debug += "<b>Slip Ratios (%):</b>\n";
                debug += $"  FL: {(wheels[0].slipRatio * 100f):F0}% | ";
                debug += $"FR: {(wheels[1].slipRatio * 100f):F0}%\n";
                debug += $"  RL: {(wheels[2].slipRatio * 100f):F0}% | ";
                debug += $"RR: {(wheels[3].slipRatio * 100f):F0}%\n";

                debug += "<b>Lateral Forces (N):</b>\n";
                debug += $"  FL: {wheels[0].lateralForce:F0} | FR: {wheels[1].lateralForce:F0}\n";
                debug += $"  RL: {wheels[2].lateralForce:F0} | RR: {wheels[3].lateralForce:F0}\n";
            }

            // Differential info
            if (car.differentialPart != null)
            {
                debug += "\n<b><color=#FF00FF>DRIVETRAIN</color></b>\n";
                debug += $"Drive: <b>{car.differentialPart.driveType}</b> | ";
                debug += $"Diff: <b>{car.differentialPart.differentialType}</b>\n";
                
                if (car.differentialPart.driveType == DifferentialPart.DriveType.AWD)
                {
                    debug += $"Torque Split: F{car.differentialPart.frontAxlePercent:F0}% / ";
                    debug += $"R{car.differentialPart.rearAxlePercent:F0}%\n";
                }

                if (car.differentialPart.differentialType == DifferentialPart.DifferentialType.LimitedSlip)
                {
                    debug += $"LSD Lock: <b>{(car.differentialPart.lockingCoefficient * 100f):F0}%</b>\n";
                }
            }
        }

        // Controls hint
        debug += $"\n<size=10><color=#888888>Press {toggleKey} to toggle debug | Gizmos in Scene view</color></size>";

        debugText.text = debug;
    }

    /// <summary>
    /// Format a value with color coding based on magnitude
    /// </summary>
    string FormatValue(float value, int decimals)
    {
        float absValue = Mathf.Abs(value);
        string formatted = value.ToString($"F{decimals}");
        
        // Color code based on magnitude
        if (absValue > 15f)
            return $"<color=#FF0000>{formatted}</color>"; // Red - high slip
        else if (absValue > 8f)
            return $"<color=#FFAA00>{formatted}</color>"; // Orange - moderate slip
        else if (absValue > 3f)
            return $"<color=#FFFF00>{formatted}</color>"; // Yellow - some slip
        else
            return $"<color=#00FF00>{formatted}</color>"; // Green - low slip
    }

    /// <summary>
    /// Draw additional debug info in scene view
    /// </summary>
    void OnDrawGizmos()
    {
        if (!showDebug || car == null || !car.usePerWheelPhysics) return;
        if (car.wheelsPart == null || !car.AreWheelsAssigned()) return;

        // Draw center of mass
        Vector3 comWorld = car.transform.TransformPoint(
            new Vector3(car.bodyPart.centerOfGravityX, car.bodyPart.centerOfGravityY, 0)
        );
        
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(comWorld, 0.2f);
        Gizmos.DrawLine(comWorld, comWorld + Vector3.up * 0.5f);

        // Draw velocity vector
        Gizmos.color = Color.cyan;
        Vector3 velEnd = car.transform.position + (Vector3)car.rb.linearVelocity * 0.2f;
        Gizmos.DrawLine(car.transform.position, velEnd);
        Gizmos.DrawSphere(velEnd, 0.1f);
    }

    void CaptureSnapshot()
    {
        if (car == null)
        {
            Debug.LogWarning("CarPhysicsDebugUI: Cannot capture snapshot because car reference is missing.");
            return;
        }

        string report = BuildSnapshotReport();
        Debug.Log(report, car);

        if (copySnapshotToClipboard)
        {
            GUIUtility.systemCopyBuffer = report;
        }
    }

    string BuildSnapshotReport()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"[Telemetry {Time.time:F1}s] {car.name}");
        sb.AppendLine($"Mode: {(car.usePerWheelPhysics ? "Per-Wheel" : "Classic")}");
        sb.AppendLine($"Speed: {car.carVelocityKm:F1} km/h ({car.carVelocityMetres:F1} m/s)");
    sb.AppendLine($"Input: {car.steeringInput:F2} | Target Angle: {(car.steeringPart != null ? car.steeringPart.rotationAngle : 0f):F1}° | Commanded: {car.commandedSteeringAngleDeg:F1}°");
    sb.AppendLine($"Heading: {car.rigidbodyHeadingDeg:F1}° | Yaw Rate: {car.rigidbodyYawRateDegPerSec:F1}°/s | Yaw Accel: {car.rigidbodyYawAccelerationDegPerSec2:F1}°/s²");
        sb.AppendLine($"Ackermann L/R: {car.ackermannLeftWheelAngle:F1}° / {car.ackermannRightWheelAngle:F1}°");
            sb.AppendLine($"Traction: {car.telemetryTractionForce:F0} N | Net: {car.telemetryNetForce:F0} N | Drag: {car.aerodynamicDragForce:F0} N | Road: {car.roadLoadForce:F0} N | Brake: {car.brakingForce:F0} N");
        sb.AppendLine($"Sideslip: {car.sideslipAngleDeg:F1}° | LongAccel(calc): {car.telemetryLongitudinalAccelerationG:F2}G | LatAccel(calc): {car.telemetryLateralAccelerationG:F2}G | Grip Usage: {(car.combinedGripUsage * 100f):F0}%");
    sb.AppendLine($"Measured Accel: Long {car.measuredLongitudinalAcceleration:F2} m/s² | Lat {car.measuredLateralAcceleration:F2} m/s²");

        if (car.usePerWheelPhysics && car.wheelsPart != null && car.AreWheelsAssigned())
        {
            WheelPhysics2D[] wheels = car.GetAllWheels();
            string[] labels = { "FL", "FR", "RL", "RR" };

            sb.AppendLine("Loads (N): " + FormatWheelArray(wheels, w => w.normalLoad, labels));
            sb.AppendLine($"Axle Loads (N): Front {car.frontAxleLoadN:F0} | Rear {car.rearAxleLoadN:F0} | Total {car.totalWheelLoadN:F0}");
            sb.AppendLine("Steer (°): " + FormatWheelArray(wheels, w => w.steeringAngleDeg, labels));
            sb.AppendLine("Torque (N·m): " + FormatWheelArray(wheels, w => w.appliedTorque, labels));
            sb.AppendLine("Slip Angle (°): " + FormatWheelArray(wheels, w => w.slipAngleDeg, labels));
            sb.AppendLine("Slip Ratio (%): " + FormatWheelArray(wheels, w => w.slipRatio * 100f, labels));
            sb.AppendLine("Lat Force (N): " + FormatWheelArray(wheels, w => w.lateralForce, labels));
        }

        return sb.ToString();
    }

    string FormatWheelArray(WheelPhysics2D[] wheels, System.Func<WheelPhysics2D, float> selector, string[] labels)
    {
        if (wheels == null || wheels.Length == 0)
        {
            return "n/a";
        }

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < wheels.Length && i < labels.Length; i++)
        {
            WheelPhysics2D wheel = wheels[i];
            if (wheel == null)
            {
                continue;
            }

            sb.Append(labels[i]);
            sb.Append(':');
            sb.Append(selector(wheel).ToString("F1"));
            if (i < wheels.Length - 1)
            {
                sb.Append(" | ");
            }
        }

        return sb.ToString();
    }
}
