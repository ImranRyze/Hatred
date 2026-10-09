using UnityEngine;
using UnityEngine.Playables;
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

    [Header("Death Cutscene")]
    [SerializeField] private PlayableDirector GameOver;

    public bool IsFullHealth => _currentHits >= maxHits;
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
    public void FullHeal()
    {
        if (_currentHits <= 0) return; // already dead, don't revive

        _currentHits = maxHits;
        UpdateVignette(); // vignette goes back to 0
    }

    public void TakeDamage(int damage)
    {
        DamageSound.Play();
        _currentHits -= damage;
        UpdateVignette();

        if (_currentHits <= 0)
        {
            GameOver.Play();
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
}

