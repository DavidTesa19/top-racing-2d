using UnityEngine;

/// <summary>
/// Lightweight shim that delegates the "semi-realistic" handling mode back into CarPhysics2D,
/// enabling Ackermann steering without duplicating the arcade physics implementation.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(CarPhysics2D))]
public class CarPhysicsSemiRealistic2D : MonoBehaviour
{
    [Tooltip("Primary physics controller that owns all parts and tuning data.")]
    public CarPhysics2D car;

    void Reset()
    {
        car = GetComponent<CarPhysics2D>();
    }

    void Awake()
    {
        if (car == null)
        {
            car = GetComponent<CarPhysics2D>();
        }
    }

    /// <summary>
    /// Called from FixedUpdate when the vehicle should run in the semi-realistic mode.
    /// </summary>
    public void ManualUpdate(float dt)
    {
        if (car == null)
        {
            return;
        }

        car.RunAckermannStep(dt);
    }
}
