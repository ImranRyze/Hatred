using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Put this on anything that needs a "hold E to fill ring, then activate"
/// interaction (vent, jammed door, etc) - same feel as the crowbar/vent
/// in Aka Manto. requiredItem uses your existing ItemData assets, so this
/// slots in next to ItemPickup/PuzzleFrame with no new item system.
/// </summary>
public class HoldInteractable : MonoBehaviour
{
    [Header("Requirements")]
    [Tooltip("The ItemData asset that must be equipped (e.g. your Knife ItemData). Leave empty for bare-handed.")]
    public ItemData requiredItem;

    [Header("Timing")]
    [Min(0.05f)] public float holdDuration = 2.5f;

    [Header("Animator Target")]
    [Tooltip("Left empty = looks for an Animator on this object.")]
    public Animator targetAnimator;
    public string animatorTriggerName = "Open";

    [Header("Behavior")]
    [Tooltip("If true, can only ever complete once (vent stays open).")]
    public bool oneShot = true;

    [Tooltip("Shown in the HUD, e.g. \"Hold [E] to pry open vent\"")]
    public string promptText = "Hold [E] to open";

    [Tooltip("Shown instead of promptText when the player doesn't have the required item equipped.")]
    public string wrongItemText = "Requires Knife";

    [Header("Events")]
    public UnityEvent onHoldStarted;
    public UnityEvent onHoldCanceled;
    public UnityEvent onHoldCompleted;

    public bool IsCompleted { get; private set; }
    private Collider PaintingCollider;

    void Awake()
    {
        if (targetAnimator == null)
            targetAnimator = GetComponentInChildren<Animator>();
        
    }

    private void Start()
    {
        PaintingCollider = GetComponent<Collider>();
    }
    /// <summary>Can this be used right now given the player's currently equipped item?</summary>
    public bool CanUse(ItemData equippedItem)
    {
        if (IsCompleted && oneShot) return false;
        if (requiredItem == null) return true;
        return equippedItem == requiredItem;
    }

    public void NotifyStarted() => onHoldStarted?.Invoke();
    public void NotifyCanceled() => onHoldCanceled?.Invoke();

    public void NotifyCompleted()
    {
        if (IsCompleted && oneShot) return;

        IsCompleted = true;

        if (targetAnimator != null && !string.IsNullOrEmpty(animatorTriggerName))
            targetAnimator.SetTrigger(animatorTriggerName);

        if (PaintingCollider  != null) PaintingCollider.enabled = false;

        onHoldCompleted?.Invoke();
    }
}