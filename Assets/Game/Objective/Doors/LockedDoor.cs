using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    public GameObject Lockdoor;
    public GameObject unlockedDoor;
    void Start()
    {
        unlockedDoor.SetActive(false);
        Lockdoor.SetActive(true);
    }

    public void KeyPickUp()
    {
        unlockedDoor.SetActive(true);
        Lockdoor.SetActive(false);
        Destroy(gameObject);

    }

}
            
        
    



