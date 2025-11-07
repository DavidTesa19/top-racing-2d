using UnityEngine;

public class CarClassButton : MonoBehaviour
{
    public GameObject menuDisable;
    public GameObject menuEnable;
    public GameObject menuEnable2;

    public int carIndex;
    public SceneController sceneController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void menuButtonActive()
    {
        menuEnable.SetActive(true);
        menuEnable2.SetActive(true);
        menuDisable.SetActive(false);
        sceneController.carIndex = carIndex;
        sceneController.SetCar();
    }
}
