using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
/// <summary>
/// Attach this to each of the 5 pressable objects in your scene.
/// This script does NOT detect input itself — call ReportPress() from
/// whatever triggers an interaction (a raycast interact system, a UI
/// Button's OnClick, etc).
/// </summary>
public class SculpturePatternButton : MonoBehaviour
{
    [Tooltip("Unique ID for this object, e.g. 0, 1, 2, 3, 4")]
    public int SculpbuttonId;

    [Tooltip("Optional: visual feedback shown briefly when pressed correctly/incorrectly")]
    public Animation correctFeedback;
    public GameObject wrongFeedback;

    private SculpturePuzzleManager managerr;
    public AudioSource InteractSound;

    private void Start()
    {
        managerr = SculpturePuzzleManager.Instancee;
    }

    // Call this from your interact script (e.g. when raycast hits this
    // object and the player presses E), or from a UI Button's OnClick().
    public void ReportPress()
    {
        if (managerr != null)
        {
            managerr.RegisterPresss(SculpbuttonId, this);
            InteractSound.Play();
        }
    }

    public void ShowFeedback(bool correct)
    {
        if (correct && correctFeedback != null) correctFeedback.Play();
        if (!correct && wrongFeedback != null) wrongFeedback.SetActive(true);
    }
}