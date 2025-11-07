using UnityEngine;
using System.Collections;

public class PedestrianMovement : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 2f;
    public Animator animator;

    private int currentIndex = 0;
    public bool isFalling = false;
    public bool screamed = false;
    public bool screamed2 = false;

    public AudioSource audioSource;

    public PedestrianAudioScriptableObject pedestrianScript;

    void Awake()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (isFalling || waypoints.Length == 0) return;

        Vector3 target = waypoints[currentIndex].position;
        Vector3 direction = (target - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, target);

        if (distance > 0.1f)
        {
            transform.position += direction * speed * Time.deltaTime;
            transform.right = direction; // Rotate towards direction (top-down)
            animator.SetBool("IsWalking", true);
        }
        else
        {
            currentIndex++;
            if (currentIndex >= waypoints.Length)
            {
                animator.SetBool("IsWalking", false);
                enabled = false; // stop moving
            }
        }
    }


    void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.CompareTag("Car") && !isFalling && !screamed)
        {
            isFalling = true;
            animator.SetBool("IsWalking", false);
            animator.SetBool("Fall", true);

            int randomHit = Random.Range(0, pedestrianScript.hitAudioClip.Length);
            int randomScream = Random.Range(0, pedestrianScript.screamAudioClip.Length);

            audioSource.PlayOneShot(pedestrianScript.hitAudioClip[randomHit]);
            audioSource.PlayOneShot(pedestrianScript.screamAudioClip[randomScream]);
            StartCoroutine(playSoundWithDelay(0.5f));
            
        }
    }


    IEnumerator playSoundWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        int randomDelayed = Random.Range(0, pedestrianScript.delayedAudioClip.Length);
        audioSource.PlayOneShot(pedestrianScript.delayedAudioClip[randomDelayed], 1f);
    }

    // then elsewhere when you want to invoke it:

    void someOtherMethodInAMonoBehaviour()
    {
        
    }

    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        Gizmos.color = Color.green;

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }

        Gizmos.color = Color.red;
        foreach (Transform point in waypoints)
        {
            if (point != null)
                Gizmos.DrawSphere(point.position, 0.1f);
        }
    }
}
