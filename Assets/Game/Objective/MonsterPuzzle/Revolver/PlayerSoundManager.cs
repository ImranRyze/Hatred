using UnityEngine;

public class PlayerSoundManager : MonoBehaviour
{
    public AudioSource footstepSound, sprintSound;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
            footstepSound.enabled = false;
            sprintSound.enabled = true;
            }
            else
            {
                footstepSound.enabled = true;
                sprintSound.enabled = false;

            }
            
        }
        else
        {
            footstepSound.enabled = false;
            sprintSound.enabled = false;
        }
    }
}
