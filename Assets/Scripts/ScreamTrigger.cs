using UnityEngine;

public class ScreamTrigger : MonoBehaviour
{

    public AudioSource audioSource;

    public PedestrianMovement pedestrianMovement;

    public PedestrianAudioScriptableObject pedestrianScript;

    public bool screamed = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        pedestrianMovement = pedestrianMovement.GetComponent<PedestrianMovement>();

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Car") && !pedestrianMovement.isFalling && !screamed)
        {
            int randomFear = Random.Range(0, pedestrianScript.fearAudioClip.Length);
            audioSource.PlayOneShot(pedestrianScript.fearAudioClip[randomFear]);
            screamed = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Car") && !pedestrianMovement.isFalling && screamed)
        {
            screamed = false;
        }
    }
}
