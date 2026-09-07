using NUnit.Framework.Internal.Execution;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    [Header("Settings")]
    public Transform holdParent;     // A child of your Camera where items appear
    public float pickupRange;
    [SerializeField] private LayerMask pickupLayer;
   

    [Header("Inventory Data")]
    public ItemData[] slots = new ItemData[3]; // Max 3 items
    public int currentSlotIndex = 0;

    [Header("UI References")]
    public Image[] slotIcons;        // The 3 UI images for items
    public RectTransform selectionHighlight; // A UI frame that moves to the active slot
    public Vector3[] highlightPositions;     // X positions for the highlight

    private GameObject currentInHandItem;


    private void Start()
    {
        if (slots == null)
        {
            Debug.Log("no slots made");
        }

        
        
        
    }
    void Update()
    {
        // 1. Picking up items (E)
        if (Input.GetKeyDown(KeyCode.E)) PickupItem();

        // 2. Switching slots (1, 2, 3)
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchSlot(2);

        // 3. Dropping items (G)
        if (Input.GetKeyDown(KeyCode.G)) DropItem();
    }

    void PickupItem()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange, pickupLayer))
        {
            // --- NEW CODE START ---
            // 1. Check if we are looking at the Puzzle Frame
            PuzzleFrame frame = hit.transform.GetComponent<PuzzleFrame>();
            if (frame != null)
            {
                // Try to place the item currently in our hand
                ItemData currentlyHeld = slots[currentSlotIndex];
                if (currentlyHeld != null)
                {
                    bool success = frame.TryPlaceCube(currentlyHeld);
                    if (success)
                    {
                        // Remove item from inventory if placement worked
                        slots[currentSlotIndex] = null;
                        if (currentInHandItem != null) Destroy(currentInHandItem);
                        UpdateUI();
                        return; // Exit so we don't try to "pickup" the frame
                    }
                }
            }
            // --- NEW CODE END ---

            // 2. Existing Pickup Logic
            ItemPickup pickup = hit.transform.GetComponent<ItemPickup>();
            if (pickup != null)
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i] == null)
                    {
                        slots[i] = pickup.itemData;
                        UpdateUI();
                        Destroy(hit.transform.gameObject);
                        if (i == currentSlotIndex) EquipItem(i);
                        return;
                    }
                }
            }
        }
    }


    void SwitchSlot(int index)
    {
        currentSlotIndex = index;
        UpdateUI();
        EquipItem(index);
    }

    void EquipItem(int index)
    {
        // Destroy old item in hand
        if (currentInHandItem != null) Destroy(currentInHandItem);

        // Spawn new viewmodel item
        if (slots[index] != null)
        {
            currentInHandItem = Instantiate(slots[index].viewPrefab, holdParent);
            currentInHandItem.transform.localPosition = Vector3.zero;
            currentInHandItem.transform.localRotation = Quaternion.identity;
        }
    }

    void DropItem()
    {
        // 1. Safety check: If the current slot is empty, do nothing
        if (slots[currentSlotIndex] == null) return;

        // 2. Set the default drop distance (how far in front of the player)
        float dropDistance = 1.2f;

        // This is where we WANT to drop the item if the path is clear
        Vector3 spawnPos = transform.position + (transform.forward * dropDistance);

        // 3. Raycast check: Start at camera and look forward
        // We use Camera.main so the ray matches exactly where the player is looking
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        // Does the ray hit a wall/floor before reaching the drop distance?
        if (Physics.Raycast(ray, out hit, dropDistance))
        {
            // If it hits a wall, spawn the item at the hit point.
            // We add (hit.normal * 0.2f) to push it slightly away from the wall 
            // so the item's collider doesn't overlap with the wall's collider.
            spawnPos = hit.point + (hit.normal * 0.2f);
        }

        // 4. Spawn the world version of the item
        Instantiate(slots[currentSlotIndex].worldPrefab, spawnPos, Quaternion.identity);

        // 5. Clear the data from the inventory
        slots[currentSlotIndex] = null;

        // 6. Destroy the object currently visible in the player's hand
        if (currentInHandItem != null) Destroy(currentInHandItem);

        // 7. Refresh the UI to hide the icon
        UpdateUI();
    }

    void UpdateUI()
    {
        // Update Icons
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                slotIcons[i].sprite = slots[i].icon;
                slotIcons[i].enabled = true;
            }
            else
            {
                slotIcons[i].enabled = false;
            }
        }

        // Move Highlight (assuming horizontal UI)
        selectionHighlight.localPosition = highlightPositions[currentSlotIndex];
    }
}