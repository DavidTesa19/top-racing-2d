using UnityEngine;

public class WheelSteering : MonoBehaviour
{
    
    public enum SteeringBehaviour {Left, Right, Disabled};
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

    public CarPhysics2DAdvanced car;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        car = FindAnyObjectByType<CarPhysics2DAdvanced>().GetComponent<CarPhysics2DAdvanced>();

        wheelBase = car.wheelBase;
        steeringSensitivity = car.steeringSensitivity;
        rearTrackLength = car.rearTrackLength;
        turningRadius = car.turningRadius;
        steeringAngle = car.steeringAngle;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GetInput();
        AckermannSteering();
    }

    void GetInput()
    {
        Vector2 inputVector = Vector2.zero;

        float steeringInputRaw = -Input.GetAxisRaw("Horizontal");
        accelerationInput = Input.GetAxis("Vertical");

        steeringInput = Mathf.MoveTowards(steeringInput, steeringInputRaw, Time.fixedDeltaTime * steeringSensitivity);
    }
    
    void AckermannSteering()
    {
        inner = Mathf.Atan(wheelBase / (turningRadius/2 + (rearTrackLength / 2.0f))) * Mathf.Rad2Deg * steeringInput;
        outer = Mathf.Atan(wheelBase / (turningRadius/2 - (rearTrackLength / 2.0f))) * Mathf.Rad2Deg * steeringInput;

        steeringAngle = 0f;

        if (steeringBehaviour != SteeringBehaviour.Disabled)
        {
            if (steeringInput > 0.0f)
            {
                if (steeringBehaviour == SteeringBehaviour.Left)
                {
                    steeringAngle = outer;
                }
                if (steeringBehaviour == SteeringBehaviour.Right)
                {
                    steeringAngle = inner;
                }
            }
            if (steeringInput < 0.0f)
            {
                if (steeringBehaviour == SteeringBehaviour.Left)
                {
                    steeringAngle = inner;
                }
                if (steeringBehaviour == SteeringBehaviour.Right)
                {
                    steeringAngle = outer;
                }
            }
        }

        transform.localRotation = Quaternion.Euler(new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.x, steeringAngle));
    }
}
