using UnityEngine;
using Unity.Cinemachine;

public class Camera3DController : MonoBehaviour
{
    public CarPhysics2D car;

    public CinemachinePositionComposer cam;

    public float camSizeStart;
    public float camSizeIncrease;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        cam = gameObject.GetComponent<CinemachinePositionComposer>();
    }

    // Update is called once per frame
    void Update()
    {
        
        car = FindAnyObjectByType<CarPhysics2D>().GetComponent<CarPhysics2D>();
        cam.CameraDistance = camSizeStart + (camSizeIncrease * car.carVelocityKm/100);
    }
}
