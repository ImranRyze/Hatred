using UnityEngine;


public class IgnorePlayerCollision : MonoBehaviour
{
    void Start()
    {
        // Find the player object by tag
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            // Get the colliders for both the item and the player
            Collider itemCollider = GetComponent<Collider>();
            Collider playerCollider = player.GetComponent<Collider>();

            // Tell Unity to ignore collisions between these two specific colliders
            if (itemCollider != null && playerCollider != null)
            {
                Physics.IgnoreCollision(itemCollider, playerCollider);
                
            }
        }
    }
}