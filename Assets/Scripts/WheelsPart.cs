using UnityEngine;

public class WheelsPart : MonoBehaviour
{
    [Header("Coefficient")]
    public float frictionCoefficient;

    [Header("Wheels")]
    public float tireAspectRatio;
    public float tireSideWallHeight;
    public float tireWidth;
    public float rimDiameter;
    public float rimDiameterMM;
    public float wheelDiameter;
    public float staticWheelRadius;
    public float dynamicWheelRadius;


    public GameObject[] tires;
    public float wheelRotation;

    public CarPhysics2D carPhysics2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CalculateParameters();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CalculateParameters(){
        carPhysics2D = FindAnyObjectByType<CarPhysics2D>().GetComponent<CarPhysics2D>();
        tireSideWallHeight = (tireAspectRatio * tireWidth) / 100;
        rimDiameterMM = rimDiameter * 0.0254f;
        wheelDiameter = rimDiameterMM + 2*tireSideWallHeight;
        staticWheelRadius = wheelDiameter / 2;
        dynamicWheelRadius = staticWheelRadius * 1;
        carPhysics2D.bodyPart.totalMass = carPhysics2D.bodyPart.carMass*carPhysics2D.bodyPart.massFactor + carPhysics2D.bodyPart.driverMass;
    }
}
