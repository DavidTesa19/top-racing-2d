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

    [Header("Input Settings")]
    [Tooltip("Keyboard steering keys")]
    public KeyCode steerLeftKey = KeyCode.A;
    public KeyCode steerRightKey = KeyCode.D;
    public KeyCode accelerateKey = KeyCode.W;
    public KeyCode brakeKey = KeyCode.S;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        carPhysics2D = GetComponent<CarPhysics2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 inputVector = GetResponsiveKeyboardInput();

        carPhysics2D.SetInputVector(inputVector);
        SpeedometerUpdate();
    }

    /// <summary>
    /// Get keyboard input with responsive steering and instant throttle/brake
    /// </summary>
    Vector2 GetResponsiveKeyboardInput()
    {
        Vector2 input = Vector2.zero;

        bool steerLeftPressed = Input.GetKey(steerLeftKey) || Input.GetKey(KeyCode.LeftArrow);
        bool steerRightPressed = Input.GetKey(steerRightKey) || Input.GetKey(KeyCode.RightArrow);

        if (steerLeftPressed && !steerRightPressed)
        {
            input.x = -1f;
        }
        else if (steerRightPressed && !steerLeftPressed)
        {
            input.x = 1f;
        }

        bool acceleratePressed = Input.GetKey(accelerateKey) || Input.GetKey(KeyCode.UpArrow);
        bool brakePressed = Input.GetKey(brakeKey) || Input.GetKey(KeyCode.DownArrow);

        if (acceleratePressed && !brakePressed)
        {
            input.y = 1f;
        }
        else if (brakePressed && !acceleratePressed)
        {
            input.y = -1f;
        }

        return input;
    }

    

    void SpeedometerUpdate()
    {
        actualSpeedText.text = Mathf.RoundToInt(carPhysics2D.carVelocityKm).ToString();
        float speedometerHandRotationDistance = speedometerHandRotationEnd - speedometerHandRotationStart;
        float speedometerRpmRotationMultiplier = carPhysics2D.enginePart.maxRPM - carPhysics2D.enginePart.minRPM;
        speedometerHand.eulerAngles = new Vector3(0, 0, speedometerHandRotationStart + speedometerHandRotationDistance*((carPhysics2D.actualEngineRPM-1000)/speedometerRpmRotationMultiplier));
    }
    

}
