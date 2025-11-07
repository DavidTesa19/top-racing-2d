using UnityEngine;

public class BodyPart : MonoBehaviour
{


    [Header("Body")]
    public float carMass;
    public float driverMass;
    public float massFactor;
    public float totalMass;
    public float carLength;
    public float carWidth;
    public float carHeight;
    public float roadLoadCoefficient;
    public float rearAxleLoadCoefficient;
    public float turningRadius = 6f;

    [Header("Drag")]
    public float airDragCoefficient;
    public float lateralDragCoefficient;
    public float frontalArea;
    public float lateralArea;

    [Header("Axles")]
    public Transform rearPivot;
    public Transform frontPivot;

    [Header("Ackermann Geometry (Optional)")]
    public bool overrideAckermannGeometry;
    public float ackermannWheelbaseMeters;
    public float ackermannFrontTrackMeters;
    public float ackermannMinTurningRadiusMeters;

    [Header("drifting")]
    public float weightDistributionRear;
    public float wheelbase;
    public float rearAxleDistance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rearAxleDistance = wheelbase * weightDistributionRear / 100;
        lateralArea = carHeight * carLength;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
