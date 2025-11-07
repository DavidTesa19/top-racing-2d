using UnityEngine;
using Unity.Cinemachine;
using UnityEditor;

public class PlayerCarSelector : MonoBehaviour
{
    public CarPhysics2D[] car;
    public int carIndex;
    public CinemachineCamera vcam;
    public SceneController sceneController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        sceneController = FindAnyObjectByType<SceneController>().GetComponent<SceneController>();
        carIndex = sceneController.carIndex;
        car = sceneController.carPhysicsList;
        vcam = FindAnyObjectByType<CinemachineCamera>().GetComponent<CinemachineCamera>();
        var car2 = Instantiate(car[carIndex].GetComponent<CarPhysics2D>());
        car2.transform.parent = transform;

        car2.transform.position = transform.position;

        vcam.Follow = car2.transform;

    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
