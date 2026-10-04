using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MonsterHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxMonsterHits = 20;
    [SerializeField] private float destroyDelay = 5f; // 0 = keep the body forever

    private int _currentMonsterHits;
    private bool _isDead;
    private EnemyController _enemy;

    private void Awake()
    {
        _currentMonsterHits = maxMonsterHits;
        _enemy = GetComponent<EnemyController>();
    }

    public void TakeMonsterDamage(int damage)
    {
        if (_isDead) return;

        _currentMonsterHits -= damage;

        if (_currentMonsterHits <= 0)
        {
            _isDead = true;
            _enemy.Die();

            if (destroyDelay > 0f)
                Destroy(gameObject, destroyDelay);
        }
    }
}