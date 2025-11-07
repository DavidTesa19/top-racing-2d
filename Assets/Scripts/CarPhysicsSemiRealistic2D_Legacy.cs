#if false
using UnityEngine;using UnityEngine;using UnityEngine;using UnityEngine;using UnityEngine;using UnityEngine;



[DisallowMultipleComponent]

[RequireComponent(typeof(Rigidbody2D))]

public class CarPhysicsSemiRealistic2D : MonoBehaviourpublic class CarPhysicsSemiRealistic2D : MonoBehaviour

{

    [Header("Source Data")]{

    public CarPhysics2D car;

    public SimulationController simulationController;}[DisallowMultipleComponent]

    public SceneController sceneController;



    [Header("Wheel Contact Points")][RequireComponent(typeof(Rigidbody2D))]

    public Transform wheelFL;

    public Transform wheelFR;public class CarPhysicsSemiRealistic2D : MonoBehaviour[DisallowMultipleComponent]

    public Transform wheelRL;

    public Transform wheelRR;{



    [Header("Tire/Grip Tuning")]    [Header("Source Data")][RequireComponent(typeof(Rigidbody2D))]

    [Tooltip("Front axle cornering stiffness (N/rad) - tweak via steering upgrades")] public float corneringStiffnessFront = 80000f;

    [Tooltip("Rear axle cornering stiffness (N/rad)")] public float corneringStiffnessRear = 90000f;    public CarPhysics2D car;

    [Tooltip("Peak lateral friction coefficient")] public float muLateral = 1.15f;

    [Tooltip("Peak longitudinal friction coefficient")] public float muLongitudinal = 1.1f;    public SimulationController simulationController;public class CarPhysicsSemiRealistic2D : MonoBehaviour[DisallowMultipleComponent]    }

    [Tooltip("Rolling resistance coefficient")] public float rollingResistance = 0.015f;

    public SceneController sceneController;

    [Header("Aero & Chassis")]

    [Tooltip("Approximate centre of gravity height (m)")] public float cgHeight = 0.55f;{

    [Tooltip("Downforce coefficient Cl (positive adds downforce)")] public float downforceCoefficient = 0.8f;

    [Tooltip("Input smoothing speed (higher reacts faster)")] public float inputSmoothing = 12f;    [Header("Wheel Contact Points")]

    [Tooltip("Extra grip multiplier applied when speed < 5 m/s")] public float lowSpeedGripBoost = 1.35f;

    public Transform wheelFL;    [Header("Source Data")][RequireComponent(typeof(Rigidbody2D))]}

    [Header("Debug (read-only)")]

    public float speedKph;    public Transform wheelFR;

    public float frontAxleLoad;

    public float rearAxleLoad;    public Transform wheelRL;    public CarPhysics2D car;

    public float flLoad;

    public float frLoad;    public Transform wheelRR;

    public float rlLoad;

    public float rrLoad;    public SimulationController simulationController;public class CarPhysicsSemiRealistic2D : MonoBehaviour        engineRPM = Mathf.Clamp(engineRPM, car.enginePart.minRPM, car.enginePart.maxRPM);

    public float flSlipDeg;

    public float frSlipDeg;    [Header("Tire/Grip Tuning")]

    public float rlSlipDeg;

    public float rrSlipDeg;    [Tooltip("Front axle cornering stiffness (N/rad) - tweak via steering upgrades")] public float corneringStiffnessFront = 80000f;    public SceneController sceneController;

    public float steerInput;

    public float throttleInput;    [Tooltip("Rear axle cornering stiffness (N/rad)")] public float corneringStiffnessRear = 90000f;

    public float brakeInput;

