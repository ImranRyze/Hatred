using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public enum EnemyState
{
    Patrolling,
    Following,
    Attacking,
    Recovering,
    Dead
}

public class EnemyController : MonoBehaviour
{
    private static readonly int IsWalking = Animator.StringToHash("IsRunning");

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;

    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float dectionRange = 5f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float losePlayerTime = 3f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float postAttackPauseTime = 3f;
    private float _recoverTimer;

    [Header("Screen Effect")]
    [SerializeField] private Volume postProcessVolume;
    [SerializeField] private float maxDistortionhIntensity = -0.5f;
    private LensDistortion _distortion;
    [SerializeField] private float maxBlurIntensity = 1f;
    private MotionBlur _blur;


    [Header("Attack Hitbox")]
    [SerializeField] private GameObject biteHitbox;

    [Header("Audio")]
    [SerializeField] private AudioSource screamSource;
    [SerializeField] private AudioClip screamClip;
    [Header("Death Cutscene")]
    [SerializeField] private PlayableDirector deathCutscene;


    private NavMeshAgent _agent;
    private Animator _animator;
    private EnemyState _state = EnemyState.Patrolling;
    private int _currentPatrolIndex;
    private bool _isWaiting;
    private float _timeSinceLostPlayer;
    private bool _isBiting;


    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        // In URP, we access settings using TryGet on the VolumeProfile
        if (postProcessVolume != null && postProcessVolume.profile != null)
        {
            postProcessVolume.profile.TryGet(out _distortion);
            if (_distortion != null)
            {
                _distortion.active = true;
                _distortion.intensity.value = 0f; // Start clean
            }
            if (postProcessVolume.profile.TryGet(out _blur))
            {
                _blur.active = true;
                _blur.intensity.overrideState = true;
                _blur.intensity.value = 0f;
            }
        }

        if (screamSource != null)
        {
            screamSource.clip = screamClip;
            screamSource.loop = true;
            screamSource.playOnAwake = false;
        }

    }

    private void Start()
    {
        GoToNextPatrolPoint();
 
    }

    private void Update()
    {
        if (_state == EnemyState.Dead) return;
        var distanceToPlayer = Vector3.Distance(player.position, transform.position);

        switch (_state)
        {
            case EnemyState.Patrolling:
                Patrol();
                if (distanceToPlayer <= dectionRange && CanSeePlayer())
                {
                    _state = EnemyState.Following;
                    StartScream();
                }

                break;

            case EnemyState.Following:

                FollowPlayer();
                if (distanceToPlayer <= attackRange)
                {
                    _state = EnemyState.Attacking;
                    StartAttack();
                }


                if (!CanSeePlayer())
                {
                    _timeSinceLostPlayer += Time.deltaTime;
                    if (_timeSinceLostPlayer >= losePlayerTime)
                    {
                        _state = EnemyState.Patrolling;
                        GoToClosestPatrolPoint();
                        StopScream();
                    }
                }
                else
                {
                    _timeSinceLostPlayer = 0f;
                }
                break;

            case EnemyState.Attacking:
                Attack();
                if (!_isBiting && distanceToPlayer > attackRange)
                {
                    _state = EnemyState.Following;
                    _agent.isStopped = false;
                }

                break;

            case EnemyState.Recovering:
                _agent.isStopped = true;
                _recoverTimer -= Time.deltaTime;
                if (_recoverTimer <= 0f)
                {
                    _agent.isStopped = false;
                    _timeSinceLostPlayer = 0f;
                    _state = EnemyState.Following;
                }
                break;
        }

        UpdateDistortion();
        UpdateBlur();
        UpdateAnimations();
        

    }

   

    private void StartAttack()
    {
        _agent.isStopped = true;
        _isBiting = true;
        _animator.SetTrigger("Attack");
    }

    private void Attack()
    {
        _agent.isStopped = true;
        var direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    //Used by animation event;
    private void OnBiteAnimationEnd()
    {
        _isBiting = false;
        _recoverTimer = postAttackPauseTime;
        _agent.isStopped = true;
        _state = EnemyState.Recovering;
    }
    private void OnBiteHit()
    {
        // We no longer shake or damage here. 
        // We just turn on the physical hitbox.
        if (biteHitbox != null)
        {
            StopAllCoroutines(); // Reset if overlapping attacks happen
            StartCoroutine(ActivateHitbox());
        }
    }

    private IEnumerator ActivateHitbox()
    {
        biteHitbox.SetActive(true);
        yield return new WaitForSeconds(0.5f); // Keep the hitbox active for a short moment
        biteHitbox.SetActive(false);
    }

    private void FollowPlayer()
    {
        _agent.SetDestination(player.position);
    }

    private void Patrol()
    {
        if (_isWaiting) return;
        if (!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);

        _agent.isStopped = false;
        GoToNextPatrolPoint();
        _isWaiting = false;
    }

    private void GoToClosestPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        var closestIndex = 0;
        var closestDistance = float.MaxValue;

        for (var i = 0; i < patrolPoints.Length; i++)
        {
            var distance = Vector3.Distance(transform.position, patrolPoints[i].position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        _currentPatrolIndex = closestIndex;
        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
    }

    private void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;
    }

    private void UpdateAnimations()
    {
        var isWalking = _agent.velocity.sqrMagnitude > 0.01;
        _animator.SetBool(IsWalking, isWalking);
    }

    private bool CanSeePlayer()
    {
        return IsFacingPlayer() && HasClearPathToPlayer();
    }

    private bool IsFacingPlayer()
    {
        var dirToPlayer = (player.position - transform.position).normalized;
        var angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        var dirToPlayer = player.position - transform.position;
        if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player;
        }

        return true;
    }

    public void Die()
    {
        if (_state == EnemyState.Dead) return;

        _state = EnemyState.Dead;
        StopAllCoroutines();                 // stops WaitAtPatrolPoint / ActivateHitbox
        _isBiting = false;
        _isWaiting = false;
        if (_distortion != null) _distortion.intensity.value = 0f;

        if (_blur !=null) _blur.intensity.value = 0f;
        if (biteHitbox != null) biteHitbox.SetActive(false);

        _agent.isStopped = true;
        _agent.velocity = Vector3.zero;
        _agent.enabled = false;              // fully release the NavMeshAgent

        _animator.SetBool(IsWalking, false);
        _animator.SetTrigger("Die");         // optional, see note below
        if (deathCutscene != null) deathCutscene.Play();
    }

    private void UpdateDistortion()
    {
        if (_distortion == null) return;

        var target = _state == EnemyState.Patrolling ? 0f : maxDistortionhIntensity;
        _distortion.intensity.value = Mathf.Lerp(
            _distortion.intensity.value, target, Time.deltaTime);
    }
    private void UpdateBlur()
    {
        if (_blur == null) return;

        var target = _state == EnemyState.Patrolling ? 0f : maxBlurIntensity;
        _blur.intensity.value = Mathf.Lerp(
            _blur.intensity.value, target, Time.deltaTime);
    }
    private void StartScream()
    {
        if (screamSource == null || screamSource.isPlaying) return;
        screamSource.Play();
    }

    private void StopScream()
    {
        if (screamSource != null) screamSource.Stop();
    }


}

