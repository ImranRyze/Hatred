using UnityEngine;
using TMPro;

public class LookTextDisplay : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private TMP_Text textObject;      // the text on your canvas
    [SerializeField] private float lookDistance = 4f;
    [SerializeField] private LayerMask hitMask = ~0;   // everything by default

    private TextIndicator current;

    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        textObject.gameObject.SetActive(false);
    }

    void Update()
    {
        TextIndicator found = null;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, lookDistance, hitMask, QueryTriggerInteraction.Ignore))
        {
            // InParent so it still works when the collider is on a child object
            found = hit.collider.GetComponentInParent<TextIndicator>();
        }

        if (found == current) return; // nothing changed
        current = found;

        if (current != null)
        {
            textObject.text = current.lookText;
            textObject.gameObject.SetActive(true);
        }
        else
        {
            textObject.gameObject.SetActive(false);
        }
    }
}