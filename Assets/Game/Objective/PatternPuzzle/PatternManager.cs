using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Put this on an empty GameObject in your scene (e.g. "PatternManager").
/// Define the correct press order in the Inspector via correctPattern
/// (use the same IDs you assigned to each PatternButton).
/// </summary>
public class PatternManager : MonoBehaviour
{
    public static PatternManager Instance { get; private set; }

    [Header("Pattern Setup")]
    [Tooltip("The correct order of button IDs, e.g. 2, 0, 4, 1, 3")]
    public List<int> correctPattern = new List<int> { 2, 0, 4, 1, 3 };

    [Header("On Success")]
    [Tooltip("Animator that will be told to play once the pattern is correct")]
    public Animator targetAnimator;
    [Tooltip("Name of the trigger parameter on the Animator")]
    public string animationTrigger = "Activate";
    [Tooltip("GameObject to SetActive(true) once the pattern is correct")]
    public GameObject objectToActivate;

    [Header("Behaviour")]
    [Tooltip("Seconds of inactivity before the current attempt resets")]
    public float resetDelay = 1.5f;
    [Tooltip("If true, a wrong press instantly resets progress")]
    public bool resetOnWrongPress = true;

    [Header("Sounds")]
    [Tooltip("AudioSource used to play the sounds below. If left empty, one is added automatically.")]
    public AudioSource audioSource;
    [Tooltip("Played when the full pattern is entered correctly")]
    public AudioClip correctSound;
    [Tooltip("Played whenever progress resets (wrong press or timeout)")]
    public AudioClip resetSound;

    public delegate void PatternEvent();
    public event PatternEvent OnPatternCorrect;
    public event PatternEvent OnPatternFailed;

    private readonly List<int> currentInput = new List<int>();
    private Coroutine resetRoutine;
    private bool solved = false;

    

    private void Awake()
    {
        // Simple singleton so buttons can find this manager easily
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Make sure we have an AudioSource to play clips from
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource.playOnAwake = false;
    }

    public void RegisterPress(int buttonId, PatternButton source)
    {
        if (solved) return; // ignore input once puzzle is already solved

        int nextIndex = currentInput.Count;
        bool isCorrectSoFar = nextIndex < correctPattern.Count &&
                               correctPattern[nextIndex] == buttonId;

        if (isCorrectSoFar)
        {
            currentInput.Add(buttonId);
            source?.ShowFeedback(true);

            RestartResetTimer();

            if (currentInput.Count == correctPattern.Count)
            {
                Solve();
            }
        }
        else
        {
            source?.ShowFeedback(false);
            OnPatternFailed?.Invoke();

            if (resetOnWrongPress)
            {
                ResetProgress();
            }
        }
    }

    private void Solve()
    {
        solved = true;

        if (resetRoutine != null) StopCoroutine(resetRoutine);

        PlaySound(correctSound);

        if (targetAnimator != null && !string.IsNullOrEmpty(animationTrigger))
        {
            targetAnimator.SetTrigger(animationTrigger);
        }

        if (objectToActivate != null)
        {
            objectToActivate.SetActive(true);
        }

        OnPatternCorrect?.Invoke();
    }

    public void ResetProgress()
    {
        if (currentInput.Count > 0)
        {
            PlaySound(resetSound);
        }
        currentInput.Clear();
        if (resetRoutine != null) StopCoroutine(resetRoutine);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void RestartResetTimer()
    {
        if (resetRoutine != null) StopCoroutine(resetRoutine);
        resetRoutine = StartCoroutine(ResetAfterDelay());
    }

    private IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(resetDelay);
        if (currentInput.Count > 0)
        {
            PlaySound(resetSound);
        }
        currentInput.Clear();
    }
}