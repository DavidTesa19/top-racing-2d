using UnityEngine;
using UnityEngine.UI;

public class SpeedometerFill : MonoBehaviour
{
    public CarPhysics2D carPhysics2D;

    public Slider fillSlider;

    public float minFillValue;
    public float maxFillValue;
    public float actualFillValue;

    public float fillAmount;
    public float fillMultiplier;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        carPhysics2D = carPhysics2D.GetComponent<CarPhysics2D>();
        fillAmount = maxFillValue - minFillValue;
        fillMultiplier = carPhysics2D.enginePart.maxRPM - carPhysics2D.enginePart.minRPM;
    }

    // Update is called once per frame
    void Update()
    {
        actualFillValue = fillAmount * ((carPhysics2D.actualEngineRPM -1000)/fillMultiplier);
        fillSlider.value = actualFillValue + minFillValue;
        
    }
}
