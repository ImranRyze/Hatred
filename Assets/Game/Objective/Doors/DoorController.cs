using UnityEngine;
using System.Collections;

public class DoorController : MonoBehaviour
{
    private Animator anim;
    private Collider doorCollider; // Reference to the collider
    private bool isOpen = false;
    public AudioSource opensound;
    public AudioSource closesound;

    [SerializeField] private string openParameter = "isOpen";


    void Start()
    {
        anim = GetComponent<Animator>();
        // Automatically find the collider on this object
        doorCollider = GetComponent<Collider>();
    }

    public void Interact()
    {
        if (!isOpen)
        {
            StartCoroutine(OpenAndClose());
        }
    }

    IEnumerator OpenAndClose()
    {
        isOpen = true;

        // 1. Open the door and DISABLE the collider
        anim.SetBool(openParameter, true);
        if (doorCollider != null) doorCollider.enabled = false;
        opensound.Play();
        Debug.Log("Door Open: Collider Disabled");

        // 2. Wait for 3 seconds
        yield return new WaitForSeconds(3f);
        closesound.Play();
        // 3. Close the door
        anim.SetBool(openParameter, false);

        yield return new WaitForSeconds(0.5f);

        // 4. Re-enable the collider
        if (doorCollider != null) doorCollider.enabled = true;
        isOpen = false;
        Debug.Log("Door Closed: Collider Enabled");
    }
}