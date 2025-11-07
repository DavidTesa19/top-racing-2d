using UnityEngine;

public class ShaderGraphUpdate : MonoBehaviour
{

    public Material material;
    public GameObject car;
    public GameObject carLight;
    public SpriteRenderer carSpriteMaterial;

    public float normalMapStrength;
    public float normalMapStrength2;

    public Vector3 carPos;
    public Vector3 carPosLight;
    public float carLightMultiplier;
    public float carLightMultiplier2;
    public Vector3 posDiff;
    public Vector3 posDiffLight;
    
    public float shaderLightHeight;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        carSpriteMaterial = car.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        carPos = car.transform.position;
        carPosLight = carLight.transform.position;
        posDiff = carPosLight - carPos;

        posDiffLight = new Vector3(posDiff.x, -posDiff.y, shaderLightHeight);

        carSpriteMaterial.material.SetVector("_LightDirection", posDiffLight*carLightMultiplier);
        carSpriteMaterial.material.SetVector("_LightDirection_2", posDiffLight * carLightMultiplier2);
        carSpriteMaterial.material.SetFloat("_NormalStrength", normalMapStrength);
        carSpriteMaterial.material.SetFloat("_NormalStrength_2", normalMapStrength2);
    }
}
