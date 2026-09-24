using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Put this on an empty GameObject in your scene (e.g. "PatternManager").
/// Define the correct press order in the Inspector via correctPattern
/// (use the same IDs you assigned to each PatternButton).
/// Entering the pattern in reverse triggers a separate "reverse" outcome.
/// </summary>
public class SculpturePuzzleManager : MonoBehaviour
{
    public static SculpturePuzzleManager Instancee { get; private set; }

    [Header("Pattern Setup")]
    [Tooltip("The correct order of button IDs, e.g. 2, 0, 4, 1, 3")]
    public List<int> correctPattern = new List<int> { 2, 0, 4, 1, 3 };

    [Header("On Success (Forward)")]
    [Tooltip("Animator that will be told to play once the pattern is correct")]
    public Animator targetAnimator;
    [Tooltip("Name of the trigger parameter on the Animator")]
    public string animationTrigger = "Activate";
    [Tooltip("GameObject to SetActive(true) once the pattern is correct")]
    public GameObject objectToActivate;

    [Header("On Success (Reverse)")]
    [Tooltip("Animator triggered when the pattern is entered in reverse order")]
    public Animator reverseAnimator;
    [Tooltip("Name of the trigger parameter on the reverse Animator")]
    public string reverseAnimationTrigger = "ActivateReverse";
    [Tooltip("GameObject to SetActive(true) once the reverse pattern is correct")]
    public GameObject reverseObjectToActivate;

    [Header("Behaviour")]
    [Tooltip("Seconds of inactivity before the current attempt resets")]
    public float resetDelay = 1.5f;
    [Tooltip("If true, a wrong press instantly resets progress")]
    public bool resetOnWrongPress = true;

    [Header("Sounds")]
    [Tooltip("AudioSource used to play the sounds below. If left empty, one is added automatically.")]
    public AudioSource audioSource;
    [Tooltip("Played when the full pattern is entered correctly (forward or reverse)")]
    public AudioClip correctSound;
    [Tooltip("Played whenever progress resets (wrong press or timeout)")]
    public AudioClip resetSound;

    public delegate void PatternEvent();
    public event PatternEvent OnPatternCorrect;
    public event PatternEvent OnPatternReverseCorrect;
    public event PatternEvent OnPatternFailed;

    private List<int> correctPatternReversed;

    private readonly List<int> currentInput = new List<int>();
    private Coroutine resetRoutine;
    private bool solved = false;

    private void Awake()
    {
        // Simple singleton so buttons can find this manager easily
        if (Instancee != null && Instancee != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancee = this;

        // Precompute the reversed sequence once
        correctPatternReversed = new List<int>(correctPattern);
        correctPatternReversed.Reverse();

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

    public void RegisterPresss(int SculpbuttonId, SculpturePatternButton source)
    {
        if (solved) return; // ignore input once puzzle is already solved

        int nextIndex = currentInput.Count;

        bool matchesForward = nextIndex < correctPattern.Count &&
                               correctPattern[nextIndex] == SculpbuttonId;
        bool matchesReverse = nextIndex < correctPatternReversed.Count &&
                               correctPatternReversed[nextIndex] == SculpbuttonId;

        // A press only counts as "correct so far" if it keeps at least one
        // of the two sequences (forward or reverse) alive.
        if (matchesForward || matchesReverse)
        {
            currentInput.Add(SculpbuttonId);
            source?.ShowFeedback(true);

            RestartResetTimer();

            // Only declare a winner once the input stops being ambiguous,
            // i.e. it no longer matches the other sequence.
            if (currentInput.Count == correctPattern.Count && matchesForward)
            {
                Solve(forward: true);
            }
            else if (currentInput.Count == correctPatternReversed.Count && matchesReverse)
            {
                Solve(forward: false);
            }
        }
        else
        {
            source?.ShowFeedback(false);
            OnPatternFailed?.Invoke();

            if (resetOnWrongPress)
            {
                ResetProgresss();
            }
        }
    }

    private void Solve(bool forward)
    {
        solved = true;

        if (resetRoutine != null) StopCoroutine(resetRoutine);

        PlaySound(correctSound);

        if (forward)
        {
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
        else
        {
            if (reverseAnimator != null && !string.IsNullOrEmpty(reverseAnimationTrigger))
            {
                reverseAnimator.SetTrigger(reverseAnimationTrigger);
            }

            if (reverseObjectToActivate != null)
            {
                reverseObjectToActivate.SetActive(true);
            }

            OnPatternReverseCorrect?.Invoke();
        }
    }

    public void ResetProgresss()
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