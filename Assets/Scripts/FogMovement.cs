using UnityEngine;

public class FogMovement : MonoBehaviour
{

    public GameObject car;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (car != null)
        { 
            transform.position = car.transform.position;
        }
    }
}
