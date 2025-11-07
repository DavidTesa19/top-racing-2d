using System;
using UnityEngine;

public class WheelVisuals : MonoBehaviour
{
    public WheelForce wheelForce;
    public WheelSteering wheelSteering;

    float wheelRot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.localPosition = new Vector2(transform.localPosition.x, wheelForce.transform.localPosition.y - wheelForce.wheelRadius / 2);
        wheelRot += wheelForce.angularVelocityLocal.y * Mathf.Rad2Deg * Time.deltaTime;
        if (Mathf.Abs(wheelRot) > 360f)
        {
            wheelRot -= 360f * Mathf.Sign(wheelRot);
        }

        transform.localRotation = Quaternion.Euler(new Vector2(wheelRot, wheelSteering.steeringAngle));
    }
}
