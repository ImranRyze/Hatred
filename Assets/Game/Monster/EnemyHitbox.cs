using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int damage = 1;

    [Header("Shake Settings (Nun Massacre Style)")]
    [SerializeField] private float shakeDuration = 0.15f;
    [SerializeField] private float shakeMagnitude = 0.3f;

    private CameraShake _cameraShake;

    private void Awake()
    {
        // Find the camera shake script on the main camera
        if (Camera.main != null)
        {
            _cameraShake = Camera.main.GetComponent<CameraShake>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only trigger if the object hit is the Player
        if (other.CompareTag("Player"))
        {
            // 1. Deal Damage
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }

            // 2. Shake the Camera (Only happens because we actually hit!)
            if (_cameraShake != null)
            {
                _cameraShake.Shake(shakeDuration, shakeMagnitude);
            }

            Debug.Log("Bite Connected! Shaking Camera.");

            // 3. Disable this hitbox immediately so it doesn't hit the player 
            // multiple times in a single animation frame.
            gameObject.SetActive(false);
        }
    }
}
