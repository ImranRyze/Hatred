using UnityEngine;

public class MirrorInteraction : MonoBehaviour
{
    public Animator mirrorAnimator;
    public GameObject objectToActivate; // The object hidden in your scene
    public string triggerParameterName = "Start"; // Match this in Animator

    private bool hasInteracted = false;

    // This is what your Raycast calls
    public void Interact()
    {
        Debug.Log ("interacted");
        if (!hasInteracted)
        {
            if (mirrorAnimator != null)
            {
                mirrorAnimator.SetTrigger(triggerParameterName);
                hasInteracted = true;
            }
            else
            {
                Debug.LogError("Animator not assigned on " + gameObject.name);
            }
        }
    }

    // This is called by the Animation Event at the end of the clip
    public void ActivateMirrorObject()
    {
        if (objectToActivate != null)
        {
            objectToActivate.SetActive(true);
            Debug.Log("Object Activated via Animation Event!");
        }
    }
}