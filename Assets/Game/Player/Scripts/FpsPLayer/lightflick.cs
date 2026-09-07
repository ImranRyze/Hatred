using UnityEngine;

public class lightflick : MonoBehaviour
{
    private Light _light;
    public float minIntensity = 2f;
    public float maxIntensity = 3.5f;

    void Start() { _light = GetComponent<Light>(); }

    void Update()
    {
        // Creates a rapid, jagged flicker typical of a flame
        _light.intensity = Mathf.Lerp(_light.intensity, Random.Range(minIntensity, maxIntensity), Time.deltaTime * 15);
    }
}