    [Tooltip("Peak lateral friction coefficient")] public float muLateral = 1.15f;{        car.actualEngineRPM = engineRPM;

    Rigidbody2D rb;

    Vector2 prevVelocity;    [Tooltip("Peak longitudinal friction coefficient")] public float muLongitudinal = 1.1f;

    float smoothedSteer;

    float smoothedThrottle;    [Tooltip("Rolling resistance coefficient")] public float rollingResistance = 0.015f;    [Header("Wheel Contact Points")]

    float smoothedBrake;

    float engineRPM;



    const float g = 9.81f;    [Header("Aero & Chassis")]    public Transform wheelFL;    [Header("Source Data")]        car.actualEngineNM = car.enginePart.engineCurve.Evaluate(engineRPM);



    void Awake()    [Tooltip("Approximate centre of gravity height (m)")] public float cgHeight = 0.55f;

    {

        rb = GetComponent<Rigidbody2D>();    [Tooltip("Downforce coefficient Cl (positive adds downforce)")] public float downforceCoefficient = 0.8f;    public Transform wheelFR;

        if (car == null) car = GetComponent<CarPhysics2D>();

    [Tooltip("Input smoothing speed (higher reacts faster)")] public float inputSmoothing = 12f;

        if (car != null)

        {    [Tooltip("Extra grip multiplier applied when speed < 5 m/s")] public float lowSpeedGripBoost = 1.35f;    public Transform wheelRL;    public CarPhysics2D car;        car.actualEngineHP = (1.36f / 1000f) * (Mathf.PI / 30f) * engineRPM * car.actualEngineNM;

            simulationController = car.simulationController != null ? car.simulationController : FindAnyObjectByType<SimulationController>();

            sceneController = car.sceneController != null ? car.sceneController : FindAnyObjectByType<SceneController>();

            engineRPM = Mathf.Max(car.enginePart != null ? car.enginePart.minRPM : 1000f, 800f);

        }    [Header("Debug (read-only)")]    public Transform wheelRR;

    }

    public float speedKph;

    void OnEnable()

    {    public float frontAxleLoad;    public SimulationController simulationController;

        if (rb == null) rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0f;    public float rearAxleLoad;

        rb.drag = 0f;

        rb.angularDrag = 0.5f;    public float flLoad;    [Header("Tire/Grip Tuning")]

        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        prevVelocity = rb.linearVelocity;    public float frLoad;



        if (car != null && car.transmissionPart != null)    public float rlLoad;    [Tooltip("Front axle cornering stiffness (N/rad) - tweak via steering upgrades")] public float corneringStiffnessFront = 80000f;    public SceneController sceneController;        car.transmissionPart.transmissionTorque = car.actualEngineNM * gearRatio * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;

        {

            car.actualGear = Mathf.Clamp(car.actualGear, 0, Mathf.Max(0, car.transmissionPart.gears.Length - 1));    public float rrLoad;

            car.transmissionPart.gearShiftInactiveInput = 1f;

            car.transmissionPart.lastShiftTime = Time.time - car.transmissionPart.gearShiftCooldown;    public float flSlipDeg;    [Tooltip("Rear axle cornering stiffness (N/rad)")] public float corneringStiffnessRear = 90000f;

        }

    }    public float frSlipDeg;



    void FixedUpdate()    public float rlSlipDeg;    [Tooltip("Peak lateral friction coefficient")] public float muLateral = 1.15f;        float wheelTorque = car.transmissionPart.transmissionTorque;

    {

        if (!ValidateReady()) return;    public float rrSlipDeg;



        float dt = Time.fixedDeltaTime;    public float steerInput;    [Tooltip("Peak longitudinal friction coefficient")] public float muLongitudinal = 1.1f;



        SampleInputs(dt);    public float throttleInput;

        Simulate(dt);

    }    public float brakeInput;    [Tooltip("Rolling resistance coefficient")] public float rollingResistance = 0.015f;    [Header("Wheel Contact Points")]        if (nitroActive)



    bool ValidateReady()

    {

        if (car == null || car.bodyPart == null || car.enginePart == null || car.transmissionPart == null || car.steeringPart == null || car.wheelsPart == null)    Rigidbody2D rb;

            return false;

        if (wheelFL == null || wheelFR == null || wheelRL == null || wheelRR == null)    Vector2 prevVelocity;

            return false;

        return true;    float smoothedSteer;    [Header("Aero & Chassis")]    public Transform wheelFL;        {

    }

    float smoothedThrottle;

    void SampleInputs(float dt)

    {    float smoothedBrake;    [Tooltip("Approximate centre of gravity height (m)")] public float cgHeight = 0.55f;

        float rawSteer = Mathf.Clamp(car.steeringInput, -1f, 1f);

        float rawAccel = Mathf.Clamp(car.accelerationInput, -1f, 1f);    float engineRPM;



        float targetThrottle = rawAccel >= 0f ? rawAccel : 0f;    [Tooltip("Downforce coefficient Cl (positive adds downforce)")] public float downforceCoefficient = 0.8f;    public Transform wheelFR;            wheelTorque += car.nitroPart.nitroNm;

        float targetBrake = rawAccel < 0f ? -rawAccel : 0f;

    const float g = 9.81f;

        smoothedSteer = Mathf.MoveTowards(smoothedSteer, rawSteer, dt * inputSmoothing);

        smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, targetThrottle, dt * inputSmoothing);    [Tooltip("Input smoothing speed (higher reacts faster)")] public float inputSmoothing = 12f;

        smoothedBrake = Mathf.MoveTowards(smoothedBrake, targetBrake, dt * inputSmoothing);

    void Awake()

        steerInput = smoothedSteer;

        throttleInput = smoothedThrottle;    {    [Tooltip("Extra grip multiplier applied when speed < 5 m/s")] public float lowSpeedGripBoost = 1.35f;    public Transform wheelRL;        }

        brakeInput = smoothedBrake;

        rb = GetComponent<Rigidbody2D>();

        car.steeringInput = smoothedSteer;

        car.accelerationInput = rawAccel;        if (car == null) car = GetComponent<CarPhysics2D>();



        if (simulationController != null)

        {

            simulationController.deccelerationInput = (smoothedBrake > 0.1f || rawAccel < 0f) ? 1f : 0f;        if (car != null)    [Header("Debug (read-only)")]    public Transform wheelRR;

        }

    }        {



    void Simulate(float dt)            simulationController = car.simulationController != null ? car.simulationController : FindAnyObjectByType<SimulationController>();    public float speedKph;

    {

        Vector2 velocity = rb.linearVelocity;            sceneController = car.sceneController != null ? car.sceneController : FindAnyObjectByType<SceneController>();

        Vector2 acceleration = (velocity - prevVelocity) / Mathf.Max(1e-4f, dt);

        prevVelocity = velocity;            engineRPM = Mathf.Max(car.enginePart != null ? car.enginePart.minRPM : 1000f, 800f);    public float frontAxleLoad;        float driveForceTotal = wheelTorque / wheelRadius;



        float mass = Mathf.Max(1f, car.bodyPart.totalMass);        }

        rb.mass = mass;

    }    public float rearAxleLoad;

        float speed = velocity.magnitude;

        speedKph = speed * 3.6f;

        float velocityMultiplier = (sceneController != null && sceneController.velocityMultiplier > 0f) ? sceneController.velocityMultiplier : 1f;

        car.carVelocityMetres = speed / Mathf.Max(0.01f, velocityMultiplier);    void OnEnable()    public float flLoad;    [Header("Tire/Grip Tuning")]        driveForceTotal *= throttleInput * car.transmissionPart.gearShiftInactiveInput;

        car.carVelocityKm = car.carVelocityMetres * 3.6f;

    {

        Vector2 forward = transform.up;

        Vector2 right = transform.right;        if (rb == null) rb = GetComponent<Rigidbody2D>();    public float frLoad;

        Vector2 accelLocal = new Vector2(Vector2.Dot(acceleration, right), Vector2.Dot(acceleration, forward));

        rb.gravityScale = 0f;

        float wheelBase = Mathf.Max(0.3f, car.bodyPart.wheelbase / 1000f);

        float trackWidth = Mathf.Max(0.3f, Mathf.Abs(wheelFR.localPosition.x - wheelFL.localPosition.x));        rb.drag = 0f;    public float rlLoad;    [Tooltip("Front axle cornering stiffness (N/rad) - tweak via steering upgrades")] public float corneringStiffnessFront = 80000f;

        float wheelRadius = Mathf.Max(0.1f, car.wheelsPart.dynamicWheelRadius);

        float airDensity = sceneController != null ? sceneController.airDensity : car.airDensity;        rb.angularDrag = 0.5f;



        float maxSteer = Mathf.Clamp(car.steeringPart.turnPower * Mathf.Pow(car.steeringPart.turnPowerDecreaseFactor, Mathf.Abs(speedKph) / 100f), 5f, 45f);        rb.interpolation = RigidbodyInterpolation2D.Interpolate;    public float rrLoad;

        ComputeAckermann(steerInput, maxSteer, wheelBase, trackWidth, out float leftDeg, out float rightDeg);

        car.steeringPart.rotationAngle = Mathf.Lerp(car.steeringPart.rotationAngle, -rightDeg, 0.3f);        prevVelocity = rb.linearVelocity;



        float weight = mass * g;    public float flSlipDeg;    [Tooltip("Rear axle cornering stiffness (N/rad)")] public float corneringStiffnessRear = 90000f;        float brakeForceTotal = (car.steeringPart.breakingPower + car.steeringPart.brakingPowerMultiplier * Mathf.Pow(Mathf.Abs(car.carVelocityKm) / 100f, 2f)) * brakeInput;

        float frontDistribution = Mathf.Clamp01(1f - car.bodyPart.weightDistributionRear / 100f);

        float rearDistribution = 1f - frontDistribution;        if (car != null && car.transmissionPart != null)



        float Wf_static = weight * frontDistribution;        {    public float frSlipDeg;

        float Wr_static = weight * rearDistribution;

            car.actualGear = Mathf.Clamp(car.actualGear, 0, Mathf.Max(0, car.transmissionPart.gears.Length - 1));

        float dynamicPressure = 0.5f * airDensity * velocity.sqrMagnitude;

        float downforce = dynamicPressure * downforceCoefficient * car.bodyPart.frontalArea;            car.transmissionPart.gearShiftInactiveInput = 1f;    public float rlSlipDeg;    [Tooltip("Peak lateral friction coefficient")] public float muLateral = 1.15f;



        float pitchTransfer = mass * accelLocal.y * cgHeight / Mathf.Max(0.1f, wheelBase);            car.transmissionPart.lastShiftTime = Time.time - car.transmissionPart.gearShiftCooldown;

        float Wf = Mathf.Max(0f, Wf_static - pitchTransfer + 0.5f * downforce);

        float Wr = Mathf.Max(0f, Wr_static + pitchTransfer + 0.5f * downforce);        }    public float rrSlipDeg;



        float rollTransfer = mass * accelLocal.x * cgHeight / Mathf.Max(0.1f, trackWidth);    }

        float rollHalf = 0.5f * rollTransfer;

    public float steerInput;    [Tooltip("Peak longitudinal friction coefficient")] public float muLongitudinal = 1.1f;        ApplyTireForces((Vector2)wheelFL.position, leftDeg, flLoad, true, true, driveForceTotal, brakeForceTotal * 0.5f);

        flLoad = Mathf.Max(0f, Wf * 0.5f - rollHalf);

        frLoad = Mathf.Max(0f, Wf * 0.5f + rollHalf);    void FixedUpdate()

        rlLoad = Mathf.Max(0f, Wr * 0.5f - rollHalf);

        rrLoad = Mathf.Max(0f, Wr * 0.5f + rollHalf);    {    public float throttleInput;



        frontAxleLoad = flLoad + frLoad;        if (!ValidateReady()) return;

        rearAxleLoad = rlLoad + rrLoad;

    public float brakeInput;    [Tooltip("Rolling resistance coefficient")] public float rollingResistance = 0.015f;        ApplyTireForces((Vector2)wheelFR.position, rightDeg, frLoad, true, false, driveForceTotal, brakeForceTotal * 0.5f);

        float wheelSpeed = Vector2.Dot(velocity, forward) / Mathf.Max(0.05f, wheelRadius);

        UpdateDrivetrain(Mathf.Abs(wheelSpeed), dt);        float dt = Time.fixedDeltaTime;



        bool nitroActive = HandleNitro();



        float driveTorque = car.actualEngineNM * car.actualGearRatio * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;        SampleInputs(dt);

        if (nitroActive)

        {        Simulate(dt);    Rigidbody2D rb;        ApplyTireForces((Vector2)wheelRL.position, 0f, rlLoad, false, true, driveForceTotal, brakeForceTotal * 0.5f);

            driveTorque += car.nitroPart.nitroNm * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;

        }    }

        driveTorque *= throttleInput * car.transmissionPart.gearShiftInactiveInput;

        car.transmissionPart.transmissionTorque = driveTorque;    Vector2 prevVelocity;



        float driveForceTotal = driveTorque / Mathf.Max(0.1f, wheelRadius);    bool ValidateReady()



        float brakeForceTotal = 0f;    {    float smoothedSteer;    [Header("Aero & Chassis")]        ApplyTireForces((Vector2)wheelRR.position, 0f, rrLoad, false, false, driveForceTotal, brakeForceTotal * 0.5f);

        if (car.steeringPart != null)

        {        if (car == null || car.bodyPart == null || car.enginePart == null || car.transmissionPart == null || car.steeringPart == null || car.wheelsPart == null)

            float brakeBase = car.steeringPart.breakingPower + car.steeringPart.brakingPowerMultiplier * Mathf.Pow(Mathf.Abs(car.carVelocityKm) / 100f, 2f);

            brakeForceTotal = brakeBase * brakeInput;            return false;    float smoothedThrottle;

        }

        if (wheelFL == null || wheelFR == null || wheelRL == null || wheelRR == null)

        ApplyTireForces(wheelFL.position, leftDeg, flLoad, true, false, 0f, brakeForceTotal * 0.25f);

        ApplyTireForces(wheelFR.position, rightDeg, frLoad, true, false, 0f, brakeForceTotal * 0.25f);            return false;    float smoothedBrake;    [Tooltip("Approximate centre of gravity height (m)")] public float cgHeight = 0.55f;

        ApplyTireForces(wheelRL.position, 0f, rlLoad, false, true, driveForceTotal * 0.5f, brakeForceTotal * 0.25f);

        ApplyTireForces(wheelRR.position, 0f, rrLoad, false, true, driveForceTotal * 0.5f, brakeForceTotal * 0.25f);        return true;



        ApplyAero(downforce, velocity);    }    float engineRPM;



        car.netForce = driveForceTotal - brakeForceTotal;

        car.vehicleAcceleration = car.netForce / Mathf.Max(1f, mass);

        car.actualTraction = driveForceTotal;    void SampleInputs(float dt)    [Tooltip("Downforce coefficient Cl (positive adds downforce)")] public float downforceCoefficient = 0.8f;        if (v2 > 0.01f)

        car.actualDriftFactor = Mathf.Abs(accelLocal.x);

        car.brakingForce = brakeForceTotal;    {

        car.wheelSpeed = wheelSpeed;

        float rawSteer = Mathf.Clamp(car.steeringInput, -1f, 1f);    const float g = 9.81f;

        if (car.rearLights != null)

        {        float rawAccel = Mathf.Clamp(car.accelerationInput, -1f, 1f);

            car.rearLights.SetActive(brakeInput > 0.2f);

        }    [Tooltip("Input smoothing speed (higher reacts faster)")] public float inputSmoothing = 12f;        {

    }

        float targetThrottle = rawAccel >= 0f ? rawAccel : 0f;

    void UpdateDrivetrain(float wheelSpeed, float dt)

    {        float targetBrake = rawAccel < 0f ? -rawAccel : 0f;    void Awake()

        var transmission = car.transmissionPart;

        var engine = car.enginePart;

        if (transmission.gears == null || transmission.gears.Length == 0) return;

        smoothedSteer = Mathf.MoveTowards(smoothedSteer, rawSteer, dt * inputSmoothing);    {    [Tooltip("Extra grip multiplier applied when speed < 5 m/s")] public float lowSpeedGripBoost = 1.35f;            float dragTerm = car.bodyPart.airDragCoefficient * car.bodyPart.frontalArea;

        int gear = Mathf.Clamp(car.actualGear, 0, transmission.gears.Length - 1);

        car.actualGear = gear;        smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, targetThrottle, dt * inputSmoothing);



        float ratio = transmission.gears[gear];        smoothedBrake = Mathf.MoveTowards(smoothedBrake, targetBrake, dt * inputSmoothing);        rb = GetComponent<Rigidbody2D>();

        car.actualGearRatio = ratio;



        float rpmFromWheels = (30f / Mathf.PI) * wheelSpeed * ratio * transmission.finalDriveRatio;

        rpmFromWheels = Mathf.Max(rpmFromWheels, engine.minRPM);        steerInput = smoothedSteer;        if (car == null) car = GetComponent<CarPhysics2D>();            Vector2 dragForce = -velocity.normalized * (dynamicPressure * dragTerm);

        engineRPM = Mathf.MoveTowards(engineRPM, rpmFromWheels, dt * 8000f);

        engineRPM = Mathf.Clamp(engineRPM, engine.minRPM, engine.maxRPM);        throttleInput = smoothedThrottle;



        car.actualEngineRPM = engineRPM;        brakeInput = smoothedBrake;

        car.actualEngineNM = engine.engineCurve.Evaluate(engineRPM);

        car.actualEngineHP = (1.36f / 1000f) * (Mathf.PI / 30f) * engineRPM * car.actualEngineNM;



        float timeSinceShift = Time.time - transmission.lastShiftTime;        car.steeringInput = smoothedSteer;        if (car != null)    [Header("Debug (read-only)")]            rb.AddForce(dragForce);

        if (timeSinceShift > transmission.gearShiftInactiveForceTime)

        {        car.accelerationInput = rawAccel;

            transmission.gearShiftInactiveInput = 1f;

            engine.inactiveEngineSoundMultiplierInput = 0f;        {

        }

        if (simulationController != null)

        if (timeSinceShift < transmission.gearShiftCooldown) return;

        {            simulationController = car.simulationController != null ? car.simulationController : FindAnyObjectByType<SimulationController>();    public float speedKph;        }

        if (gear < transmission.gears.Length - 1)

        {            simulationController.deccelerationInput = (smoothedBrake > 0.1f || rawAccel < 0f) ? 1f : 0f;

            float nextRatio = transmission.gears[gear + 1];

            float nextRpm = (30f / Mathf.PI) * wheelSpeed * nextRatio * transmission.finalDriveRatio;        }            sceneController = car.sceneController != null ? car.sceneController : FindAnyObjectByType<SceneController>();

            float nextTorque = engine.engineCurve.Evaluate(nextRpm);

            if ((engineRPM >= transmission.gearShiftUp && nextTorque >= car.actualEngineNM) || engineRPM >= engine.maxRPM * 0.98f)    }

            {

                car.actualGear = gear + 1;            engineRPM = Mathf.Max(car.enginePart != null ? car.enginePart.minRPM : 1000f, 800f);    public float frontAxleLoad;

                transmission.gearShiftInactiveInput = 0f;

                transmission.lastShiftTime = Time.time;    void Simulate(float dt)

                engine.inactiveEngineSoundMultiplierInput = 1f;

                return;    {        }

            }

        }        Vector2 velocity = rb.linearVelocity;



        if (gear > 0)        Vector2 acceleration = (velocity - prevVelocity) / Mathf.Max(1e-4f, dt);    }    public float rearAxleLoad;        car.netForce = driveForceTotal - brakeForceTotal;

        {

            float downThreshold = Mathf.Max(transmission.gearShiftDown, engine.minRPM + 250f);        prevVelocity = velocity;

            if (engineRPM <= downThreshold)

            {

                car.actualGear = gear - 1;

                transmission.gearShiftInactiveInput = 0f;        float mass = Mathf.Max(1f, car.bodyPart.totalMass);

                transmission.lastShiftTime = Time.time;

                engine.inactiveEngineSoundMultiplierInput = 1f;        rb.mass = mass;    void OnEnable()    public float flLoad;        car.vehicleAcceleration = car.netForce / Mathf.Max(1f, mass);

            }

        }

    }

