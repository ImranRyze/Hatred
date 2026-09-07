using UnityEngine;

public class LookItem : MonoBehaviour
{
    [Header("Settings")]
    public float interactDistance = 3f;      // how far the player can see the item
    public LayerMask pickupLayer;              // the layer your items are on
    public GameObject uiPrompt;             // drag your UI Text/Image here

    void Start()
    {
       
        // Start with the UI hidden
        if (uiPrompt != null)
            uiPrompt.SetActive(false);
    }

    void Update()
    {
        // Create a ray starting from the camera center moving forward
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Check if the ray hits anything on the specific Item Layer within distance
        if (Physics.Raycast(ray, out hit, interactDistance, pickupLayer))
        {
            // We hit an item! Show the UI
            if (uiPrompt != null)
                uiPrompt.SetActive(true);
        }
        else
        {
            // We are not looking at an item. Hide the UI
            if (uiPrompt != null)
                uiPrompt.SetActive(false);
        }
    }
}
