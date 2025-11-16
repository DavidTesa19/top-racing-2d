using UnityEngine;

public class TransmissionPart : MonoBehaviour
{
    
    [Header("Transmission")]
    public float[] gears;
    public float finalDriveRatio;
    public float drivelineEfficiency;
    public float transmissionTorque;
    public float transmissionTorqueNextGear;
    public float transmissionTorquePreviousGear;

    public float gearShiftUp;
    public float gearShiftDown;

    public float gearShiftCooldown = 0.5f;
    public float gearShiftInactiveForceTime = 0.2f;
    public float gearShiftInactiveInput = 1;
    public float lastShiftTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
