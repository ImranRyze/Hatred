using NUnit.Framework.Internal.Execution;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;
[DefaultExecutionOrder(-10)]

public class PlayerInventory : MonoBehaviour
{
    [Header("Settings")]
    public Transform holdParent;     // A child of your Camera where items appear
    public float pickupRange;
    [SerializeField] private LayerMask pickupLayer;
    [SerializeField] private LayerMask InteractLayer;
    public Transform dropPoint;


    [Header("Inventory Data")]
    public ItemData[] slots = new ItemData[3]; // Max 3 items
    public int currentSlotIndex = 0;

    [Header("UI References")]
    public Image[] slotIcons;        // The 3 UI images for items
    public RectTransform selectionHighlight; // A UI frame that moves to the active slot
    public Vector3[] highlightPositions;     // X positions for the highlight

    private GameObject currentInHandItem;

    /// <summary>The ItemData currently equipped, or null if the active slot is empty.
    /// Used by SimpleController to check HoldInteractable.requiredItem.</summary>
    public ItemData CurrentItem => slots[currentSlotIndex];

    public AudioSource InventorySound;
    public AudioSource ItemDropSound;
    public AudioSource ItemPickUpSound;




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
        if (Input.GetKeyDown(KeyCode.Mouse0)) UseItem();

        // 2. Switching slots (1, 2, 3)
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchSlot(2);

        // 3. Dropping items (G)
        if (Input.GetKeyDown(KeyCode.G)) DropItem();
    }

    public void ConsumeCurrentItem()
    {
        slots[currentSlotIndex] = null;
        if (currentInHandItem != null) Destroy(currentInHandItem);
        UpdateUI();
    }

    void PickupItem()
    {
        
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange, pickupLayer))
        {
            

            // --- NEW CODE START ---
            // 1. Check if we are looking at the Puzzle Frame


            // 2. Existing Pickup Logic
            ItemPickup pickup = hit.transform.GetComponent<ItemPickup>();
            if (pickup != null)
            {
                ItemPickUpSound.Play();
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

    void UseItem()
    {

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange, InteractLayer))
        {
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
            MatchPuzzle match = hit.transform.GetComponent<MatchPuzzle>();
            if (match != null)
            {
                ItemData currentlyHeld = slots[currentSlotIndex];
                if (currentlyHeld != null)
                {
                    bool success = match.TryPlaceCube(currentlyHeld);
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
            BadendingLock BadKey = hit.transform.GetComponent<BadendingLock>();
            if (BadKey != null)
            {
                ItemData currentlyHeld = slots[currentSlotIndex];
                if (currentlyHeld != null)
                {
                    bool success = BadKey.TryPlaceCube(currentlyHeld);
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
            LockedDoorSystem key = hit.transform.GetComponent<LockedDoorSystem>();
            if (key != null)
            {
                ItemData currentlyHeld = slots[currentSlotIndex];
                if (currentlyHeld != null)
                {
                    bool success = key.TryPlaceCube(currentlyHeld);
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
            InventorySound.Play();
            currentInHandItem = Instantiate(slots[index].viewPrefab, holdParent);
            currentInHandItem.transform.localPosition = Vector3.zero;
            currentInHandItem.transform.localRotation = Quaternion.identity;
        }
    }

    void DropItem()
    {
        
        // 1. Safety check: If the current slot is empty, do nothing
        if (slots[currentSlotIndex] == null) return;

        // 2. Use the drop point's position directly
        Vector3 spawnPos = dropPoint.position;

        // 3. Spawn the world version of the item
        Instantiate(slots[currentSlotIndex].worldPrefab, spawnPos, Quaternion.identity);

        // 4. Clear the data from the inventory
        slots[currentSlotIndex] = null;

        // 5. Destroy the object currently visible in the player's hand
        if (currentInHandItem != null) 
            ItemDropSound.Play();
            Destroy(currentInHandItem);

        // 6. Refresh the UI to hide the icon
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