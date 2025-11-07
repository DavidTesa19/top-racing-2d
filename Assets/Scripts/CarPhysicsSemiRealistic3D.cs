using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class CarPhysicsSemiRealistic3D : MonoBehaviour
{
    [Header("Source Data")]
    public CarPhysics3DAdvanced basePhysics;
    public VehicleDynamicsSettings settings;

    [Header("Wheel Contact Points")]
    public Transform wheelFL;
    public Transform wheelFR;
    public Transform wheelRL;
    public Transform wheelRR;

    [Header("Input & Behaviour")]
    [Tooltip("Process behaviour inside FixedUpdate automatically")]
    public bool autoUpdate = true;

    [Tooltip("Disable CarPhysics3DAdvanced while this script runs")]
    public bool disableBasePhysicsWhenActive = true;

    [Tooltip("Smoothing rate for steering input")]
    public float steeringResponse = 12f;

    [Tooltip("Smoothing rate for throttle input")]
    public float throttleResponse = 10f;

    [Tooltip("Smoothing rate for brake input")]
    public float brakeResponse = 12f;

    [Tooltip("Additional yaw damping torque to help stability (N·m·s)")]
    public float yawDamping = 0.8f;

    [Tooltip("Extra lateral damping applied to chassis drift")]
    public float lateralDamping = 0.3f;

    [Tooltip("Draw debug lines for per-wheel forces")]
    public bool drawDebug;

    [Header("Powertrain")]
    public float idleRPM = 900f;
    public float shiftUpRPM = 6800f;
    public float shiftDownRPM = 1800f;
    public float brakeTorque = 4500f;
    public float engineBrakingTorque = 180f;

    [Header("Debug (Read Only)")]
    public float speedKph;
    public float engineRPM;
    public float engineTorque;
    public int currentGear;
    public float frontAxleLoad;
    public float rearAxleLoad;
    public float flLoad;
    public float frLoad;
    public float rlLoad;
    public float rrLoad;
    public float flSlipDeg;
    public float frSlipDeg;
    public float rlSlipDeg;
    public float rrSlipDeg;
    public float debugDriveTorque;
    public float debugDriveForce;
    public float debugBrakeForce;
    public float debugThrottle;
    public float debugBrake;
    public float debugSteer;

    Rigidbody rb;
    VehicleDynamicsSettings effectiveSettings;

    float smoothedThrottle;
    float smoothedBrake;
    float smoothedSteer;
    float prevSpeed;
    Vector3 previousVelocity;

    float shiftCooldown;
    float shiftInertiaTimer;

    const float g = 9.81f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (basePhysics == null)
        {
            basePhysics = GetComponent<CarPhysics3DAdvanced>();
        }
        LoadSettings();
    ConfigureBasePhysicsState(false);
    }

    void OnEnable()
    {
        ConfigureBasePhysicsState(false);
    previousVelocity = rb.linearVelocity;
    }

    void OnDisable()
    {
    ConfigureBasePhysicsState(true);
    }

    void FixedUpdate()
    {
        if (!autoUpdate) return;
        Simulate(Time.fixedDeltaTime);
    }

    public void Simulate(float dt)
    {
        if (!Validate()) return;

        SampleInputs(dt);
        UpdateShiftTimers(dt);
    ApplyPowertrain(dt);
        ApplyWheelForces(dt);
        ApplyLateralDamping(dt);
        ApplyYawDamping(dt);
        UpdateTelemetry(dt);

    previousVelocity = rb.linearVelocity;
    }

    void LoadSettings()
    {
        effectiveSettings = settings;
        if (effectiveSettings == null)
        {
            effectiveSettings = Resources.Load<VehicleDynamicsSettings>("VehicleDynamicsSettings");
        }
        if (effectiveSettings == null)
        {
            effectiveSettings = ScriptableObject.CreateInstance<VehicleDynamicsSettings>();
        }
    }

    void ConfigureBasePhysicsState(bool enabled)
    {
        if (!disableBasePhysicsWhenActive) return;
        if (basePhysics == null) return;
        basePhysics.enabled = enabled;
    }

    bool Validate()
    {
        if (effectiveSettings == null)
        {
            LoadSettings();
        }

        if (wheelFL == null || wheelFR == null || wheelRL == null || wheelRR == null)
        {
            Debug.LogWarning("CarPhysicsSemiRealistic3D missing wheel transforms on " + name);
            return false;
        }

        if (basePhysics == null)
        {
            Debug.LogWarning("CarPhysicsSemiRealistic3D missing CarPhysics3DAdvanced reference on " + name);
            return false;
        }

        if (basePhysics.engineCurve == null || basePhysics.engineCurve.keys.Length == 0)
        {
            Debug.LogWarning("CarPhysicsSemiRealistic3D requires a populated engine curve on " + name);
            return false;
        }

        return true;
    }

    void SampleInputs(float dt)
    {
        float steer = Mathf.Clamp(-Input.GetAxisRaw("Horizontal"), -1f, 1f);
        float accel = Mathf.Clamp(Input.GetAxis("Vertical"), -1f, 1f);

    float throttleTarget = Mathf.Max(0f, accel);
    float brakeTarget = Mathf.Max(0f, -accel);

        smoothedSteer = Mathf.MoveTowards(smoothedSteer, steer, steeringResponse * dt);
        smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, throttleTarget, throttleResponse * dt);
        smoothedBrake = Mathf.MoveTowards(smoothedBrake, brakeTarget, brakeResponse * dt);

    debugThrottle = smoothedThrottle;
    debugBrake = smoothedBrake;
    debugSteer = smoothedSteer;
    }

    void UpdateShiftTimers(float dt)
    {
        shiftCooldown = Mathf.Max(0f, shiftCooldown - dt);
        shiftInertiaTimer = Mathf.Max(0f, shiftInertiaTimer - dt);
    }

    void ApplyPowertrain(float dt)
    {
        float[] gears = basePhysics.gearRatios;
        if (gears == null || gears.Length == 0)
        {
            gears = new[] { 3.2f, 2.1f, 1.5f, 1.2f, 0.95f };
        }

        float wheelRadius = Mathf.Max(0.05f, basePhysics.wheelRadius > 0f ? basePhysics.wheelRadius : 0.3f);
        float drivelineEfficiency = Mathf.Clamp01(basePhysics.drivelineEfficiency > 0f ? basePhysics.drivelineEfficiency : 0.85f);
        float finalDrive = basePhysics.finalDriveRatio > 0f ? basePhysics.finalDriveRatio : 3.5f;

        currentGear = Mathf.Clamp(currentGear, 0, gears.Length - 1);
        float gearRatio = gears[currentGear];

    Vector3 velocity = rb.linearVelocity;
        float forwardSpeed = Vector3.Dot(velocity, transform.forward);
        float wheelAngularSpeed = forwardSpeed / wheelRadius;

        engineRPM = Mathf.Max(idleRPM, (30f / Mathf.PI) * Mathf.Abs(wheelAngularSpeed) * gearRatio * finalDrive);
        engineRPM = Mathf.Min(engineRPM, basePhysics.curveRPM.Length > 0 ? basePhysics.curveRPM[basePhysics.curveRPM.Length - 1] : shiftUpRPM);

        engineTorque = basePhysics.engineCurve.Evaluate(engineRPM);
        float driveTorque = engineTorque * gearRatio * finalDrive * drivelineEfficiency * smoothedThrottle;
        if (shiftInertiaTimer > 0f)
        {
            driveTorque = 0f;
        }

        float brakingForce = brakeTorque * smoothedBrake;
        float engineBrake = engineBrakingTorque * Mathf.Clamp01(1f - smoothedThrottle) * Mathf.Sign(forwardSpeed);

        cachedDriveTorque = driveTorque;
        cachedBrakeForce = brakingForce + Mathf.Abs(engineBrake);

        debugDriveTorque = cachedDriveTorque;
        debugBrakeForce = cachedBrakeForce;

        HandleGearShifts(gears, wheelAngularSpeed, finalDrive, dt);
    }

    float cachedDriveTorque;
    float cachedBrakeForce;

    void HandleGearShifts(float[] gears, float wheelAngularSpeed, float finalDrive, float dt)
    {
        if (gears.Length <= 1) return;

        if (shiftCooldown > 0f) return;

        float currentRatio = gears[currentGear];
        float rpmCurrent = engineRPM;

        if (currentGear < gears.Length - 1)
        {
            float nextRatio = gears[currentGear + 1];
            float rpmNext = (30f / Mathf.PI) * Mathf.Abs(wheelAngularSpeed) * nextRatio * finalDrive;
            if (rpmCurrent >= shiftUpRPM || rpmNext < rpmCurrent && rpmCurrent > idleRPM + 500f)
            {
                currentGear++;
                shiftCooldown = 0.35f;
                shiftInertiaTimer = 0.2f;
                return;
            }
        }

        if (currentGear > 0)
        {
            float prevRatio = gears[currentGear - 1];
            float rpmPrev = (30f / Mathf.PI) * Mathf.Abs(wheelAngularSpeed) * prevRatio * finalDrive;
            if (rpmCurrent <= shiftDownRPM && rpmPrev > rpmCurrent)
            {
                currentGear--;
                shiftCooldown = 0.35f;
                shiftInertiaTimer = 0.2f;
            }
        }
    }

    void ApplyWheelForces(float dt)
    {
        float mass = basePhysics.totalMass > 0f ? basePhysics.totalMass : basePhysics.vehicleMass;
        mass = Mathf.Max(100f, mass);
        rb.mass = mass;

        float wheelbase = Mathf.Max(1f, effectiveSettings.wheelbase);
        float frontTrack = Mathf.Max(1f, effectiveSettings.frontTrack);
        float rearTrack = Mathf.Max(1f, effectiveSettings.rearTrack);
        float cgHeight = Mathf.Max(0.2f, effectiveSettings.centreOfGravityHeight);

    Vector3 velocity = rb.linearVelocity;
        float speed = velocity.magnitude;
        speedKph = speed * 3.6f;

        Vector3 acceleration = (velocity - previousVelocity) / Mathf.Max(dt, 1e-3f);
        float longitudinalAcc = Vector3.Dot(acceleration, transform.forward);
        float lateralAcc = Vector3.Dot(acceleration, transform.right);

        float staticFront = mass * g * Mathf.Clamp01(effectiveSettings.frontStaticWeightBalance);
        float staticRear = mass * g - staticFront;

        float airDensity = 1.225f;
        float frontalArea = basePhysics.frontalArea > 0f ? basePhysics.frontalArea : 2.0f;
        float downforce = 0.5f * airDensity * effectiveSettings.downforceCoefficient * frontalArea * speed * speed;
        float frontAeroShare = Mathf.Lerp(effectiveSettings.lowSpeedAeroFrontShare, effectiveSettings.highSpeedAeroFrontShare, Mathf.Clamp01(speed / Mathf.Max(1f, effectiveSettings.aeroBalanceSpeed)));
        float rearAeroShare = 1f - frontAeroShare;

        float longitudinalTransfer = mass * longitudinalAcc * cgHeight / Mathf.Max(0.5f, wheelbase);
        frontAxleLoad = Mathf.Max(100f, staticFront - longitudinalTransfer + downforce * frontAeroShare);
        rearAxleLoad = Mathf.Max(100f, staticRear + longitudinalTransfer + downforce * rearAeroShare);

        float latTransferFront = mass * lateralAcc * cgHeight * effectiveSettings.frontRollDistribution / Mathf.Max(0.5f, frontTrack);
        float latTransferRear = mass * lateralAcc * cgHeight * (1f - effectiveSettings.frontRollDistribution) / Mathf.Max(0.5f, rearTrack);

        float latSign = Mathf.Sign(lateralAcc);
        float latAbsFront = Mathf.Abs(latTransferFront) * 0.5f;
        float latAbsRear = Mathf.Abs(latTransferRear) * 0.5f;

        float frontHalf = frontAxleLoad * 0.5f;
        float rearHalf = rearAxleLoad * 0.5f;

        flLoad = Mathf.Max(50f, latSign >= 0f ? frontHalf + latAbsFront : frontHalf - latAbsFront);
        frLoad = Mathf.Max(50f, latSign >= 0f ? frontHalf - latAbsFront : frontHalf + latAbsFront);
        rlLoad = Mathf.Max(50f, latSign >= 0f ? rearHalf + latAbsRear : rearHalf - latAbsRear);
        rrLoad = Mathf.Max(50f, latSign >= 0f ? rearHalf - latAbsRear : rearHalf + latAbsRear);

        if (basePhysics.rearAxleTransform != null)
        {
            rb.centerOfMass = basePhysics.rearAxleTransform.localPosition;
        }

        float baseSteer = effectiveSettings.maxSteerAngle * smoothedSteer;
        float leftSteerDeg = baseSteer;
        float rightSteerDeg = baseSteer;

        if (Mathf.Abs(baseSteer) > 0.001f)
        {
            float radius = wheelbase / Mathf.Tan(Mathf.Deg2Rad * Mathf.Abs(baseSteer));
            float halfTrack = frontTrack * 0.5f;
            float inner = Mathf.Rad2Deg * Mathf.Atan(wheelbase / Mathf.Max(0.1f, radius - halfTrack));
            float outer = Mathf.Rad2Deg * Mathf.Atan(wheelbase / (radius + halfTrack));

            inner = Mathf.Lerp(Mathf.Abs(baseSteer), inner, effectiveSettings.ackermannFactor) * Mathf.Sign(baseSteer);
            outer = Mathf.Lerp(Mathf.Abs(baseSteer), outer, effectiveSettings.ackermannFactor) * Mathf.Sign(baseSteer);

            if (baseSteer > 0f)
            {
                rightSteerDeg = inner;
                leftSteerDeg = outer;
            }
            else
            {
                leftSteerDeg = inner;
                rightSteerDeg = outer;
            }
        }

    float wheelRadius = Mathf.Max(0.05f, basePhysics.wheelRadius > 0f ? basePhysics.wheelRadius : 0.3f);
    float driveForce = cachedDriveTorque / wheelRadius;
    debugDriveForce = driveForce;
        float brakeForce = cachedBrakeForce;

        float frontDriveShare;
        float rearDriveShare;
        switch (effectiveSettings.drivetrain)
        {
            case VehicleDynamicsSettings.Drivetrain.FWD:
                frontDriveShare = 1f;
                rearDriveShare = 0f;
                break;
            case VehicleDynamicsSettings.Drivetrain.RWD:
                frontDriveShare = 0f;
                rearDriveShare = 1f;
                break;
            default:
                frontDriveShare = Mathf.Clamp01(effectiveSettings.awdFrontTorqueBias);
                rearDriveShare = 1f - frontDriveShare;
                break;
        }

        float frontDrivePerWheel = driveForce * frontDriveShare * 0.5f;
        float rearDrivePerWheel = driveForce * rearDriveShare * 0.5f;
        float brakePerWheel = brakeForce * 0.25f;

        ApplyTireForces(wheelFL, leftSteerDeg, flLoad, effectiveSettings.frontTires, true, frontDrivePerWheel, brakePerWheel, ref flSlipDeg);
        ApplyTireForces(wheelFR, rightSteerDeg, frLoad, effectiveSettings.frontTires, true, frontDrivePerWheel, brakePerWheel, ref frSlipDeg);
        ApplyTireForces(wheelRL, 0f, rlLoad, effectiveSettings.rearTires, false, rearDrivePerWheel, brakePerWheel, ref rlSlipDeg);
        ApplyTireForces(wheelRR, 0f, rrLoad, effectiveSettings.rearTires, false, rearDrivePerWheel, brakePerWheel, ref rrSlipDeg);
    }

    void ApplyTireForces(Transform wheel, float steerAngleDeg, float normalLoad, VehicleDynamicsSettings.TireModel tire, bool canSteer, float driveForce, float brakeForce, ref float slipOutDeg)
    {
        Quaternion steerRot = Quaternion.AngleAxis(steerAngleDeg, Vector3.up);
        Vector3 forward = steerRot * transform.forward;
        Vector3 right = steerRot * transform.right;

        Vector3 pointVelocity = rb.GetPointVelocity(wheel.position);
        float vLong = Vector3.Dot(pointVelocity, forward);
        float vLat = Vector3.Dot(pointVelocity, right);

        float slipAngleRad = Mathf.Atan2(vLat, Mathf.Max(0.1f, Mathf.Abs(vLong)));
        slipOutDeg = slipAngleRad * Mathf.Rad2Deg;

    float speed = rb.linearVelocity.magnitude;
        float gripBoost = 1f;
        if (speed < effectiveSettings.lowSpeedGripThreshold)
        {
            float lerp = Mathf.Clamp01(speed / Mathf.Max(0.01f, effectiveSettings.lowSpeedGripThreshold));
            gripBoost = Mathf.Lerp(effectiveSettings.lowSpeedGripBoost, 1f, lerp);
        }

        float peakForce = Mathf.Max(1f, normalLoad * tire.frictionCoefficient * gripBoost);

        float latLinear = tire.corneringStiffness * slipAngleRad;
        float peakSlipAngle = Mathf.Deg2Rad * Mathf.Max(1f, tire.peakSlipAngleDeg);
        float saturation = Mathf.Clamp(Mathf.Sin((slipAngleRad / peakSlipAngle) * (Mathf.PI * 0.5f)), -1f, 1f) * peakForce;
        float blend = Mathf.Clamp01(Mathf.Abs(slipAngleRad) / peakSlipAngle);
        float lateralForce = Mathf.Lerp(latLinear, saturation, blend);

        float longForce = driveForce - brakeForce * Mathf.Sign(vLong >= 0f ? 1f : -1f);
        float combined = Mathf.Sqrt(longForce * longForce + lateralForce * lateralForce);
        if (combined > peakForce && combined > 0.01f)
        {
            float scale = peakForce / combined;
            longForce *= scale;
            lateralForce *= scale;
        }

        Vector3 force = forward * longForce - right * lateralForce;
        rb.AddForceAtPosition(force, wheel.position, ForceMode.Force);

        if (drawDebug)
        {
            Debug.DrawLine(wheel.position, wheel.position + forward * longForce * 0.0005f, Color.green, Time.fixedDeltaTime);
            Debug.DrawLine(wheel.position, wheel.position - right * lateralForce * 0.0005f, Color.blue, Time.fixedDeltaTime);
        }
    }

    void ApplyLateralDamping(float dt)
    {
        if (lateralDamping <= 0f) return;
    Vector3 lateralVelocity = Vector3.Project(rb.linearVelocity, transform.right);
        rb.AddForce(-lateralVelocity * lateralDamping, ForceMode.Force);
    }

    void ApplyYawDamping(float dt)
    {
        if (yawDamping <= 0f) return;
        Vector3 angularVel = rb.angularVelocity;
        float yaw = angularVel.y;
        float dampingTorque = -yaw * yawDamping;
        rb.AddTorque(Vector3.up * dampingTorque, ForceMode.Force);
    }

    void UpdateTelemetry(float dt)
    {
    prevSpeed = rb.linearVelocity.magnitude;
    }
}
