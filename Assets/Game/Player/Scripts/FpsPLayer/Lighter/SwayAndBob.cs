using UnityEngine;

public class SwayAndBob : MonoBehaviour
{
    [Header("Sway Settings")]
    public float swayAmount = 0.02f;
    public float maxSwayAmount = 0.06f;
    public float swaySmoothing = 8f;

    [Header("Rotation Settings")]
    public float rotationAmount = 4f;
    public float maxRotationAmount = 5f;
    public float rotationSmoothing = 12f;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    void Update()
    {
        CalculateSway();
    }

    void CalculateSway()
    {
        // Get Mouse Input
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // --- POSITION SWAY ---
        // Calculate target position based on mouse movement
        float moveX = -mouseX * swayAmount;
        float moveY = -mouseY * swayAmount;

        // Clamp the movement so it doesn't go off screen
        moveX = Mathf.Clamp(moveX, -maxSwayAmount, maxSwayAmount);
        moveY = Mathf.Clamp(moveY, -maxSwayAmount, maxSwayAmount);

        Vector3 targetPosition = new Vector3(moveX, moveY, 0);

        // Apply position smoothly
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition + initialPosition, Time.deltaTime * swaySmoothing);


        // --- ROTATION SWAY ---
        // Calculate target rotation (tilting the lighter as you look)
        float tiltY = mouseX * rotationAmount;
        float tiltX = mouseY * rotationAmount;

        // Clamp rotation
        tiltY = Mathf.Clamp(tiltY, -maxRotationAmount, maxRotationAmount);
        tiltX = Mathf.Clamp(tiltX, -maxRotationAmount, maxRotationAmount);

        Quaternion targetRotation = Quaternion.Euler(new Vector3(-tiltX, tiltY, 0));

        // Apply rotation smoothly
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation * initialRotation, Time.deltaTime * rotationSmoothing);
    }
}