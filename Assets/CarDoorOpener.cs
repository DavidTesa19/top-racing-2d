using UnityEngine;

public class CarDoorOpener : MonoBehaviour
{

    public Transform door;
    public Vector3 closedRotation = new Vector3(0, 0, 0);
    public Vector3 openRotation = new Vector3(0, 70, 0);
    public float openSpeed = 2f;
    public AudioClip openClip;
    public AudioClip closeClip;

    private AudioSource doorAudio;
    private bool isOpen = false;
    private Quaternion targetRotation;
    private bool wasMoving = false;

    void Start()
    {
        doorAudio = door.GetComponent<AudioSource>();
        targetRotation = Quaternion.Euler(closedRotation);
    }

    void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.O) && Quaternion.Angle(door.localRotation, targetRotation) < 0.5f)
        {
            isOpen = !isOpen;
            targetRotation = Quaternion.Euler(isOpen ? openRotation : closedRotation);

            if (isOpen && openClip != null)
            {
                doorAudio.clip = openClip;
                doorAudio.Play();
            }

            wasMoving = true;
        }

        door.localRotation = Quaternion.RotateTowards(door.localRotation, targetRotation, openSpeed * Time.deltaTime);

        // Check if rotation is done and door was moving
        if (wasMoving && Quaternion.Angle(door.localRotation, targetRotation) < 0.5f)
        {
            wasMoving = false;

            if (!isOpen && closeClip != null)
            {
                doorAudio.clip = closeClip;
                doorAudio.Play();
            }
        }
    }
}
