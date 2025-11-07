using UnityEngine;

public class CarStatsTimer2D : MonoBehaviour
{
    [Header("Acceleration")]
    public float acc0To60;
    public float acc0To100;
    public float acc0To160;
    public float acc0To200;

    [Header("Automobile Catalog Reference")]
    public float claimed0To60;
    public float claimed0To100;
    public float claimed0To160;
    public float claimed0To200;

    [Header("Acceleration Difference")]
    public float diff0To60;
    public float diff0To100;
    public float diff0To160;
    public float diff0To200;

    [Header("Time")]
    public float timePassed;

    public bool bool60;
    public bool bool100;
    public bool bool160;
    public bool bool200;

    CarPhysics2D carPhysics2D;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        carPhysics2D = GetComponent<CarPhysics2D>();

        claimed0To60 = carPhysics2D.claimed0To60;
        claimed0To100 = carPhysics2D.claimed0To100;
        claimed0To160 = carPhysics2D.claimed0To160;
        claimed0To200 = carPhysics2D.claimed0To200;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        timePassed += Time.fixedDeltaTime;

        if (carPhysics2D.carVelocityKm >= 60 && !bool60){
            acc0To60 = timePassed;
            bool60 = true;
            diff0To60 = acc0To60 - claimed0To60;
        }
        if (carPhysics2D.carVelocityKm >= 100 && !bool100){
            acc0To100 = timePassed;
            bool100 = true;
            diff0To100 = acc0To100 - claimed0To100;
        }
        if (carPhysics2D.carVelocityKm >= 160 && !bool160){
            acc0To160 = timePassed;
            bool160 = true;
            diff0To160 = acc0To160 - claimed0To160;
        }
        if (carPhysics2D.carVelocityKm >= 200 && !bool200){
            acc0To200 = timePassed;
            bool200 = true;
            diff0To200 = acc0To200 - claimed0To200;
        }
    }
}
