using UnityEngine;
using Unity.Cinemachine;

public class CinemachineCameraZoomer : MonoBehaviour
{

    public CinemachineCamera cam;

    public float startSize;
    public float zoomSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Z))
        {
            cam.Lens.OrthographicSize = zoomSize;
        }
        else
        {
            cam.Lens.OrthographicSize = startSize;
        }
    }
}
