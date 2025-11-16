using UnityEngine;
using TMPro;
using Unity.Cinemachine;
using UnityEngine.UI;
using System;
using System.Linq.Expressions;
using System.Xml;
using System.Collections;
using System.Collections.Generic;
using System.Text;




#if UNITY_EDITOR
using UnityEditor;
#endif

public class CarPhysics2D : MonoBehaviour
{
    public enum HandlingMode
    {
        Arcade,
        SemiRealistic
    }

    [Header("Handling Model")]
    public HandlingMode handlingMode = HandlingMode.Arcade;
    public CarPhysicsSemiRealistic2D semiRealisticPhysics;

    [Header("Car Parts")]

    public BodyPart[] bodyPartList;
    public Engine[] enginePartList;
    public TransmissionPart[] transmissionPartList;
    public SteeringPart[] steeringPartList;
    public WheelsPart[] wheelsPartList;
    public NitroPart[] nitroPartList;
    public DifferentialPart[] differentialPartList;

    public BodyPart bodyPart;
    public Engine enginePart;
    public TransmissionPart transmissionPart;
    public SteeringPart steeringPart;
    public WheelsPart wheelsPart;
    public NitroPart nitroPart;
    public DifferentialPart differentialPart;

    public GameObject nitroTrail;

    
    public int bodyPartIndex;
    public int enginePartIndex;
    public int transmissionPartIndex;
    public int steeringPartIndex;
    public int wheelsPartIndex;
    public int nitroPartIndex;
    public int differentialPartIndex;

    [Header("Car Visual Parts")]
    public GameObject rearLights;

    [Header("Car Claimed Stats")]
    public float claimedTopSpeed;
    public float claimed0To60;
    public float claimed0To100;
    public float claimed0To160;
    public float claimed0To200;
    public float claimedSteering;

    [Header("Car Claimed Stats Actual")]
    public float claimedTopSpeedActual;
    public float claimed0To60Actual;
    public float claimed0To100Actual;
    public float claimed0To160Actual;
    public float claimed0To200Actual;

    [Header("Car Potential Stats")]
    public float claimed0To100Potential;
    public float claimedTopSpeedPotential;
    public float claimedSteeringPotential;

    [Header("Real Time Stats")]
    public float carVelocityKm;
    public float carVelocityMetres;
    public float actualTraction;
    public float actualDriftFactor;
    public float actualEngineRPM;
    public float nextEngineRPM;
    public float actualEngineNM;
    public float actualEngineHP;
    public int actualGear;
    public float actualGearRatio;
    public float wheelSpeed;
    public float vehicleAcceleration;

    [Header("Telemetry (Previous Step)")]
    [Tooltip("Last physics step net longitudinal force (N)")]
    public float telemetryNetForce;

    [Tooltip("Last physics step summed traction force (N)")]
    public float telemetryTractionForce;

    [Tooltip("Last physics step longitudinal acceleration in G")]
    public float telemetryLongitudinalAccelerationG;

    [Tooltip("Last physics step lateral acceleration in G")]
    public float telemetryLateralAccelerationG;

    [Tooltip("Last physics step longitudinal acceleration in m/s²")]
    public float telemetryVehicleAcceleration;

    [Header("Advanced Physics Stats (New)")]
    [Tooltip("Yaw rate - how fast the car is rotating (deg/s)")]
    public float yawRate;
    
    [Tooltip("Sideslip angle - angle between car heading and velocity (deg)")]
    public float sideslipAngleDeg;
    
    [Tooltip("Lateral acceleration in G-force")]
    public float lateralAccelerationG;
    
    [Tooltip("Longitudinal acceleration in G-force")]
    public float longitudinalAccelerationG;
    
    [Tooltip("Total combined grip being used (0-1, >1 = sliding)")]
    public float combinedGripUsage;

    [Header("Load Transfer Debug")]
    [Tooltip("Sum of all wheel normal loads (N)")]
    public float totalWheelLoadN;

    [Tooltip("Current front axle load (N)")]
    public float frontAxleLoadN;

    [Tooltip("Current rear axle load (N)")]
    public float rearAxleLoadN;

    [Tooltip("Lateral load transfer applied to the front axle (N)")]
    public float frontLateralTransferN;

    [Tooltip("Lateral load transfer applied to the rear axle (N)")]
    public float rearLateralTransferN;

    [Header("Steering Dynamics Debug")]
    [Tooltip("Driver-commanded steering angle after all assists (deg)")]
    public float commandedSteeringAngleDeg;

    [Tooltip("Current Rigidbody2D heading (deg)")]
    public float rigidbodyHeadingDeg;

    [Tooltip("Current Rigidbody2D yaw rate (deg/s)")]
    public float rigidbodyYawRateDegPerSec;

    [Tooltip("Angular acceleration derived from Rigidbody2D (deg/s²)")]
    public float rigidbodyYawAccelerationDegPerSec2;

    [Tooltip("Measured longitudinal acceleration from rigidbody velocity (m/s²)")]
    public float measuredLongitudinalAcceleration;

    [Tooltip("Measured lateral acceleration from rigidbody velocity (m/s²)")]
    public float measuredLateralAcceleration;

    [Header("Input")]
    public float steeringInput;
    public float accelerationInput;
    public bool driftApplied;

    [Header("bools")]
    public bool onRoad = true;
    private bool hasShifted = false;
    private int negativeVelocity = 1;
    
    [Tooltip("Use new per-wheel tire physics (simcade mode)")]
    public bool usePerWheelPhysics = false;

    [Header("Wheel Transforms")]
    [Tooltip("Physical positions of the 4 wheels - create child GameObjects with WheelPhysics2D components")]
    public Transform wheelFrontLeft;
    public Transform wheelFrontRight;
    public Transform wheelRearLeft;
    public Transform wheelRearRight;

    public bool HasShifted
    {
        get => hasShifted;
        set => hasShifted = value;
    }
    

    [Header("Simulation")]
    public float gripFactorActual;
    public float driftSteerAddMultiplier;
    public float lateralRatio;
    public float driftAddVelocityMultiplier;
    public float driftAddVelocityPower;

    [Header("Steering Response")]
    public float steeringResponseMultiplier = 2.2f;
    public float steeringReleaseRate = 1f;
    

    [Header("Main Forces")]
    public float netForce;
    public float tractionForce;
    public float inertialForce;
    public float roadLoadForce;
    public float brakingForce;
    public float aerodynamicDragForce;
    public float lateralDragForce;

    [Header("Other Forces")]
    public float maxFrictionForce;
    public float gravitationalAcceleration = 9.81f;
    public float airDensity;
    public float wheelTractionForce;
    public float gripFactor;
    public float driftFactor;
    public float steeringForceMultiplier;
    public float roadLoadCoefficient;
    public float roadFrictionCoefficient;

    [Header("Audio")]

    public AudioSource woodSFX;
    public AudioSource tireSqueekSFX;
    public AudioSource dirtRoadSFX;
    public AudioClip woodSFXClip;
    public float driftVolume;
    public float woodPitch;
    public float woodPitchVariation;
    public float woodVolume;
    public float woodVolumeIncrease;
    public float woodVolumeVariation;
    public float woodFrequency;
    public float woodLength;
    public float woodTimer;

    

    public Rigidbody2D rb;
    private CarSurfacePhysics2D carSurfacePhysics2D;
    public SimulationController simulationController;
    public SceneController sceneController;
    public float aeroMultiplierFriction;
    public TireTrail wheelLeft;
    public TireTrail wheelRight;

    public float tractionForceSimulate;
    public Transform frontAxlePivot;
    public Transform rearAxlePivot;
    public float rotationAngleActual;
    public float rotationAnglePrevious;
    public float driftStaySteeringForceActual;
    private float previousVelocityMetres;

    private float sceneAccelerationTimeMultiplier = 1f;
    private float sceneSteeringMultiplier = 1f;
    private float sceneDriftAddSteerPower = 1f;
    private float sceneClampDriftStartGripDecreaseValue = 1f;
    private float sceneDriftDecreaseGripTimePower = 1f;
    private float sceneClampDriftMinGripValue = 0.2f;
    private float sceneDriftBrakingForceMultiplier = 1f;
    private float sceneVelocityMultiplier = 1f;
    private PedestrianAudioScriptableObject scenePedestrianAudio;
    private float simulationVelocityMultiplier = 1f;
    private float simulationDecelerationMultiplier = 1f;
    private float simulationDecelerationInput;
    private readonly List<Transform> wheelForcePoints = new List<Transform>();
    private Vector3[] wheelForceOffsets = Array.Empty<Vector3>();
    private WheelsPart cachedWheelForceSource;
    private bool useAckermannSteering;
    private Vector2 previousVelocityVector;
    private float previousYawRateDegPerSec;
    private const float MinAutoShiftCooldown = 0.45f;
    private const float MinShiftRpmGap = 350f;
    private bool wheelPhysicsInitialized;

    [Header("Ackermann (Debug)")]
    public float ackermannTurnRadius;
    public float ackermannLeftWheelAngle;
    public float ackermannRightWheelAngle;

    [Header("Ackermann Settings")]
    [Range(0f, 1f)]
    public float ackermannInputDeadZoneDeg = 0f;

    [Header("Per-Wheel Steering Assist")]
    [Tooltip("Reduce drivetrain torque as steering input increases to keep front tires from saturating.")]
    [Range(0f, 0.8f)]
    public float steeringTorqueCut = 0.35f;

    [Tooltip("Additional front axle torque share applied when steering (AWD only).")]
    [Range(0f, 0.5f)]
    public float steeringFrontBiasBoost = 0.15f;

    [Tooltip("Extra load shifted to the front axle while steering to help turn-in (fraction of total weight).")]
    [Range(0f, 0.2f)]
    public float steeringLoadTransferBoost = 0.05f;

    [Tooltip("Extra steering lock in degrees applied at 0 m/s to overcome sprite/world scaling and guarantee realistic minimum radius.")]
    [Range(0f, 30f)]
    public float lowSpeedSteeringBoostDeg = 12f;

    [Tooltip("Speed in m/s where the low-speed boost fades out completely.")]
    [Range(1f, 50f)]
    public float lowSpeedBoostFadeSpeed = 12f;

    // NOTE: Removed "Per-Wheel Yaw Assist" artificial forces.
    // Steering behaviour is now driven purely by Ackermann geometry, wheelbase/track width,
    // tire slip curves and real car data via BodyPart/WheelsPart.


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (semiRealisticPhysics == null)
        {
            semiRealisticPhysics = GetComponent<CarPhysicsSemiRealistic2D>();
        }
        if (semiRealisticPhysics != null)
        {
            semiRealisticPhysics.car = this;
        }
        SetCarParts();
        
        // CRITICAL: Sync Rigidbody2D mass with car's total mass
        if (bodyPart != null && rb != null)
        {
            rb.mass = bodyPart.totalMass;
            Debug.Log($"<color=green>CarPhysics2D: Set Rigidbody2D mass to {rb.mass}kg</color>");
        }
        
        simulationController = FindAnyObjectByType<SimulationController>();
        carSurfacePhysics2D = GetComponent<CarSurfacePhysics2D>();
        actualEngineRPM = enginePart.minRPM;
        SetRPMCurve();
        actualEngineNM = enginePart.curveNm[0];

