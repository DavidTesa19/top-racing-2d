using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.Cinemachine;

public class InputHandler : MonoBehaviour
{

    CarController2D carController2D;
    CarPhysics2D carPhysics2D;

    [Header("Speedometer")]
    public RectTransform speedometerHand;
    public TextMeshProUGUI actualSpeedText;
    public float speedometerHandRotation;
    public float speedometerHandRotationStart;
    public float speedometerHandRotationEnd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        carPhysics2D = GetComponent<CarPhysics2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 inputVector = Vector2.zero;

        inputVector.x = Input.GetAxis("Horizontal");
        inputVector.y = Input.GetAxis("Vertical");
        carPhysics2D.SetInputVector(inputVector);

        
        SpeedometerUpdate();

        
        
    }

    

    void SpeedometerUpdate()
    {
        actualSpeedText.text = Mathf.RoundToInt(carPhysics2D.carVelocityKm).ToString();
        float speedometerHandRotationDistance = speedometerHandRotationEnd - speedometerHandRotationStart;
        float speedometerRpmRotationMultiplier = carPhysics2D.enginePart.maxRPM - carPhysics2D.enginePart.minRPM;
        speedometerHand.eulerAngles = new Vector3(0, 0, speedometerHandRotationStart + speedometerHandRotationDistance*((carPhysics2D.actualEngineRPM-1000)/speedometerRpmRotationMultiplier));
    }
    

}
