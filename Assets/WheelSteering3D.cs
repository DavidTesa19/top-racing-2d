using UnityEngine;

public class WheelSteering3D : MonoBehaviour
{
    public enum SteeringBehaviour { Left, Right, Disabled };
    public SteeringBehaviour steeringBehaviour;

    [Header("Ackermann Steering")]
    public float steeringSensitivity = 10f;
    public float wheelBase;
    public float rearTrackLength;
    public float turningRadius;
    public float steeringAngle;

    [Header("Ackermann Steering Real Time")]
    public float inner;
    public float outer;

    [Header("Input")]
    public float accelerationInput;
    public float steeringInput;

    public CarPhysics3DAdvanced car;

    void Awake()
    {
        car = FindAnyObjectByType<CarPhysics3DAdvanced>();

        wheelBase = car.wheelBase;
        steeringSensitivity = car.steeringSensitivity;
        rearTrackLength = car.rearTrackLength;
    }

    void FixedUpdate()
    {
        GetInput();
        turningRadius = car.turningRadius;
        AckermannSteering();
    }

    void GetInput()
    {
        float steeringInputRaw = -Input.GetAxisRaw("Horizontal");
        accelerationInput = Input.GetAxis("Vertical");

        steeringInput = Mathf.MoveTowards(steeringInput, steeringInputRaw, Time.fixedDeltaTime * steeringSensitivity);
    }

    void AckermannSteering()
    {
        inner = Mathf.Atan(wheelBase / (turningRadius / 2 + (rearTrackLength / 2.0f))) * Mathf.Rad2Deg * steeringInput;
        outer = Mathf.Atan(wheelBase / (turningRadius / 2 - (rearTrackLength / 2.0f))) * Mathf.Rad2Deg * steeringInput;

        steeringAngle = 0f;

        if (steeringBehaviour != SteeringBehaviour.Disabled)
        {
            if (steeringInput > 0.0f)
            {
                steeringAngle = (steeringBehaviour == SteeringBehaviour.Left) ? outer : inner;
            }
            else if (steeringInput < 0.0f)
            {
                steeringAngle = (steeringBehaviour == SteeringBehaviour.Left) ? inner : outer;
            }
        }

        // Apply Y-axis rotation for wheel mesh
        transform.localRotation = Quaternion.Euler(0f, 0f, steeringAngle);
    }
}
