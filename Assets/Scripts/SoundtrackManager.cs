using UnityEngine;

public class SoundtrackManager : MonoBehaviour
{
    public AudioClip[] soundtrackList;
    public int soundtrackIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        soundtrackIndex = Random.Range(0, soundtrackList.Length);
        var audioSource = gameObject.GetComponent<AudioSource>();

        audioSource.resource = soundtrackList[soundtrackIndex];
        audioSource.Play();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
