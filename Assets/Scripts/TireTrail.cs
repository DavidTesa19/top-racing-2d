using UnityEngine;
using UnityEngine.UI;

public class TireTrail : MonoBehaviour
{

    public TrailRenderer tireTrail;

    public bool onRoad;
    public bool onGrass;
    public bool onWood;
    public bool isEmitting;
    public bool frontWheelRotation;
    public float wheelRotationAngle;

    public float timeToSmokeActual;
    public float timeToSmokeStart = 2;

    public ParticleSystem dustParticleSystem;
    public ParticleSystem smokeParticleSystem;

    public float roadLoadCoefficient;
    public float surfaceFrictionCoefficient;
    [SerializeField][Range(0,50)] float smoothFactor = 20f;

    public CarPhysics2D carPhysics2D;
    public CarSurfacePhysics2D carSurfacePhysics2D;
    public SimulationController simulationController;
    public SceneController sceneController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        tireTrail = GetComponent<TrailRenderer>();
        tireTrail.emitting = false; 
        carPhysics2D = transform.parent.parent.GetComponent<CarPhysics2D>();
        carSurfacePhysics2D = transform.parent.parent.GetComponent<CarSurfacePhysics2D>();
        simulationController = FindAnyObjectByType<SimulationController>();
        sceneController = FindAnyObjectByType<SceneController>();

        if (sceneController != null)
        {
            roadLoadCoefficient = sceneController.roadRoadLoadCoefficient;
            surfaceFrictionCoefficient = sceneController.roadFriction;
        }
        else
        {
            roadLoadCoefficient = 0.015f;
            surfaceFrictionCoefficient = 1f;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(frontWheelRotation){
            WheelRotation();
            

        }
    }

    public void WheelSmoke(){

        if (carPhysics2D.driftApplied == true || carPhysics2D.lateralRatio > 0.1f)
        {
            tireTrail.emitting = true;
            smokeParticleSystem.Play();
            carPhysics2D.tireSqueekSFX.mute = false;
        }
        else
        {
            tireTrail.emitting = false;
            smokeParticleSystem.Stop();
            carPhysics2D.tireSqueekSFX.mute = true;
        }
        if (Mathf.Abs(carPhysics2D.steeringInput) == 1)
        {
            timeToSmokeActual += Time.fixedDeltaTime * carPhysics2D.steeringInput;
        }
        else
        {
            timeToSmokeActual = 0;
            
        }
    }

    public void WheelRotation(){
        float curr = transform.localEulerAngles.z;
        float targ = -wheelRotationAngle * Mathf.Pow(carPhysics2D.steeringPart.turnPowerDecreaseFactor, carPhysics2D.carVelocityKm/100/2) * carPhysics2D.steeringInput;
        float z    = Mathf.LerpAngle(curr, targ, smoothFactor * Time.deltaTime);
        transform.localEulerAngles = new Vector3(0, 0, z);
    }

    

    public void OnTriggerStay2D(Collider2D collider)
    {
        if (collider.tag == "Road")
        {
            if (dustParticleSystem != null)
            {

                dustParticleSystem.Stop();
            }
            carPhysics2D.dirtRoadSFX.mute = true;
            if (sceneController != null)
            {
                roadLoadCoefficient = sceneController.roadRoadLoadCoefficient;
                surfaceFrictionCoefficient = sceneController.roadFriction;
            }


            float smokeThreshold = simulationController != null ? simulationController.timeToSmokeStart : timeToSmokeStart;

            if (timeToSmokeActual > smokeThreshold || carPhysics2D.wheelTractionForce >= carPhysics2D.maxFrictionForce)
            {
                tireTrail.emitting = true;
            }
            else
            {

                tireTrail.emitting = false;
            }

            WheelSmoke();

        }

        if (collider.tag == "Ladder")
        {
            if(dustParticleSystem != null) {

                dustParticleSystem.Stop();
            }
            carPhysics2D.dirtRoadSFX.mute = true;
            if (sceneController != null)
            {
                roadLoadCoefficient = sceneController.woodRoadLoadCoefficient;
                surfaceFrictionCoefficient = sceneController.woodFriction;
            }
            tireTrail.emitting = false;
            if (dustParticleSystem != null)
            {

                dustParticleSystem.Stop();
            }

            isEmitting = false;
        }
    }

    public void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.tag == "Road" || collider.tag == "Ladder")
        {
            if (sceneController != null)
            {
                roadLoadCoefficient = sceneController.grassRoadLoadCoefficient;
                surfaceFrictionCoefficient = sceneController.grassFriction;
            }
            tireTrail.emitting = true;
            isEmitting = true;
            smokeParticleSystem.Stop();
            if (dustParticleSystem != null)
            {

                dustParticleSystem.Play();
            }
            carPhysics2D.dirtRoadSFX.mute = false;
        }
    }
}
