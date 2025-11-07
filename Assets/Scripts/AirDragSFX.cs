using UnityEngine;

public class AirDragSFX : MonoBehaviour
{

    public AudioSource airAudioSource;

    public SceneController sceneController;

    public CarPhysics2D car;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        sceneController = FindAnyObjectByType<SceneController>();
        if (sceneController == null)
        {
            Debug.LogWarning($"{name}: SceneController not found; air drag SFX will be disabled.", this);
        }

        car = FindAnyObjectByType<CarPhysics2D>();
        if (car == null)
        {
            Debug.LogWarning($"{name}: CarPhysics2D not found; air drag SFX will be disabled.", this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (airAudioSource == null || car == null)
        {
            return;
        }

        float baseVolume = sceneController != null ? sceneController.airDragVolumeStart : 0f;
        float increase = sceneController != null ? sceneController.airDragVolumeIncrease : 0f;
        airAudioSource.volume = baseVolume + increase * (car.carVelocityKm / 100f);
    }
}
