using UnityEngine;

public class LockedDoorSystem : MonoBehaviour
{
    private Collider lockdoorCollider;
    [System.Serializable]
    public class KeySlot
    {
        public string KeyItemName;      // The name of the ItemData required
        public GameObject visualCube;    // The cube model inside the frame (initially disabled)
        public bool isPlaced = false;
    }

    [Header("Puzzle Settings")]
    public KeySlot[] slots = new KeySlot[1];
    public int cubesPlaced = 0;

    [Header("End Events")]

    public Animator matchAnimator;       // Drag the Animator you want to play
    public string animationTrigger = "Start";

    void Start()
    {
        
        lockdoorCollider = GetComponent<Collider>();

    }

    // This function will be called by your PlayerInventory script
    public bool TryPlaceCube(ItemData heldItem)
    {
        if (heldItem == null) return false;

        for (int i = 0; i < slots.Length; i++)
        {
            // Check if this slot matches the item in your hand AND isn't already filled
            if (!slots[i].isPlaced && slots[i].KeyItemName == heldItem.name)
            {
                PlaceCube(i);
                return true; // Return true so inventory knows to remove the item
            }
        }

        Debug.Log("This cube doesn't fit here or is already placed!");
        return false;
    }

    private void PlaceCube(int index)
    {
        slots[index].isPlaced = true;
        slots[index].visualCube.SetActive(true); // Show the cube in the frame
        cubesPlaced++;

        Debug.Log($"Placed cube {cubesPlaced}/7");

        if (cubesPlaced >= 1)
        {
            FinishPuzzle();
        }
    }

    private void FinishPuzzle()
    {
        Debug.Log("Puzzle Complete!");


        // Start Animation
        if (matchAnimator != null)
            matchAnimator.SetTrigger(animationTrigger);
        if (lockdoorCollider != null) lockdoorCollider.enabled = false;
    }
}