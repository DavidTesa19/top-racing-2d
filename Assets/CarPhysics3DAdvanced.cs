using UnityEngine;
using TMPro;
using Unity.Cinemachine;
using UnityEngine.UI;
using System;
using System.Linq.Expressions;
using System.Xml;
using System.Collections;
using UnityEditor;

public class CarPhysics3DAdvanced : MonoBehaviour
{
    [Header("Set Simulation Varibles")]
    public bool oldAckermannSteering;
    public bool steering3D;


    [Header("Engine Specs")]
    public AnimationCurve engineCurve;
    public float[] curveNm;
    public float[] curveRPM;

    [Header("Driveline")]
    public float drivelineEfficiency;

    [Header("Wheel Specs")]
    public float aspectRatio;
    public float rimDiameter;
    public float wheelRadius;
    public float wheelWidth;
    public float wheelFrictionCoefficient;
    public float wheelStaticRadius;

    [Header("Transmission Specs")]
    public float[] gearRatios;
    public float finalDriveRatio;
    public float gearRatioIndex;

    [Header("Body Aerodynamics Specs")]
    public float airDragCoefficient;
    public float frontalArea;
    public float carMass;
    public float driverMass;
    public float totalMass;
    public float rearAxleLoadCoefficient;
    public float roadLoadCoefficient;

    [Header("Body Transform Specs")]
    public float carLength;
    public float carWidth;
    public float carHeight;
    public float rearTrackLength = 1.2f;
    public float wheelBase = 1.5f;

    [Header("Environment Specs")]
    public float airDensity = 1.225f;

    [Header("Camera")]
    public float camStartSize = 5f;
    public float camZoomOut = 0.5f;
    public float camZoomOutMultiplier3D;
    public CinemachineCamera cam;
    public CinemachinePositionComposer cinemachinePositionComposer;

    [Header("Car Specs")]
    public float accelerationForce = 5f;
    public float vehicleMass = 1f;
    public Rigidbody rb;
    public float carVelocity;

    [Header("Ackermann Steering")]
    public float steeringSensitivity = 10f;    // distance between the two rear wheels (meters)
    public float maxSteeringAngle = 30f;    // max wheel yaw in degrees
    public float steeringAngleDecrease;
    public float tireFrictionDecrease;
    public Transform rearAxleTransform;

    [Header("Tire Friction")]
    public float lateralFrictionCoef = 5f;  // ↑ increase to reduce sliding
    public float lateralFrictionCoefStart = 5f;

    [HideInInspector] public float turningRadius = Mathf.Infinity;
    [HideInInspector] public float steeringAngle = 0f;

    float accelerationInputRaw, steeringInputRaw;
    float accelerationInput, steeringInput;

    void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        rb.mass = vehicleMass;
        SetEngineCurve();
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        accelerationInputRaw = Input.GetAxis("Vertical");
        steeringInputRaw = -Input.GetAxisRaw("Horizontal");
        

        if (oldAckermannSteering && !steering3D)
        {
            AckermannSteeringOld();
            
        }
        if (oldAckermannSteering && steering3D)
        {
            AckermannSteeringOld3D();
            
        }

        

        CamZoomOut();
    }


    void SetEngineCurve()
    {
        if (curveRPM.Length != curveNm.Length)
        {
            Debug.LogError("curveRPM and curveNm lengths do not match.");
            return;
        }

        Keyframe[] keys = new Keyframe[curveRPM.Length];

        for (int i = 0; i < curveRPM.Length; i++)
        {
            keys[i] = new Keyframe(curveRPM[i], curveNm[i]);
        }

        engineCurve = new AnimationCurve(keys);

        #if UNITY_EDITOR
        for (int i = 0; i < engineCurve.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(engineCurve, i, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(engineCurve, i, AnimationUtility.TangentMode.Linear);
        }
        #endif
    }

    void AckermannSteeringOld()
    {
        
    }

    void AckermannSteeringOld3D()
    {
        // Get smoothed input
        steeringInput = Mathf.MoveTowards(steeringInput, steeringInputRaw, Time.fixedDeltaTime * steeringSensitivity);
        accelerationInput = accelerationInputRaw;

        // Set center of mass
        rb.centerOfMass = rearAxleTransform.localPosition;

        // Adjust lateral grip
        lateralFrictionCoef = lateralFrictionCoefStart - (accelerationInput * tireFrictionDecrease);

        // 1) Apply forward force along Z axis
        Vector3 forwardForce = transform.forward * (accelerationForce * accelerationInput);
        rb.AddForce(forwardForce, ForceMode.Force);

        // 2) Apply lateral friction to counter sliding along X axis
        Vector3 lateralVelocity = Vector3.Dot(rb.linearVelocity, transform.right) * transform.right;
        Vector3 lateralFriction = -lateralVelocity * lateralFrictionCoef;
        rb.AddForce(lateralFriction, ForceMode.Force);

        // 3) Steering angle and turning radius
        float speed = rb.linearVelocity.magnitude;
        float speedDivider = Mathf.Pow(1 + (speed * steeringAngleDecrease), 2);
        steeringAngle = steeringInput * (maxSteeringAngle / speedDivider);

        if (Mathf.Abs(steeringAngle) > 0.01f)
        {
            float thetaRad = Mathf.Deg2Rad * Mathf.Abs(steeringAngle);
            turningRadius = wheelBase / Mathf.Tan(thetaRad);
        }
        else
        {
            turningRadius = Mathf.Infinity;
        }

        // 4) Angular velocity to rotate car
        if (!float.IsInfinity(turningRadius) && speed > 0.1f)
        {
            float omegaRad = speed / turningRadius;
            Vector3 angularVelocity = transform.up * omegaRad * -Mathf.Sign(steeringAngle);
            rb.angularVelocity = angularVelocity;
        }
        else
        {
            rb.angularVelocity = Vector3.zero;
        }
    }

    void CamZoomOut()
    {
        carVelocity = rb.linearVelocity.magnitude;
        cam.Lens.OrthographicSize = camStartSize + carVelocity * camZoomOut;

        cinemachinePositionComposer.CameraDistance = (camStartSize + carVelocity * camZoomOut)*camZoomOutMultiplier3D;
    }
}
