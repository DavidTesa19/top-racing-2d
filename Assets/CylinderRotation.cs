using UnityEngine;

public class CylinderRotation : MonoBehaviour
{
    public Vector3 cylinderRotation;

    public float timeScale;

    public float timeToFlipRotation;

    public float timeToFlipRotationActual;

    public float rotationX;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        timeToFlipRotationActual = timeToFlipRotation / 2;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        transform.localEulerAngles = transform.localEulerAngles + cylinderRotation * Time.fixedDeltaTime * timeScale;

        timeToFlipRotationActual -= Time.fixedDeltaTime * timeScale;

        if (timeToFlipRotationActual <= 0)
        {
            cylinderRotation.x *= -1;
            timeToFlipRotationActual = timeToFlipRotation;
        }
    }
}
