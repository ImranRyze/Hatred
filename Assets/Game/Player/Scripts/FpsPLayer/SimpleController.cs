
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class SimpleController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float jumpForce = 1.5f;
    public float gravity = -9.81f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 100f;
    public Transform cameraTransform;

    [Header("Head Bob")]
    public float walkBobSpeed = 14f;
    public float walkBobAmount = 0.05f;
    public float sprintBobSpeed = 18f;
    public float sprintBobAmount = 0.1f;



    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrain = 25f;      // per second while sprinting
    public float staminaRegen = 20f;       // per second when not sprinting
    public float jumpStaminaCost = 10f;    // cost per jump
    public bool jumpUsesStamina = true;
  
    float currentStamina;
    float yVelocity;
    float xRotation = 0f;
    float bobTimer;

    Vector3 cameraStartPos;
    CharacterController controller;
    public float interactRange = 3f;
    public KeyCode interactKey = KeyCode.E;

   

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraStartPos = cameraTransform.localPosition;

        currentStamina = maxStamina;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (StaminaHUD.Instance != null)
        {
            StaminaHUD.Instance.fillAmount = currentStamina / maxStamina;
        }

        if (Input.GetKeyDown(interactKey))
        {
            PerformRaycast();
        }

        Look();
        Move();
        HeadBob();
        RegenerateStamina();
    }
    void PerformRaycast()
    {
        // Create a ray from the center of the screen
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.SphereCast(Camera.main.transform.position, 0.2f, Camera.main.transform.forward, out hit, interactRange))
        {
            Debug.Log(hit.collider.name);
    
            Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward, Color.green,10);
            // Check if the object we hit has the DoorController script
            DoorController door = hit.collider.GetComponent<DoorController>();

            if (door != null)
            {
                door.Interact();
            }

            DrawerChestOpen drawer = hit.collider.GetComponent<DrawerChestOpen>();
            if (drawer != null)
            {
                drawer.Interact();
            }

            DrawerChestNone drawernoitem = hit.collider.GetComponent<DrawerChestNone>();
            if (drawernoitem != null)
            {
                drawernoitem.Interact();
            }

            MirrorInteraction mirror = hit.collider.GetComponent<MirrorInteraction>();
            if (mirror != null)
            {
                mirror.Interact();
            }
            PatternButton button = hit.collider.GetComponent<PatternButton>();
            if (button != null)
            {
                button.ReportPress();
            }
            SculpturePatternButton sculpbutton = hit.collider.GetComponent<SculpturePatternButton>();
            if (sculpbutton != null)
            {
                sculpbutton.ReportPress();
            }

            LockedDoor KeyPick = hit.collider.GetComponent<LockedDoor>();
            if (KeyPick != null)
            {
                KeyPick.KeyPickUp();
            }
        }
    }

    void Move()
    {
        bool wantsToSprint = Input.GetKey(KeyCode.LeftShift);
        bool canSprint = currentStamina > 0f;
        
        float speed = (wantsToSprint && canSprint) ? sprintSpeed : walkSpeed;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = (transform.right * x + transform.forward * z) * speed;

        if (controller.isGrounded)
        {
            if (yVelocity < 0)
                yVelocity = -2f;

            if (Input.GetButtonDown("Jump"))
            {
                if (!jumpUsesStamina || currentStamina >= jumpStaminaCost)
                {
                    yVelocity = Mathf.Sqrt(jumpForce * -2f * gravity);

                    if (jumpUsesStamina)
                        currentStamina -= jumpStaminaCost;
                }
            }
        }

        if (wantsToSprint && canSprint && controller.velocity.magnitude > 0.1f)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            currentStamina = Mathf.Max(currentStamina, 0f);
        }

        yVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move;
        velocity.y = yVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void HeadBob()
    {
        if (!controller.isGrounded)
            return;

        bool sprinting = Input.GetKey(KeyCode.LeftShift) && currentStamina > 0f;

        float bobSpeed = sprinting ? sprintBobSpeed : walkBobSpeed;
        float bobAmount = sprinting ? sprintBobAmount : walkBobAmount;

        if (controller.velocity.magnitude > 0.1f)
        {
            bobTimer += Time.deltaTime * bobSpeed;
            float bobOffset = Mathf.Sin(bobTimer) * bobAmount;

            cameraTransform.localPosition = new Vector3(
                cameraStartPos.x,
                cameraStartPos.y + bobOffset,
                cameraStartPos.z
            );
        }
        else
        {
            bobTimer = 0;
            cameraTransform.localPosition = Vector3.Lerp(
                cameraTransform.localPosition,
                cameraStartPos,
                Time.deltaTime * 5f
            );
        }
    }

    void RegenerateStamina()
    {
        bool sprinting = Input.GetKey(KeyCode.LeftShift) && controller.velocity.magnitude > 0.1f;

        if (!sprinting && currentStamina < maxStamina)
        {
            currentStamina += staminaRegen * Time.deltaTime;
            currentStamina = Mathf.Min(currentStamina, maxStamina);
        }
    }

    // Optional: call this from UI
    public float GetStaminaNormalized()
    {
        return currentStamina / maxStamina;
    }
}