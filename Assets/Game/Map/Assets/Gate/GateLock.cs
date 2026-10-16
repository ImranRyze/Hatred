using UnityEngine;

public class GateLock : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private GameObject objectToActivate;
    [SerializeField] private GameObject objectToDeactivate;
    [SerializeField] private GameObject monsterToActivate2;
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        // Activate the target object
        if (objectToActivate != null)
            objectToActivate.SetActive(true);

        // Activate the target object
        if (objectToDeactivate != null)
            objectToDeactivate.SetActive(false);


        if (monsterToActivate2 != null)
            monsterToActivate2.SetActive(true);
        // Play the audio clip at this position so it isn't cut off
        // when this GameObject is destroyed
        if (audioClip != null)
            AudioSource.PlayClipAtPoint(audioClip, transform.position);

        Destroy(gameObject);
    }
}