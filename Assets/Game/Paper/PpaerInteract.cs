using UnityEngine;

public class PaperInteract : MonoBehaviour
{
    [SerializeField] private GameObject imagePanel;
    [SerializeField] private KeyCode closeKey = KeyCode.E;

    // The paper that is currently open (null if none)
    private static PaperInteract current;

    // Other scripts can still check this (e.g. to block look/movement)
    public static bool IsOpen => current != null;

    private int openedFrame = -1;

    public void Interact()
    {
        // Another paper is already open: ignore
        if (current != null && current != this) return;

        // This paper is open: pressing interact again closes it
        if (current == this)
        {
            if (Time.frameCount != openedFrame) Close();
            return;
        }

        imagePanel.SetActive(true);
        current = this;
        openedFrame = Time.frameCount;
    }

    private void Update()
    {
        if (current != this) return;
        if (Time.frameCount == openedFrame) return;

        if (Input.GetKeyDown(closeKey))
        {
            Close();
        }
    }

    private void Close()
    {
        imagePanel.SetActive(false);
        if (current == this) current = null;
    }

    private void OnDisable()
    {
        if (current == this) current = null;
    }
}