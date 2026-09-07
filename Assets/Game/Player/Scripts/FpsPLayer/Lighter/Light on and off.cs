using UnityEngine;

public class Lightonandoff : MonoBehaviour
{

    public GameObject prefabObject;
    


    public void Toggle()
    {
        if (prefabObject != null)
            prefabObject.SetActive(!prefabObject.activeSelf);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Toggle();
        }
    }
}
