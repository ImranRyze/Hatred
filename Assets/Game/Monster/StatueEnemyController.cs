using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent))]
public class StatueEnemyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Animator animator;
    [Tooltip("Leave empty to auto-find all renderers on this object and its children.")]
    [SerializeField] private Renderer[] renderers;

    [Header("Vision")]
    [SerializeField] private float maxSeenDistance = 60f;
    [Tooltip("Layers that block the player's view (walls, doors, etc.). Include the angel's own layer.")]
    [SerializeField] private LayerMask obstructionMask = ~0;

    [Header("Movement")]
    [SerializeField] private float chaseRange = 25f;
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float wanderWaitTime = 1.5f;

    [Header("Catching the player")]
    [SerializeField] private float catchDistance = 1.2f;
    public UnityEvent onCatchPlayer;
    [Tooltip("Shrinks the effective view. 0.1 means points near the screen edges don't count as seen.")]
    [SerializeField] private float viewMargin = 0.1f;

    private NavMeshAgent _agent;
    private float _wanderTimer;
    private bool _isFrozen;
    private bool _hasCaughtPlayer;


    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] stepClips;
    [SerializeField] private float stepInterval = 0.6f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.1f);

    private float _stepTimer;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();

        if (playerCamera == null) playerCamera = Camera.main;
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (_hasCaughtPlayer || playerCamera == null) return;

        var seen = IsSeenByPlayer();
        SetFrozen(seen);

        // Weeping Angel rule: never moves (or acts) while observed.
        if (seen) return;
        HandleFootsteps();

        var distanceToPlayer = Vector3.Distance(transform.position, playerCamera.transform.position);

        if (distanceToPlayer <= catchDistance)
        {
            _hasCaughtPlayer = true;
            _agent.isStopped = true;
            onCatchPlayer?.Invoke();
            return;
        }

        if (distanceToPlayer <= chaseRange)
        {
            if (NavMesh.SamplePosition(playerCamera.transform.position, out var navHit, 3f, NavMesh.AllAreas))
            {
                _agent.SetDestination(navHit.position);
            }
        }
        else
        {
            Wander();
        }
    }

    private void SetFrozen(bool freeze)
    {
        if (freeze == _isFrozen) return;
        _isFrozen = freeze;

        _agent.isStopped = freeze;
        if (freeze) _agent.velocity = Vector3.zero;

        // Speed 0 freezes the pose mid-animation, like a statue.
        if (animator != null) animator.speed = freeze ? 0f : 1f;
    }

    private void Wander()
    {
        var arrived = !_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance + 0.1f;
        if (!arrived) return;

        // This timer only runs while the angel is unobserved, since Update returns early when seen.
        _wanderTimer += Time.deltaTime;
        if (_wanderTimer < wanderWaitTime) return;
        _wanderTimer = 0f;

        var randomPoint = transform.position + Random.insideUnitSphere * wanderRadius;
        if (NavMesh.SamplePosition(randomPoint, out var hit, wanderRadius, NavMesh.AllAreas))
        {
            _agent.SetDestination(hit.position);
        }
    }
    private void HandleFootsteps()
    {
        if (stepClips == null || stepClips.Length == 0 || audioSource == null) return;

        // Only step while actually moving
        if (_agent.isStopped || _agent.velocity.sqrMagnitude < 0.05f)
        {
            _stepTimer = 0f;
            return;
        }

        _stepTimer -= Time.deltaTime;
        if (_stepTimer > 0f) return;

        _stepTimer = stepInterval;
        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.PlayOneShot(stepClips[Random.Range(0, stepClips.Length)]);
    }

    private bool IsSeenByPlayer()
    {
        if (renderers == null || renderers.Length == 0) return false;

        var bounds = renderers[0].bounds;
        for (var i = 1; i < renderers.Length; i++)
        {
            if (renderers[i] != null) bounds.Encapsulate(renderers[i].bounds);
        }

        var camPos = playerCamera.transform.position;
        Vector3[] samplePoints =
        {
        bounds.center,
        new Vector3(bounds.center.x, bounds.max.y, bounds.center.z),
        new Vector3(bounds.center.x, bounds.min.y, bounds.center.z)
    };

        foreach (var point in samplePoints)
        {
            // Is this point actually on screen (inside the margin)?
            var vp = playerCamera.WorldToViewportPoint(point);
            if (vp.z <= 0f || vp.x < viewMargin || vp.x > 1f - viewMargin ||
                vp.y < viewMargin || vp.y > 1f - viewMargin) continue;

            var toPoint = point - camPos;
            var distance = toPoint.magnitude;
            if (distance > maxSeenDistance) continue;

            // Is there a clear line of sight to that point?
            if (Physics.Raycast(camPos, toPoint / distance, out var hit, distance,
                    obstructionMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform)) return true;
            }
            else
            {
                return true;
            }
        }

        return false;
    }

}