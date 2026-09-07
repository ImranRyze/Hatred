using UnityEngine;
using UnityEngine.UI;
public class StaminaHUD : MonoBehaviour
{
    public static Image Instance; // This allows the player to find it easily

    void Awake()
    {
        Instance = GetComponent<Image>();
    }
}



