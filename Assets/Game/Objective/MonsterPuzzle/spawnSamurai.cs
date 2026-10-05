using UnityEngine;

public class spawnSamurai : MonoBehaviour
{
    [SerializeField] private GameObject monsterToActivate;
    [SerializeField] private string playerTag = "Player";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        // Activate the target object
        if (monsterToActivate != null)
            monsterToActivate.SetActive(true);


        Destroy(gameObject);
    }
}
