using UnityEngine;
using Unity.Cinemachine;

public class SimulationController : MonoBehaviour
{

    public float velocityMultiplier;
    public float dt;
    public float timeSpeedMultiplier;
    public float accelerationTimeMulttiplier;
    public float deccelerationMultiplier;
    public float deccelerationInput;
    public float steeringMultiplier;
    public float timeToSmokeStart;

    public float zoomOutMore = 0;

    public bool zoomOutMoreApplied = false;

    public Vector3 lightOffsetPosition;
    

    public GameObject windowSpecularLight;

    public CinemachineCamera cam;
    public CarPhysics2D carPhysics2D;
    public SceneController sceneController;

    [Header("Camera")]
    public float camStartSize;
    public float camZoomOutMultiplier;
    float targetSize;
    float camZoomOutInputMultiplier;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (cam == null)
        {
            cam = GetComponent<CinemachineCamera>();
        }

        InputHandler inputHandler = FindAnyObjectByType<InputHandler>();
        if (inputHandler != null)
        {
            carPhysics2D = inputHandler.GetComponent<CarPhysics2D>();
        }
        if (carPhysics2D == null)
        {
            carPhysics2D = FindAnyObjectByType<CarPhysics2D>();
            if (carPhysics2D == null)
            {
                Debug.LogWarning($"{name}: CarPhysics2D not found; camera tracking disabled.", this);
            }
        }

        sceneController = FindAnyObjectByType<SceneController>();
        if (sceneController != null)
        {
            deccelerationMultiplier = sceneController.deccelerationMultiplier;
            velocityMultiplier = Mathf.Approximately(sceneController.velocityMultiplier, 0f) ? 1f : sceneController.velocityMultiplier;
            camStartSize = sceneController.camStartSize;
            camZoomOutMultiplier = sceneController.camZoomOutMultiplier;
            camZoomOutInputMultiplier = sceneController.camZoomOutInputMultiplier;
            accelerationTimeMulttiplier = sceneController.accelerationTimeMulttiplier;
        }
        else
        {
            if (Mathf.Approximately(deccelerationMultiplier, 0f))
            {
                deccelerationMultiplier = 1f;
            }
            if (Mathf.Approximately(velocityMultiplier, 0f))
            {
                velocityMultiplier = 1f;
            }
            if (cam != null && camStartSize <= 0f)
            {
                camStartSize = cam.Lens.OrthographicSize;
            }
            if (Mathf.Approximately(camZoomOutMultiplier, 0f))
            {
                camZoomOutMultiplier = 0.5f;
            }
            camZoomOutInputMultiplier = 0f;
            if (Mathf.Approximately(accelerationTimeMulttiplier, 0f))
            {
                accelerationTimeMulttiplier = 1f;
            }
            Debug.LogWarning($"{name}: SceneController not found, using default simulation camera values.", this);
        }

        zoomOutMore = 0;
    }

    // Update is called once per frame
    void Update()
    {
        CameraUpdate();
        SetLightPosition();

    }

    void SetLightPosition()
    {
        if (windowSpecularLight != null && carPhysics2D != null)
        {
            
            windowSpecularLight.transform.position = carPhysics2D.transform.position + lightOffsetPosition*carPhysics2D.transform.localScale.x;
        }
    }

    
    void CameraUpdate()
    {
        if (carPhysics2D == null || cam == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (zoomOutMoreApplied)
            {
                zoomOutMore = 0;
                zoomOutMoreApplied = false;
            }
            else
            {
                zoomOutMore = camZoomOutInputMultiplier;
                zoomOutMoreApplied = true;
            }
        }



        targetSize = camStartSize + zoomOutMore + (Mathf.Abs(carPhysics2D.carVelocityKm / 100f) * camZoomOutMultiplier * velocityMultiplier);
        cam.Lens.OrthographicSize = Mathf.Lerp(cam.Lens.OrthographicSize, targetSize, Time.deltaTime * 10f); // 3f is smoothing speed
    }   
}
