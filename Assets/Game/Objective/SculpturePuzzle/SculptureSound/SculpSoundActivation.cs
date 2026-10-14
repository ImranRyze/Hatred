using UnityEngine;

public class SculpSoundActivation : MonoBehaviour
{
    public AudioSource SoundPuzzle;
    public Animation leverActivate;


    public void SoundSculpture()
    {
        leverActivate.Play();
        SoundPuzzle.Play();
    }
}
