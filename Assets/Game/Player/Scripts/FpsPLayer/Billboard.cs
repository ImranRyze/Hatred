using UnityEngine;



   public class Billboard : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        transform.forward = cam.forward; // or use transform.LookAt(cam) for a different look
    }
}