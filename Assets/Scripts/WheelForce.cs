using UnityEditor;
using UnityEngine;

public class WheelForce : MonoBehaviour
{
    public float throttle;
    public float uLong;
    public float uLat;

    public Vector2 fZ;

    public Vector2 simpleTireForce;

    public Vector2 longitudalDir;
    public Vector2 lateralDir;

    public Vector2 linearVelocityLocal;
    public Vector2 angularVelocityLocal;

    public Rigidbody2D car;

    public CarPhysics2DAdvanced carPhysics;

    public float wheelRadius;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        car = FindAnyObjectByType<CarPhysics2DAdvanced>().GetComponent<Rigidbody2D>();
        carPhysics = FindAnyObjectByType<CarPhysics2DAdvanced>().GetComponent<CarPhysics2DAdvanced>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GetWheelMotionOnGround();

        GetSimpleTireForce();
        ApplySimpleTireForce();
    }

    void GetWheelMotionOnGround()
    {
        linearVelocityLocal = transform.InverseTransformDirection(car.GetPointVelocity(transform.position));
        angularVelocityLocal = linearVelocityLocal / wheelRadius;

        longitudalDir = transform.up.normalized;
        lateralDir = transform.right.normalized;

    }

    void GetSimpleTireForce()
    {
        throttle = -Input.GetAxisRaw("Vertical");

        Vector2 longitudinalTireForce = (throttle * uLong) * Mathf.Max(0.0f, fZ.y) * -longitudalDir;
        Vector2 lateralTireForce = (Mathf.Clamp(linearVelocityLocal.x, -1.0f, 1.0f) * uLat) * Mathf.Max(0.0f, fZ.y) * -lateralDir;
        simpleTireForce = longitudinalTireForce + lateralTireForce;

    }

    void ApplySimpleTireForce()
    {
        car.AddForceAtPosition(simpleTireForce, transform.position);
    }
}
