using UnityEngine;

[CreateAssetMenu(fileName = "PedestrianAudioScriptableObject", menuName = "Scriptable Objects/PedestrianAudioScriptableObject")]
public class PedestrianAudioScriptableObject : ScriptableObject
{
    public AudioClip[] fearAudioClip;
    public AudioClip[] hitAudioClip;
    public AudioClip[] screamAudioClip;
    public AudioClip[] delayedAudioClip;

    public AudioClip[] crashAudioClip;
}