        float speed = velocity.magnitude;    {

    bool HandleNitro()

    {        speedKph = speed * 3.6f;

        if (car.nitroPart == null || car.nitroPart.nitroTrails == null) return false;

        float velocityMultiplier = (sceneController != null && sceneController.velocityMultiplier > 0f) ? sceneController.velocityMultiplier : 1f;        if (rb == null) rb = GetComponent<Rigidbody2D>();    public float frLoad;

        bool nitroActive = Input.GetKey(KeyCode.X) && throttleInput > 0.1f;

        for (int i = 0; i < car.nitroPart.nitroTrails.Length; i++)        car.carVelocityMetres = speed / Mathf.Max(0.01f, velocityMultiplier);

        {

            if (car.nitroPart.nitroTrails[i] != null)        car.carVelocityKm = car.carVelocityMetres * 3.6f;        rb.gravityScale = 0f;

            {

                car.nitroPart.nitroTrails[i].emitting = nitroActive;

            }

        }        Vector2 forward = transform.up;        rb.drag = 0f;    public float rlLoad;        car.actualTraction = driveForceTotal;

        return nitroActive;

    }        Vector2 right = transform.right;



    void ApplyAero(float downforce, Vector2 velocity)        Vector2 accelLocal = new Vector2(Vector2.Dot(acceleration, right), Vector2.Dot(acceleration, forward));        rb.angularDrag = 0.5f;

    {

        if (velocity.sqrMagnitude < 1e-4f) return;



        float density = sceneController != null ? sceneController.airDensity : car.airDensity;        float wheelBase = Mathf.Max(0.3f, car.bodyPart.wheelbase / 1000f);        rb.interpolation = RigidbodyInterpolation2D.Interpolate;    public float rrLoad;        car.actualDriftFactor = Mathf.Abs(accelLocal.x);

        Vector2 dragForce = -velocity.normalized * 0.5f * density * car.bodyPart.airDragCoefficient * car.bodyPart.frontalArea * velocity.sqrMagnitude;

        rb.AddForce(dragForce);        float trackWidth = Mathf.Max(0.3f, Mathf.Abs(wheelFR.localPosition.x - wheelFL.localPosition.x));

        rb.AddForce(-transform.up * downforce);

        car.aerodynamicDragForce = dragForce.magnitude;        float wheelRadius = Mathf.Max(0.1f, car.wheelsPart.dynamicWheelRadius);        prevVelocity = rb.linearVelocity;

    }

        float airDensity = sceneController != null ? sceneController.airDensity : car.airDensity;

    void ApplyTireForces(Vector2 wheelPos, float steerAngleDeg, float normalLoad, bool canSteer, bool isDrive, float driveForceWheel, float brakeForceWheel)

    {    public float flSlipDeg;

        if (normalLoad <= 0f) return;

        float maxSteer = Mathf.Clamp(car.steeringPart.turnPower * Mathf.Pow(car.steeringPart.turnPowerDecreaseFactor, Mathf.Abs(speedKph) / 100f), 5f, 45f);

        Quaternion steerRot = Quaternion.AngleAxis(steerAngleDeg, Vector3.forward);

        Vector2 tireForward = (Vector2)(steerRot * transform.up);        ComputeAckermann(steerInput, maxSteer, wheelBase, trackWidth, out float leftDeg, out float rightDeg);        if (car != null && car.transmissionPart != null)

        Vector2 tireRight = (Vector2)(steerRot * transform.right);

        car.steeringPart.rotationAngle = Mathf.Lerp(car.steeringPart.rotationAngle, -rightDeg, 0.3f);

        Vector2 contactVelocity = rb.GetPointVelocity(wheelPos);

        float vLong = Vector2.Dot(contactVelocity, tireForward);        {    public float frSlipDeg;        if (car.rearLights != null)

        float vLat = Vector2.Dot(contactVelocity, tireRight);

        float weight = mass * g;

        float speed = Mathf.Sqrt(vLong * vLong + vLat * vLat);

        float lowSpeedFactor = Mathf.SmoothStep(0f, 1f, speed / 2f);        float frontDistribution = Mathf.Clamp01(1f - car.bodyPart.weightDistributionRear / 100f);            car.actualGear = Mathf.Clamp(car.actualGear, 0, Mathf.Max(0, car.transmissionPart.gears.Length - 1));

        float gripBonus = Mathf.Lerp(lowSpeedGripBoost, 1f, Mathf.Clamp01(speed / 5f));

        float rearDistribution = 1f - frontDistribution;

        float slipAngle = Mathf.Atan2(vLat, Mathf.Max(0.5f, Mathf.Abs(vLong)));

        slipAngle *= lowSpeedFactor;            car.transmissionPart.gearShiftInactiveInput = 1f;    public float rlSlipDeg;        {



        float stiffness = (canSteer ? corneringStiffnessFront : corneringStiffnessRear) * gripBonus;        float Wf_static = weight * frontDistribution;

        float Fy = -stiffness * slipAngle;

        float FyMax = muLateral * normalLoad;        float Wr_static = weight * rearDistribution;            car.transmissionPart.lastShiftTime = Time.time - car.transmissionPart.gearShiftCooldown;

        Fy = Mathf.Clamp(Fy, -FyMax, FyMax);



        float Fx = 0f;

        if (isDrive)        float dynamicPressure = 0.5f * airDensity * velocity.sqrMagnitude;        }    public float rrSlipDeg;            car.rearLights.SetActive(brakeInput > 0.2f);

        {

            Fx += driveForceWheel;        float downforce = dynamicPressure * downforceCoefficient * car.bodyPart.frontalArea;

        }

        if (brakeForceWheel > 0f)    }

        {

            Fx += -Mathf.Sign(vLong) * brakeForceWheel;        float pitchTransfer = mass * accelLocal.y * cgHeight / Mathf.Max(0.1f, wheelBase);

        }

        float Wf = Mathf.Max(0f, Wf_static - pitchTransfer + 0.5f * downforce);    public float steerInput;        }

        float FxMax = muLongitudinal * normalLoad;

        float nx = Fx / Mathf.Max(1f, FxMax);        float Wr = Mathf.Max(0f, Wr_static + pitchTransfer + 0.5f * downforce);

        float ny = Fy / Mathf.Max(1f, FyMax);

        float combo = Mathf.Sqrt(nx * nx + ny * ny);    void FixedUpdate()

        if (combo > 1f)

        {        float rollTransfer = mass * accelLocal.x * cgHeight / Mathf.Max(0.1f, trackWidth);

            float scale = 1f / combo;

            Fx *= scale;        float rollHalf = 0.5f * rollTransfer;    {    public float throttleInput;

            Fy *= scale;

        }



        float rollingDrag = rollingResistance * normalLoad;        flLoad = Mathf.Max(0f, Wf * 0.5f - rollHalf);        if (!ValidateReady()) return;

        Fx += -Mathf.Sign(vLong) * rollingDrag;

        frLoad = Mathf.Max(0f, Wf * 0.5f + rollHalf);

        Vector2 totalForce = tireForward * Fx + tireRight * Fy;

        rb.AddForceAtPosition(totalForce, wheelPos);        rlLoad = Mathf.Max(0f, Wr * 0.5f - rollHalf);    public float brakeInput;        for (int i = 0; i < car.nitroPart.nitroTrails.Length; i++)



        float slipDeg = slipAngle * Mathf.Rad2Deg;        rrLoad = Mathf.Max(0f, Wr * 0.5f + rollHalf);

        if (canSteer)

        {        float dt = Time.fixedDeltaTime;

            if (Mathf.Abs(wheelPos.x - wheelFL.position.x) < Mathf.Abs(wheelPos.x - wheelFR.position.x))

            {        frontAxleLoad = flLoad + frLoad;

                flSlipDeg = slipDeg;

            }        rearAxleLoad = rlLoad + rrLoad;        {

            else

            {

                frSlipDeg = slipDeg;

            }        float wheelSpeed = Vector2.Dot(velocity, forward) / Mathf.Max(0.05f, wheelRadius);        SampleInputs(dt);

        }

        else        UpdateDrivetrain(Mathf.Abs(wheelSpeed), dt);

        {

            if (Mathf.Abs(wheelPos.x - wheelRL.position.x) < Mathf.Abs(wheelPos.x - wheelRR.position.x))        Simulate(dt);    Rigidbody2D rb;            car.nitroPart.nitroTrails[i].emitting = nitroActive;

            {

                rlSlipDeg = slipDeg;        bool nitroActive = HandleNitro();

            }

            else    }

            {

                rrSlipDeg = slipDeg;        float driveTorque = car.actualEngineNM * car.actualGearRatio * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;

            }

        }        if (nitroActive)    Vector2 prevVelocity;        }

    }

