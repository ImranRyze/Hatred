using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MonsterHealth : MonoBehaviour
{


    [Header("Health Settings")]
    [SerializeField] private int maxMonsterHits = 3;
    private int _currentMonsterHits;

    private void Awake()
    {
        _currentMonsterHits = maxMonsterHits;
    }
    public void TakeMonsterDamage(int damage)
    {
        _currentMonsterHits -= damage;
        

        if (_currentMonsterHits <= 0)
        {
            Destroy(gameObject);
        }
    }
}
