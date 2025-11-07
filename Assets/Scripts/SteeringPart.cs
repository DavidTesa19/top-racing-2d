using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class SteeringPart : MonoBehaviour
{

    [Header("Steering")]
    public float turnPower;
    public float turnPowerDecreaseFactor;
    public float breakingPower;
    public float minTurningVelocity;
    public float rotationAngle;
    public float noInputSteeringIncrease;
    public float brakingPowerMultiplier;

    public float steeringScore;

    // Start is called once before the 
    // first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        steeringScore = 2f * turnPower * Mathf.Pow(turnPowerDecreaseFactor, 1.5f);
        
    }

    // Update is called once per frame
    void Update()
    {
    }
}
