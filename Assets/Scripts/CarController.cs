using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class CarController : MonoBehaviour
{
    [System.Serializable]
    public class WheelSpec
    {
        public float widthMM = 175f;
        public float profilePercent = 65f;
        public float rimInches = 15f;

        public float GetRadius()
        {
            float sidewall = (widthMM / 1000f) * (profilePercent / 100f);
            float rimRadius = (rimInches * 0.0254f) / 2f;
            return rimRadius + sidewall;
        }
    }

    [Header("Vehicle Specs")]
    public float mass = 1135f;
    public WheelSpec wheelSpec = new WheelSpec();
    private float wheelRadius;

    [Header("Drivetrain")]
    public List<float> gearRatios = new List<float> { 3.615f, 1.952f, 1.241f, 0.969f, 0.806f, 0.683f };
    public float finalDriveRatio = 3.421f;
    [Range(0.5f,1f)] public float driveEfficiency = 0.85f;

    [Header("Engine")]
    public float maxRPM = 6500f;
    public float idleRPM = 800f;
    public AnimationCurve torqueCurve;
    private int currentGear = 0;

    [Header("Aerodynamics")]
    public float dragFactor = 1f;
    public float dragCoefficient = 0.29f;
    public float frontalArea = 2.07f;
    public float rollingResistanceCoefficient = 0.015f;
    public float airDensity = 1.225f;

    [Header("Braking")]
    [Tooltip("Braking torque applied at wheels (Nm)")]
    public float brakingTorque = 1500f;

    [Header("Damping & Steering")]
    [Range(0f,1f)] public float linearDamping = 0.2f;
    public float steerAngle = 120f;
    public float idleSteeringMultiplier = 1.2f;

    private Rigidbody2D rb;
    public TMPro.TMP_Text speedDisplay;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.mass = mass;
        rb.linearDamping = linearDamping;
        wheelRadius = wheelSpec.GetRadius();

        torqueCurve.preWrapMode  = WrapMode.ClampForever;
        torqueCurve.postWrapMode = WrapMode.ClampForever;
    }

    void FixedUpdate()
    {
        // Input
        float throttle = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f;
        float brakeInput = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f;
        int steerInput = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? -1 :
                         Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0;

        // Speed display
        float speed = rb.linearVelocity.magnitude;
        if (speedDisplay != null)
            speedDisplay.text = $"{speed * 3.6f:F0} km/h";

        // Engine & torque
        float wheelAngVel = speed / wheelRadius;
        float engineRPM = Mathf.Clamp(CalcEngineRPM(currentGear, wheelAngVel), idleRPM, maxRPM);
        float engineTorque = torqueCurve.Evaluate(engineRPM);
        float wheelTorque = engineTorque * gearRatios[currentGear] * finalDriveRatio * driveEfficiency * throttle;
        float tractiveForce = wheelTorque / wheelRadius;

        // Resistive forces
        float dragForce = 0.5f * airDensity * dragCoefficient * frontalArea * speed * speed * dragFactor;
        float rrForce = rollingResistanceCoefficient * mass * 9.81f;
        Vector2 driveForce = transform.up * tractiveForce;

        Vector2 resistForce = -rb.linearVelocity.normalized * (dragForce + rrForce);

        // Braking or engine braking
        if (brakeInput > 0f)
        {
            float brakeForce = brakingTorque * brakeInput * finalDriveRatio * driveEfficiency / wheelRadius;
            resistForce += -rb.linearVelocity.normalized * brakeForce;
        }
        else if (throttle == 0f)
        {
            float engineBrakingNm = 50f;
            float engineBrakeForce = engineBrakingNm * gearRatios[currentGear] * finalDriveRatio * driveEfficiency / wheelRadius;
            resistForce += -rb.linearVelocity.normalized * engineBrakeForce;
        }

        rb.AddForce(driveForce + resistForce);

        // Lateral grip
        Vector2 lateral = Vector2.Dot(rb.linearVelocity, transform.right) * transform.right;
        rb.linearVelocity -= lateral * 0.9f;

        // Steering
        float steerStrength = steerAngle * Mathf.Clamp01(speed / 5f);
        if (throttle == 0f) steerStrength *= idleSteeringMultiplier;
        float steerAmount = steerInput * steerStrength * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation - steerAmount);

        HandleAutomaticShifting(wheelAngVel);
    }

    float CalcEngineRPM(int gearIndex, float wheelAngularVelocity)
    {
        return wheelAngularVelocity * gearRatios[gearIndex] * finalDriveRatio * 60f / (2 * Mathf.PI);
    }

    void HandleAutomaticShifting(float wheelAngularVelocity)
    {
        if (currentGear < gearRatios.Count - 1)
        {
            float rpmCur  = CalcEngineRPM(currentGear, wheelAngularVelocity);
            float rpmNext = CalcEngineRPM(currentGear + 1, wheelAngularVelocity);
            float torqueCur = torqueCurve.Evaluate(rpmCur) * gearRatios[currentGear];
            float torqueNext = torqueCurve.Evaluate(rpmNext) * gearRatios[currentGear + 1];
            if (torqueNext > torqueCur)
                currentGear++;
        }
        if (currentGear > 0)
        {
            float rpmCur  = CalcEngineRPM(currentGear, wheelAngularVelocity);
            float rpmPrev = CalcEngineRPM(currentGear - 1, wheelAngularVelocity);
            float torqueCur = torqueCurve.Evaluate(rpmCur) * gearRatios[currentGear];
            float torquePrev = torqueCurve.Evaluate(rpmPrev) * gearRatios[currentGear - 1];
            if (torquePrev > torqueCur)
                currentGear--;
        }
    }
}