        {

    void ComputeAckermann(float input, float maxSteerDeg, float wheelBase, float trackWidth, out float leftDeg, out float rightDeg)

    {            driveTorque += car.nitroPart.nitroNm * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;    bool ValidateReady()

        if (Mathf.Abs(input) < 1e-3f)

        {        }

            leftDeg = rightDeg = 0f;

            return;        driveTorque *= throttleInput * car.transmissionPart.gearShiftInactiveInput;    {    float smoothedSteer;    }

        }

        car.transmissionPart.transmissionTorque = driveTorque;

        float baseAngle = Mathf.Abs(input) * maxSteerDeg;

        float radius = wheelBase / Mathf.Tan(baseAngle * Mathf.Deg2Rad);        if (car == null || car.bodyPart == null || car.enginePart == null || car.transmissionPart == null || car.steeringPart == null || car.wheelsPart == null)

        float inner = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius - trackWidth * 0.5f));

        float outer = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius + trackWidth * 0.5f));        float driveForceTotal = driveTorque / Mathf.Max(0.1f, wheelRadius);



        if (input > 0f)            return false;    float smoothedThrottle;

        {

            leftDeg = outer;        float brakeForceTotal = 0f;

            rightDeg = inner;

        }        if (car.steeringPart != null)        if (wheelFL == null || wheelFR == null || wheelRL == null || wheelRR == null)

        else

        {        {

            leftDeg = -inner;

            rightDeg = -outer;            float brakeBase = car.steeringPart.breakingPower + car.steeringPart.brakingPowerMultiplier * Mathf.Pow(Mathf.Abs(car.carVelocityKm) / 100f, 2f);            return false;    float smoothedBrake;    void ComputeAckermann(float input, float maxSteerDeg, float wheelBase, float trackWidth, out float leftDeg, out float rightDeg)

        }

    }            brakeForceTotal = brakeBase * brakeInput;



    public void SetInputVector(Vector2 input)        }        return true;

    {

        if (car != null)

        {

            car.SetInputVector(input);        ApplyTireForces(wheelFL.position, leftDeg, flLoad, true, false, 0f, brakeForceTotal * 0.25f);    }    float engineRPM;    {

        }

    }        ApplyTireForces(wheelFR.position, rightDeg, frLoad, true, false, 0f, brakeForceTotal * 0.25f);

}

        ApplyTireForces(wheelRL.position, 0f, rlLoad, false, true, driveForceTotal * 0.5f, brakeForceTotal * 0.25f);

        ApplyTireForces(wheelRR.position, 0f, rrLoad, false, true, driveForceTotal * 0.5f, brakeForceTotal * 0.25f);

    void SampleInputs(float dt)        if (Mathf.Abs(input) < 1e-3f)

        ApplyAero(downforce, velocity);

    {

        car.netForce = driveForceTotal - brakeForceTotal;

        car.vehicleAcceleration = car.netForce / Mathf.Max(1f, mass);        float rawSteer = Mathf.Clamp(car.steeringInput, -1f, 1f);    const float g = 9.81f;        {

        car.actualTraction = driveForceTotal;

        car.actualDriftFactor = Mathf.Abs(accelLocal.x);        float rawAccel = Mathf.Clamp(car.accelerationInput, -1f, 1f);

        car.brakingForce = brakeForceTotal;

        car.wheelSpeed = wheelSpeed;            leftDeg = rightDeg = 0f;



        if (car.rearLights != null)        float targetThrottle = rawAccel >= 0f ? rawAccel : 0f;

        {

            car.rearLights.SetActive(brakeInput > 0.2f);        float targetBrake = rawAccel < 0f ? -rawAccel : 0f;    void Awake()            return;

        }

    }



    void UpdateDrivetrain(float wheelSpeed, float dt)        smoothedSteer = Mathf.MoveTowards(smoothedSteer, rawSteer, dt * inputSmoothing);    {        }

    {

        var transmission = car.transmissionPart;        smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, targetThrottle, dt * inputSmoothing);

        var engine = car.enginePart;

        if (transmission.gears == null || transmission.gears.Length == 0) return;        smoothedBrake = Mathf.MoveTowards(smoothedBrake, targetBrake, dt * inputSmoothing);        rb = GetComponent<Rigidbody2D>();



        int gear = Mathf.Clamp(car.actualGear, 0, transmission.gears.Length - 1);

        car.actualGear = gear;

        steerInput = smoothedSteer;        if (car == null) car = GetComponent<CarPhysics2D>();        float baseAbs = Mathf.Abs(input) * maxSteerDeg;

        float ratio = transmission.gears[gear];

        car.actualGearRatio = ratio;        throttleInput = smoothedThrottle;



        float rpmFromWheels = (30f / Mathf.PI) * wheelSpeed * ratio * transmission.finalDriveRatio;        brakeInput = smoothedBrake;        float radius = wheelBase / Mathf.Tan(Mathf.Deg2Rad * baseAbs);

        rpmFromWheels = Mathf.Max(rpmFromWheels, engine.minRPM);

        engineRPM = Mathf.MoveTowards(engineRPM, rpmFromWheels, dt * 8000f);

        engineRPM = Mathf.Clamp(engineRPM, engine.minRPM, engine.maxRPM);

        car.steeringInput = smoothedSteer;        if (car != null)        float innerMag = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius - trackWidth * 0.5f));

        car.actualEngineRPM = engineRPM;

        car.actualEngineNM = engine.engineCurve.Evaluate(engineRPM);        car.accelerationInput = rawAccel;

        car.actualEngineHP = (1.36f / 1000f) * (Mathf.PI / 30f) * engineRPM * car.actualEngineNM;

        {        float outerMag = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius + trackWidth * 0.5f));

        float timeSinceShift = Time.time - transmission.lastShiftTime;

        if (timeSinceShift > transmission.gearShiftInactiveForceTime)        if (simulationController != null)

        {

            transmission.gearShiftInactiveInput = 1f;        {            simulationController = car.simulationController != null ? car.simulationController : FindAnyObjectByType<SimulationController>();

            engine.inactiveEngineSoundMultiplierInput = 0f;

        }            simulationController.deccelerationInput = (smoothedBrake > 0.1f || rawAccel < 0f) ? 1f : 0f;



        if (timeSinceShift < transmission.gearShiftCooldown) return;        }            sceneController = car.sceneController != null ? car.sceneController : FindAnyObjectByType<SceneController>();        float sign = -Mathf.Sign(input);



        if (gear < transmission.gears.Length - 1)    }

        {

            float nextRatio = transmission.gears[gear + 1];            engineRPM = Mathf.Max(car.enginePart != null ? car.enginePart.minRPM : 1000f, 800f);        if (input > 0f)

            float nextRpm = (30f / Mathf.PI) * wheelSpeed * nextRatio * transmission.finalDriveRatio;

            float nextTorque = engine.engineCurve.Evaluate(nextRpm);    void Simulate(float dt)

            if ((engineRPM >= transmission.gearShiftUp && nextTorque >= car.actualEngineNM) || engineRPM >= engine.maxRPM * 0.98f)

            {    {        }        {

                car.actualGear = gear + 1;

                transmission.gearShiftInactiveInput = 0f;        Vector2 velocity = rb.linearVelocity;

                transmission.lastShiftTime = Time.time;

                engine.inactiveEngineSoundMultiplierInput = 1f;        Vector2 acceleration = (velocity - prevVelocity) / Mathf.Max(1e-4f, dt);    }            rightDeg = sign * innerMag;

                return;

            }        prevVelocity = velocity;

        }

            leftDeg = sign * outerMag;

        if (gear > 0)

        {        float mass = Mathf.Max(1f, car.bodyPart.totalMass);

            float downThreshold = Mathf.Max(transmission.gearShiftDown, engine.minRPM + 250f);

            if (engineRPM <= downThreshold)        rb.mass = mass;    void OnEnable()        }

            {

                car.actualGear = gear - 1;

                transmission.gearShiftInactiveInput = 0f;

                transmission.lastShiftTime = Time.time;        float speed = velocity.magnitude;    {        else

                engine.inactiveEngineSoundMultiplierInput = 1f;

            }        speedKph = speed * 3.6f;

        }

    }        float velocityMultiplier = (sceneController != null && sceneController.velocityMultiplier > 0f) ? sceneController.velocityMultiplier : 1f;        if (rb == null) rb = GetComponent<Rigidbody2D>();        {



    bool HandleNitro()        car.carVelocityMetres = speed / Mathf.Max(0.01f, velocityMultiplier);

    {

        if (car.nitroPart == null || car.nitroPart.nitroTrails == null) return false;        car.carVelocityKm = car.carVelocityMetres * 3.6f;        rb.gravityScale = 0f;            rightDeg = sign * outerMag;



        bool nitroActive = Input.GetKey(KeyCode.X) && throttleInput > 0.1f;

        for (int i = 0; i < car.nitroPart.nitroTrails.Length; i++)

        {        Vector2 forward = transform.up;        rb.drag = 0f;            leftDeg = sign * innerMag;

            if (car.nitroPart.nitroTrails[i] != null)

            {        Vector2 right = transform.right;

                car.nitroPart.nitroTrails[i].emitting = nitroActive;

            }        Vector2 accelLocal = new Vector2(Vector2.Dot(acceleration, right), Vector2.Dot(acceleration, forward));        rb.angularDrag = 0.5f;        }

        }

        return nitroActive;

    }

        float wheelBase = Mathf.Max(0.3f, car.bodyPart.wheelbase / 1000f);        rb.interpolation = RigidbodyInterpolation2D.Interpolate;    }

    void ApplyAero(float downforce, Vector2 velocity)

    {        float trackWidth = Mathf.Max(0.3f, Mathf.Abs(wheelFR.localPosition.x - wheelFL.localPosition.x));

        if (velocity.sqrMagnitude < 1e-4f) return;

        float wheelRadius = Mathf.Max(0.1f, car.wheelsPart.dynamicWheelRadius);        prevVelocity = rb.linearVelocity;

        float density = sceneController != null ? sceneController.airDensity : car.airDensity;

        Vector2 dragForce = -velocity.normalized * 0.5f * density * car.bodyPart.airDragCoefficient * car.bodyPart.frontalArea * velocity.sqrMagnitude;        float airDensity = sceneController != null ? sceneController.airDensity : car.airDensity;

        rb.AddForce(dragForce);

        rb.AddForce(-transform.up * downforce);    void ApplyTireForces(Vector2 wheelPos, float steerAngleDeg, float normalLoad, bool canSteer, bool isLeft, float driveForceTotal, float brakeForceWheel)

        car.aerodynamicDragForce = dragForce.magnitude;

    }        float maxSteer = Mathf.Clamp(car.steeringPart.turnPower * Mathf.Pow(car.steeringPart.turnPowerDecreaseFactor, Mathf.Abs(speedKph) / 100f), 5f, 45f);



    void ApplyTireForces(Vector2 wheelPos, float steerAngleDeg, float normalLoad, bool canSteer, bool isDrive, float driveForceWheel, float brakeForceWheel)        ComputeAckermann(steerInput, maxSteer, wheelBase, trackWidth, out float leftDeg, out float rightDeg);        if (car != null && car.transmissionPart != null)    {

    {

        if (normalLoad <= 0f) return;        car.steeringPart.rotationAngle = Mathf.Lerp(car.steeringPart.rotationAngle, -rightDeg, 0.3f);



        Quaternion steerRot = Quaternion.AngleAxis(steerAngleDeg, Vector3.forward);        {        if (normalLoad <= 0f) return;

        Vector2 tireForward = (Vector2)(steerRot * transform.up);

        Vector2 tireRight = (Vector2)(steerRot * transform.right);        float weight = mass * g;



        Vector2 contactVelocity = rb.GetPointVelocity(wheelPos);        float frontDistribution = Mathf.Clamp01(1f - car.bodyPart.weightDistributionRear / 100f);            car.actualGear = Mathf.Clamp(car.actualGear, 0, Mathf.Max(0, car.transmissionPart.gears.Length - 1));

        float vLong = Vector2.Dot(contactVelocity, tireForward);

        float vLat = Vector2.Dot(contactVelocity, tireRight);        float rearDistribution = 1f - frontDistribution;



        float speed = Mathf.Sqrt(vLong * vLong + vLat * vLat);            car.transmissionPart.gearShiftInactiveInput = 1f;        Quaternion steerRot = Quaternion.AngleAxis(steerAngleDeg, Vector3.forward);

        float lowSpeedFactor = Mathf.SmoothStep(0f, 1f, speed / 2f);

        float gripBonus = Mathf.Lerp(lowSpeedGripBoost, 1f, Mathf.Clamp01(speed / 5f));        float Wf_static = weight * frontDistribution;



        float slipAngle = Mathf.Atan2(vLat, Mathf.Max(0.5f, Mathf.Abs(vLong)));        float Wr_static = weight * rearDistribution;            car.transmissionPart.lastShiftTime = Time.time - car.transmissionPart.gearShiftCooldown;        Vector2 tireForward = (Vector2)(steerRot * transform.up);

        slipAngle *= lowSpeedFactor;



        float stiffness = (canSteer ? corneringStiffnessFront : corneringStiffnessRear) * gripBonus;

        float Fy = -stiffness * slipAngle;        float dynamicPressure = 0.5f * airDensity * velocity.sqrMagnitude;        }        Vector2 tireRight = (Vector2)(steerRot * transform.right);

        float FyMax = muLateral * normalLoad;

        Fy = Mathf.Clamp(Fy, -FyMax, FyMax);        float downforce = dynamicPressure * downforceCoefficient * car.bodyPart.frontalArea;



        float Fx = 0f;    }

        if (isDrive)

        {        float pitchTransfer = mass * accelLocal.y * cgHeight / Mathf.Max(0.1f, wheelBase);

            Fx += driveForceWheel;

        }        float Wf = Mathf.Max(0f, Wf_static - pitchTransfer + 0.5f * downforce);        Vector2 contactVelocity = rb.GetPointVelocity(wheelPos);

        if (brakeForceWheel > 0f)

        {        float Wr = Mathf.Max(0f, Wr_static + pitchTransfer + 0.5f * downforce);

            Fx += -Mathf.Sign(vLong) * brakeForceWheel;

        }    void FixedUpdate()        float vLong = Vector2.Dot(contactVelocity, tireForward);



        float FxMax = muLongitudinal * normalLoad;        float rollTransfer = mass * accelLocal.x * cgHeight / Mathf.Max(0.1f, trackWidth);

        float nx = Fx / Mathf.Max(1f, FxMax);

        float ny = Fy / Mathf.Max(1f, FyMax);        float rollHalf = 0.5f * rollTransfer;    {        float vLat = Vector2.Dot(contactVelocity, tireRight);

        float combo = Mathf.Sqrt(nx * nx + ny * ny);

        if (combo > 1f)

        {

            float scale = 1f / combo;        flLoad = Mathf.Max(0f, Wf * 0.5f - rollHalf);        if (!ValidateReady()) return;

            Fx *= scale;

            Fy *= scale;        frLoad = Mathf.Max(0f, Wf * 0.5f + rollHalf);

        }

        rlLoad = Mathf.Max(0f, Wr * 0.5f - rollHalf);        float speedMag = new Vector2(vLong, vLat).magnitude;

        float rollingDrag = rollingResistance * normalLoad;

        Fx += -Mathf.Sign(vLong) * rollingDrag;        rrLoad = Mathf.Max(0f, Wr * 0.5f + rollHalf);



        Vector2 totalForce = tireForward * Fx + tireRight * Fy;        float dt = Time.fixedDeltaTime;        float lowSpeedFactor = Mathf.SmoothStep(0f, 1f, speedMag / 2f);

        rb.AddForceAtPosition(totalForce, wheelPos);

        frontAxleLoad = flLoad + frLoad;

        float slipDeg = slipAngle * Mathf.Rad2Deg;

        if (canSteer)        rearAxleLoad = rlLoad + rrLoad;

        {

            if (Mathf.Abs(wheelPos.x - wheelFL.position.x) < Mathf.Abs(wheelPos.x - wheelFR.position.x))

            {

                flSlipDeg = slipDeg;        float wheelSpeed = Vector2.Dot(velocity, forward) / Mathf.Max(0.05f, wheelRadius);        SampleInputs(dt);        float slipAngle = Mathf.Atan2(vLat, Mathf.Max(0.1f, Mathf.Abs(vLong)));

            }

            else        UpdateDrivetrain(Mathf.Abs(wheelSpeed), dt);

            {

                frSlipDeg = slipDeg;        Simulate(dt);        slipAngle *= lowSpeedFactor;

            }

        }        bool nitroActive = HandleNitro();

        else

        {    }

            if (Mathf.Abs(wheelPos.x - wheelRL.position.x) < Mathf.Abs(wheelPos.x - wheelRR.position.x))

            {        float driveTorque = car.actualEngineNM * car.actualGearRatio * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;

                rlSlipDeg = slipDeg;

            }        if (nitroActive)        float stiffness = (canSteer ? corneringStiffnessFront : corneringStiffnessRear) * 0.5f;

            else

            {        {

                rrSlipDeg = slipDeg;

            }            driveTorque += car.nitroPart.nitroNm * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;    bool ValidateReady()        float Fy_lin = -stiffness * slipAngle;

        }

    }        }



    void ComputeAckermann(float input, float maxSteerDeg, float wheelBase, float trackWidth, out float leftDeg, out float rightDeg)        driveTorque *= throttleInput * car.transmissionPart.gearShiftInactiveInput;    {        float Fy_max = muLateral * normalLoad;

    {

        if (Mathf.Abs(input) < 1e-3f)        car.transmissionPart.transmissionTorque = driveTorque;

        {

            leftDeg = rightDeg = 0f;        if (car == null || car.bodyPart == null || car.enginePart == null || car.transmissionPart == null || car.steeringPart == null || car.wheelsPart == null)        float Fy = Mathf.Clamp((float)(Fy_max * System.Math.Tanh(Fy_lin / Mathf.Max(1f, Fy_max))), -Fy_max, Fy_max) * lowSpeedFactor;

            return;

        }        float driveForceTotal = driveTorque / Mathf.Max(0.1f, wheelRadius);



        float baseAngle = Mathf.Abs(input) * maxSteerDeg;            return false;

        float radius = wheelBase / Mathf.Tan(baseAngle * Mathf.Deg2Rad);

        float inner = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius - trackWidth * 0.5f));        float brakeForceTotal = 0f;

        float outer = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius + trackWidth * 0.5f));

        if (car.steeringPart != null)        if (wheelFL == null || wheelFR == null || wheelRL == null || wheelRR == null)        float Fx_drive = 0f;

        if (input > 0f)

        {        {

            leftDeg = outer;

            rightDeg = inner;            float brakeBase = car.steeringPart.breakingPower + car.steeringPart.brakingPowerMultiplier * Mathf.Pow(Mathf.Abs(car.carVelocityKm) / 100f, 2f);            return false;        if (!canSteer)

        }

        else            brakeForceTotal = brakeBase * brakeInput;

        {

            leftDeg = -inner;        }        return true;        {

            rightDeg = -outer;

        }

    }

        ApplyTireForces(wheelFL.position, leftDeg, flLoad, true, false, 0f, brakeForceTotal * 0.25f);    }            Fx_drive = driveForceTotal * 0.5f;

    public void SetInputVector(Vector2 input)

    {        ApplyTireForces(wheelFR.position, rightDeg, frLoad, true, false, 0f, brakeForceTotal * 0.25f);

        if (car != null)

        {        ApplyTireForces(wheelRL.position, 0f, rlLoad, false, true, driveForceTotal * 0.5f, brakeForceTotal * 0.25f);        }

            car.SetInputVector(input);

        }        ApplyTireForces(wheelRR.position, 0f, rrLoad, false, true, driveForceTotal * 0.5f, brakeForceTotal * 0.25f);

    }

}    void SampleInputs(float dt)


        ApplyAero(downforce, velocity);

    {        float Fx_brake = -Mathf.Sign(vLong) * brakeForceWheel;

        car.netForce = driveForceTotal - brakeForceTotal;

        car.vehicleAcceleration = car.netForce / Mathf.Max(1f, mass);        float rawSteer = Mathf.Clamp(car.steeringInput, -1f, 1f);        float Fx_raw = Fx_drive + Fx_brake;

        car.actualTraction = driveForceTotal;

        car.actualDriftFactor = Mathf.Abs(accelLocal.x);        float rawAccel = Mathf.Clamp(car.accelerationInput, -1f, 1f);

        car.brakingForce = brakeForceTotal;

        car.wheelSpeed = wheelSpeed;        float Fx_max = muLongitudinal * normalLoad;



        if (car.rearLights != null)        float targetThrottle = rawAccel >= 0f ? rawAccel : 0f;        float nx = Fx_raw / Mathf.Max(1f, Fx_max);

        {

            car.rearLights.SetActive(brakeInput > 0.2f);        float targetBrake = rawAccel < 0f ? -rawAccel : 0f;        float ny = Fy / Mathf.Max(1f, Fy_max);

        }

    }        float magnitude = Mathf.Sqrt(nx * nx + ny * ny);



    void UpdateDrivetrain(float wheelSpeed, float dt)        smoothedSteer = Mathf.MoveTowards(smoothedSteer, rawSteer, dt * inputSmoothing);        if (magnitude > 1f)

    {

        var transmission = car.transmissionPart;        smoothedThrottle = Mathf.MoveTowards(smoothedThrottle, targetThrottle, dt * inputSmoothing);        {

        var engine = car.enginePart;

        if (transmission.gears == null || transmission.gears.Length == 0) return;        smoothedBrake = Mathf.MoveTowards(smoothedBrake, targetBrake, dt * inputSmoothing);            float scale = 1f / magnitude;



        int gear = Mathf.Clamp(car.actualGear, 0, transmission.gears.Length - 1);            Fx_raw *= scale;

        car.actualGear = gear;

        steerInput = smoothedSteer;            Fy *= scale;

        float ratio = transmission.gears[gear];

        car.actualGearRatio = ratio;        throttleInput = smoothedThrottle;        }



        float rpmFromWheels = (30f / Mathf.PI) * wheelSpeed * ratio * transmission.finalDriveRatio;        brakeInput = smoothedBrake;

        rpmFromWheels = Mathf.Max(rpmFromWheels, engine.minRPM);

        engineRPM = Mathf.MoveTowards(engineRPM, rpmFromWheels, dt * 8000f);        float rollingDrag = rollingResistance * normalLoad;

        engineRPM = Mathf.Clamp(engineRPM, engine.minRPM, engine.maxRPM);

        car.steeringInput = smoothedSteer;        float Fx_rr = -Mathf.Sign(vLong) * rollingDrag;

        car.actualEngineRPM = engineRPM;

        car.actualEngineNM = engine.engineCurve.Evaluate(engineRPM);        car.accelerationInput = rawAccel;        float Fx = Fx_raw + Fx_rr;

        car.actualEngineHP = (1.36f / 1000f) * (Mathf.PI / 30f) * engineRPM * car.actualEngineNM;



        float timeSinceShift = Time.time - transmission.lastShiftTime;

        if (timeSinceShift > transmission.gearShiftInactiveForceTime)        if (simulationController != null)        Vector2 totalForce = tireForward * Fx + tireRight * Fy;

        {

            transmission.gearShiftInactiveInput = 1f;        {        rb.AddForceAtPosition(totalForce, wheelPos);

            engine.inactiveEngineSoundMultiplierInput = 0f;

        }            simulationController.deccelerationInput = (smoothedBrake > 0.1f || rawAccel < 0f) ? 1f : 0f;



        if (timeSinceShift < transmission.gearShiftCooldown) return;        }        float slipDeg = slipAngle * Mathf.Rad2Deg;



        if (gear < transmission.gears.Length - 1)    }        if (canSteer)

        {

            float nextRatio = transmission.gears[gear + 1];        {

            float nextRpm = (30f / Mathf.PI) * wheelSpeed * nextRatio * transmission.finalDriveRatio;

            float nextTorque = engine.engineCurve.Evaluate(nextRpm);    void Simulate(float dt)            if (isLeft) flSlipDeg = slipDeg; else frSlipDeg = slipDeg;

            if ((engineRPM >= transmission.gearShiftUp && nextTorque >= car.actualEngineNM) || engineRPM >= engine.maxRPM * 0.98f)

            {    {        }

                car.actualGear = gear + 1;

                transmission.gearShiftInactiveInput = 0f;        Vector2 velocity = rb.linearVelocity;        else

                transmission.lastShiftTime = Time.time;

                engine.inactiveEngineSoundMultiplierInput = 1f;        Vector2 acceleration = (velocity - prevVelocity) / Mathf.Max(1e-4f, dt);        {

                return;

            }        prevVelocity = velocity;            if (isLeft) rlSlipDeg = slipDeg; else rrSlipDeg = slipDeg;

        }

        }

        if (gear > 0)

        {        float mass = Mathf.Max(1f, car.bodyPart.totalMass);    }

            float downThreshold = Mathf.Max(transmission.gearShiftDown, engine.minRPM + 250f);

            if (engineRPM <= downThreshold)        rb.mass = mass;}using UnityEngine;using UnityEngine;using UnityEngine;

            {

                car.actualGear = gear - 1;

                transmission.gearShiftInactiveInput = 0f;

                transmission.lastShiftTime = Time.time;        float speed = velocity.magnitude;

                engine.inactiveEngineSoundMultiplierInput = 1f;

            }        speedKph = speed * 3.6f;

        }

    }        car.carVelocityMetres = speed / Mathf.Max(0.01f, car.sceneController != null ? car.sceneController.velocityMultiplier : 1f);[RequireComponent(typeof(Rigidbody2D))]



    bool HandleNitro()        car.carVelocityKm = car.carVelocityMetres * 3.6f;

    {

        if (car.nitroPart == null || car.nitroPart.nitroTrails == null) return false;public class CarPhysicsSemiRealistic2D : MonoBehaviour



        bool nitroActive = Input.GetKey(KeyCode.X) && throttleInput > 0.1f;        Vector2 forward = transform.up;

        for (int i = 0; i < car.nitroPart.nitroTrails.Length; i++)

        {        Vector2 right = transform.right;{[RequireComponent(typeof(Rigidbody2D))][RequireComponent(typeof(Rigidbody2D))]

            if (car.nitroPart.nitroTrails[i] != null)

            {        Vector2 accelLocal = new Vector2(Vector2.Dot(acceleration, right), Vector2.Dot(acceleration, forward));

                car.nitroPart.nitroTrails[i].emitting = nitroActive;

            }    [Header("Source Data")]

        }

        return nitroActive;        float wheelBase = Mathf.Max(0.3f, car.bodyPart.wheelbase / 1000f);

    }

        float trackWidth = Mathf.Max(0.3f, Mathf.Abs(wheelFR.localPosition.x - wheelFL.localPosition.x));    public CarPhysics2D car;public class CarPhysicsSemiRealistic2D : MonoBehaviourpublic class CarPhysicsSemiRealistic2D : MonoBehaviour

    void ApplyAero(float downforce, Vector2 velocity)

    {        float wheelRadius = Mathf.Max(0.1f, car.wheelsPart.dynamicWheelRadius);

        if (velocity.sqrMagnitude < 1e-4f) return;

        float airDensity = sceneController != null ? sceneController.airDensity : car.airDensity;

        float density = sceneController != null ? sceneController.airDensity : car.airDensity;

        Vector2 dragForce = -velocity.normalized * 0.5f * density * car.bodyPart.airDragCoefficient * car.bodyPart.frontalArea * velocity.sqrMagnitude;

        rb.AddForce(dragForce);

        rb.AddForce(-transform.up * downforce);        float maxSteer = Mathf.Clamp(car.steeringPart.turnPower * Mathf.Pow(car.steeringPart.turnPowerDecreaseFactor, Mathf.Abs(speedKph) / 100f), 5f, 45f);    [Header("Wheel Contact Points")]{{

        car.aerodynamicDragForce = dragForce.magnitude;

    }        ComputeAckermann(steerInput, maxSteer, wheelBase, trackWidth, out float leftDeg, out float rightDeg);



    void ApplyTireForces(Vector2 wheelPos, float steerAngleDeg, float normalLoad, bool canSteer, bool isDrive, float driveForceWheel, float brakeForceWheel)        car.steeringPart.rotationAngle = Mathf.Lerp(car.steeringPart.rotationAngle, -rightDeg, 0.3f);    public Transform wheelFL;

    {

        if (normalLoad <= 0f) return;



        Quaternion steerRot = Quaternion.AngleAxis(steerAngleDeg, Vector3.forward);        float weight = mass * g;    public Transform wheelFR;    [Header("Source Data")]    [Header("Setup")]

        Vector2 tireForward = (Vector2)(steerRot * transform.up);

        Vector2 tireRight = (Vector2)(steerRot * transform.right);        float frontDistribution = Mathf.Clamp01(1f - car.bodyPart.weightDistributionRear / 100f);



        Vector2 contactVelocity = rb.GetPointVelocity(wheelPos);        float rearDistribution = 1f - frontDistribution;    public Transform wheelRL;

        float vLong = Vector2.Dot(contactVelocity, tireForward);

        float vLat = Vector2.Dot(contactVelocity, tireRight);



        float speed = Mathf.Sqrt(vLong * vLong + vLat * vLat);        float Wf_static = weight * frontDistribution;    public Transform wheelRR;    public CarPhysics2D car;    public VehicleDynamicsSettings settings;

        float lowSpeedFactor = Mathf.SmoothStep(0f, 1f, speed / 2f);

        float gripBonus = Mathf.Lerp(lowSpeedGripBoost, 1f, Mathf.Clamp01(speed / 5f));        float Wr_static = weight * rearDistribution;



        float slipAngle = Mathf.Atan2(vLat, Mathf.Max(0.5f, Mathf.Abs(vLong)));

        slipAngle *= lowSpeedFactor;

        float dynamicPressure = 0.5f * airDensity * velocity.sqrMagnitude;

        float stiffness = (canSteer ? corneringStiffnessFront : corneringStiffnessRear) * gripBonus;

        float Fy = -stiffness * slipAngle;        float downforce = dynamicPressure * downforceCoefficient * car.bodyPart.frontalArea;    [Header("Tire/Grip Tuning")]

        float FyMax = muLateral * normalLoad;

        Fy = Mathf.Clamp(Fy, -FyMax, FyMax);



        float Fx = 0f;        float pitchTransfer = mass * accelLocal.y * cgHeight / Mathf.Max(0.1f, wheelBase);    [Tooltip("Front axle cornering stiffness (N/rad)")] public float corneringStiffnessFront = 80000f;

        if (isDrive)

        {        float Wf = Mathf.Max(0f, Wf_static - pitchTransfer + 0.5f * downforce);

            Fx += driveForceWheel;

        }        float Wr = Mathf.Max(0f, Wr_static + pitchTransfer + 0.5f * downforce);    [Tooltip("Rear axle cornering stiffness (N/rad)")] public float corneringStiffnessRear = 90000f;    [Header("Wheel Contact Points")]    [Header("Wheel Contact Points")] 

        if (brakeForceWheel > 0f)

        {

            Fx += -Mathf.Sign(vLong) * brakeForceWheel;

        }        float rollTransfer = mass * accelLocal.x * cgHeight / Mathf.Max(0.1f, trackWidth);    [Tooltip("Peak lateral friction coefficient")] public float muLateral = 1.2f;



        float FxMax = muLongitudinal * normalLoad;        float rollHalf = 0.5f * rollTransfer;

        float nx = Fx / Mathf.Max(1f, FxMax);

        float ny = Fy / Mathf.Max(1f, FyMax);    [Tooltip("Peak longitudinal friction coefficient")] public float muLongitudinal = 1.2f;    public Transform wheelFL;    public Transform wheelFL;

        float combo = Mathf.Sqrt(nx * nx + ny * ny);

        if (combo > 1f)        flLoad = Mathf.Max(0f, Wf * 0.5f - rollHalf);

        {

            float scale = 1f / combo;        frLoad = Mathf.Max(0f, Wf * 0.5f + rollHalf);    [Tooltip("Rolling resistance coefficient")] public float rollingResistance = 0.015f;

            Fx *= scale;

            Fy *= scale;        rlLoad = Mathf.Max(0f, Wr * 0.5f - rollHalf);

        }

        rrLoad = Mathf.Max(0f, Wr * 0.5f + rollHalf);    public Transform wheelFR;    public Transform wheelFR;

        float rollingDrag = rollingResistance * normalLoad;

        Fx += -Mathf.Sign(vLong) * rollingDrag;



        Vector2 totalForce = tireForward * Fx + tireRight * Fy;        frontAxleLoad = flLoad + frLoad;    [Header("Aero & Chassis")]

        rb.AddForceAtPosition(totalForce, wheelPos);

        rearAxleLoad = rlLoad + rrLoad;

        float slipDeg = slipAngle * Mathf.Rad2Deg;

        if (canSteer)    [Tooltip("Approximate centre of gravity height (m)")] public float cgHeight = 0.55f;    public Transform wheelRL;    public Transform wheelRL;

        {

            if (Mathf.Abs(wheelPos.x - wheelFL.position.x) < Mathf.Abs(wheelPos.x - wheelFR.position.x))        float wheelSpeed = Vector2.Dot(velocity, forward) / Mathf.Max(0.05f, wheelRadius);

            {

                flSlipDeg = slipDeg;        UpdateDrivetrain(Mathf.Abs(wheelSpeed), dt);    [Tooltip("Downforce coefficient Cl (positive adds downforce)")] public float downforceCoefficient = 0.8f;

            }

            else

            {

                frSlipDeg = slipDeg;        bool nitroActive = HandleNitro();    public Transform wheelRR;    public Transform wheelRR;

            }

        }

        else

        {        float driveTorque = car.actualEngineNM * car.actualGearRatio * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;    [Header("Debug (read-only)")]

            if (Mathf.Abs(wheelPos.x - wheelRL.position.x) < Mathf.Abs(wheelPos.x - wheelRR.position.x))

            {        if (nitroActive)

                rlSlipDeg = slipDeg;

            }        {    public float speedKph;

            else

            {            driveTorque += car.nitroPart.nitroNm * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;

                rrSlipDeg = slipDeg;

            }        }    public float frontAxleLoad;

        }

    }        driveTorque *= throttleInput * car.transmissionPart.gearShiftInactiveInput;



    void ComputeAckermann(float input, float maxSteerDeg, float wheelBase, float trackWidth, out float leftDeg, out float rightDeg)        car.transmissionPart.transmissionTorque = driveTorque;    public float rearAxleLoad;    [Header("Tire/Grip Tuning")]    [Header("Input")]

    {

        if (Mathf.Abs(input) < 1e-3f)

        {

            leftDeg = rightDeg = 0f;        float driveForceTotal = driveTorque / Mathf.Max(0.1f, wheelRadius);    public float flLoad, frLoad, rlLoad, rrLoad;

            return;

        }



        float baseAngle = Mathf.Abs(input) * maxSteerDeg;        float brakeForceTotal = 0f;    public float flSlipDeg, frSlipDeg, rlSlipDeg, rrSlipDeg;    [Tooltip("Front axle cornering stiffness (N/rad) - tweak via steering upgrades")] public float corneringStiffnessFront = 80000f;    [Range(-1f, 1f)] public float steerInput; // -1..1 (left/right)

        float radius = wheelBase / Mathf.Tan(baseAngle * Mathf.Deg2Rad);

        float inner = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius - trackWidth * 0.5f));        if (car.steeringPart != null)

        float outer = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius + trackWidth * 0.5f));

        {

        if (input > 0f)

        {            float brakeBase = car.steeringPart.breakingPower + car.steeringPart.brakingPowerMultiplier * Mathf.Pow(Mathf.Abs(car.carVelocityKm) / 100f, 2f);

            leftDeg = outer;

            rightDeg = inner;            brakeForceTotal = brakeBase * brakeInput;    Rigidbody2D rb;    [Tooltip("Rear axle cornering stiffness (N/rad)")] public float corneringStiffnessRear = 90000f;    [Range(0f, 1f)] public float throttleInput; // 0..1

        }

        else        }

        {

            leftDeg = -inner;    Vector2 prevVelocity;

            rightDeg = -outer;

        }        ApplyTireForces(wheelFL.position, leftDeg, flLoad, true, false, 0f, brakeForceTotal * 0.25f);

    }

        ApplyTireForces(wheelFR.position, rightDeg, frLoad, true, false, 0f, brakeForceTotal * 0.25f);    [Tooltip("Peak lateral friction coefficient")]    [Range(0f, 1f)] public float brakeInput; // 0..1

    public void SetInputVector(Vector2 input)

    {        ApplyTireForces(wheelRL.position, 0f, rlLoad, false, true, driveForceTotal * 0.5f, brakeForceTotal * 0.25f);

        if (car != null)

        {        ApplyTireForces(wheelRR.position, 0f, rrLoad, false, true, driveForceTotal * 0.5f, brakeForceTotal * 0.25f);    const float g = 9.81f;

            car.SetInputVector(input);

        }

    }

}        ApplyAero(downforce, velocity);    public float muLateral = 1.2f;    public float inputSmoothing = 10f;




        car.netForce = driveForceTotal - brakeForceTotal;    void Awake()

        car.vehicleAcceleration = car.netForce / Mathf.Max(1f, mass);

        car.actualTraction = driveForceTotal;    {    [Tooltip("Peak longitudinal friction coefficient")]

        car.actualDriftFactor = Mathf.Abs(accelLocal.x);

        car.brakingForce = brakeForceTotal;        rb = GetComponent<Rigidbody2D>();

        car.wheelSpeed = wheelSpeed;

        rb.gravityScale = 0f;    public float muLongitudinal = 1.2f;    [Header("Debug (read-only)")]

        if (car.rearLights != null)

        {        rb.angularDamping = 0.5f;

            car.rearLights.SetActive(brakeInput > 0.2f);

        }        rb.interpolation = RigidbodyInterpolation2D.Interpolate;    [Tooltip("Rolling resistance coefficient")]    public float speedKph;

    }

        prevVelocity = rb.linearVelocity;

    void UpdateDrivetrain(float wheelSpeed, float dt)

    {    public float rollingResistance = 0.015f;    public float frontAxleLoad;

        var transmission = car.transmissionPart;

        var engine = car.enginePart;        if (car == null)

        if (transmission.gears == null || transmission.gears.Length == 0) return;

        {    public float rearAxleLoad;

        int gear = Mathf.Clamp(car.actualGear, 0, transmission.gears.Length - 1);

        gear = Mathf.Clamp(gear, 0, transmission.gears.Length - 1);            car = GetComponent<CarPhysics2D>();

        car.actualGear = gear;

        }    [Header("Aero & Chassis")]    public float flLoad, frLoad, rlLoad, rrLoad;

        float ratio = transmission.gears[gear];

        car.actualGearRatio = ratio;    }



        float rpmFromWheels = (30f / Mathf.PI) * wheelSpeed * ratio * transmission.finalDriveRatio;    [Tooltip("Approximate centre of gravity height (m)")] public float cgHeight = 0.55f;    public float flSlipDeg, frSlipDeg, rlSlipDeg, rrSlipDeg;

        rpmFromWheels = Mathf.Max(rpmFromWheels, engine.minRPM);

        engineRPM = Mathf.MoveTowards(engineRPM, rpmFromWheels, dt * 8000f);    public void SimulateStep(float deltaTime)

        engineRPM = Mathf.Clamp(engineRPM, engine.minRPM, engine.maxRPM);

    {    [Tooltip("Downforce coefficient Cl (positive adds downforce)")] public float downforceCoefficient = 0.8f;

        car.actualEngineRPM = engineRPM;

        car.actualEngineNM = engine.engineCurve.Evaluate(engineRPM);        if (car == null || wheelFL == null || wheelFR == null || wheelRL == null || wheelRR == null)

        car.actualEngineHP = (1.36f / 1000f) * (Mathf.PI / 30f) * engineRPM * car.actualEngineNM;

            return;    Rigidbody2D rb;

        float timeSinceShift = Time.time - transmission.lastShiftTime;

        if (timeSinceShift > transmission.gearShiftInactiveForceTime)

        {

            transmission.gearShiftInactiveInput = 1f;        Vector2 velocity = rb.linearVelocity;    [Header("Debug (read-only)")]    Vector2 prevVel;

            engine.inactiveEngineSoundMultiplierInput = 0f;

        }        Vector2 acceleration = (velocity - prevVelocity) / Mathf.Max(1e-4f, deltaTime);



        if (timeSinceShift < transmission.gearShiftCooldown) return;        prevVelocity = velocity;    public float speedKph;



        if (gear < transmission.gears.Length - 1)

        {

            float nextRatio = transmission.gears[gear + 1];        float accelInput = car.accelerationInput;    public float frontAxleLoad;    const float g = 9.81f;

            float nextRpm = (30f / Mathf.PI) * wheelSpeed * nextRatio * transmission.finalDriveRatio;

            float nextTorque = engine.engineCurve.Evaluate(nextRpm);        float steerInput = Mathf.Clamp(car.steeringInput, -1f, 1f);

            if ((engineRPM >= transmission.gearShiftUp && nextTorque >= car.actualEngineNM) || engineRPM >= engine.maxRPM * 0.98f)

            {        float throttleInput = Mathf.Clamp01(accelInput);    public float rearAxleLoad;

                car.actualGear = gear + 1;

                transmission.gearShiftInactiveInput = 0f;        float brakeInput = Mathf.Clamp01(-accelInput);

                transmission.lastShiftTime = Time.time;

                engine.inactiveEngineSoundMultiplierInput = 1f;        bool nitroActive = Input.GetKey(KeyCode.X);    public float flLoad, frLoad, rlLoad, rrLoad;    void Awake()

                return;

            }

        }

        float mass = car.bodyPart.totalMass;    public float flSlipDeg, frSlipDeg, rlSlipDeg, rrSlipDeg;    {

        if (gear > 0)

        {        float wheelBase = car.bodyPart.wheelbase;

            float downThreshold = Mathf.Max(transmission.gearShiftDown, engine.minRPM + 250f);

            if (engineRPM <= downThreshold)        float trackWidth = Mathf.Abs(wheelFR.localPosition.x - wheelFL.localPosition.x);        rb = GetComponent<Rigidbody2D>();

            {

                car.actualGear = gear - 1;        float wheelRadius = Mathf.Max(0.1f, car.wheelsPart.dynamicWheelRadius);

                transmission.gearShiftInactiveInput = 0f;

                transmission.lastShiftTime = Time.time;        float frontWeightDistribution = Mathf.Clamp01(1f - car.bodyPart.weightDistributionRear / 100f);    Rigidbody2D rb;        if (settings != null)

                engine.inactiveEngineSoundMultiplierInput = 1f;

            }

        }

    }        Vector2 velocityLocal = new Vector2(Vector2.Dot(velocity, transform.right), Vector2.Dot(velocity, transform.up));    Vector2 prevVelocity;        {



    bool HandleNitro()        Vector2 accelLocal = new Vector2(Vector2.Dot(acceleration, transform.right), Vector2.Dot(acceleration, transform.up));

    {

        if (car.nitroPart == null || car.nitroPart.nitroTrails == null) return false;            rb.mass = settings.mass;



        bool nitroActive = Input.GetKey(KeyCode.X) && throttleInput > 0.1f;        float speed = velocity.magnitude;

        for (int i = 0; i < car.nitroPart.nitroTrails.Length; i++)

        {        speedKph = speed * 3.6f;    const float g = 9.81f;        }

            if (car.nitroPart.nitroTrails[i] != null)

            {        car.carVelocityMetres = speed / car.sceneController.velocityMultiplier;

                car.nitroPart.nitroTrails[i].emitting = nitroActive;

            }        car.carVelocityKm = car.carVelocityMetres * 3.6f;        // Top-down 2D defaults

        }

        return nitroActive;

    }

        car.simulationController.deccelerationInput = (brakeInput > 0f || accelInput < 0f) ? 1f : 0f;    void Awake()        rb.gravityScale = 0f;

    void ApplyAero(float downforce, Vector2 velocity)

    {

        if (velocity.sqrMagnitude < 1e-4f) return;

        float baseSteer = car.steeringPart.turnPower;    {        rb.angularDamping = 0.5f;

        Vector2 dragForce = -velocity.normalized * 0.5f * (sceneController != null ? sceneController.airDensity : car.airDensity) * car.bodyPart.airDragCoefficient * car.bodyPart.frontalArea * velocity.sqrMagnitude;

        rb.AddForce(dragForce);        float steerSpeedFactor = car.steeringPart.turnPowerDecreaseFactor;

        rb.AddForce(-transform.up * downforce);

        car.aerodynamicDragForce = dragForce.magnitude;        float maxSteer = Mathf.Clamp(baseSteer * Mathf.Pow(steerSpeedFactor, Mathf.Abs(speedKph) / 100f), 5f, 45f);        rb = GetComponent<Rigidbody2D>();        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

    }



    void ApplyTireForces(Vector2 wheelPos, float steerAngleDeg, float normalLoad, bool canSteer, bool isDrive, float driveForceWheel, float brakeForceWheel)

    {        float leftDeg, rightDeg;        rb.gravityScale = 0f;        prevVel = rb.linearVelocity;

        if (normalLoad <= 0f) return;

        ComputeAckermann(steerInput, maxSteer, wheelBase, trackWidth, out leftDeg, out rightDeg);

        Quaternion steerRot = Quaternion.AngleAxis(steerAngleDeg, Vector3.forward);

        Vector2 tireForward = (Vector2)(steerRot * transform.up);        car.steeringPart.rotationAngle = Mathf.Lerp(car.steeringPart.rotationAngle, -rightDeg, 0.35f);        rb.angularDamping = 0.5f;    }

        Vector2 tireRight = (Vector2)(steerRot * transform.right);



        Vector2 contactVelocity = rb.GetPointVelocity(wheelPos);

        float vLong = Vector2.Dot(contactVelocity, tireForward);        float weight = mass * g;        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        float vLat = Vector2.Dot(contactVelocity, tireRight);

        float Wf_static = weight * frontWeightDistribution;

        float speed = Mathf.Sqrt(vLong * vLong + vLat * vLat);

        float lowSpeedFactor = Mathf.SmoothStep(0f, 1f, speed / 2f);        float Wr_static = weight - Wf_static;        prevVelocity = rb.linearVelocity;    void Update()

        float gripBonus = Mathf.Lerp(lowSpeedGripBoost, 1f, Mathf.Clamp01(speed / 5f));



        float slipAngle = Mathf.Atan2(vLat, Mathf.Max(0.5f, Mathf.Abs(vLong)));

        slipAngle *= lowSpeedFactor;        float airDensity = car.airDensity;    {



        float stiffness = (canSteer ? corneringStiffnessFront : corneringStiffnessRear) * gripBonus;        float v2 = velocity.sqrMagnitude;

        float Fy = -stiffness * slipAngle;

        float FyMax = muLateral * normalLoad;        float dynamicPressure = 0.5f * airDensity * v2;        if (car == null)        // Read input axes directly; optional external input setter can override

        Fy = Mathf.Clamp(Fy, -FyMax, FyMax);

        float downforce = dynamicPressure * downforceCoefficient * car.bodyPart.frontalArea;

        float Fx = 0f;

        if (isDrive)        {        float accel = Input.GetAxis("Vertical");

        {

            Fx += driveForceWheel;        float Wf = Mathf.Max(0f, Wf_static + 0.5f * downforce - mass * accelLocal.y * cgHeight / Mathf.Max(0.01f, wheelBase));

        }

        if (brakeForceWheel > 0f)        float Wr = Mathf.Max(0f, Wr_static + 0.5f * downforce + mass * accelLocal.y * cgHeight / Mathf.Max(0.01f, wheelBase));            car = GetComponent<CarPhysics2D>();        float steer = Input.GetAxisRaw("Horizontal");

        {

            Fx += -Mathf.Sign(vLong) * brakeForceWheel;        frontAxleLoad = Wf; rearAxleLoad = Wr;

        }

        }

        float FxMax = muLongitudinal * normalLoad;

        float nx = Fx / Mathf.Max(1f, FxMax);        float dW_lat = mass * accelLocal.x * cgHeight / Mathf.Max(0.01f, trackWidth);

        float ny = Fy / Mathf.Max(1f, FyMax);

        float combo = Mathf.Sqrt(nx * nx + ny * ny);        flLoad = Mathf.Max(0f, Wf * 0.5f - 0.5f * dW_lat);    }        float targetThrottle = Mathf.Clamp01(accel);

        if (combo > 1f)

        {        frLoad = Mathf.Max(0f, Wf * 0.5f + 0.5f * dW_lat);

            float scale = 1f / combo;

            Fx *= scale;        rlLoad = Mathf.Max(0f, Wr * 0.5f - 0.5f * dW_lat);        float targetBrake = Mathf.Clamp01(-accel);

            Fy *= scale;

        }        rrLoad = Mathf.Max(0f, Wr * 0.5f + 0.5f * dW_lat);



        float rollingDrag = rollingResistance * normalLoad;    public void SimulateStep(float deltaTime)

        Fx += -Mathf.Sign(vLong) * rollingDrag;

        float wheelSpeed = velocityLocal.y / Mathf.Max(0.05f, wheelRadius);

        Vector2 totalForce = tireForward * Fx + tireRight * Fy;

        rb.AddForceAtPosition(totalForce, wheelPos);        car.wheelSpeed = wheelSpeed;    {        throttleInput = Mathf.MoveTowards(throttleInput, targetThrottle, Time.deltaTime * inputSmoothing);



        float slipDeg = slipAngle * Mathf.Rad2Deg;

        if (canSteer)

        {        int gear = Mathf.Clamp(car.actualGear, 0, car.transmissionPart.gears.Length - 1);        if (car == null || wheelFL == null || wheelFR == null || wheelRL == null || wheelRR == null)        brakeInput = Mathf.MoveTowards(brakeInput, targetBrake, Time.deltaTime * inputSmoothing);

            if (Mathf.Approximately(wheelPos.x, wheelFL.position.x)) flSlipDeg = slipDeg; else frSlipDeg = slipDeg;

        }        float gearRatio = car.transmissionPart.gears[gear];

        else

        {        car.actualGearRatio = gearRatio;            return;        steerInput = Mathf.MoveTowards(steerInput, steer, Time.deltaTime * inputSmoothing);

            if (Mathf.Approximately(wheelPos.x, wheelRL.position.x)) rlSlipDeg = slipDeg; else rrSlipDeg = slipDeg;

        }

    }

        float engineRPM = (30f / Mathf.PI) * wheelSpeed * gearRatio * car.transmissionPart.finalDriveRatio;    }

    void ComputeAckermann(float input, float maxSteerDeg, float wheelBase, float trackWidth, out float leftDeg, out float rightDeg)

    {        engineRPM = Mathf.Clamp(engineRPM, car.enginePart.minRPM, car.enginePart.maxRPM);

        if (Mathf.Abs(input) < 1e-3f)

        {        car.actualEngineRPM = engineRPM;        Vector2 velocity = rb.linearVelocity;

            leftDeg = rightDeg = 0f;

            return;        car.actualEngineNM = car.enginePart.engineCurve.Evaluate(engineRPM);

        }

        car.actualEngineHP = (1.36f / 1000f) * (Mathf.PI / 30f) * engineRPM * car.actualEngineNM;        Vector2 acceleration = (velocity - prevVelocity) / Mathf.Max(1e-4f, deltaTime);    public void SetInputVector(Vector2 input)

        float baseAngle = Mathf.Abs(input) * maxSteerDeg;

        float radius = wheelBase / Mathf.Tan(baseAngle * Mathf.Deg2Rad);

        float inner = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius - trackWidth * 0.5f));

        float outer = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius + trackWidth * 0.5f));        car.transmissionPart.transmissionTorque = car.actualEngineNM * gearRatio * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;        prevVelocity = velocity;    {



        float sign = Mathf.Sign(input);        float wheelTorque = car.transmissionPart.transmissionTorque;

        if (sign > 0f)

        {        if (nitroActive)        // Compatibility helper if you want to drive it via an external input script

            leftDeg = outer;

            rightDeg = inner;        {

        }

        else            wheelTorque += car.nitroPart.nitroNm;        float accelInput = car.accelerationInput;        steerInput = Mathf.MoveTowards(steerInput, input.x, Time.deltaTime * inputSmoothing);

        {

            leftDeg = -inner;        }

            rightDeg = -outer;

        }        float steerInput = Mathf.Clamp(car.steeringInput, -1f, 1f);        float targetThrottle = Mathf.Clamp01(input.y);

    }

        float driveForceTotal = wheelTorque / wheelRadius;

    public void SetInputVector(Vector2 input)

    {        driveForceTotal *= throttleInput * car.transmissionPart.gearShiftInactiveInput;        float throttleInput = Mathf.Clamp01(accelInput);        float targetBrake = Mathf.Clamp01(-input.y);

        if (car != null)

        {

            car.SetInputVector(input);

        }        float brakeForceTotal = (car.steeringPart.breakingPower + car.steeringPart.brakingPowerMultiplier * Mathf.Pow(Mathf.Abs(car.carVelocityKm) / 100f, 2f)) * brakeInput;        float brakeInput = Mathf.Clamp01(-accelInput);        throttleInput = Mathf.MoveTowards(throttleInput, targetThrottle, Time.deltaTime * inputSmoothing);

    }

}


        ApplyTireForces((Vector2)wheelFL.position, leftDeg, flLoad, true, true, driveForceTotal, brakeForceTotal * 0.5f);        bool nitroActive = Input.GetKey(KeyCode.X);        brakeInput = Mathf.MoveTowards(brakeInput, targetBrake, Time.deltaTime * inputSmoothing);

        ApplyTireForces((Vector2)wheelFR.position, rightDeg, frLoad, true, false, driveForceTotal, brakeForceTotal * 0.5f);

        ApplyTireForces((Vector2)wheelRL.position, 0f, rlLoad, false, true, driveForceTotal, brakeForceTotal * 0.5f);    }

        ApplyTireForces((Vector2)wheelRR.position, 0f, rrLoad, false, false, driveForceTotal, brakeForceTotal * 0.5f);

        float mass = car.bodyPart.totalMass;

        if (v2 > 0.01f)

        {        float wheelBase = car.bodyPart.wheelbase;    void FixedUpdate()

            float dragTerm = car.bodyPart.airDragCoefficient * car.bodyPart.frontalArea;

            Vector2 dragForce = -velocity.normalized * (dynamicPressure * dragTerm);        float trackWidth = Mathf.Abs(wheelFR.localPosition.x - wheelFL.localPosition.x);    {

            rb.AddForce(dragForce);

        }        float wheelRadius = Mathf.Max(0.1f, car.wheelsPart.dynamicWheelRadius);        if (settings == null || wheelFL == null || wheelFR == null || wheelRL == null || wheelRR == null)



        car.netForce = driveForceTotal - brakeForceTotal;        float frontWeightDistribution = Mathf.Clamp01(1f - car.bodyPart.weightDistributionRear / 100f);            return;

        car.vehicleAcceleration = car.netForce / Mathf.Max(1f, mass);



        car.actualTraction = driveForceTotal;

        car.actualDriftFactor = Mathf.Abs(accelLocal.x);        Vector2 velocityLocal = new Vector2(Vector2.Dot(velocity, transform.right), Vector2.Dot(velocity, transform.up));        Vector2 v = rb.linearVelocity;



        if (car.rearLights != null)        Vector2 accelLocal = new Vector2(Vector2.Dot(acceleration, transform.right), Vector2.Dot(acceleration, transform.up));        Vector2 a = (v - prevVel) / Time.fixedDeltaTime;

        {

            car.rearLights.SetActive(brakeInput > 0.2f);        prevVel = v;

        }

        float speed = velocity.magnitude;

        for (int i = 0; i < car.nitroPart.nitroTrails.Length; i++)

        {        speedKph = speed * 3.6f;        Vector2 fwd = transform.up;

            car.nitroPart.nitroTrails[i].emitting = nitroActive;

        }        car.carVelocityMetres = speed / car.sceneController.velocityMultiplier;        Vector2 right = transform.right;

    }

        car.carVelocityKm = car.carVelocityMetres * 3.6f;

    void ComputeAckermann(float input, float maxSteerDeg, float wheelBase, float trackWidth, out float leftDeg, out float rightDeg)

    {        Vector2 vLocal = new Vector2(Vector2.Dot(v, right), Vector2.Dot(v, fwd)); // x: lateral, y: forward

        if (Mathf.Abs(input) < 1e-3f)

        {        car.simulationController.deccelerationInput = (brakeInput > 0f || accelInput < 0f) ? 1f : 0f;        Vector2 aLocal = new Vector2(Vector2.Dot(a, right), Vector2.Dot(a, fwd));

            leftDeg = rightDeg = 0f;

            return;

        }

        float baseSteer = car.steeringPart.turnPower;        speedKph = v.magnitude * 3.6f;

        float baseAbs = Mathf.Abs(input) * maxSteerDeg;

        float radius = wheelBase / Mathf.Tan(Mathf.Deg2Rad * baseAbs);        float steerSpeedFactor = car.steeringPart.turnPowerDecreaseFactor;

        float innerMag = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius - trackWidth * 0.5f));

        float outerMag = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius + trackWidth * 0.5f));        float maxSteer = Mathf.Clamp(baseSteer * Mathf.Pow(steerSpeedFactor, Mathf.Abs(speedKph) / 100f), 5f, 45f);        // Dynamic steering limit



        float sign = -Mathf.Sign(input);        float maxSteer = settings.maxSteerAngle / (1f + settings.steerAngleSpeedFactor * Mathf.Abs(speedKph));

        if (input > 0f)

        {        float leftDeg, rightDeg;        maxSteer = Mathf.Clamp(maxSteer, 5f, settings.maxSteerAngle);

            rightDeg = sign * innerMag;

            leftDeg = sign * outerMag;        ComputeAckermann(steerInput, maxSteer, wheelBase, trackWidth, out leftDeg, out rightDeg);

        }

        else        car.steeringPart.rotationAngle = Mathf.Lerp(car.steeringPart.rotationAngle, -rightDeg, 0.35f);        float leftDeg, rightDeg;

        {

            rightDeg = sign * outerMag;        ComputeAckermann2D(steerInput, maxSteer, out leftDeg, out rightDeg);

            leftDeg = sign * innerMag;

        }        float weight = mass * g;

    }

        float Wf_static = weight * frontWeightDistribution;        // Static loads

    void ApplyTireForces(Vector2 wheelPos, float steerAngleDeg, float normalLoad, bool canSteer, bool isLeft, float driveForceTotal, float brakeForceWheel)

    {        float Wr_static = weight - Wf_static;        float weight = settings.mass * g;

        if (normalLoad <= 0f) return;

        float Wf_static = weight * settings.frontWeightDistribution;

        Quaternion steerRot = Quaternion.AngleAxis(steerAngleDeg, Vector3.forward);

        Vector2 tireForward = (Vector2)(steerRot * transform.up);        float airDensity = car.airDensity;        float Wr_static = weight - Wf_static;

        Vector2 tireRight = (Vector2)(steerRot * transform.right);

        float v2 = velocity.sqrMagnitude;

        Vector2 contactVelocity = rb.GetPointVelocity(wheelPos);

        float vLong = Vector2.Dot(contactVelocity, tireForward);        float dynamicPressure = 0.5f * airDensity * v2;        // Simple downforce as additional normal load (even split F/R)

        float vLat = Vector2.Dot(contactVelocity, tireRight);

        float downforce = dynamicPressure * downforceCoefficient * car.bodyPart.frontalArea;        float v2 = v.sqrMagnitude;

        float speedMag = new Vector2(vLong, vLat).magnitude;

        float lowSpeedFactor = Mathf.SmoothStep(0f, 1f, speedMag / 2f);        float q = 0.5f * settings.airDensity * v2;



        float slipAngle = Mathf.Atan2(vLat, Mathf.Max(0.1f, Mathf.Abs(vLong)));        float Wf = Mathf.Max(0f, Wf_static + 0.5f * downforce - mass * accelLocal.y * cgHeight / Mathf.Max(0.01f, wheelBase));        float Fdown = q * settings.downforceCoefficient * settings.frontalArea;

        slipAngle *= lowSpeedFactor;

        float Wr = Mathf.Max(0f, Wr_static + 0.5f * downforce + mass * accelLocal.y * cgHeight / Mathf.Max(0.01f, wheelBase));        float Wf = Mathf.Max(0f, Wf_static + 0.5f * Fdown - settings.mass * aLocal.y * settings.cgHeight / Mathf.Max(0.01f, settings.wheelBase));

        float stiffness = (canSteer ? corneringStiffnessFront : corneringStiffnessRear) * 0.5f;

        float Fy_lin = -stiffness * slipAngle;        frontAxleLoad = Wf; rearAxleLoad = Wr;        float Wr = Mathf.Max(0f, Wr_static + 0.5f * Fdown + settings.mass * aLocal.y * settings.cgHeight / Mathf.Max(0.01f, settings.wheelBase));

        float Fy_max = muLateral * normalLoad;

        float Fy = Mathf.Clamp((float)(Fy_max * System.Math.Tanh(Fy_lin / Mathf.Max(1f, Fy_max))), -Fy_max, Fy_max) * lowSpeedFactor;        frontAxleLoad = Wf; rearAxleLoad = Wr;



        float Fx_drive = 0f;        float dW_lat = mass * accelLocal.x * cgHeight / Mathf.Max(0.01f, trackWidth);

        if (!canSteer)

        {        flLoad = Mathf.Max(0f, Wf * 0.5f - 0.5f * dW_lat);        // Lateral transfer from aLocal.x

            Fx_drive = driveForceTotal * 0.5f;

        }        frLoad = Mathf.Max(0f, Wf * 0.5f + 0.5f * dW_lat);        float dW_lat = settings.mass * aLocal.x * settings.cgHeight / Mathf.Max(0.01f, settings.trackWidth);



        float Fx_brake = -Mathf.Sign(vLong) * brakeForceWheel;        rlLoad = Mathf.Max(0f, Wr * 0.5f - 0.5f * dW_lat);        flLoad = Mathf.Max(0f, Wf * 0.5f - 0.5f * dW_lat);

        float Fx_raw = Fx_drive + Fx_brake;

        rrLoad = Mathf.Max(0f, Wr * 0.5f + 0.5f * dW_lat);        frLoad = Mathf.Max(0f, Wf * 0.5f + 0.5f * dW_lat);

        float Fx_max = muLongitudinal * normalLoad;

        float nx = Fx_raw / Mathf.Max(1f, Fx_max);        rlLoad = Mathf.Max(0f, Wr * 0.5f - 0.5f * dW_lat);

        float ny = Fy / Mathf.Max(1f, Fy_max);

        float magnitude = Mathf.Sqrt(nx * nx + ny * ny);        float wheelSpeed = velocityLocal.y / Mathf.Max(0.05f, wheelRadius);        rrLoad = Mathf.Max(0f, Wr * 0.5f + 0.5f * dW_lat);

        if (magnitude > 1f)

        {        car.wheelSpeed = wheelSpeed;

            float scale = 1f / magnitude;

            Fx_raw *= scale;        // Apply per-wheel forces

            Fy *= scale;

        }        int gear = Mathf.Clamp(car.actualGear, 0, car.transmissionPart.gears.Length - 1);        ApplyTireForces((Vector2)wheelFL.position, leftDeg, flLoad, true, true);



        float rollingDrag = rollingResistance * normalLoad;        float gearRatio = car.transmissionPart.gears[gear];        ApplyTireForces((Vector2)wheelFR.position, rightDeg, frLoad, true, false);

        float Fx_rr = -Mathf.Sign(vLong) * rollingDrag;

        float Fx = Fx_raw + Fx_rr;        car.actualGearRatio = gearRatio;        ApplyTireForces((Vector2)wheelRL.position, 0f, rlLoad, false, true);



        Vector2 totalForce = tireForward * Fx + tireRight * Fy;        ApplyTireForces((Vector2)wheelRR.position, 0f, rrLoad, false, false);

        rb.AddForceAtPosition(totalForce, wheelPos);

        float engineRPM = (30f / Mathf.PI) * wheelSpeed * gearRatio * car.transmissionPart.finalDriveRatio;

        float slipDeg = slipAngle * Mathf.Rad2Deg;

        if (canSteer)        engineRPM = Mathf.Clamp(engineRPM, car.enginePart.minRPM, car.enginePart.maxRPM);        // Aero drag (acts opposite velocity)

        {

            if (isLeft) flSlipDeg = slipDeg; else frSlipDeg = slipDeg;        car.actualEngineRPM = engineRPM;        if (v2 > 0.01f)

        }

        else        car.actualEngineNM = car.enginePart.engineCurve.Evaluate(engineRPM);        {

        {

            if (isLeft) rlSlipDeg = slipDeg; else rrSlipDeg = slipDeg;        car.actualEngineHP = (1.36f / 1000f) * (Mathf.PI / 30f) * engineRPM * car.actualEngineNM;            Vector2 Fd = -v.normalized * (q * settings.dragCoefficient * settings.frontalArea);

        }

    }            rb.AddForce(Fd);

}

        car.transmissionPart.transmissionTorque = car.actualEngineNM * gearRatio * car.transmissionPart.finalDriveRatio * car.transmissionPart.drivelineEfficiency;        }

        float wheelTorque = car.transmissionPart.transmissionTorque;    }

        if (nitroActive)

        {    void ComputeAckermann2D(float input, float maxSteerDeg, out float leftDeg, out float rightDeg)

            wheelTorque += car.nitroPart.nitroNm;    {

        }        if (Mathf.Abs(input) < 1e-3f)

        {

        float driveForceTotal = wheelTorque / wheelRadius;            leftDeg = rightDeg = 0f;

        driveForceTotal *= throttleInput * car.transmissionPart.gearShiftInactiveInput;            return;

        }

        float brakeForceTotal = (car.steeringPart.breakingPower + car.steeringPart.brakingPowerMultiplier * Mathf.Pow(Mathf.Abs(car.carVelocityKm) / 100f, 2f)) * brakeInput;

        // Compute magnitudes (always positive)

        ApplyTireForces((Vector2)wheelFL.position, leftDeg, flLoad, true, true, driveForceTotal, brakeForceTotal * 0.5f);        float baseAbs = Mathf.Abs(input) * maxSteerDeg;

        ApplyTireForces((Vector2)wheelFR.position, rightDeg, frLoad, true, false, driveForceTotal, brakeForceTotal * 0.5f);        float R = settings.wheelBase / Mathf.Tan(Mathf.Deg2Rad * baseAbs);

        ApplyTireForces((Vector2)wheelRL.position, 0f, rlLoad, false, true, driveForceTotal, brakeForceTotal * 0.5f);        float innerMag = Mathf.Rad2Deg * Mathf.Atan(settings.wheelBase / (R - settings.trackWidth * 0.5f));

        ApplyTireForces((Vector2)wheelRR.position, 0f, rrLoad, false, false, driveForceTotal, brakeForceTotal * 0.5f);        float outerMag = Mathf.Rad2Deg * Mathf.Atan(settings.wheelBase / (R + settings.trackWidth * 0.5f));



        if (v2 > 0.01f)        // Blend with parallel steering

        {        float parallel = baseAbs;

            float dragTerm = car.bodyPart.airDragCoefficient * car.bodyPart.frontalArea;        innerMag = Mathf.Lerp(parallel, innerMag, settings.ackermann);

            Vector2 dragForce = -velocity.normalized * (dynamicPressure * dragTerm);        outerMag = Mathf.Lerp(parallel, outerMag, settings.ackermann);

            rb.AddForce(dragForce);

        }        // Sign convention: In Unity 2D, positive Z-rotation is CCW (turns the wheels to the left).

        // Right arrow (input > 0) should turn right (CW), so we invert the sign relative to input.

        car.netForce = driveForceTotal - brakeForceTotal;        float sign = -Mathf.Sign(input);

        car.vehicleAcceleration = car.netForce / Mathf.Max(1f, mass);

        if (input > 0f)

        car.actualTraction = driveForceTotal;        {

        car.actualDriftFactor = Mathf.Abs(accelLocal.x);            // steer right -> right is inner

            rightDeg = sign * innerMag;

        if (car.rearLights != null)            leftDeg  = sign * outerMag;

        {        }

            car.rearLights.SetActive(brakeInput > 0.2f);        else

        }        {

            // steer left -> left is inner

        for (int i = 0; i < car.nitroPart.nitroTrails.Length; i++)            rightDeg = sign * outerMag;

        {            leftDeg  = sign * innerMag;

            car.nitroPart.nitroTrails[i].emitting = nitroActive;        }

        }    }

    }

    void ApplyTireForces(Vector2 wheelPos, float steerAngleDeg, float Fz, bool canSteer, bool isLeft)

    void ComputeAckermann(float input, float maxSteerDeg, float wheelBase, float trackWidth, out float leftDeg, out float rightDeg)    {

    {        if (Fz <= 0f) return;

        if (Mathf.Abs(input) < 1e-3f)

        {        // Tire frame in world

            leftDeg = rightDeg = 0f;        Quaternion rot = Quaternion.AngleAxis(steerAngleDeg, Vector3.forward); // 2D uses Z as out-of-plane

            return;        Vector2 tireForward = (Vector2)(rot * transform.up);

        }        Vector2 tireRight = (Vector2)(rot * transform.right);



        float baseAbs = Mathf.Abs(input) * maxSteerDeg;    // Velocity at contact point in tire frame

        float radius = wheelBase / Mathf.Tan(Mathf.Deg2Rad * baseAbs);    Vector2 vPoint = rb.GetPointVelocity(wheelPos);

        float innerMag = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius - trackWidth * 0.5f));    float v_long = Vector2.Dot(vPoint, tireForward);

        float outerMag = Mathf.Rad2Deg * Mathf.Atan(wheelBase / (radius + trackWidth * 0.5f));    float v_lat = Vector2.Dot(vPoint, tireRight);



        float sign = -Mathf.Sign(input);    // Low-speed stabilization to avoid idle yaw from tiny numerical slips

        if (input > 0f)    float vRel = new Vector2(v_long, v_lat).magnitude;

        {    float lowSpeedFactor = Mathf.SmoothStep(0f, 1f, vRel / 2f); // ramps up by ~2 m/s

            rightDeg = sign * innerMag;

            leftDeg = sign * outerMag;        // Slip angle

        }    float alpha = Mathf.Atan2(v_lat, Mathf.Max(0.1f, Mathf.Abs(v_long)));

        else    alpha *= lowSpeedFactor; // no lateral bite at standstill

        {

            rightDeg = sign * outerMag;        // Cornering stiffness per wheel (half axle)

            leftDeg = sign * innerMag;        float Ca = (canSteer ? settings.corneringStiffnessFront : settings.corneringStiffnessRear) * 0.5f;

        }

    }        // Lateral force with smooth saturation

        float Fy_lin = -Ca * alpha; // opposes slip

    void ApplyTireForces(Vector2 wheelPos, float steerAngleDeg, float normalLoad, bool canSteer, bool isLeft, float driveForceTotal, float brakeForceWheel)        float Fy_max = settings.muLateral * Fz;

    {    float Fy = Mathf.Clamp((float)(Fy_max * System.Math.Tanh(Fy_lin / Mathf.Max(1f, Fy_max))), -Fy_max, Fy_max) * lowSpeedFactor;

        if (normalLoad <= 0f) return;

        // Longitudinal drive/brake

        Quaternion steerRot = Quaternion.AngleAxis(steerAngleDeg, Vector3.forward);        bool driven = settings.drivetrain == VehicleDynamicsSettings.Drivetrain.AWD ||

        Vector2 tireForward = (Vector2)(steerRot * transform.up);                      (settings.drivetrain == VehicleDynamicsSettings.Drivetrain.FWD && canSteer) ||

        Vector2 tireRight = (Vector2)(steerRot * transform.right);                      (settings.drivetrain == VehicleDynamicsSettings.Drivetrain.RWD && !canSteer);



        Vector2 contactVelocity = rb.GetPointVelocity(wheelPos);        float Fx_drive = 0f;

        float vLong = Vector2.Dot(contactVelocity, tireForward);        if (driven)

        float vLat = Vector2.Dot(contactVelocity, tireRight);        {

            float split = 0.5f;

        float speedMag = new Vector2(vLong, vLat).magnitude;            if (settings.drivetrain == VehicleDynamicsSettings.Drivetrain.AWD)

        float lowSpeedFactor = Mathf.SmoothStep(0f, 1f, speedMag / 2f);            {

                float axleSplit = canSteer ? settings.awdFrontSplit : (1f - settings.awdFrontSplit);

        float slipAngle = Mathf.Atan2(vLat, Mathf.Max(0.1f, Mathf.Abs(vLong)));                split = axleSplit * 0.5f;

        slipAngle *= lowSpeedFactor;            }

            Fx_drive = (settings.baseWheelTorque * throttleInput * split) / Mathf.Max(0.05f, settings.wheelRadius);

        float stiffness = (canSteer ? corneringStiffnessFront : corneringStiffnessRear) * 0.5f;        }

        float Fy_lin = -stiffness * slipAngle;

        float Fy_max = muLateral * normalLoad;        float Fx_brake = -Mathf.Sign(v_long) * (settings.maxBrakeTorque * brakeInput) / Mathf.Max(0.05f, settings.wheelRadius);

        float Fy = Mathf.Clamp((float)(Fy_max * System.Math.Tanh(Fy_lin / Mathf.Max(1f, Fy_max))), -Fy_max, Fy_max) * lowSpeedFactor;        float Fx_raw = Fx_drive + Fx_brake;



        float Fx_drive = 0f;        // Friction circle

        if (!canSteer)        float Fx_max = settings.muLongitudinal * Fz;

        {        float nx = Fx_raw / Mathf.Max(1f, Fx_max);

            Fx_drive = driveForceTotal * 0.5f;        float ny = Fy / Mathf.Max(1f, Fy_max);

        }        float mag = Mathf.Sqrt(nx * nx + ny * ny);

        if (mag > 1f)

        float Fx_brake = -Mathf.Sign(vLong) * brakeForceWheel;        {

        float Fx_raw = Fx_drive + Fx_brake;            float scale = 1f / mag;

            Fx_raw *= scale;

        float Fx_max = muLongitudinal * normalLoad;            Fy *= scale;

        float nx = Fx_raw / Mathf.Max(1f, Fx_max);        }

        float ny = Fy / Mathf.Max(1f, Fy_max);

        float magnitude = Mathf.Sqrt(nx * nx + ny * ny);        // Rolling resistance

        if (magnitude > 1f)        float Frr = settings.rollingResistance * Fz;

        {        float Fx_rr = -Mathf.Sign(v_long) * Frr;

            float scale = 1f / magnitude;        float Fx = Fx_raw + Fx_rr;

            Fx_raw *= scale;

            Fy *= scale;        // Apply in world

        }    // Apply forces: longitudinal along tireForward, lateral along tireRight

    // Note: Fy is already computed to oppose slip (Fy_lin = -Ca*alpha), so don't negate again

        float rollingDrag = rollingResistance * normalLoad;    Vector2 force = tireForward * Fx + tireRight * Fy;

        float Fx_rr = -Mathf.Sign(vLong) * rollingDrag;        rb.AddForceAtPosition(force, wheelPos);

        float Fx = Fx_raw + Fx_rr;

        // Debug slip

        Vector2 totalForce = tireForward * Fx + tireRight * Fy;        float slipDeg = alpha * Mathf.Rad2Deg;

        rb.AddForceAtPosition(totalForce, wheelPos);        if (canSteer)

        {

        float slipDeg = slipAngle * Mathf.Rad2Deg;            if (isLeft) flSlipDeg = slipDeg; else frSlipDeg = slipDeg;

        if (canSteer)        }

        {        else

            if (isLeft) flSlipDeg = slipDeg; else frSlipDeg = slipDeg;        {

        }            if (isLeft) rlSlipDeg = slipDeg; else rrSlipDeg = slipDeg;

        else        }

        {    }

            if (isLeft) rlSlipDeg = slipDeg; else rrSlipDeg = slipDeg;}

        }
    }
}
#endif
