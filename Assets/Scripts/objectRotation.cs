using UnityEngine;

public class objectRotation : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0f, 90f, 0f); // degrees per second

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }   
}
