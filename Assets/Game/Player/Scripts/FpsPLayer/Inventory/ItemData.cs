using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;          // For the UI slot
    public GameObject worldPrefab; // The physical object on the ground
    public GameObject viewPrefab;  // The version seen in player's hands
}
