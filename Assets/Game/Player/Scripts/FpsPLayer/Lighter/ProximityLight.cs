using UnityEngine;
public class ProximityLight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform monster;
    [SerializeField] private Light lightSource;
    [Header("Distance Settings")]
    [SerializeField] private float maxDistance = 20f; // beyond this, light stays steady on
    [SerializeField] private float minDistance = 2f;  // at this distance, fastest toggling
    [Header("Toggle Speed Settings")]
    [SerializeField] private float minToggleInterval = 0.5f; // time between toggles when far away
    [SerializeField] private float maxToggleInterval = 0.05f; // time between toggles when close (smaller = faster)
    [Header("Behavior")]
    [SerializeField] private bool steadyWhenOutOfRange = true; // if false, light stays off when monster is far
    private float timer;
    private bool lightOn = true;
    void Start()
    {
        if (lightSource == null)
            lightSource = GetComponent<Light>();
    }
    void Update()
    {
        if (monster == null || lightSource == null) return;
        float distance = Vector3.Distance(transform.position, monster.position);
        // Outside max range: keep light steady (on or off, your choice)
        if (distance >= maxDistance)
        {
            lightSource.enabled = steadyWhenOutOfRange;
            timer = 0f;
            lightOn = true;
            return;
        }
        // Map distance to a toggle interval (closer = smaller interval = faster toggling)
        float proximity01 = 1f - Mathf.InverseLerp(minDistance, maxDistance, distance);
        float toggleInterval = Mathf.Lerp(minToggleInterval, maxToggleInterval, proximity01);
        // Count down and flip the light when the timer runs out
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            lightOn = !lightOn;
            lightSource.enabled = lightOn;
            timer = toggleInterval;
        }
    }
}