        if (simulationController != null)
        {
            Time.timeScale = simulationController.timeSpeedMultiplier;
            simulationController.dt = Time.fixedDeltaTime;
            simulationVelocityMultiplier = Mathf.Approximately(simulationController.velocityMultiplier, 0f) ? 1f : simulationController.velocityMultiplier;
            simulationDecelerationMultiplier = Mathf.Approximately(simulationController.deccelerationMultiplier, 0f) ? 1f : simulationController.deccelerationMultiplier;
            simulationDecelerationInput = simulationController.deccelerationInput;
        }
        else
        {
            Time.timeScale = 1f;
            simulationVelocityMultiplier = 1f;
            simulationDecelerationMultiplier = 1f;
            simulationDecelerationInput = 0f;
            Debug.LogWarning($"{name}: SimulationController not found, using default simulation values.", this);
        }
        
        gripFactorActual = gripFactor;
        rotationAngleActual = rb.rotation;
        rotationAnglePrevious = rb.rotation;
        sceneController = FindAnyObjectByType<SceneController>();

        if (sceneController != null)
        {
            sceneAccelerationTimeMultiplier = Mathf.Approximately(sceneController.accelerationTimeMulttiplier, 0f) ? 1f : sceneController.accelerationTimeMulttiplier;
            sceneSteeringMultiplier = Mathf.Approximately(sceneController.steeringMultiplier, 0f) ? 1f : sceneController.steeringMultiplier;
            sceneDriftAddSteerPower = sceneController.driftAddSteerPower;
            sceneClampDriftStartGripDecreaseValue = sceneController.clampDriftStartGripDecreaseValue;
            sceneDriftDecreaseGripTimePower = sceneController.driftDecreaseGripTimePower;
            sceneClampDriftMinGripValue = sceneController.clampDriftMinGripValue;
            sceneDriftBrakingForceMultiplier = sceneController.driftBrakingForceMultiplier;
            sceneVelocityMultiplier = Mathf.Approximately(sceneController.velocityMultiplier, 0f) ? 1f : sceneController.velocityMultiplier;
            scenePedestrianAudio = sceneController.pedestrianScript;
            airDensity = sceneController.airDensity;
            sceneController.CalculateStats();
        }
        else
        {
            sceneAccelerationTimeMultiplier = 1f;
            sceneSteeringMultiplier = 1f;
            sceneDriftAddSteerPower = 1f;
            sceneClampDriftStartGripDecreaseValue = 1f;
            sceneDriftDecreaseGripTimePower = 1f;
            sceneClampDriftMinGripValue = 0.2f;
            sceneDriftBrakingForceMultiplier = 1f;
            sceneVelocityMultiplier = 1f;
            scenePedestrianAudio = null;
            if (airDensity <= 0f)
            {
                airDensity = 1.225f;
            }
            Debug.LogWarning($"{name}: SceneController not found, using default scene tuning.", this);
        }

