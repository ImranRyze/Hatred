using UnityEngine;
using System.Collections;
public class DrawerChestNone : MonoBehaviour
{
    private Animator anim;
    private Collider doorCollider;
    private bool OpenDrawer = false;
    public AudioSource OpenDrawerSound;

    [SerializeField] private string openParameter = "OpenDrawer";

    void Start()
    {
        anim = GetComponent<Animator>();
        doorCollider = GetComponent<Collider>();

    }

    public void Interact()
    {
        if (!OpenDrawer)
        {
            StartCoroutine(OpenAndClose());
        }
    }

    IEnumerator OpenAndClose()
    {
        OpenDrawer = true;
        OpenDrawerSound.Play();
        // 1. Open the door and DISABLE the collider
        anim.SetBool(openParameter, true);
       if (doorCollider != null) doorCollider.enabled = false;
        Debug.Log("Door Open: Collider Disabled");

        // 2. Wait for 3 seconds
        yield return new WaitForSeconds(3f);

        // 3. Close the door
        anim.SetBool(openParameter, false);
 
        yield return new WaitForSeconds(0.5f);

        // 4. Re-enable the collider
        if (doorCollider != null) doorCollider.enabled = true;

        OpenDrawer = false;
        Debug.Log("Door Closed: Collider Enabled");
    }
}
