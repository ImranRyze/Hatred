using UnityEngine;

public class HealingItem : MonoBehaviour
{
    [SerializeField] private AudioClip healSound; // optional

    private PlayerHealth health;
    private PlayerInventory inventory;
    private bool used;

    private void Start()
    {
        health = FindFirstObjectByType<PlayerHealth>();
        inventory = FindFirstObjectByType<PlayerInventory>();
    }

    private void Update()
    {
        if (used) return;

        if (Input.GetMouseButtonDown(0))
        {
            // Don't waste the item if already at full health
            if (health.IsFullHealth) return;

            used = true;
            health.FullHeal();

            if (healSound != null)
                AudioSource.PlayClipAtPoint(healSound, Camera.main.transform.position);

            inventory.ConsumeCurrentItem();
        }
    }
}