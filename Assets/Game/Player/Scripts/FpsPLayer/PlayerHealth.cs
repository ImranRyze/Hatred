using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHits = 3;
    private int _currentHits;

    [Header("Post Processing Reference")]
    [SerializeField] private Volume postProcessVolume;
    [SerializeField] private float maxVignetteIntensity = 0.5f;
    private Vignette _vignette;
    public AudioSource DamageSound;
    private void Awake()
    {
        _currentHits = maxHits;

        // In URP, we access settings using TryGet on the VolumeProfile
        if (postProcessVolume != null && postProcessVolume.profile != null)
        {
            postProcessVolume.profile.TryGet(out _vignette);
            if (_vignette != null)
            {
                _vignette.active = true;
                _vignette.intensity.value = 0f; // Start clean
            }
        }
    }

    public void TakeDamage(int damage)
    {
        DamageSound.Play();
        _currentHits -= damage;
        UpdateVignette();

        if (_currentHits <= 0)
        {
            RestartMap();
        }
    }

    private void UpdateVignette()
    {
        if (_vignette != null)
        {
            float damageTaken = (float)(maxHits - _currentHits);
            float percentage = damageTaken / (float)maxHits;

            _vignette.intensity.value = percentage * maxVignetteIntensity;
            _vignette.color.value = Color.red;
        }
    }

    private void RestartMap()
    {
        if (_vignette != null) _vignette.intensity.value = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Menu");
    }
}