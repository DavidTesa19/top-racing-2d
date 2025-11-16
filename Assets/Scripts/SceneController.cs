using System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;

    public GameObject[] carSections;

    public CarPhysics2D[] carPhysicsList;

    public CarPhysics2D carPhysics;

    public GameObject bodykitUpgrade;

    public GameObject nitroTrail;

    public float accelerationSliderMultiplier;
    public float topSpeedSliderMultiplier;
    public float steeringSliderMultiplier;

    public Slider[] accelerationSlider;
    public Slider[] topSpeedSlider;
    public Slider[] steeringSlider;

    public TextMeshProUGUI accelerationText;
    public TextMeshProUGUI topSpeedText;
    public TextMeshProUGUI steeringText;

    public float[] accelerationSliderRange;
    public float[] topSpeedSliderRange;
    public float[] steeringSliderRange;

    public int carIndex;
    [Header("Simulation")]
    public float velocityMultiplier;
    public float accelerationTimeMulttiplier;
    public float gripFactor;
    public float driftFactor;
    public float steeringForceMultiplier;
    public float timeScaleMultiplier;
    public float deccelerationMultiplier;
    public float steeringMultiplier;
    public float airDensity;

    [Header("Audio")]
    public float airDragVolumeStart;
    public float airDragVolumeIncrease;

    [Header("Drift")]
    
    public float driftSteerAddMultiplier;
    public float driftAddVelocityMultiplier;
    public float driftAddVelocityPower;
    public float driftAddSteerPower;

    public float driftDecreaseGripTimePower;
    public float clampDriftStartGripDecreaseValue;
    public float clampDriftMinGripValue;
    public float driftBrakingForceMultiplier;
    public float driftStaySteeringMultiplier;
    public float turnFactorLerpDivider;  

    [Header("Surface Road Load Coefficient")]
    public float grassRoadLoadCoefficient;
    public float woodRoadLoadCoefficient;
    public float roadRoadLoadCoefficient;

    [Header("Surface Friction Coefficient")]
    public float grassFriction;
    public float woodFriction;
    public float roadFriction;

    [Header("Camera")]
    public float camStartSize;
    public float camZoomOutMultiplier;
    public float camZoomOutInputMultiplier;

    [Header("Engine Audio")]
    public float engineStartVolumeMultiplier;
    public float engineStartPitchMultiplier;
    public float inactiveEngineSoundMultiplier;
    public float inactiveEngineSoundMultiplierInput;

    public PedestrianAudioScriptableObject pedestrianScript;

    void Start(){
        for (int i = 0; i < carPhysicsList.Length; i++) {
            carPhysicsList[i].steeringPartIndex = 0;
        }
    
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            carIndex = 0;
            SetCar();

        }
        if (instance == null || SceneManager.GetActiveScene().buildIndex == 0)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        accelerationSlider[0].minValue = -Mathf.Pow(accelerationSliderRange[0], accelerationSliderMultiplier);
        accelerationSlider[1].minValue = -Mathf.Pow(accelerationSliderRange[0], accelerationSliderMultiplier);
        accelerationSlider[0].maxValue = -Mathf.Pow(accelerationSliderRange[1], accelerationSliderMultiplier);
        accelerationSlider[1].maxValue = -Mathf.Pow(accelerationSliderRange[1], accelerationSliderMultiplier);

        topSpeedSlider[0].minValue = -Mathf.Pow(topSpeedSliderRange[0], topSpeedSliderMultiplier);
        topSpeedSlider[1].minValue = -Mathf.Pow(topSpeedSliderRange[0], topSpeedSliderMultiplier);
        topSpeedSlider[0].maxValue = -Mathf.Pow(topSpeedSliderRange[1], topSpeedSliderMultiplier);
        topSpeedSlider[1].maxValue = -Mathf.Pow(topSpeedSliderRange[1], topSpeedSliderMultiplier);

        steeringSlider[0].minValue = -Mathf.Pow(steeringSliderRange[0], steeringSliderMultiplier);
        steeringSlider[1].minValue = -Mathf.Pow(steeringSliderRange[0], steeringSliderMultiplier);
        steeringSlider[0].maxValue = -Mathf.Pow(steeringSliderRange[1], steeringSliderMultiplier);
        steeringSlider[1].maxValue = -Mathf.Pow(steeringSliderRange[1], steeringSliderMultiplier);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            Time.timeScale = timeScaleMultiplier;

        }
        if (Input.GetKeyUp(KeyCode.Q))
        {
            Time.timeScale = 1;

        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadSceneAsync(0);
            Time.timeScale = 1;
            carIndex = 0;

        }


        carPhysics = carPhysicsList[carIndex].GetComponent<CarPhysics2D>();
        carPhysics.gripFactor = gripFactor;
        carPhysics.steeringForceMultiplier = steeringForceMultiplier;
        carPhysics.driftFactor = driftFactor;
        carPhysics.driftSteerAddMultiplier = driftSteerAddMultiplier;
        carPhysics.driftAddVelocityMultiplier = driftAddVelocityMultiplier;
        carPhysics.driftAddVelocityPower = driftAddVelocityPower;


        CarStatsSliderValues();
        CalculateStats();
    }


    public void CalculateStats()
    {
        carPhysics.claimedSteering = carPhysics.steeringPart.steeringScore;
        carPhysics.claimedSteeringPotential = carPhysics.steeringPartList[carPhysics.steeringPartList.Length - 1].GetComponent<SteeringPart>().steeringScore;

        steeringText.text = Math.Round(carPhysics.claimedSteering, 1).ToString().Replace(",",".");
    }

    void CarStatsSliderValues()
    {
        accelerationSlider[0].value = -Mathf.Pow(carPhysics.claimed0To100, accelerationSliderMultiplier);
        accelerationSlider[1].value = -Mathf.Pow(carPhysics.claimed0To100Potential, accelerationSliderMultiplier);

        topSpeedSlider[0].value = carPhysics.claimedTopSpeed;
        topSpeedSlider[1].value = carPhysics.claimedTopSpeedPotential;

        steeringSlider[0].value = carPhysics.claimedSteering;
        steeringSlider[1].value = carPhysics.claimedSteeringPotential;

        accelerationText.text = Math.Round(carPhysics.claimed0To100, 1).ToString().Replace(",", ".") + " s";
        topSpeedText.text = Math.Round(carPhysics.claimedTopSpeed, 1).ToString().Replace(",", ".") + " km/h";
    }

    // Update is called once per frame
    public void RaceScene()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void RaceScene2()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 2);
    }

    public void RaceScene3()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 3);
    }

    public void RaceScene4()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 4);
    }


    public void SteeringUpgrade()
    {
        Destroy(carPhysics.steeringPart);
        carPhysics.steeringPartIndex = carPhysics.steeringPartList.Length - 1;
        carPhysics.steeringPart = Instantiate(carPhysics.steeringPartList[carPhysics.steeringPartIndex].GetComponent<SteeringPart>());
        carPhysics.steeringPart.transform.parent = transform;
        carPhysics.steeringPart.rotationAngle = carPhysics.rb.rotation;
        bodykitUpgrade.SetActive(true);
        CalculateStats();
        
    }

    public void TransmissionUpgrade()
    {
        Destroy(carPhysics.transmissionPart);
        carPhysics.transmissionPartIndex = carPhysics.transmissionPartList.Length - 1;
        carPhysics.transmissionPart = Instantiate(carPhysics.transmissionPartList[carPhysics.transmissionPartIndex].GetComponent<TransmissionPart>());
        carPhysics.transmissionPart.transform.parent = transform;
        bodykitUpgrade.SetActive(true);
        CalculateStats();
        
    }

    public void WheelsUpgrade()
    {
        Destroy(carPhysics.wheelsPart);
        carPhysics.wheelsPartIndex = carPhysics.wheelsPartList.Length - 1;
        WheelsPart upgradedPart = Instantiate(carPhysics.wheelsPartList[carPhysics.wheelsPartIndex].GetComponent<WheelsPart>());
        carPhysics.InstallWheelsPart(upgradedPart);
        bodykitUpgrade.SetActive(true);
        CalculateStats();
        
    }

    public void BodyUpgrade()
    {
        Destroy(carPhysics.bodyPart);
        carPhysics.bodyPartIndex = carPhysics.bodyPartList.Length - 1;
    carPhysics.bodyPart = Instantiate(carPhysics.bodyPartList[carPhysics.bodyPartIndex].GetComponent<BodyPart>());
    carPhysics.bodyPart.transform.SetParent(carPhysics.transform);
        carPhysics.transform.localScale = new Vector3(carPhysics.bodyPart.carLength / 1000f, carPhysics.bodyPart.carLength / 1000f, 1f);
        carPhysics.RegenerateWheelGeometry(false, true);
        bodykitUpgrade.SetActive(true);
        CalculateStats();
        
    }

    public void EngineUpgrade()
    {
        Destroy(carPhysics.enginePart);
        carPhysics.enginePartIndex = carPhysics.enginePartList.Length - 1;
        carPhysics.enginePart = Instantiate(carPhysics.enginePartList[carPhysics.enginePartIndex].GetComponent<Engine>());
        carPhysics.enginePart.transform.parent = transform;
        bodykitUpgrade.SetActive(true);
        CalculateStats();
        
    }

    public void NextCar()
    {
        carIndex++;

        for (int i = 0; i < carSections.Length; i++)
        {
            carSections[i].SetActive(false);
        }
        carSections[carIndex].SetActive(true);
    }
    public void PreviousCar()
    {
        carIndex--;
        for (int i = 0; i < carSections.Length; i++)
        {
            carSections[i].SetActive(false);
        }
        carSections[carIndex].SetActive(true);
    }

    public void SetCar()
    {
        for (int i = 0; i < carSections.Length; i++)
        {
            carSections[i].SetActive(false);
        }
        carSections[carIndex].SetActive(true);
       
    }



}
