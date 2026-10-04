using UnityEngine;

public class Revolver : MonoBehaviour
{
    [SerializeField] private HitMarker hitMarker;
    [SerializeField] private LayerMask Enemy;
    [SerializeField] private float fireCooldown = 0.4f;
    private float nextFireTime;
    private Camera Equipcamera;
    [SerializeField] private Animator animator;
    public AudioSource shotSound;
    [Header("Damage Settings")]
    [SerializeField] private int damage = 1;
    public AudioSource Hitsound;
 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Equipcamera = Camera.main;
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            if (shotSound != null) shotSound.Play();
            animator.SetTrigger("Shoot");

            Ray gunray = new Ray(Equipcamera.transform.position, Equipcamera.transform.forward);
            if (Physics.Raycast(gunray, out RaycastHit hitInfo, 100f, Enemy))
            {
                Hitsound.Play();
             
                Debug.Log("u hit");
                Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward, Color.green, 10);
                if(hitInfo.collider.gameObject.TryGetComponent(out MonsterHealth MonsterHit))
                {
                    
                    MonsterHit.TakeMonsterDamage(damage);
                    Debug.Log("blood");
                }
            }
        }
    }
}
