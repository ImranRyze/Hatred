using UnityEngine;

public class PaperInteract : MonoBehaviour
{
    [SerializeField] private GameObject imagePanel;
    [SerializeField] private KeyCode closeKey = KeyCode.E;

    public static bool IsOpen { get; private set; }

    private int openedFrame = -1;

    // Your PerformInstantInteract calls this
    public void Interact()
    {
        // Pressing the interact key again while open closes it
        if (IsOpen)
        {
            if (Time.frameCount != openedFrame) Close();
            return;
        }

        imagePanel.SetActive(true);
      
        IsOpen = true;
        openedFrame = Time.frameCount;
    }

    private void Update()
    {
        if (!IsOpen) return;
        if (Time.frameCount == openedFrame) return;

        if (Input.GetKeyDown(closeKey))
        {
            Debug.Log("Close key pressed");
            Close();
        }
    }

    private void Close()
    {
        imagePanel.SetActive(false);
        
        IsOpen = false;
    }

    private void OnDisable()
    {
        if (IsOpen)
        {
            
            IsOpen = false;
        }
    }
}