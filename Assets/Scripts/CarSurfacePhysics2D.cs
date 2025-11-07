using UnityEngine;

public class CarSurfacePhysics2D : MonoBehaviour
{
    [Header("Traction")]
    public float roadFriction;
    public float grassFriction;
    public float woodFriction;

    [Header("Drift")]
    public float roadDriftFactor;
    public float grassDriftFactor;
    public float woodDriftFactor;

    CarPhysics2D carPhysics2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        carPhysics2D = GetComponent<CarPhysics2D>();  
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