        SimulateAccelerationTime(100f);
        
    }



    // Update is called once per frame
    void FixedUpdate()
    {
        CacheTelemetryForDebug();
        if (handlingMode == HandlingMode.Arcade)
        {
            RunArcadeModel();
        }
        else
        {
            RunSemiRealisticModel();
        }
    }

    void RunArcadeModel()
    {
        useAckermannSteering = false;
        RunHandlingModel(Time.fixedDeltaTime);
    }

    void RunSemiRealisticModel()
    {
        useAckermannSteering = true;
        if (semiRealisticPhysics != null)
        {
            semiRealisticPhysics.ManualUpdate(Time.fixedDeltaTime);
        }
        else
        {
            RunHandlingModel(Time.fixedDeltaTime);
        }
    }

    public void RunAckermannStep(float dt)
    {
        useAckermannSteering = true;
        RunHandlingModel(dt);
    }

    void RunHandlingModel(float dt)
    {
        bool perWheelActive = usePerWheelPhysics && wheelsPart != null && AreWheelsAssigned();
        if (perWheelActive && !wheelPhysicsInitialized)
        {
            InitializeWheelPhysics();
            perWheelActive = wheelPhysicsInitialized && usePerWheelPhysics;
        }

        if (perWheelActive)
        {
            // New per-wheel tire model physics - rely only on real-world components
            UpdatePerWheelPhysicsInputs(dt);
            GearShift();
            GearShiftTime();
            ProcessPerWheelPhysics(); // NEW: Per-wheel force calculation
            // Note: ApplySteering is handled inside ProcessPerWheelPhysics for wheel angles
        }
        else
        {
            // Original arcade/semi-realistic physics
            CalculateForces();
            GearShift();
            GearShiftTime();
            ApplyEngineForce();
            ApplySteering(dt);
        }
        
        UpdateRigidbodySteeringTelemetry(dt);
        Headlights();
        hasShifted = false;
    }

    void CacheTelemetryForDebug()
    {
        telemetryNetForce = netForce;
        telemetryTractionForce = tractionForce;
        telemetryLongitudinalAccelerationG = longitudinalAccelerationG;
        telemetryLateralAccelerationG = lateralAccelerationG;
        telemetryVehicleAcceleration = vehicleAcceleration;
    }

    



    public float SimulateAccelerationTime(float targetSpeedKmh)
    {
        float velocityKmh = 0f;
        float velocityMs = 0f;
        float acceleration = 0f;
        float rpm = enginePart.minRPM;
        float time = 0f;
        float dt = 0.001f;
        int gear = 0;

        bool reached60 = false;
        bool reached100 = false;
        bool reached160 = false;
        bool reached200 = false;

        float maxSimTime = 120f; // Prevent runaway loops when vehicle cannot reach target speed
        while (velocityKmh < targetSpeedKmh && time < maxSimTime)
        {
            float wheelSpeed = velocityMs / wheelsPart.dynamicWheelRadius;
            float gearRatio = transmissionPart.gears[gear];

            // RPM and Torque
            rpm = (30f / Mathf.PI) * wheelSpeed * gearRatio * transmissionPart.finalDriveRatio;
            rpm = Mathf.Max(rpm, enginePart.minRPM);
            float torqueNm = enginePart.engineCurve.Evaluate(rpm);



            // Gear shift logic
            if (gear < transmissionPart.gears.Length - 1)
            {
                float nextRpm = (30f / Mathf.PI) * wheelSpeed * transmissionPart.gears[gear + 1] * transmissionPart.finalDriveRatio;
                float nextTorque = enginePart.engineCurve.Evaluate(nextRpm);
                if (nextTorque > torqueNm || rpm >= enginePart.maxRPM)
                {
                    gear++;
                    transmissionPart.lastShiftTime = time;
                    transmissionPart.gearShiftInactiveInput = 0;
                    continue;
                }
            }

            if (time - transmissionPart.lastShiftTime > transmissionPart.gearShiftInactiveForceTime)
            {

                transmissionPart.gearShiftInactiveInput = 1;
            }
            // Forces
            if (transmissionPart.gearShiftInactiveInput == 0)
            {
                tractionForceSimulate = 0;
            }
            if (transmissionPart.gearShiftInactiveInput == 1)
            {
                tractionForceSimulate = torqueNm * gearRatio * transmissionPart.finalDriveRatio * transmissionPart.drivelineEfficiency / wheelsPart.dynamicWheelRadius;
            }

            float aeroDrag = 0.5f * airDensity * bodyPart.airDragCoefficient * bodyPart.frontalArea * velocityMs * velocityMs;
            float roadLoad = bodyPart.totalMass * gravitationalAcceleration * bodyPart.roadLoadCoefficient;
            float netForce = tractionForceSimulate - aeroDrag - roadLoad;

            acceleration = netForce / bodyPart.totalMass;
            velocityMs += acceleration * dt;
            velocityKmh = velocityMs * 3.6f;
            time += dt;

            if (velocityKmh >= 60 && reached60 == false)
            {
                claimed0To60 = time;
                reached60 = true;
            }
            if (velocityKmh >= 100 && reached100 == false)
            {
                claimed0To100 = time;
                reached100 = true;
            }
            if (velocityKmh >= 160 && reached160 == false)
            {
                claimed0To160 = time;
                reached160 = true;
            }
            if (velocityKmh >= 200 && reached200 == false)
            {
                claimed0To200 = time;
                reached200 = true;
            }
            // Bail out if acceleration stalls (cannot reach higher speed)
            if (Mathf.Abs(acceleration) < 0.01f && velocityKmh > targetSpeedKmh * 0.95f)
            {
                break;
            }
        }

        transmissionPart.lastShiftTime = 0;

        claimedTopSpeed = velocityKmh;

        SimulateAccelerationTimeReal(100f);
        return time;
    }

    public float SimulateAccelerationTimeReal(float targetSpeedKmh)
    {
        float velocityKmh = 0f;
        float velocityMs = 0f;
        float acceleration = 0f;
        float rpm = enginePart.minRPM;
        float time = 0f;
        float dt = 0.01f;
        int gear = 0;

        bool reached60 = false;
        bool reached100 = false;
        bool reached160 = false;
        bool reached200 = false;

        float maxSimTime = 120f;
        while (velocityKmh < targetSpeedKmh && time < maxSimTime)
        {
            float wheelSpeed = velocityMs / wheelsPart.dynamicWheelRadius;
            float gearRatio = transmissionPart.gears[gear];

            // RPM and Torque
            rpm = (30f / Mathf.PI) * wheelSpeed * gearRatio * transmissionPart.finalDriveRatio;
            rpm = Mathf.Max(rpm, enginePart.minRPM);
            float torqueNm = enginePart.engineCurve.Evaluate(rpm);



            // Gear shift logic
            if (gear < transmissionPart.gears.Length - 1)
            {
                float nextRpm = (30f / Mathf.PI) * wheelSpeed * transmissionPart.gears[gear + 1] * transmissionPart.finalDriveRatio;
                float nextTorque = enginePart.engineCurve.Evaluate(nextRpm);
                if (nextTorque > torqueNm || rpm >= enginePart.maxRPM)
                {
                    gear++;
                    transmissionPart.lastShiftTime = time;
                    transmissionPart.gearShiftInactiveInput = 0;
                    continue;
                }
            }

            if (time - transmissionPart.lastShiftTime > transmissionPart.gearShiftInactiveForceTime)
            {

                transmissionPart.gearShiftInactiveInput = 1;
            }
            // Forces
            if (transmissionPart.gearShiftInactiveInput == 0)
            {
                tractionForceSimulate = 0;
            }
            if (transmissionPart.gearShiftInactiveInput == 1)
            {
                tractionForceSimulate = torqueNm * gearRatio * transmissionPart.finalDriveRatio * transmissionPart.drivelineEfficiency / wheelsPart.dynamicWheelRadius;
            }

            float aeroDrag = 0.5f * airDensity * bodyPart.airDragCoefficient * bodyPart.frontalArea * velocityMs * velocityMs;
            float roadLoad = bodyPart.totalMass * gravitationalAcceleration * bodyPart.roadLoadCoefficient;
            float netForce = tractionForceSimulate - aeroDrag - roadLoad;

            acceleration = netForce / bodyPart.totalMass;
            velocityMs += acceleration * sceneAccelerationTimeMultiplier * dt;
            velocityKmh = velocityMs * 3.6f;
            time += dt;

            if (velocityKmh >= 60 && reached60 == false)
            {
                claimed0To60Actual = time;
                reached60 = true;
            }
            if (velocityKmh >= 100 && reached100 == false)
            {
                claimed0To100Actual = time;
                reached100 = true;
            }
            if (velocityKmh >= 160 && reached160 == false)
            {
                claimed0To160Actual = time;
                reached160 = true;
            }
            if (velocityKmh >= 200 && reached200 == false)
            {
                claimed0To200Actual = time;
                reached200 = true;
            }
            if (Mathf.Abs(acceleration) < 0.01f && velocityKmh > targetSpeedKmh * 0.95f)
            {
                break;
            }
        }

        claimedTopSpeedActual = velocityKmh;

        transmissionPart.lastShiftTime = 0;
        actualGear = 0;
        actualEngineRPM = 1000;
        carVelocityMetres = 0;
        carVelocityKm = 0;
        enginePart.engineSound.volume = 0;
        enginePart.engineSound.pitch = 0;

        return time;
    }


    void Headlights(){
        if(accelerationInput < -0.2f){
            rearLights.SetActive(true);
        }
        else{
            rearLights.SetActive(false);
        }
    }

    void SetNitroTrailsActive(bool active)
    {
        if (nitroTrail != null && nitroTrail.activeSelf != active)
        {
            nitroTrail.SetActive(active);
        }

        if (nitroPart == null || nitroPart.nitroTrails == null)
        {
            return;
        }

        for (int i = 0; i < nitroPart.nitroTrails.Length; i++)
        {
            TrailRenderer trail = nitroPart.nitroTrails[i];
            if (trail == null)
            {
                continue;
            }

            if (trail.emitting != active)
            {
                trail.emitting = active;
            }
        }
    }

    void SetCarParts()
    {

        enginePart = Instantiate(enginePartList[enginePartIndex].GetComponent<Engine>());
        steeringPart = Instantiate(steeringPartList[steeringPartIndex].GetComponent<SteeringPart>());
        transmissionPart = Instantiate(transmissionPartList[transmissionPartIndex].GetComponent<TransmissionPart>());
        bodyPart = Instantiate(bodyPartList[bodyPartIndex].GetComponent<BodyPart>());
        wheelsPart = Instantiate(wheelsPartList[wheelsPartIndex].GetComponent<WheelsPart>());
        nitroPart = Instantiate(nitroPartList[nitroPartIndex].GetComponent<NitroPart>());

        // Instantiate differential part if available
        if (differentialPartList != null && differentialPartList.Length > differentialPartIndex)
        {
            differentialPart = Instantiate(differentialPartList[differentialPartIndex].GetComponent<DifferentialPart>());
            differentialPart.transform.parent = transform;
            differentialPart.transform.localPosition = Vector2.zero;
        }

        enginePart.transform.parent = transform;
        steeringPart.transform.parent = transform;
        transmissionPart.transform.parent = transform;
        bodyPart.transform.parent = transform;
        wheelsPart.transform.parent = transform;
        nitroPart.transform.parent = transform;

        nitroPart.transform.localPosition = Vector2.zero;

        


        steeringPart.rotationAngle = rb.rotation;

        steeringPart.transform.localPosition = Vector2.zero;
        steeringPart.transform.localEulerAngles = Vector3.zero;


        if (bodyPart != null)
        {
            rb.mass = bodyPart.totalMass;
        }

        enginePart.carPhysics2D = this;
        wheelsPart.carPhysics2D = this;

    transform.localScale = new Vector3(bodyPart.carLength / 1000, bodyPart.carLength / 1000, 1);

    RegenerateWheelGeometry(false, usePerWheelPhysics);
    }

    /// <summary>
    /// Initialize individual wheel physics components
    /// Called when usePerWheelPhysics is enabled
    /// </summary>
    void InitializeWheelPhysics()
    {
        wheelPhysicsInitialized = false;
        if (wheelsPart == null || !AreWheelsAssigned())
        {
            Debug.LogWarning($"{name}: Per-wheel physics enabled but wheels not assigned in CarPhysics2D!", this);
            usePerWheelPhysics = false;
            return;
        }

    WheelPhysics2D[] wheels = GetAllWheels();
    float steeringAbs = Mathf.Abs(steeringInput);
        
        // Initialize each wheel
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i] != null)
            {
                wheels[i].Initialize(rb);
                
                // Set driven wheels based on differential
                if (differentialPart != null)
                {
                    switch (differentialPart.driveType)
                    {
                        case DifferentialPart.DriveType.RWD:
                            wheels[i].isDrivenWheel = (i == 2 || i == 3); // Rear wheels
                            break;
                        case DifferentialPart.DriveType.FWD:
                            wheels[i].isDrivenWheel = (i == 0 || i == 1); // Front wheels
                            break;
                        case DifferentialPart.DriveType.AWD:
                            wheels[i].isDrivenWheel = true; // All wheels
                            break;
                    }
                }
                
                // Set steering wheels (front wheels typically)
                wheels[i].isSteeringWheel = (i == 0 || i == 1);
            }
        }
        
        wheelPhysicsInitialized = true;
        Debug.Log($"{name}: Per-wheel physics initialized successfully!");
    }

    void CollectWheelForcePoints()
    {
        wheelForcePoints.Clear();

        if (wheelsPart != null && wheelsPart.tires != null && wheelsPart.tires.Length > 0)
        {
            for (int i = 0; i < wheelsPart.tires.Length; i++)
            {
                GameObject tire = wheelsPart.tires[i];
                if (tire != null)
                {
                    wheelForcePoints.Add(tire.transform);
                }
            }
        }

        if (wheelForcePoints.Count == 0 && bodyPart != null)
        {
            if (bodyPart.frontPivot != null)
            {
                wheelForcePoints.Add(bodyPart.frontPivot);
            }
            if (bodyPart.rearPivot != null)
            {
                wheelForcePoints.Add(bodyPart.rearPivot);
            }
        }

        if (wheelForcePoints.Count == 0)
        {
            wheelForcePoints.Add(transform);
        }

        wheelForceOffsets = new Vector3[wheelForcePoints.Count];
        for (int i = 0; i < wheelForcePoints.Count; i++)
        {
            Transform point = wheelForcePoints[i];
            if (point != null)
            {
                wheelForceOffsets[i] = transform.InverseTransformPoint(point.position);
            }
            else
            {
                wheelForceOffsets[i] = Vector3.zero;
            }
        }

        cachedWheelForceSource = wheelsPart;
    }

    /// <summary>
    /// Ensure the active WheelsPart knows about this car's wheel transforms and physics context.
    /// Call this after instantiating or swapping wheel parts so geometry math stays valid.
    /// </summary>
    public void RefreshWheelPartReferences(bool reinitializeWheelPhysics = true)
    {
        if (wheelsPart == null)
        {
            Debug.LogWarning($"{name}: Cannot refresh wheels because wheelsPart is null.", this);
            return;
        }

        wheelsPart.carPhysics2D = this;

        if (wheelsPart.tires == null || wheelsPart.tires.Length != 4)
        {
            wheelsPart.tires = new GameObject[4];
        }

        wheelsPart.tires[0] = wheelFrontLeft != null ? wheelFrontLeft.gameObject : null;
        wheelsPart.tires[1] = wheelFrontRight != null ? wheelFrontRight.gameObject : null;
        wheelsPart.tires[2] = wheelRearLeft != null ? wheelRearLeft.gameObject : null;
        wheelsPart.tires[3] = wheelRearRight != null ? wheelRearRight.gameObject : null;

        cachedWheelForceSource = null;
        wheelPhysicsInitialized = false;

        if (reinitializeWheelPhysics && usePerWheelPhysics)
        {
            InitializeWheelPhysics();
        }

        CollectWheelForcePoints();
    }

    /// <summary>
    /// Install a new WheelsPart at runtime (e.g., from upgrades) while keeping wheel references valid.
    /// </summary>
    public void InstallWheelsPart(WheelsPart replacement)
    {
        if (replacement == null)
        {
            Debug.LogWarning($"{name}: Attempted to install a null WheelsPart.", this);
            return;
        }

        wheelsPart = replacement;
        wheelsPart.transform.SetParent(transform);
        wheelsPart.transform.localPosition = Vector3.zero;
        wheelsPart.transform.localRotation = Quaternion.identity;

        RegenerateWheelGeometry(true, true);
    }

    public bool RegenerateWheelGeometry(bool preferPrefabSwap = false, bool reinitializeWheelPhysics = true)
    {
        bool changed = TryAutoGenerateWheelGeometry(preferPrefabSwap);
        RefreshWheelPartReferences(reinitializeWheelPhysics);
        return changed;
    }

    bool TryAutoGenerateWheelGeometry(bool preferPrefabSwap)
    {
        if (bodyPart == null || wheelsPart == null)
        {
            return false;
        }

        bool missingWheels = !AreWheelsAssigned();
        bool shouldGenerate = wheelsPart.autoGenerateWheelGeometry || missingWheels || preferPrefabSwap;
        if (!shouldGenerate)
        {
            return false;
        }

        bool forceSwap = preferPrefabSwap || wheelsPart.regenerateExistingWheels || missingWheels;
        bool changed = WheelPlacementUtility.RebuildWheelGeometry(this, bodyPart, wheelsPart, forceSwap);
        if (changed)
        {
            bodyPart.SyncAckermannFromBodyDimensions();
        }

        return changed;
    }

    bool WheelForcePointsInvalid()
    {
        if (wheelForcePoints.Count == 0)
        {
            return true;
        }

        for (int i = 0; i < wheelForcePoints.Count; i++)
        {
            if (wheelForcePoints[i] == null)
            {
                return true;
            }
        }

        return false;
    }

    void ApplyForceToWheels(Vector2 totalForce)
    {
        if (totalForce == Vector2.zero)
        {
            return;
        }

        bool wheelSourceChanged = wheelsPart != cachedWheelForceSource;
        if (wheelSourceChanged || WheelForcePointsInvalid())
        {
            CollectWheelForcePoints();
        }

        int pointCount = wheelForcePoints.Count;
        if (pointCount == 0)
        {
            rb.AddForce(totalForce);
            return;
        }

        Vector2 forcePerWheel = totalForce / pointCount;
        for (int i = 0; i < pointCount; i++)
        {
            Transform point = wheelForcePoints[i];
            Vector2 worldPoint;
            if (point != null)
            {
                worldPoint = point.position;
            }
            else if (wheelForceOffsets != null && i < wheelForceOffsets.Length)
            {
                worldPoint = transform.TransformPoint(wheelForceOffsets[i]);
            }
            else
            {
                worldPoint = transform.position;
            }

            rb.AddForceAtPosition(forcePerWheel, worldPoint);
        }
    }

    float GetWheelbaseMeters()
    {
        if (bodyPart != null)
        {
            if (bodyPart.overrideAckermannGeometry && bodyPart.ackermannWheelbaseMeters > 0f)
            {
                return Mathf.Max(0.5f, bodyPart.ackermannWheelbaseMeters);
            }

            if (bodyPart.wheelbase > 0f)
            {
                return Mathf.Max(0.5f, bodyPart.wheelbase / 1000f);
            }
        }

        float computed = ComputeWheelbaseFromTires();
        if (computed > 0f)
        {
            return Mathf.Max(0.5f, computed);
        }

        if (frontAxlePivot != null && rearAxlePivot != null)
        {
            float distance = Vector3.Distance(frontAxlePivot.position, rearAxlePivot.position);
            if (distance > 0f)
            {
                return Mathf.Max(0.5f, distance);
            }
        }

        return 2.48f;
    }

    float GetTrackWidthMeters()
    {
        if (bodyPart != null)
        {
            if (bodyPart.overrideAckermannGeometry && bodyPart.ackermannFrontTrackMeters > 0f)
            {
                return Mathf.Max(0.5f, bodyPart.ackermannFrontTrackMeters);
            }

            if (bodyPart.carWidth > 0f)
            {
                return Mathf.Max(0.5f, bodyPart.carWidth / 1000f);
            }
        }

        float computed = ComputeTrackWidthFromTires();
        if (computed > 0f)
        {
            return Mathf.Max(0.5f, computed);
        }

    return 1.42f;
    }

    float GetAckermannMinTurningRadiusMeters()
    {
        if (bodyPart != null)
        {
            if (bodyPart.overrideAckermannGeometry && bodyPart.ackermannMinTurningRadiusMeters > 0f)
            {
                return Mathf.Max(1f, bodyPart.ackermannMinTurningRadiusMeters);
            }

            if (bodyPart.turningRadius > 0f)
            {
                return Mathf.Max(1f, bodyPart.turningRadius);
            }
        }

    return 5.4f;
    }

    float ComputeWheelbaseFromTires()
    {
        if (wheelsPart == null || wheelsPart.tires == null || wheelsPart.tires.Length == 0)
        {
            return 0f;
        }

        bool any = false;
        float min = float.MaxValue;
        float max = float.MinValue;

        for (int i = 0; i < wheelsPart.tires.Length; i++)
        {
            GameObject tire = wheelsPart.tires[i];
            if (tire == null) continue;
            Vector3 local = transform.InverseTransformPoint(tire.transform.position);
            min = Mathf.Min(min, local.y);
            max = Mathf.Max(max, local.y);
            any = true;
        }

        if (!any)
        {
            return 0f;
        }

        return Mathf.Abs(max - min);
    }

    float ComputeTrackWidthFromTires()
    {
        if (wheelsPart == null || wheelsPart.tires == null || wheelsPart.tires.Length == 0)
        {
            return 0f;
        }

        bool any = false;
        float min = float.MaxValue;
        float max = float.MinValue;

        for (int i = 0; i < wheelsPart.tires.Length; i++)
        {
            GameObject tire = wheelsPart.tires[i];
            if (tire == null) continue;
            Vector3 local = transform.InverseTransformPoint(tire.transform.position);
            min = Mathf.Min(min, local.x);
            max = Mathf.Max(max, local.x);
            any = true;
        }

        if (!any)
        {
            return 0f;
        }

        return Mathf.Abs(max - min);
    }

    void ApplyAckermannSteering(float targetOrientationDeg, float dt)
    {
        float wheelbase = Mathf.Max(0.5f, GetWheelbaseMeters());
        float trackWidth = Mathf.Max(0.5f, GetTrackWidthMeters());
        float steerDeltaDeg = Mathf.DeltaAngle(rb.rotation, targetOrientationDeg);

        if (Mathf.Abs(steerDeltaDeg) <= ackermannInputDeadZoneDeg)
        {
            ackermannTurnRadius = float.PositiveInfinity;
            ackermannLeftWheelAngle = steerDeltaDeg;
            ackermannRightWheelAngle = steerDeltaDeg;

            float alignSpeed = Mathf.Abs(Vector2.Dot(rb.linearVelocity, transform.up));
            float alignRate = Mathf.Lerp(90f, 360f, Mathf.Clamp01(alignSpeed / 20f));
            float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetOrientationDeg, alignRate * dt);
            rb.MoveRotation(newAngle);
            return;
        }

        float steerRad = steerDeltaDeg * Mathf.Deg2Rad;
        float tanSteer = Mathf.Tan(steerRad);
        float turnRadius = wheelbase / tanSteer;
        float minRadius = Mathf.Max(1f, GetAckermannMinTurningRadiusMeters());
        if (Mathf.Abs(turnRadius) < minRadius)
        {
            turnRadius = minRadius * Mathf.Sign(turnRadius);
        }
        float absRadius = Mathf.Abs(turnRadius);
        ackermannTurnRadius = turnRadius;

        float halfTrack = trackWidth * 0.5f;
        float insideRadius = Mathf.Max(0.01f, absRadius - halfTrack);
        float outsideRadius = Mathf.Max(0.01f, absRadius + halfTrack);

        if (steerDeltaDeg > 0f)
        {
            ackermannLeftWheelAngle = Mathf.Rad2Deg * Mathf.Atan(wheelbase / insideRadius);
            ackermannRightWheelAngle = Mathf.Rad2Deg * Mathf.Atan(wheelbase / outsideRadius);
        }
        else
        {
            ackermannLeftWheelAngle = -Mathf.Rad2Deg * Mathf.Atan(wheelbase / outsideRadius);
            ackermannRightWheelAngle = -Mathf.Rad2Deg * Mathf.Atan(wheelbase / insideRadius);
        }

        float signedSpeed = Vector2.Dot(rb.linearVelocity, transform.up);
        float angularVelocityRad = 0f;
        if (absRadius > 0.01f)
        {
            angularVelocityRad = (signedSpeed / absRadius) * Mathf.Sign(tanSteer);
        }

        float deltaAngle = angularVelocityRad * Mathf.Rad2Deg * dt;
        rb.MoveRotation(rb.rotation + deltaAngle);
    }

    void ApplySteering(float dt)
    {
        transform.localScale = new Vector3(bodyPart.carLength / 1000, bodyPart.carLength / 1000, 1);

    float minSpeedBeforeAllowTurningFactor = rb.linearVelocity.magnitude / steeringPart.minTurningVelocity;
    minSpeedBeforeAllowTurningFactor = Mathf.Clamp01(minSpeedBeforeAllowTurningFactor);

        CalculateLateralMovementRatio();

        float driftAddMultiplier = 1 + (Mathf.Pow(lateralRatio, sceneDriftAddSteerPower) * driftSteerAddMultiplier);

        WeightTransfer();

        float steeringGain = steeringPart.turnPower * Mathf.Pow(steeringPart.turnPowerDecreaseFactor, carVelocityKm / 100f);
        float steeringRate = driftAddMultiplier * (0.5f + (gripFactorActual / 2f)) * steeringInput * steeringGain * minSpeedBeforeAllowTurningFactor;
        float centeringRate = steeringInput * steeringPart.noInputSteeringIncrease * (1f - Mathf.Abs(accelerationInput));
        steeringPart.rotationAngle -= steeringResponseMultiplier * (steeringRate + centeringRate);

        if (Mathf.Abs(steeringInput) < 0.001f)
        {
            steeringPart.rotationAngle = Mathf.MoveTowards(steeringPart.rotationAngle, 0f, steeringReleaseRate * steeringGain * dt);
        }
        rotationAnglePrevious = rb.rotation;

        float driftStaySteeringForce = (rotationAngleActual - rotationAnglePrevious);
        driftStaySteeringForceActual = Mathf.MoveTowards(driftStaySteeringForceActual, steeringPart.rotationAngle * sceneSteeringMultiplier, dt * 0.1f);

        float targetRotation = steeringPart.rotationAngle * sceneSteeringMultiplier;
    commandedSteeringAngleDeg = targetRotation;
        float steerDeltaDeg = Mathf.DeltaAngle(rb.rotation, targetRotation);

        if (useAckermannSteering)
        {
            ApplyAckermannSteering(targetRotation, dt);
        }
        else
        {
            rb.MoveRotation(targetRotation);
            ackermannTurnRadius = float.PositiveInfinity;
            ackermannLeftWheelAngle = steerDeltaDeg;
            ackermannRightWheelAngle = steerDeltaDeg;
        }

        rotationAngleActual = rb.rotation;

        DriftPhysics();

        
    }

    // ==================== NEW PER-WHEEL PHYSICS METHODS ====================

    /// <summary>
    /// Main per-wheel physics calculation loop
    /// Called instead of CalculateForces when usePerWheelPhysics is true
    /// </summary>
    void Calculate2DLoadTransfer()
    {
    if (wheelsPart == null || !AreWheelsAssigned()) return;
        
    WheelPhysics2D[] wheels = GetAllWheels();
    float steeringAbs = Mathf.Abs(steeringInput);
        if (wheels == null || wheels.Length != 4)
        {
            return;
        }

        float totalMass = bodyPart.totalMass;
        float g = gravitationalAcceleration;
        float wheelbaseM = Mathf.Max(0.5f, GetWheelbaseMeters());
        float trackWidthM = Mathf.Max(0.5f, GetTrackWidthMeters());
        float cgHeight = Mathf.Max(0.05f, bodyPart.cgHeightForLoadTransfer);

        // Static axle loads (Newtons)
    float staticFrontLoad = totalMass * g * bodyPart.frontWeightDistribution;
    float staticRearLoad = totalMass * g * (1f - bodyPart.frontWeightDistribution);

        // Longitudinal transfer (acceleration positive = rearward)
        float longitudinalTransfer = (totalMass * vehicleAcceleration * cgHeight) / wheelbaseM;

        float frontAxleLoad = staticFrontLoad - longitudinalTransfer;
        float rearAxleLoad = staticRearLoad + longitudinalTransfer;

        if (steeringLoadTransferBoost > 0f && steeringAbs > 0.01f)
        {
            float loadShift = steeringLoadTransferBoost * steeringAbs * totalMass * g;
            frontAxleLoad += loadShift;
            rearAxleLoad -= loadShift;
        }

        // Lateral acceleration approximation using yaw rate and forward speed (a = v * omega)
        float forwardSpeed = Vector2.Dot(rb.linearVelocity, transform.up);
        float yawRateRad = rb.angularVelocity * Mathf.Deg2Rad;
        float lateralAccel = yawRateRad * forwardSpeed;
        float lateralAccelAbs = Mathf.Abs(lateralAccel);

        // Per-axle lateral transfer using respective static weights
        float frontLateralTransfer = ((staticFrontLoad / g) * lateralAccelAbs * cgHeight) / trackWidthM;
        float rearLateralTransfer = ((staticRearLoad / g) * lateralAccelAbs * cgHeight) / trackWidthM;

        float lateralSign = Mathf.Sign(lateralAccel);
        if (Mathf.Approximately(lateralSign, 0f))
        {
            lateralSign = Mathf.Sign(Vector2.Dot(rb.linearVelocity, transform.right));
        }

        // Base loads per wheel (Newtons)
        float frontBase = frontAxleLoad * 0.5f;
        float rearBase = rearAxleLoad * 0.5f;

        float halfFrontTransfer = frontLateralTransfer * 0.5f * lateralSign;
        float halfRearTransfer = rearLateralTransfer * 0.5f * lateralSign;

        const float minLoad = 100f;
        wheels[0].normalLoad = Mathf.Max(frontBase - halfFrontTransfer, minLoad); // Front left
        wheels[1].normalLoad = Mathf.Max(frontBase + halfFrontTransfer, minLoad); // Front right
        wheels[2].normalLoad = Mathf.Max(rearBase - halfRearTransfer, minLoad);  // Rear left
        wheels[3].normalLoad = Mathf.Max(rearBase + halfRearTransfer, minLoad);  // Rear right

        float loadSum = wheels[0].normalLoad + wheels[1].normalLoad + wheels[2].normalLoad + wheels[3].normalLoad;
        float expectedLoad = Mathf.Max(1f, totalMass * g);
        if (loadSum > 0.01f)
        {
            float correction = expectedLoad / loadSum;
            for (int i = 0; i < wheels.Length; i++)
            {
                wheels[i].normalLoad = Mathf.Max(minLoad, wheels[i].normalLoad * correction);
            }
        }

        frontAxleLoadN = wheels[0].normalLoad + wheels[1].normalLoad;
        rearAxleLoadN = wheels[2].normalLoad + wheels[3].normalLoad;
        totalWheelLoadN = frontAxleLoadN + rearAxleLoadN;
        frontLateralTransferN = halfFrontTransfer * 2f;
        rearLateralTransferN = halfRearTransfer * 2f;
    }

    /// <summary>
    /// Process all wheel physics: slip, tire forces, and application
    /// </summary>
    void ProcessPerWheelPhysics()
    {
        if (wheelsPart == null || !AreWheelsAssigned()) return;
        
    WheelPhysics2D[] wheels = GetAllWheels();
    float steeringAbs = Mathf.Abs(steeringInput);
        float throttleCommand = accelerationInput;
        float brakeCommand = 0f;

    bool movingForward = carVelocityKm > 1f && negativeVelocity >= 0;
        if (accelerationInput < 0f && movingForward)
        {
            brakeCommand = -accelerationInput;
            throttleCommand = 0f;
        }
        
        // 1. Calculate load transfer
        Calculate2DLoadTransfer();
        
        // 2. Get engine torque and distribute via differential
        float engineTorqueNm = actualEngineNM * actualGearRatio * transmissionPart.finalDriveRatio * 
                               transmissionPart.drivelineEfficiency * transmissionPart.gearShiftInactiveInput * 
                               throttleCommand;
        
        bool nitroEngaged = nitroPart != null && Input.GetKey(KeyCode.X) && throttleCommand > 0f;
        if (nitroEngaged)
        {
            engineTorqueNm += nitroPart.nitroNm * actualGearRatio * transmissionPart.finalDriveRatio * 
                             transmissionPart.drivelineEfficiency;
        }
        SetNitroTrailsActive(nitroEngaged);

        if (steeringTorqueCut > 0f && steeringAbs > 0.01f)
        {
            float torqueCutFactor = Mathf.Lerp(1f, 1f - steeringTorqueCut, steeringAbs);
            engineTorqueNm *= Mathf.Clamp01(torqueCutFactor);
        }
        
        // Distribute torque through differential
        float[] wheelTorques = new float[4];
        if (differentialPart != null)
        {
            wheelTorques = differentialPart.DistributeTorque(engineTorqueNm, wheels);
            ApplySteeringFrontBias(wheelTorques, steeringAbs);
            
            // Apply braking
            if (brakeCommand > 0.001f)
            {
                float brakeTorqueTotal = steeringPart.breakingPower * brakeCommand * 1000f;
                differentialPart.ApplyBraking(brakeTorqueTotal, wheels, 0.65f);
                brakingForce = brakeTorqueTotal / Mathf.Max(wheelsPart.dynamicWheelRadius, 0.01f);
            }
            else
            {
                brakingForce = 0f;
            }
        }
        else
        {
            // Fallback: distribute evenly to driven wheels
            for (int i = 0; i < 4; i++)
            {
                if (wheels[i].isDrivenWheel)
                {
                    wheelTorques[i] = engineTorqueNm / 2f; // Assuming 2 driven wheels
                }
            }

            if (brakeCommand > 0.001f)
            {
                float brakeTorqueTotal = steeringPart.breakingPower * brakeCommand * 1000f;
                ApplyFallbackBraking(brakeTorqueTotal, wheels);
                brakingForce = brakeTorqueTotal / Mathf.Max(wheelsPart.dynamicWheelRadius, 0.01f);
            }
            else
            {
                brakingForce = 0f;
            }
        }

        UpdateSimulationDecelState(brakeCommand);
        
        // 3. Process each wheel
    Vector2 forward = transform.up;
    Vector2 right = transform.right;
    float totalLongForce = 0f;
    float totalLatForce = 0f;
    Vector2 totalWheelForceWorld = Vector2.zero;

    ackermannLeftWheelAngle = 0f;
    ackermannRightWheelAngle = 0f;

    float maxSteeringAngle = steeringPart != null ? Mathf.Max(1f, steeringPart.maxSteeringAngleDeg) : 45f;
    float steerInput = Mathf.Clamp(steeringInput, -1f, 1f);
    float commandedSteerAngle = steerInput * maxSteeringAngle * sceneSteeringMultiplier;
    float maxCommandableAngle = maxSteeringAngle + lowSpeedSteeringBoostDeg;
    commandedSteerAngle = Mathf.Clamp(commandedSteerAngle, -maxCommandableAngle, maxCommandableAngle);

    if (steeringPart != null && steeringPart.enableSpeedSensitiveSteering && steeringPart.speedSteeringMaxSpeed > 0.1f)
    {
        float speed = rb.linearVelocity.magnitude;
        float t = Mathf.Clamp01(speed / steeringPart.speedSteeringMaxSpeed);
        float maxReduction = Mathf.Clamp01(steeringPart.speedSteeringReduction);
        float reduction = Mathf.Lerp(1f, maxReduction, t);
        commandedSteerAngle *= Mathf.Clamp(reduction, 0.1f, 1f);
    }

    if (Mathf.Abs(steerInput) > 0.001f && lowSpeedSteeringBoostDeg > 0.01f)
    {
        float fade = Mathf.Approximately(lowSpeedBoostFadeSpeed, 0f) ? 0f : Mathf.Clamp01(rb.linearVelocity.magnitude / lowSpeedBoostFadeSpeed);
        float boost = Mathf.Lerp(lowSpeedSteeringBoostDeg, 0f, fade);
        commandedSteerAngle = Mathf.Clamp(commandedSteerAngle + Mathf.Sign(steerInput) * boost, -maxCommandableAngle, maxCommandableAngle);
    }

    commandedSteerAngle = Mathf.Clamp(commandedSteerAngle, -maxCommandableAngle, maxCommandableAngle);

    commandedSteeringAngleDeg = commandedSteerAngle;

    if (steeringPart != null)
    {
        steeringPart.rotationAngle = commandedSteerAngle;
    }
        
        for (int i = 0; i < 4; i++)
        {
            WheelPhysics2D wheel = wheels[i];
            if (wheel == null) continue;
            
            // Reset for this frame
            wheel.ResetForFrame();
            
            // Apply torque
            wheel.appliedTorque = wheelTorques[i];
            
            // Apply steering angle to front wheels
            if (wheel.isSteeringWheel)
            {
                float steerAngle = commandedSteerAngle;
                if (Mathf.Abs(commandedSteerAngle) > 0.1f)
                {
                    // Get vehicle dimensions
                    float wheelbase = GetWheelbaseMeters();
                    float trackWidth = GetTrackWidthMeters();
                    
                    if (wheelbase > 0.5f && trackWidth > 0.5f)
                    {
                        // Calculate turn radius from steering angle
                        float steerRad = commandedSteerAngle * Mathf.Deg2Rad;
                        float turnRadius = wheelbase / Mathf.Tan(steerRad);
                        float halfTrack = trackWidth * 0.5f;
                        
                        // Calculate individual wheel angles using Ackermann formula
                        // Inner wheel gets more angle, outer wheel gets less
                        if (commandedSteerAngle > 0f) // Turning left
                        {
                            if (i == 0) // Front left (inner)
                            {
                                float innerRadius = Mathf.Max(0.01f, Mathf.Abs(turnRadius) - halfTrack);
                                steerAngle = Mathf.Rad2Deg * Mathf.Atan(wheelbase / innerRadius);
                            }
                            else if (i == 1) // Front right (outer)
                            {
                                float outerRadius = Mathf.Max(0.01f, Mathf.Abs(turnRadius) + halfTrack);
                                steerAngle = Mathf.Rad2Deg * Mathf.Atan(wheelbase / outerRadius);
                            }
                        }
                        else // Turning right
                        {
                            if (i == 0) // Front left (outer)
                            {
                                float outerRadius = Mathf.Max(0.01f, Mathf.Abs(turnRadius) + halfTrack);
                                steerAngle = -Mathf.Rad2Deg * Mathf.Atan(wheelbase / outerRadius);
                            }
                            else if (i == 1) // Front right (inner)
                            {
                                float innerRadius = Mathf.Max(0.01f, Mathf.Abs(turnRadius) - halfTrack);
                                steerAngle = -Mathf.Rad2Deg * Mathf.Atan(wheelbase / innerRadius);
                            }
                        }
                    }
                }
                
                // Apply toe angle
                if (i == 0) // Front left
                    steerAngle += steeringPart.toeAngleFrontDeg;
                else if (i == 1) // Front right
                    steerAngle += steeringPart.toeAngleFrontDeg;
                
                steerAngle = Mathf.Clamp(steerAngle, -maxSteeringAngle, maxSteeringAngle);
                wheel.steeringAngleDeg = steerAngle;
                if (i == 0)
                {
                    ackermannLeftWheelAngle = steerAngle;
                }
                else if (i == 1)
                {
                    ackermannRightWheelAngle = steerAngle;
                }
                
                // Actually rotate the wheel transform
                wheel.transform.localRotation = Quaternion.Euler(0, 0, steerAngle);
            }
            else
            {
                // Rear wheels - apply rear toe
                wheel.steeringAngleDeg = steeringPart.toeAngleRearDeg;
                wheel.transform.localRotation = Quaternion.Euler(0, 0, steeringPart.toeAngleRearDeg);
            }
            
            // Calculate wheel kinematics
            wheel.CalculateWheelVelocity();
            wheel.CalculateSlipAngle();
            wheel.CalculateSlipRatio(wheelsPart.dynamicWheelRadius, Time.fixedDeltaTime);
            
            // Calculate tire forces
            wheel.CalculateTireForces(wheelsPart);
            
            // Apply forces to car
            wheel.ApplyForceToRigidbody();
            
            // Accumulate force components in vehicle space
            float longComponent = Vector2.Dot(wheel.tireForceWorld, forward);
            float latComponent = Vector2.Dot(wheel.tireForceWorld, right);
            totalLongForce += longComponent;
            totalLatForce += latComponent;
            totalWheelForceWorld += wheel.tireForceWorld;
        }
        
    float resistanceLongitudinal = ApplyPerWheelResistance();
    float netLongitudinalForce = totalLongForce + resistanceLongitudinal;
        
        // Update vehicle-level stats
        Vector2 velocity = rb.linearVelocity;
        
        // Sideslip angle (angle between car heading and velocity)
        if (velocity.magnitude > 0.5f)
        {
            sideslipAngleDeg = Vector2.SignedAngle(forward, velocity);
        }
        else
        {
            sideslipAngleDeg = 0f;
        }
        
        // Combined grip usage (approximation)
        float maxPossibleForce = wheelsPart.tirePeakMu * bodyPart.totalMass * gravitationalAcceleration;
        float totalForceUsed = totalWheelForceWorld.magnitude;
        combinedGripUsage = Mathf.Clamp01(totalForceUsed / Mathf.Max(maxPossibleForce, 1f));

        // Update acceleration metrics using actual forces
        if (bodyPart.totalMass > 0.1f)
        {
            vehicleAcceleration = netLongitudinalForce / bodyPart.totalMass;
            netForce = netLongitudinalForce;
            tractionForce = totalLongForce;
            inertialForce = bodyPart.totalMass * vehicleAcceleration;
            longitudinalAccelerationG = vehicleAcceleration / gravitationalAcceleration;
            float lateralAcceleration = totalLatForce / bodyPart.totalMass;
            lateralAccelerationG = lateralAcceleration / gravitationalAcceleration;
        }
    }

    void ApplyFallbackBraking(float brakeTorqueTotal, WheelPhysics2D[] wheels)
    {
        if (wheels == null || wheels.Length == 0)
        {
            return;
        }

        float perWheel = brakeTorqueTotal / wheels.Length;
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i] == null)
            {
                continue;
            }

            wheels[i].brakeTorque = perWheel;
        }
    }

    void UpdateSimulationDecelState(float brakeCommand)
    {
        float decelState = brakeCommand > 0.01f ? 1f : 0f;
        simulationDecelerationInput = decelState;
        if (simulationController != null)
        {
            simulationController.deccelerationInput = decelState;
        }
    }

    void UpdateRigidbodySteeringTelemetry(float dt)
    {
        if (rb == null || dt <= 0f)
        {
            return;
        }

        rigidbodyHeadingDeg = rb.rotation;
        rigidbodyYawRateDegPerSec = rb.angularVelocity;
        yawRate = rigidbodyYawRateDegPerSec;

        rigidbodyYawAccelerationDegPerSec2 = (rigidbodyYawRateDegPerSec - previousYawRateDegPerSec) / dt;
        previousYawRateDegPerSec = rigidbodyYawRateDegPerSec;

        Vector2 currentVelocity = rb.linearVelocity;
        Vector2 accelVector = (currentVelocity - previousVelocityVector) / dt;
        previousVelocityVector = currentVelocity;

        Vector2 forward = transform.up;
        Vector2 right = transform.right;
        measuredLongitudinalAcceleration = Vector2.Dot(accelVector, forward);
        measuredLateralAcceleration = Vector2.Dot(accelVector, right);
    }

    void ApplySteeringFrontBias(float[] wheelTorques, float steeringAbs)
    {
        if (wheelTorques == null || wheelTorques.Length != 4)
        {
            return;
        }

        if (differentialPart == null || differentialPart.driveType != DifferentialPart.DriveType.AWD)
        {
            return;
        }

        if (steeringFrontBiasBoost <= 0f || steeringAbs < 0.01f)
        {
            return;
        }

        float totalFront = wheelTorques[0] + wheelTorques[1];
        float totalRear = wheelTorques[2] + wheelTorques[3];
        float total = totalFront + totalRear;
        if (total <= 0.01f)
        {
            return;
        }

        float desiredFrontShare = Mathf.Clamp01((totalFront / Mathf.Max(total, 0.01f)) + steeringFrontBiasBoost * steeringAbs);
        float desiredFrontTorque = desiredFrontShare * total;
        float desiredRearTorque = total - desiredFrontTorque;

        float frontScale = totalFront > 0.01f ? desiredFrontTorque / totalFront : 0f;
        float rearScale = totalRear > 0.01f ? desiredRearTorque / Mathf.Max(totalRear, 0.01f) : 0f;

        if (frontScale > 0f)
        {
            wheelTorques[0] *= frontScale;
            wheelTorques[1] *= frontScale;
        }

        if (rearScale > 0f)
        {
            wheelTorques[2] *= rearScale;
            wheelTorques[3] *= rearScale;
        }
    }

    float ApplyPerWheelResistance()
    {
        Vector2 forward = transform.up;
        float forwardSpeed = Vector2.Dot(rb.linearVelocity, forward);
        if (Mathf.Abs(forwardSpeed) < 0.05f)
        {
            return 0f;
        }
        float motionSign = Mathf.Approximately(forwardSpeed, 0f) ? negativeVelocity : Mathf.Sign(forwardSpeed);

        float rollingForce = Mathf.Abs(roadLoadForce);
        float blendedDrag = Mathf.Lerp(aerodynamicDragForce, lateralDragForce, lateralRatio);
        Vector2 resistance = -forward * motionSign * (rollingForce + blendedDrag);

        if (resistance == Vector2.zero)
        {
            return 0f;
        }

        float velocityMultiplier = simulationController != null && !Mathf.Approximately(simulationController.velocityMultiplier, 0f)
            ? simulationController.velocityMultiplier
            : simulationVelocityMultiplier;
        float accelMultiplier = sceneAccelerationTimeMultiplier;
        if (usePerWheelPhysics)
        {
            velocityMultiplier = 1f;
            accelMultiplier = 1f;
        }

        rb.AddForce(resistance * accelMultiplier * velocityMultiplier);
        return Vector2.Dot(resistance, forward);
    }

    // ==================== END PER-WHEEL PHYSICS ====================

    void WeightTransfer()
    {
        if (frontAxlePivot == null || rearAxlePivot == null)
        {
            if (sceneController != null && sceneController.carPhysicsList != null && sceneController.carPhysicsList.Length > 5 && sceneController.carPhysicsList[5] != null)
            {
                frontAxlePivot = sceneController.carPhysicsList[5].frontAxlePivot;
                rearAxlePivot = sceneController.carPhysicsList[5].rearAxlePivot;
            }
        }

        if (frontAxlePivot == null || rearAxlePivot == null)
        {
            return;
        }

        float acceleratedRatio = Mathf.Clamp01(lateralRatio * 2); // 0 to 0.5 mapped to 0 to 1
        acceleratedRatio = acceleratedRatio * acceleratedRatio;   // nonlinear acceleration

        // Linear interpolation (lerp) between front and rear pivots based on lateralRatio (0 to 1)
        rb.centerOfMass = Vector3.Lerp(
            rearAxlePivot.localPosition,
            frontAxlePivot.localPosition,
            acceleratedRatio
        );
    }

    void CalculateLateralMovementRatio()
    {
        Vector2 forward = transform.up;
        Vector2 right = transform.right;
        Vector2 velocity = rb.linearVelocity;


        float forwardSpeed = Vector2.Dot(velocity, forward);
        float lateralSpeed = Vector2.Dot(velocity, right);

        float forwardAbs = Mathf.Abs(forwardSpeed);
        float lateralAbs = Mathf.Abs(lateralSpeed);

        if (forwardAbs < 5f) forwardAbs = 5f; // avoid divide by near-zero
        lateralRatio = Mathf.Clamp(lateralAbs / forwardAbs, 0f, 1f); // clamp max lateral ratio
    }

    void DriftPhysics()
    {
       
        
        float gripFactor2 = gripFactor*roadFrictionCoefficient;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            gripFactor2 = driftFactor;
            driftApplied = true;
        }
        else if (wheelTractionForce >= maxFrictionForce && accelerationInput > 0.9f)
        {
            gripFactor2 = driftFactor;
            driftApplied = true;
        }
        else
        {
            driftApplied = false;
        }
        if (driftApplied)
        {
            gripFactorActual = gripFactor2;
        }
        else
        {
            
            gripFactorActual = Mathf.MoveTowards(gripFactorActual, gripFactor2, Time.fixedDeltaTime * Mathf.Clamp(sceneClampDriftStartGripDecreaseValue - Mathf.Pow(lateralRatio, sceneDriftDecreaseGripTimePower), sceneClampDriftMinGripValue, 1));
        }

        Vector2 forwardVelocity = transform.up * Vector2.Dot(rb.linearVelocity, transform.up);
        Vector2 rightVelocity = transform.right * Vector2.Dot(rb.linearVelocity, transform.right);

        rb.linearVelocity = forwardVelocity + rightVelocity * (1-gripFactorActual);
    }

    void GearShiftTime(){

        if (Time.time - transmissionPart.lastShiftTime > transmissionPart.gearShiftInactiveForceTime){
            
            transmissionPart.gearShiftInactiveInput = 1;
            enginePart.inactiveEngineSoundMultiplierInput = 0;
        }

    }




    void CalculateForces()
    {
        if (usePerWheelPhysics)
        {
            // Per-wheel physics has its own realistic pipeline
            return;
        }


    float defaultRoadLoad = GetDefaultRoadLoadCoefficient();
    roadLoadCoefficient = ResolveTireMetric(trail => trail.roadLoadCoefficient, defaultRoadLoad, wheelLeft, wheelRight);

        if (accelerationInput >= 0)
        {
            simulationDecelerationInput = 0;
            if (simulationController != null)
            {
                simulationController.deccelerationInput = 0;
            }
            brakingForce = 0;
        }
        float direction = Vector2.Dot(rb.linearVelocity.normalized, transform.up);
        if (accelerationInput < 0 && carVelocityKm > 0 && direction > 0)
        {
            simulationDecelerationInput = 1;
            if (simulationController != null)
            {
                simulationController.deccelerationInput = 1;
            }
            brakingForce = (steeringPart.breakingPower + steeringPart.brakingPowerMultiplier * Mathf.Pow(carVelocityKm / 100, 2)) * Mathf.Abs(accelerationInput);
        }
        if (Input.GetKey(KeyCode.LeftShift) && carVelocityKm > 0 && direction > 0)
        {
            simulationDecelerationInput = 1;
            if (simulationController != null)
            {
                simulationController.deccelerationInput = 1;
            }
            brakingForce = (steeringPart.breakingPower + steeringPart.brakingPowerMultiplier * Mathf.Pow(carVelocityKm / 100, 2)) * sceneDriftBrakingForceMultiplier;
        }

        actualGearRatio = transmissionPart.gears[actualGear];

        float engineNmWithNitro = actualEngineNM;
        bool nitroEngaged = nitroPart != null && Input.GetKey(KeyCode.X) && accelerationInput > 0f;
        if (nitroEngaged)
        {
            engineNmWithNitro += nitroPart.nitroNm;
        }
        SetNitroTrailsActive(nitroEngaged);

        tractionForce = engineNmWithNitro * actualGearRatio * transmissionPart.finalDriveRatio * transmissionPart.drivelineEfficiency * transmissionPart.gearShiftInactiveInput * accelerationInput / wheelsPart.dynamicWheelRadius;
        tractionForce = Mathf.Clamp(tractionForce, -maxFrictionForce, maxFrictionForce);
        float tractionForce2 = tractionForce * (1 + (Mathf.Pow(lateralRatio, driftAddVelocityPower) * driftAddVelocityMultiplier));

        inertialForce = bodyPart.totalMass * vehicleAcceleration;
        roadLoadForce = bodyPart.totalMass * gravitationalAcceleration * roadLoadCoefficient * negativeVelocity;
        aeroMultiplierFriction = 1;
        float decelerationInput = simulationController != null ? simulationController.deccelerationInput : simulationDecelerationInput;
        float decelerationMultiplier = simulationController != null ? simulationController.deccelerationMultiplier : simulationDecelerationMultiplier;

        aerodynamicDragForce = 0.5f * airDensity * bodyPart.airDragCoefficient * bodyPart.frontalArea * negativeVelocity * (carVelocityMetres * carVelocityMetres) * aeroMultiplierFriction * (1 + (decelerationInput * decelerationMultiplier));
        lateralDragForce = 0.5f * airDensity * bodyPart.lateralDragCoefficient * bodyPart.lateralArea * negativeVelocity * (carVelocityMetres * carVelocityMetres) * aeroMultiplierFriction * (1 + (decelerationInput * decelerationMultiplier));

        float actualDragForce = Mathf.Lerp(aerodynamicDragForce, lateralDragForce, lateralRatio);
    float defaultRoadFriction = GetDefaultRoadFriction();
    roadFrictionCoefficient = ResolveTireMetric(trail => trail.surfaceFrictionCoefficient, defaultRoadFriction, wheelLeft, wheelRight);

        if (actualEngineRPM > enginePart.maxRPM)
        {
            actualEngineRPM = enginePart.maxRPM;
            tractionForce2 = 0;
        }

        maxFrictionForce = bodyPart.totalMass * gravitationalAcceleration * (wheelsPart.frictionCoefficient * roadFrictionCoefficient) * bodyPart.rearAxleLoadCoefficient;
        wheelTractionForce = transmissionPart.transmissionTorque / wheelsPart.dynamicWheelRadius;

        if (wheelTractionForce > maxFrictionForce)
        {
            wheelTractionForce = maxFrictionForce;
            if (accelerationInput > 0.5f)
            {
                tireSqueekSFX.mute = false;

            }
        }
        else
        {
            tireSqueekSFX.mute = true;
        }

        if (direction < 0)
        {
            negativeVelocity = -1;
        }
        if (direction >= 0)
        {
            negativeVelocity = 1;
        }


        netForce = tractionForce2 - (roadLoadForce + actualDragForce + brakingForce);
        vehicleAcceleration = netForce / bodyPart.totalMass;
        carVelocityMetres = rb.linearVelocity.magnitude / sceneVelocityMultiplier;
        carVelocityKm = carVelocityMetres * 3.6f;
        
    float wheelRadius = Mathf.Max(0.05f, wheelsPart.dynamicWheelRadius);
    wheelSpeed = carVelocityMetres / wheelRadius;
        float computedRPM = (30f / Mathf.PI) * wheelSpeed * actualGearRatio * transmissionPart.finalDriveRatio;
        actualEngineRPM = Mathf.Clamp(computedRPM, enginePart.minRPM, enginePart.maxRPM);
        actualEngineNM = enginePart.engineCurve.Evaluate(actualEngineRPM);
        actualEngineHP = (1.36f/1000) * (Mathf.PI / 30) * actualEngineRPM * actualEngineNM;
        CacheTransmissionTorques(wheelSpeed);

    }

    void UpdatePerWheelPhysicsInputs(float dt)
    {
        if (wheelsPart == null || rb == null)
        {
            return;
        }

        CalculateLateralMovementRatio();

    float velocityMetresPerSecond = rb.linearVelocity.magnitude;
    carVelocityMetres = velocityMetresPerSecond;
    carVelocityKm = carVelocityMetres * 3.6f;

        float dtSafe = Mathf.Max(dt, 0.0001f);
        vehicleAcceleration = (carVelocityMetres - previousVelocityMetres) / dtSafe;
        previousVelocityMetres = carVelocityMetres;

        float wheelRadius = Mathf.Max(0.05f, wheelsPart.dynamicWheelRadius);
        wheelSpeed = wheelRadius > 0.0001f ? carVelocityMetres / wheelRadius : 0f;

        int clampedGear = Mathf.Clamp(actualGear, 0, transmissionPart.gears.Length - 1);
        actualGearRatio = transmissionPart.gears[clampedGear];
        float computedRpm = (30f / Mathf.PI) * wheelSpeed * actualGearRatio * transmissionPart.finalDriveRatio;
        actualEngineRPM = Mathf.Clamp(computedRpm, enginePart.minRPM, enginePart.maxRPM);
        actualEngineNM = enginePart.engineCurve.Evaluate(actualEngineRPM);
        actualEngineHP = (1.36f / 1000f) * (Mathf.PI / 30f) * actualEngineRPM * actualEngineNM;
    CacheTransmissionTorques(wheelSpeed);

        float direction = 0f;
        if (rb.linearVelocity.sqrMagnitude > 0.0001f)
        {
            direction = Vector2.Dot(rb.linearVelocity.normalized, transform.up);
        }
        if (direction < 0f)
        {
            negativeVelocity = -1;
        }
        else if (direction > 0f)
        {
            negativeVelocity = 1;
        }

        float defaultRoadLoad = GetDefaultRoadLoadCoefficient();
        roadLoadCoefficient = ResolveTireMetric(trail => trail.roadLoadCoefficient, defaultRoadLoad, wheelLeft, wheelRight);

        float defaultRoadFriction = GetDefaultRoadFriction();
        roadFrictionCoefficient = ResolveTireMetric(trail => trail.surfaceFrictionCoefficient, defaultRoadFriction, wheelLeft, wheelRight);

        float decelerationInput = simulationController != null ? simulationController.deccelerationInput : simulationDecelerationInput;
        float decelerationMultiplier = simulationController != null ? simulationController.deccelerationMultiplier : simulationDecelerationMultiplier;
        aeroMultiplierFriction = 1f;

        roadLoadForce = bodyPart.totalMass * gravitationalAcceleration * roadLoadCoefficient * negativeVelocity;

        float velocitySq = carVelocityMetres * carVelocityMetres;
        aerodynamicDragForce = 0.5f * airDensity * bodyPart.airDragCoefficient * bodyPart.frontalArea * negativeVelocity * velocitySq * aeroMultiplierFriction * (1f + (decelerationInput * decelerationMultiplier));
        lateralDragForce = 0.5f * airDensity * bodyPart.lateralDragCoefficient * bodyPart.lateralArea * negativeVelocity * velocitySq * aeroMultiplierFriction * (1f + (decelerationInput * decelerationMultiplier));

        tractionForce = 0f;
        netForce = 0f;
    }

    void CacheTransmissionTorques(float currentWheelSpeed)
    {
        if (transmissionPart == null || transmissionPart.gears == null || transmissionPart.gears.Length == 0 || enginePart == null)
        {
            return;
        }

        int gearIndex = Mathf.Clamp(actualGear, 0, transmissionPart.gears.Length - 1);
        actualGear = gearIndex;
        actualGearRatio = transmissionPart.gears[gearIndex];

        float finalDrive = transmissionPart.finalDriveRatio;
        float efficiency = Mathf.Max(0f, transmissionPart.drivelineEfficiency);
        transmissionPart.transmissionTorque = actualEngineNM * actualGearRatio * finalDrive * efficiency;

        if (gearIndex < transmissionPart.gears.Length - 1)
        {
            float nextRatio = transmissionPart.gears[gearIndex + 1];
            float nextRpm = (30f / Mathf.PI) * currentWheelSpeed * nextRatio * finalDrive;
            nextEngineRPM = Mathf.Clamp(nextRpm, enginePart.minRPM, enginePart.maxRPM);
            float nextNm = enginePart.engineCurve.Evaluate(nextEngineRPM);
            transmissionPart.transmissionTorqueNextGear = nextNm * nextRatio * finalDrive * efficiency;
        }
        else
        {
            nextEngineRPM = actualEngineRPM;
            transmissionPart.transmissionTorqueNextGear = transmissionPart.transmissionTorque;
        }

        if (gearIndex > 0)
        {
            float prevRatio = transmissionPart.gears[gearIndex - 1];
            float prevRpm = (30f / Mathf.PI) * currentWheelSpeed * prevRatio * finalDrive;
            prevRpm = Mathf.Clamp(prevRpm, enginePart.minRPM, enginePart.maxRPM);
            float prevNm = enginePart.engineCurve.Evaluate(prevRpm);
            transmissionPart.transmissionTorquePreviousGear = prevNm * prevRatio * finalDrive * efficiency;
        }
        else
        {
            transmissionPart.transmissionTorquePreviousGear = transmissionPart.transmissionTorque;
        }
    }

    float ResolveTireMetric(Func<TireTrail, float> selector, float fallbackValue, params TireTrail[] tires)
    {
        float sum = 0f;
        int count = 0;

        if (tires != null)
        {
            foreach (var tire in tires)
            {
                if (tire == null) continue;
                float value = selector(tire);
                if (value <= 0f) continue;
                sum += value;
                count++;
            }
        }

        if (count == 0)
        {
            return fallbackValue;
        }

        float average = sum / count;
        return average > 0f ? average : fallbackValue;
    }

    float GetDefaultRoadLoadCoefficient()
    {
        if (sceneController != null && sceneController.roadRoadLoadCoefficient > 0f)
        {
            return sceneController.roadRoadLoadCoefficient;
        }
        return 0.015f;
    }

    float GetDefaultRoadFriction()
    {
        if (sceneController != null && sceneController.roadFriction > 0f)
        {
            return sceneController.roadFriction;
        }
        return 1f;
    }

    void ApplyEngineForce()
    {
        float velocityMultiplier = simulationController != null && !Mathf.Approximately(simulationController.velocityMultiplier, 0f)
            ? simulationController.velocityMultiplier
            : simulationVelocityMultiplier;
        Vector2 force = transform.up * netForce * sceneAccelerationTimeMultiplier * velocityMultiplier; // Already calculated in CalculateForces()
        ApplyForceToWheels(force);

    }


    void GearShift(){
        if (transmissionPart == null || transmissionPart.gears == null || transmissionPart.gears.Length == 0)
        {
            return;
        }

        float cooldown = Mathf.Max(MinAutoShiftCooldown, transmissionPart.gearShiftCooldown);
        float timeSinceShift = Time.time - transmissionPart.lastShiftTime;
        if (timeSinceShift < cooldown)
        {
            return;
        }

        int lastGearIndex = transmissionPart.gears.Length - 1;
        float throttleIntent = Mathf.Clamp01(Mathf.Max(0f, accelerationInput));
        float brakeIntent = Mathf.Clamp01(Mathf.Max(0f, -accelerationInput));

        if (carVelocityKm <= 0.1f && brakeIntent > 0.2f)
        {
            actualGear = 0;
        }

        float upshiftRpm = ComputeUpshiftRPM();
    float downshiftRpmBase = ComputeDownshiftRPM(upshiftRpm);
    float minDownshiftClamp = enginePart.minRPM * 1.05f;
    float maxDownshiftClamp = Mathf.Max(minDownshiftClamp + 25f, upshiftRpm - MinShiftRpmGap);
    float downshiftRpm = Mathf.Clamp(downshiftRpmBase, minDownshiftClamp, maxDownshiftClamp);
        bool wantsAcceleration = throttleIntent > 0.2f;
        bool isCoasting = throttleIntent < 0.05f && brakeIntent < 0.05f;

        if (actualGear < lastGearIndex && carVelocityKm >= 0f)
        {
            bool rpmReady = actualEngineRPM >= upshiftRpm;
            bool torqueGain = transmissionPart.transmissionTorqueNextGear > transmissionPart.transmissionTorque * 1.02f;
            if ((rpmReady && wantsAcceleration) || actualEngineRPM >= enginePart.maxRPM * 0.995f || (torqueGain && !isCoasting))
            {
                PerformGearShift(actualGear + 1);
                return;
            }
        }

        if (actualGear > 0)
        {
            bool rpmLow = actualEngineRPM <= downshiftRpm;
            bool torqueBenefit = transmissionPart.transmissionTorquePreviousGear > transmissionPart.transmissionTorque * 1.05f;
            bool lowSpeedDemand = carVelocityKm < 25f && throttleIntent > 0.05f;
            bool brakingForEngineHold = brakeIntent > 0.25f && carVelocityKm > 8f;
            bool allowDownshiftDemand = wantsAcceleration || lowSpeedDemand || brakingForEngineHold;
            bool allowTorqueDownshift = torqueBenefit && wantsAcceleration;

            if ((rpmLow && allowDownshiftDemand) || allowTorqueDownshift)
            {
                PerformGearShift(actualGear - 1);
            }
        }
    }

    float ComputeUpshiftRPM()
    {
        float desired = transmissionPart.gearShiftUp > 0f ? transmissionPart.gearShiftUp : enginePart.maxRPM * 0.97f;
        float minClamp = enginePart.minRPM + 500f;
        return Mathf.Clamp(desired, minClamp, enginePart.maxRPM);
    }

    float ComputeDownshiftRPM(float upshiftRpm)
    {
        float desired = transmissionPart.gearShiftDown > 0f ? transmissionPart.gearShiftDown : upshiftRpm * 0.7f;
        float minClamp = enginePart.minRPM * 1.1f;
        float maxClamp = upshiftRpm - 400f;
        if (maxClamp <= minClamp)
        {
            maxClamp = minClamp + 100f;
        }
        return Mathf.Clamp(desired, minClamp, maxClamp);
    }

    void PerformGearShift(int targetGear)
    {
        if (transmissionPart == null || transmissionPart.gears == null || transmissionPart.gears.Length == 0)
        {
            return;
        }

        int clamped = Mathf.Clamp(targetGear, 0, transmissionPart.gears.Length - 1);
        if (clamped == actualGear)
        {
            return;
        }

        actualGear = clamped;
        actualGearRatio = transmissionPart.gears[actualGear];

        float wheelRadius = wheelsPart != null ? Mathf.Max(0.05f, wheelsPart.dynamicWheelRadius) : 0.05f;
        float wheelSpeedLocal = wheelRadius > 0.0001f ? carVelocityMetres / wheelRadius : 0f;
        float computedRPM = (30f / Mathf.PI) * wheelSpeedLocal * actualGearRatio * transmissionPart.finalDriveRatio;
        actualEngineRPM = Mathf.Clamp(computedRPM, enginePart.minRPM, enginePart.maxRPM);
        actualEngineNM = enginePart.engineCurve.Evaluate(actualEngineRPM);
        CacheTransmissionTorques(wheelSpeedLocal);

        transmissionPart.gearShiftInactiveInput = 0;
        enginePart.inactiveEngineSoundMultiplierInput = 1;
        transmissionPart.lastShiftTime = Time.time;
        hasShifted = false;
    }
    public void SetInputVector(Vector2 inputVector)
    {
        // Unity's 2D coordinate system rotates counter-clockwise for positive angles.
        // Our steering math assumes positive angles steer the car to the right, so flip X input once here
        // to keep input mappings intuitive (Right Arrow -> steer right).
        inputVector = Vector2.ClampMagnitude(inputVector, 1f);

        float steer = Mathf.Clamp(inputVector.x, -1f, 1f);
        steeringInput = -Mathf.Sign(steer) * (Mathf.Abs(steer) > 0.5f ? 1f : 0f);

        float accel = Mathf.Clamp(inputVector.y, -1f, 1f);
        accelerationInput = Mathf.Sign(accel) * (Mathf.Abs(accel) > 0.5f ? 1f : 0f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (scenePedestrianAudio != null && scenePedestrianAudio.crashAudioClip != null && scenePedestrianAudio.crashAudioClip.Length > 0)
        {
            tireSqueekSFX.PlayOneShot(scenePedestrianAudio.crashAudioClip[0]);
        }
    }

    void OnTriggerStay2D(Collider2D collider)
    {

        if (collider.tag == "Road")
        {

        }

        if (collider.tag == "Ladder")
        {
            woodTimer += Time.fixedDeltaTime;
            woodFrequency = woodLength / (carVelocityKm / 100f);

            if (woodTimer > woodFrequency)
            {
                var woodVolumeRandom = UnityEngine.Random.Range(-woodVolumeVariation, woodVolumeVariation);
                var woodPitchRandom = UnityEngine.Random.Range(-woodPitchVariation, woodPitchVariation);
                woodSFX.pitch = woodPitch + woodPitchRandom;
                woodSFX.PlayOneShot(woodSFXClip, woodVolume + woodVolumeRandom);
                woodTimer = 0;
            }

        }
    }

    
    void OnTriggerExit2D(Collider2D collider) {
        
        if (collider.tag == "Road") {
        }

        if (collider.tag == "Ladder") {
        }
    }
    


    void SetRPMCurve()
    {
        if (enginePart.curveRPM.Length != enginePart.curveNm.Length)
        {
            Debug.LogError("curveRPM and curveNm lengths do not match.");
            return;
        }

        Keyframe[] keys = new Keyframe[enginePart.curveRPM.Length];

        for (int i = 0; i < enginePart.curveRPM.Length; i++)
        {
            keys[i] = new Keyframe(enginePart.curveRPM[i], enginePart.curveNm[i]);
        }

        enginePart.engineCurve = new AnimationCurve(keys);

#if UNITY_EDITOR
        for (int i = 0; i < enginePart.engineCurve.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(enginePart.engineCurve, i, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(enginePart.engineCurve, i, AnimationUtility.TangentMode.Linear);
        }
#endif
    }

    float EvaluateTorque(float rpm)
    {
        for (int i = 0; i < enginePart.curveRPM.Length - 1; i++)
        {
            if (rpm >= enginePart.curveRPM[i] && rpm <= enginePart.curveRPM[i + 1])
            {
                float t = Mathf.InverseLerp(enginePart.curveRPM[i], enginePart.curveRPM[i + 1], rpm);
                return Mathf.Lerp(enginePart.curveNm[i], enginePart.curveNm[i + 1], t);
            }
        }

        if (rpm < enginePart.curveRPM[0]) return enginePart.curveNm[0];
        if (rpm > enginePart.curveRPM[enginePart.curveRPM.Length - 1]) return enginePart.curveNm[enginePart.curveNm.Length - 1];
        return 0f;
    }

    /// <summary>
    /// Get all wheel physics components as an array
    /// Order: [FrontLeft, FrontRight, RearLeft, RearRight]
    /// </summary>
    public WheelPhysics2D[] GetAllWheels()
    {
        return new WheelPhysics2D[] 
        { 
            wheelFrontLeft?.GetComponent<WheelPhysics2D>(), 
            wheelFrontRight?.GetComponent<WheelPhysics2D>(), 
            wheelRearLeft?.GetComponent<WheelPhysics2D>(), 
            wheelRearRight?.GetComponent<WheelPhysics2D>() 
        };
    }

    /// <summary>
    /// Check if all wheel references are assigned
    /// </summary>
    public bool AreWheelsAssigned()
    {
        return wheelFrontLeft != null && 
               wheelFrontRight != null && 
               wheelRearLeft != null && 
               wheelRearRight != null;
    }
#if UNITY_EDITOR
    [ContextMenu("Validate Car Setup")]
    void ValidateCarSetup()
    {
        List<string> issues = new List<string>();

        if (bodyPartList == null || bodyPartList.Length == 0)
        {
            issues.Add("Body part list is empty.");
        }
        else if (bodyPartIndex < 0 || bodyPartIndex >= bodyPartList.Length)
        {
            issues.Add($"bodyPartIndex {bodyPartIndex} is out of range (0-{bodyPartList.Length - 1}).");
        }

        if (enginePartList == null || enginePartList.Length == 0)
        {
            issues.Add("Engine part list is empty.");
        }
        else if (enginePartIndex < 0 || enginePartIndex >= enginePartList.Length)
        {
            issues.Add($"enginePartIndex {enginePartIndex} is out of range (0-{enginePartList.Length - 1}).");
        }

        if (transmissionPartList == null || transmissionPartList.Length == 0)
        {
            issues.Add("Transmission part list is empty.");
        }
        else if (transmissionPartIndex < 0 || transmissionPartIndex >= transmissionPartList.Length)
        {
            issues.Add($"transmissionPartIndex {transmissionPartIndex} is out of range (0-{transmissionPartList.Length - 1}).");
        }

        if (usePerWheelPhysics && !AreWheelsAssigned())
        {
            issues.Add("Per-wheel physics is enabled but one or more wheel transforms are unassigned.");
        }

        if (wheelLeft == null || wheelRight == null)
        {
            issues.Add("TireTrail references (wheelLeft/wheelRight) are not assigned; assign left/right tire contact objects so surface friction updates work.");
        }
        else
        {
            Collider2D leftCollider = wheelLeft.GetComponent<Collider2D>();
            Collider2D rightCollider = wheelRight.GetComponent<Collider2D>();
            if (leftCollider == null || rightCollider == null)
            {
                issues.Add("Wheel TireTrail objects require a Collider2D set as trigger to detect road surfaces.");
            }
        }

        if (wheelsPart != null && wheelsPart.dynamicWheelRadius < 0.1f)
        {
            issues.Add("Wheel radius is below 0.1 m; check tire width/aspect inputs in WheelsPart.");
        }

        if (bodyPart != null)
        {
            if (!Mathf.Approximately(rb.mass, bodyPart.totalMass))
            {
                issues.Add($"Rigidbody2D mass ({rb.mass:F1}) differs from BodyPart total mass ({bodyPart.totalMass:F1}).");
            }

            if (bodyPart.frontWeightDistribution <= 0f || bodyPart.frontWeightDistribution >= 1f)
            {
                issues.Add("Front weight distribution should be between 0 and 1 (exclusive).");
            }
        }

        if (issues.Count == 0)
        {
            Debug.Log($"{name}: Car setup validation passed.", this);
        }
        else
        {
            foreach (string issue in issues)
            {
                Debug.LogWarning($"{name}: {issue}", this);
            }
        }
    }

    [ContextMenu("Print Setup Summary")]
    void PrintSetupSummary()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"=== {name} Setup Summary ===");
        sb.AppendLine($"Handling: {handlingMode} | Per-Wheel Physics: {usePerWheelPhysics}");

        if (bodyPart != null)
        {
            sb.AppendLine($"Body mass: {bodyPart.totalMass:F1} kg | Claimed wheelbase: {bodyPart.wheelbase / 1000f:F3} m | Width: {bodyPart.carWidth / 1000f:F3} m");
        }
        else
        {
            sb.AppendLine("Body part is not assigned.");
        }

        float computedWheelbase = ComputeWheelbaseFromTires();
        float computedTrack = ComputeTrackWidthFromTires();
        if (computedWheelbase > 0f)
        {
            sb.AppendLine($"Wheelbase from transforms: {computedWheelbase:F3} m (difference vs body spec: {((bodyPart?.wheelbase ?? 0f) / 1000f) - computedWheelbase:+0.000;-0.000;0.000} m)");
        }
        else
        {
            sb.AppendLine("Wheelbase could not be computed from wheel transforms.");
        }

        if (computedTrack > 0f)
        {
            sb.AppendLine($"Track width from transforms: {computedTrack:F3} m");
        }
        else
        {
            sb.AppendLine("Track width could not be computed from wheel transforms.");
        }

        if (wheelsPart != null)
        {
            sb.AppendLine($"Wheel radius (dynamic): {wheelsPart.dynamicWheelRadius:F3} m | Tire friction coeff: {wheelsPart.frictionCoefficient:F2}");
        }
        else
        {
            sb.AppendLine("WheelsPart not assigned.");
        }

        if (transmissionPart != null)
        {
            sb.AppendLine($"Transmission: {transmissionPart.gears.Length} gears | Final drive: {transmissionPart.finalDriveRatio:F2}");
        }

        if (wheelLeft != null && wheelRight != null)
        {
            Collider2D leftCollider = wheelLeft.GetComponent<Collider2D>();
            Collider2D rightCollider = wheelRight.GetComponent<Collider2D>();
            sb.AppendLine($"TireTrail colliders - Left: {(leftCollider != null ? leftCollider.GetType().Name : "Missing")}, Right: {(rightCollider != null ? rightCollider.GetType().Name : "Missing")}");
        }

        if (AreWheelsAssigned())
        {
            void AppendWheel(string label, Transform wheel)
            {
                if (wheel == null)
                {
                    sb.AppendLine($"{label}: not assigned");
                    return;
                }
                Vector3 local = transform.InverseTransformPoint(wheel.position);
                sb.AppendLine($"{label}: local ({local.x:F3}, {local.y:F3}) m");
            }

            AppendWheel("Front Left", wheelFrontLeft);
            AppendWheel("Front Right", wheelFrontRight);
            AppendWheel("Rear Left", wheelRearLeft);
            AppendWheel("Rear Right", wheelRearRight);
        }
        else
        {
            sb.AppendLine("Wheel transforms are not fully assigned.");
        }

        Debug.Log(sb.ToString(), this);
    }
#endif
}
