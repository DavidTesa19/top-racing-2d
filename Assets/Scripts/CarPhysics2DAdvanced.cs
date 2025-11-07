using UnityEngine;
using TMPro;
using Unity.Cinemachine;
using UnityEngine.UI;
using System;
using System.Linq.Expressions;
using System.Xml;
using System.Collections;
using UnityEditor;

public class CarPhysics2DAdvanced : MonoBehaviour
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
    public CinemachineCamera cam;

    [Header("Car Specs")]
    public float accelerationForce = 5f;
    public float vehicleMass = 1f;
    public Rigidbody2D rb;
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
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.mass = vehicleMass;
        SetEngineCurve();
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        accelerationInputRaw = Input.GetAxis("Vertical");
        steeringInputRaw = Input.GetAxisRaw("Horizontal");
        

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
        steeringInput = Mathf.MoveTowards(steeringInput, steeringInputRaw,Time.fixedDeltaTime * steeringSensitivity);
        accelerationInput = accelerationInputRaw;

        rb.centerOfMass = rearAxleTransform.localPosition;

        lateralFrictionCoef = lateralFrictionCoefStart - (accelerationInput * tireFrictionDecrease);

        // 2) Apply forward force
        Vector2 forwardForce = transform.up * (accelerationForce * accelerationInput);
        rb.AddForce(forwardForce);

        // 3) Lateral (sideways) friction
        //    Compute lateral velocity vector (world‐space)
        Vector2 lateralVel = Vector2.Dot(rb.linearVelocity, transform.right) * transform.right;
        //    Apply counter‐force proportional to lateral speed
        Vector2 lateralFriction = -lateralVel * lateralFrictionCoef;
        rb.AddForce(lateralFriction);

        float speedDivider = Mathf.Pow(1 + (carVelocity * steeringAngleDecrease), 2);

        // 4) Compute steeringAngle (deg)
        steeringAngle = steeringInput * (maxSteeringAngle/speedDivider);

        // 5) Compute instantaneous turning radius: R = wheelBase / tan(|θ|)
        if (Mathf.Abs(steeringAngle) > 0.01f)
        {
            float thetaRad = Mathf.Deg2Rad * Mathf.Abs(steeringAngle);
            turningRadius = wheelBase / Mathf.Tan(thetaRad);
        }
        else
        {
            turningRadius = Mathf.Infinity;
        }

        // 6) Convert forward speed to angular velocity
        float speed = rb.linearVelocity.magnitude;
        if (!float.IsInfinity(turningRadius) && speed > 0.01f)
        {
            float omegaRad = speed / turningRadius;
            float omegaDeg = omegaRad * Mathf.Rad2Deg * -Mathf.Sign(steeringAngle);
            rb.angularVelocity = omegaDeg;
        }
        else
        {
            rb.angularVelocity = 0f;
        }
    }

     void AckermannSteeringOld3D()
    {
        steeringInput = Mathf.MoveTowards(steeringInput, steeringInputRaw,Time.fixedDeltaTime * steeringSensitivity);
        accelerationInput = accelerationInputRaw;

        rb.centerOfMass = rearAxleTransform.localPosition;

        lateralFrictionCoef = lateralFrictionCoefStart - (accelerationInput * tireFrictionDecrease);

        // 2) Apply forward force
        Vector2 forwardForce = transform.up * (accelerationForce * accelerationInput);
        rb.AddForce(forwardForce);

        // 3) Lateral (sideways) friction
        //    Compute lateral velocity vector (world‐space)
        Vector2 lateralVel = Vector2.Dot(rb.linearVelocity, transform.up) * transform.up;
        //    Apply counter‐force proportional to lateral speed
        Vector2 lateralFriction = -lateralVel * lateralFrictionCoef;
        rb.AddForce(lateralFriction);

        float speedDivider = Mathf.Pow(1 + (carVelocity * steeringAngleDecrease), 2);

        // 4) Compute steeringAngle (deg)
        steeringAngle = steeringInput * (maxSteeringAngle/speedDivider);

        // 5) Compute instantaneous turning radius: R = wheelBase / tan(|θ|)
        if (Mathf.Abs(steeringAngle) > 0.01f)
        {
            float thetaRad = Mathf.Deg2Rad * Mathf.Abs(steeringAngle);
            turningRadius = wheelBase / Mathf.Tan(thetaRad);
        }
        else
        {
            turningRadius = Mathf.Infinity;
        }

        // 6) Convert forward speed to angular velocity
        float speed = rb.linearVelocity.magnitude;
        if (!float.IsInfinity(turningRadius) && speed > 0.01f)
        {
            float omegaRad = speed / turningRadius;
            float omegaDeg = omegaRad * Mathf.Rad2Deg * -Mathf.Sign(steeringAngle);
            rb.angularVelocity = omegaDeg;
        }
        else
        {
            rb.angularVelocity = 0f;
        }
    }

    void CamZoomOut()
    {
        carVelocity = rb.linearVelocity.magnitude;
        cam.Lens.OrthographicSize = camStartSize + carVelocity * camZoomOut;
    }
}
