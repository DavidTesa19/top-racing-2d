using UnityEngine;
using TMPro;
using Unity.Cinemachine;
using UnityEngine.UI;
using System;
using System.Linq.Expressions;
using System.Xml;
using System.Collections;
using System.Collections.Generic;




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

    public BodyPart bodyPart;
    public Engine enginePart;
    public TransmissionPart transmissionPart;
    public SteeringPart steeringPart;
    public WheelsPart wheelsPart;
    public NitroPart nitroPart;

    public GameObject nitroTrail;

    
    public int bodyPartIndex;
    public int enginePartIndex;
    public int transmissionPartIndex;
    public int steeringPartIndex;
    public int wheelsPartIndex;
    public int nitroPartIndex;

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

    [Header("Input")]
    public float steeringInput;
    public float accelerationInput;
    public bool driftApplied;

    [Header("bools")]
    public bool onRoad = true;
    private bool hasShifted = false;
    private int negativeVelocity = 1;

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

    [Header("Ackermann (Debug)")]
    public float ackermannTurnRadius;
    public float ackermannLeftWheelAngle;
    public float ackermannRightWheelAngle;

    [Header("Ackermann Settings")]
    [Range(0f, 1f)]
    public float ackermannInputDeadZoneDeg = 0f;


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
        CalculateForces();
        GearShift();
        GearShiftTime();
        ApplyEngineForce();
        ApplySteering(dt);
        Headlights();
        hasShifted = false;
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

        while (time < targetSpeedKmh)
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

        while (time < targetSpeedKmh)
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

    void SetCarParts()
    {

        enginePart = Instantiate(enginePartList[enginePartIndex].GetComponent<Engine>());
        steeringPart = Instantiate(steeringPartList[steeringPartIndex].GetComponent<SteeringPart>());
        transmissionPart = Instantiate(transmissionPartList[transmissionPartIndex].GetComponent<TransmissionPart>());
        bodyPart = Instantiate(bodyPartList[bodyPartIndex].GetComponent<BodyPart>());
        wheelsPart = Instantiate(wheelsPartList[wheelsPartIndex].GetComponent<WheelsPart>());
        nitroPart = Instantiate(nitroPartList[nitroPartIndex].GetComponent<NitroPart>());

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


        rb.mass = bodyPart.carMass;

        enginePart.carPhysics2D = gameObject.GetComponent<CarPhysics2D>();
        wheelsPart.carPhysics2D = gameObject.GetComponent<CarPhysics2D>();

        transform.localScale = new Vector3(bodyPart.carLength / 1000, bodyPart.carLength / 1000, 1);
        CollectWheelForcePoints();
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




        roadLoadCoefficient = (wheelLeft.roadLoadCoefficient + wheelRight.roadLoadCoefficient) / 2;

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



        if (actualGear < transmissionPart.gears.Length - 1)
        {
            nextEngineRPM = (30f / Mathf.PI) * wheelSpeed * transmissionPart.gears[actualGear + 1] * transmissionPart.finalDriveRatio;
            transmissionPart.transmissionTorqueNextGear = enginePart.engineCurve.Evaluate(nextEngineRPM) * transmissionPart.gears[actualGear + 1] * transmissionPart.finalDriveRatio * transmissionPart.drivelineEfficiency;

        }
        
        if (actualEngineRPM < enginePart.minRPM)
        {
            actualEngineRPM = enginePart.minRPM;
        }



        if (Input.GetKey(KeyCode.X))
        {
            tractionForce = (actualEngineNM + nitroPart.nitroNm) * actualGearRatio * transmissionPart.finalDriveRatio * transmissionPart.drivelineEfficiency * transmissionPart.gearShiftInactiveInput * accelerationInput / wheelsPart.dynamicWheelRadius;

            for (int i = 0; i < nitroPart.nitroTrails.Length; i++)
            {
                nitroPart.nitroTrails[i].emitting = true;
            }
        }
        else
        {
            tractionForce = actualEngineNM * actualGearRatio * transmissionPart.finalDriveRatio * transmissionPart.drivelineEfficiency * transmissionPart.gearShiftInactiveInput * accelerationInput / wheelsPart.dynamicWheelRadius;
            for (int i = 0; i < nitroPart.nitroTrails.Length; i++)
            {
                nitroPart.nitroTrails[i].emitting = false;
            }
        }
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
        roadFrictionCoefficient = (wheelLeft.surfaceFrictionCoefficient + wheelRight.surfaceFrictionCoefficient) / 2;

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
        
        actualEngineRPM = Mathf.Clamp((30f / Mathf.PI) * wheelSpeed * actualGearRatio * transmissionPart.finalDriveRatio, 1000, enginePart.maxRPM);
        wheelSpeed = carVelocityMetres / wheelsPart.dynamicWheelRadius;
        transmissionPart.transmissionTorque = actualEngineNM * transmissionPart.gears[actualGear] * transmissionPart.finalDriveRatio * transmissionPart.drivelineEfficiency;
        actualEngineHP = (1.36f/1000) * (Mathf.PI / 30) * actualEngineRPM * actualEngineNM;
        actualEngineNM = enginePart.engineCurve.Evaluate(actualEngineRPM);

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
        if (Time.time - transmissionPart.lastShiftTime < transmissionPart.gearShiftCooldown) return;

        if (carVelocityKm <= 0 && accelerationInput < -0.2f) {
            actualGear = 0;
        }

        if((transmissionPart.transmissionTorqueNextGear > transmissionPart.transmissionTorque || actualEngineRPM >= enginePart.maxRPM) && actualGear < (transmissionPart.gears.Length-1) && carVelocityKm >= 0) {
            
                
            actualEngineRPM = nextEngineRPM;
            transmissionPart.transmissionTorque = transmissionPart.transmissionTorqueNextGear;
            actualGear++;
            transmissionPart.gearShiftInactiveInput = 0;
            enginePart.inactiveEngineSoundMultiplierInput = 1;
            transmissionPart.lastShiftTime = Time.time;
            hasShifted = false;
        }

        if(actualEngineRPM < transmissionPart.gearShiftDown && actualGear != 0){
            nextEngineRPM = actualEngineRPM;
            transmissionPart.transmissionTorqueNextGear = transmissionPart.transmissionTorque;
            actualGear--;
            transmissionPart.gearShiftInactiveInput = 0;
            enginePart.inactiveEngineSoundMultiplierInput = 1;
            transmissionPart.lastShiftTime = Time.time;
            hasShifted = false;
        }
    }
    public void SetInputVector(Vector2 inputVector)
    {
        steeringInput = inputVector.x;
        accelerationInput = inputVector.y;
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
}