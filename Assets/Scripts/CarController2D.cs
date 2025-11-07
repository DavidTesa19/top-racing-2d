using UnityEngine;
using TMPro;
using Unity.Cinemachine;
using UnityEngine.UI;
using System;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class CarController2D : MonoBehaviour
{
    [Header("New Engine Model")]
    public float maxNm;
    public float maxHp;
    public float idleRPM;
    public AnimationCurve engineCurve;
    public float[] curveNm;
    public float[] curveRPM;
    public float actualRPM;
    public float actualHp;
    public float actualNm;
    public float actualForce;

    [Header("Official Stats")]
    public float officialMaxSpeed;
    public float official0To60;
    public float official0To100;

    [Header("Gearbox")]
    public float[] gears;
    public float finalDriveRatio;
    public int actualGear;
    public float actualGearRatio;

    [Header("Body Physics")]
    public float airDragCoefficient;
    public float carHeight;
    public float carWidth;
    public float frontalArea;

    [Header("Tires")]
    public float tireWidth;
    public float tireAspectRatio;
    public float rimDiameter;
    public float rimDiameterMM;
    public float wheelDiameter;
    public float wheelRadius;
    public float tireSideWallHeight;

    [Header("Wheels Physics")]
    public float drivelineEfficiency;
    public float roadLoadCoefficient;
    public float roadSlopeAngle;
    public float rearAxleLoadCoefficient;
    public float wheelSpeed;
    public float frictionCoefficient;

    [Header("Engine / Brake")]
    public float enginePower = 1500f;
    public float brakePower = 3000f;
    public float enginePowerMultiplier;

    public float enginePowerActual;

    [Header("Body")]
    public float mass = 1000f;
    public float carLength;

    [Header("Steering")]
    public float turnFactor = 300f;
    public float driftFactor;
    public float minTurningVelocity;
    public float steeringDecreaseFactor;

    [Header("Drifting / Cornering")]
    public float turnMultiplier;

    [Header("Real Time Stats")]
    public float actualTurnFactor;
    private float turnMultiplierActual;
    private float accelerationInput;
    private float steeringInput;
    private float rotationAngle;
    public float actualFrictionFactor;
    public float actualDriftFactor;

    [Header("Tires")]
    public GameObject frontTireLeft;
    public GameObject frontTireRight;
    public GameObject rearTiresParent;
    public bool onRoad = true;
    public TrailRenderer tireTrails;
    public TrailRenderer tireTrails2;
    public float tireRotation;

    [Header("Forces")]
    public float tractionForce;
    public float inertialForce;
    public float roadSlopeForce;
    public float roadLoadForce;
    public float aerodynamicDragForce;
    public float maximumFrictionForce;
    public float carSpeedMetres;
    public float accelerationForce;
    public float transmissionTorque;

    [Header("Simulation")]
    public float speedMulitplier;
    public float grassFrictionFactor;
    public float grassDriftFactor;
    public float woodFrictionFactor;
    public float woodDriftFactor;
    public float camStartSize;
    public float camZoomOutMultiplier;
    public CinemachineCamera cam;

    [Header("Audio")]
    public AudioSource engineSound;
    public float engineVolume;
    public float enginePitch;
    public float engineVolumeIncrease;
    public float enginePitchIncrease;
    public float inactiveEngineSoundMultiplier;

    public AudioSource woodSFX;
    public AudioClip woodSFXClip;
    public float woodPitch;
    public float woodPitchVariation;
    public float woodVolume;
    public float woodVolumeIncrease;
    public float woodVolumeVariation;
    public float woodFrequency;
    public float woodLength;
    public float woodTimer;

    [Header("Speedometer")]
    public RectTransform speedometerHand;
    public TextMeshProUGUI actualSpeedText;
    public float speedometerHandRotation;
    public float carSpeed = 0;
    public float speedometerHandRotationStart;

    private Rigidbody2D rb;

    public void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        speedometerHandRotationStart = speedometerHand.eulerAngles.z;
        rotationAngle = rb.rotation;
        actualFrictionFactor = 1;
        actualGear = 0;
        actualGearRatio = gears[actualGear];
        actualRPM = idleRPM;

        CalculateWheelRadius();
        SetRPMCurve();
    }

    void CalculateWheelRadius()
    {
        tireSideWallHeight = (tireAspectRatio * tireWidth) / 100;
        rimDiameterMM = rimDiameter * 25.4f;
        wheelDiameter = rimDiameterMM + 2 * tireSideWallHeight;
        wheelRadius = (wheelDiameter / 2) * 0.95f;
    }

    void SetRPMCurve()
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

    float EvaluateTorque(float rpm)
    {
        for (int i = 0; i < curveRPM.Length - 1; i++)
        {
            if (rpm >= curveRPM[i] && rpm <= curveRPM[i + 1])
            {
                float t = Mathf.InverseLerp(curveRPM[i], curveRPM[i + 1], rpm);
                return Mathf.Lerp(curveNm[i], curveNm[i + 1], t);
            }
        }

        if (rpm < curveRPM[0]) return curveNm[0];
        if (rpm > curveRPM[curveRPM.Length - 1]) return curveNm[curveNm.Length - 1];
        return 0f;
    }

    public void Update()
    {
        SpeedometerUpdate();
    }

    void SpeedometerUpdate()
    {
        carSpeed = rb.linearVelocity.magnitude * carLength / speedMulitplier;
        actualSpeedText.text = Mathf.RoundToInt(carSpeed).ToString();

        float carSpeedFloat = rb.linearVelocity.magnitude * carLength / speedMulitplier;
        cam.Lens.OrthographicSize = camStartSize + carSpeedFloat * camZoomOutMultiplier;

        speedometerHand.eulerAngles = new Vector3(0, 0, speedometerHandRotationStart + (carSpeed * speedometerHandRotation) / 100);
    }

    public void FixedUpdate()
    {
        ApplyEngineForce();
        KillOrthogonalVelocity();
        ApplySteering();
        EnginePhysics();
    }

    void EnginePhysics()
    {
        carSpeedMetres = carSpeed / 3.6f;
        wheelSpeed = carSpeedMetres / wheelRadius;
        actualRPM = (30f / Mathf.PI) * wheelSpeed * actualGearRatio * finalDriveRatio;
        actualNm = EvaluateTorque(actualRPM);
        actualHp = (Mathf.PI / 30f) * actualRPM * actualNm / 1000f * 1.36f;

        if(actualRPM < idleRPM){
            actualRPM = idleRPM;
        }

        tractionForce = (actualNm * actualGearRatio * finalDriveRatio * drivelineEfficiency) / wheelRadius;
        transmissionTorque = actualGearRatio * finalDriveRatio * drivelineEfficiency;

        roadSlopeForce = mass * 9.81f * Mathf.Sin(roadSlopeAngle);
        roadLoadForce = mass * 9.81f * roadLoadCoefficient * Mathf.Cos(roadSlopeAngle);
        aerodynamicDragForce = 0.5f * 1.2f * airDragCoefficient * frontalArea * carSpeedMetres * carSpeedMetres;

        float normalForce = mass * 9.81f * rearAxleLoadCoefficient * Mathf.Cos(roadSlopeAngle);
        maximumFrictionForce = normalForce * frictionCoefficient;

        accelerationForce = tractionForce - (roadSlopeForce + roadLoadForce + aerodynamicDragForce);
        inertialForce = accelerationForce;
    }

    void ApplyEngineForce()
    {
        enginePowerActual = enginePower + (Mathf.Pow(carSpeed/100, 1)*enginePowerMultiplier);
        Vector2 engineForceVector = transform.up * enginePowerActual * actualFrictionFactor * accelerationInput;
        rb.AddForce(engineForceVector, ForceMode2D.Force);

        engineSound.pitch = enginePitch + (carSpeed / 100 * enginePitchIncrease);
        engineSound.volume = (engineVolume + (carSpeed / 100 * engineVolumeIncrease)) * inactiveEngineSoundMultiplier;
    }

    void ApplySteering()
    {
        float minSpeedBeforeAllowTurningFactor = rb.linearVelocity.magnitude / minTurningVelocity;
        minSpeedBeforeAllowTurningFactor = Mathf.Clamp01(minSpeedBeforeAllowTurningFactor);
        actualTurnFactor = turnFactor - (carSpeed / 100 * steeringDecreaseFactor);

        rotationAngle -= steeringInput * actualTurnFactor * minSpeedBeforeAllowTurningFactor;
        rb.MoveRotation(rotationAngle);

        frontTireLeft.transform.localEulerAngles = new Vector3(0, 0, steeringInput * -tireRotation);
        frontTireRight.transform.localEulerAngles = new Vector3(0, 0, steeringInput * -tireRotation);
    }

    void KillOrthogonalVelocity()
    {
        Vector2 forwardVelocity = transform.up * Vector2.Dot(rb.linearVelocity, transform.up);
        Vector2 rightVelocity = transform.right * Vector2.Dot(rb.linearVelocity, transform.right);
        actualDriftFactor = Mathf.Clamp01(actualDriftFactor);
        rb.linearVelocity = forwardVelocity + rightVelocity * actualDriftFactor;
    }

    public void SetInputVector(Vector2 inputVector)
    {
        steeringInput = inputVector.x;
        accelerationInput = inputVector.y;
    }

    void OnTriggerStay2D(Collider2D collider)
    {
        if (collider.tag == "Road")
        {
            actualFrictionFactor = 1;
            tireTrails.emitting = false;
            tireTrails2.emitting = false;
            actualDriftFactor = Mathf.MoveTowards(actualDriftFactor, driftFactor, 0.02f);
        }

        if (collider.tag == "Ladder")
        {
            actualDriftFactor = Mathf.MoveTowards(actualDriftFactor, woodFrictionFactor, 0.02f);
            woodTimer += Time.fixedDeltaTime;
            woodFrequency = woodLength / (carSpeed / 100f);

            if (woodTimer > woodFrequency)
            {
                var woodVolumeRandom = UnityEngine.Random.Range(-woodVolumeVariation, woodVolumeVariation);
                var woodPitchRandom = UnityEngine.Random.Range(-woodPitchVariation, woodPitchVariation);
                woodSFX.pitch = woodPitch + woodPitchRandom;
                woodSFX.PlayOneShot(woodSFXClip, woodVolume + woodVolumeRandom);
                woodTimer = 0;
            }

            actualFrictionFactor = woodFrictionFactor;
            tireTrails.emitting = false;
            tireTrails2.emitting = false;
            actualDriftFactor = Mathf.MoveTowards(actualDriftFactor, woodDriftFactor, 0.02f);
        }
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.tag == "Road")
        {
            actualFrictionFactor = grassFrictionFactor;
            actualDriftFactor = grassDriftFactor;
            tireTrails.emitting = true;
            tireTrails2.emitting = true;
        }
    }
}
