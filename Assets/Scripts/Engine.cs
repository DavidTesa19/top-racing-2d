using UnityEngine;

public class Engine : MonoBehaviour
{
    [Header("Engine")]
    public float maxNM;
    public float maxHP;
    public float minRPM;
    public float maxRPM;
    public AnimationCurve engineCurve;
    public float[] curveNm;
    public float[] curveRPM;

    public float staticEnginePower;
    public float staticEngineTorque;

    [Header("Engine Sound")]
    public AudioSource engineSound;
    public AudioSource engineSoundIdle;
    public float engineVolume = 0.5f;
    public float enginePitch = 0.5f;
    public float engineVolumeIncrease = 0.5f;
    public float enginePitchIncrease = 0.5f;
    public float engineStartVolumeMultiplier;
    public float engineStartPitchMultiplier;
    public float inactiveEngineSoundMultiplier;
    public float inactiveEngineSoundMultiplierInput;

    public bool idleActive = false;
    public float idleVolumeOffRPM = 1200;
    public float idleVolumeStart;

    [Header("Other")]
    public CarPhysics2D carPhysics2D;
    public SceneController sceneController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        sceneController = FindAnyObjectByType<SceneController>().GetComponent<SceneController>();
        SetEngineAudioValues();
    }

    void SetEngineAudioValues(){
        engineStartVolumeMultiplier = sceneController.engineStartVolumeMultiplier;
        engineStartPitchMultiplier = sceneController.engineStartPitchMultiplier;
        inactiveEngineSoundMultiplier = sceneController.inactiveEngineSoundMultiplier;
        inactiveEngineSoundMultiplierInput = sceneController.inactiveEngineSoundMultiplier;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        ApplyEngineForce();
        if (idleActive)
        {
            EngineIdleSound();
        }
    }

    void EngineIdleSound()
    {
        engineSoundIdle.volume = Mathf.Clamp01((idleVolumeOffRPM - carPhysics2D.actualEngineRPM) / (idleVolumeOffRPM-1000))*idleVolumeStart;
    }

    void ApplyEngineForce()
    {

        float accelerationTargetVolume = (engineStartVolumeMultiplier+(carPhysics2D.accelerationInput*(1-engineStartVolumeMultiplier)))*((engineVolume + (carPhysics2D.actualEngineRPM / maxRPM * engineVolumeIncrease)) * (1-inactiveEngineSoundMultiplierInput*(1-inactiveEngineSoundMultiplier)));
        float accelerationTargetVolume2 = engineStartVolumeMultiplier*((engineVolume + (carPhysics2D.actualEngineRPM / maxRPM * engineVolumeIncrease)) * (1-inactiveEngineSoundMultiplierInput*(1-inactiveEngineSoundMultiplier)));
        float accelerationTargetPitch = (engineStartPitchMultiplier+(carPhysics2D.accelerationInput*(1-engineStartPitchMultiplier)))*(enginePitch + (carPhysics2D.actualEngineRPM / maxRPM * enginePitchIncrease));
        float accelerationTargetPitch2 = engineStartPitchMultiplier*(enginePitch + (carPhysics2D.actualEngineRPM / maxRPM * enginePitchIncrease));

        if(carPhysics2D.accelerationInput >= 0) {
            if(engineSound.volume < accelerationTargetVolume) {

                engineSound.volume += 5f * Time.fixedDeltaTime;
            }
            if(engineSound.volume > accelerationTargetVolume) {

                engineSound.volume -= 5f * Time.fixedDeltaTime;
            }
            if(engineSound.pitch < accelerationTargetPitch) {

                engineSound.pitch += 2f * Time.fixedDeltaTime;
            }
            if(engineSound.pitch > accelerationTargetPitch) {

                engineSound.pitch -= 0.25f * Time.fixedDeltaTime;
            }
        }
        else {
            if(engineSound.volume < accelerationTargetVolume2) {

                engineSound.volume += 5f * Time.fixedDeltaTime;
            }
            if(engineSound.volume > accelerationTargetVolume2) {

                engineSound.volume -= 5f * Time.fixedDeltaTime;
            }
            if(engineSound.pitch < accelerationTargetPitch2) {

                engineSound.pitch += 2f * Time.fixedDeltaTime;
            }
            if(engineSound.pitch > accelerationTargetPitch2) {

                engineSound.pitch -= 0.25f * Time.fixedDeltaTime;
            }

        }
    }
}