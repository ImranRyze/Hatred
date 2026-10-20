using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class SimpleController : MonoBehaviour
{
    private float sensitivity;


    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float jumpForce = 1.5f;
    public float gravity = -9.81f;

    [Header("Mouse Look")]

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

    [Header("Hold Interact")]
    [Tooltip("Button used for hold-to-interact (vents, etc). Kept separate from interactKey so E stays free for item pickup.")]
    public KeyCode holdInteractKey = KeyCode.Mouse0;
    [Tooltip("Reference to the player's inventory, used to check the currently equipped item against a HoldInteractable's requiredItem.")]
    public PlayerInventory inventory;

    HoldInteractable currentHoldTarget;
    float holdProgress;

    void Start()
    {
        ReloadSensitivity();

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


        HandleInteraction();

        Look();
        Move();
        HeadBob();
        RegenerateStamina();
    }
    public void ReloadSensitivity()
    {
        sensitivity = PlayerPrefs.GetFloat("Sensitivity", 100f);
    }


    void HandleInteraction()
    {
        bool hasHit = Physics.SphereCast(
            Camera.main.transform.position,
            0.2f,
            Camera.main.transform.forward,
            out RaycastHit hit,
            interactRange
        );

        HoldInteractable holdTarget = hasHit ? hit.collider.GetComponentInParent<HoldInteractable>() : null;

        // Looking away / lost the hit while holding -> cancel.
        if (currentHoldTarget != null && holdTarget != currentHoldTarget)
        {
            CancelHold();
        }

        if (holdTarget != null)
        {
            ItemData equipped = inventory != null ? inventory.CurrentItem : null;
            bool canUse = holdTarget.CanUse(equipped);

            if (!canUse)
            {
                InteractHUD.Instance?.ShowPrompt(holdTarget.wrongItemText);
                return;
            }

            if (Input.GetKeyDown(holdInteractKey))
            {
                currentHoldTarget = holdTarget;
                holdProgress = 0f;
                holdTarget.NotifyStarted();
            }

            if (Input.GetKey(holdInteractKey) && currentHoldTarget == holdTarget)
            {
                holdProgress += Time.deltaTime / holdTarget.holdDuration;
                InteractHUD.Instance?.ShowProgress(holdTarget.promptText, Mathf.Clamp01(holdProgress));

                if (holdProgress >= 1f)
                {
                    holdTarget.NotifyCompleted();
                    currentHoldTarget = null;
                    holdProgress = 0f;
                    InteractHUD.Instance?.Hide();
                }
            }
            else if (Input.GetKeyUp(holdInteractKey) && currentHoldTarget == holdTarget)
            {
                CancelHold();
            }
            else if (currentHoldTarget == null)
            {
                InteractHUD.Instance?.ShowPrompt(holdTarget.promptText);
            

            }

            return; // don't fall through to instant-interact when looking at a hold target
        }

        InteractHUD.Instance?.Hide();
    

        // Existing instant (single-press) interactables - unchanged, but reuses
        // this frame's raycast instead of casting again.
        if (Input.GetKeyDown(interactKey) && hasHit)
        {
            PerformInstantInteract(hit);
        }
    }

    void CancelHold()
    {
        if (currentHoldTarget != null)
            currentHoldTarget.NotifyCanceled();

        currentHoldTarget = null;
        holdProgress = 0f;
        InteractHUD.Instance?.Hide();
    }

    void PerformInstantInteract(RaycastHit hit)
    {
        Debug.Log(hit.collider.name);
        Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward, Color.green, 10);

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
        PaperInteract imageInteract = hit.collider.GetComponent<PaperInteract>();
        if (imageInteract != null)
        {
            imageInteract.Interact();
        }
        SculpSoundActivation SoundSculpActivate = hit.collider.GetComponent<SculpSoundActivation>();
        if (SoundSculpActivate != null)
        {
            SoundSculpActivate.SoundSculpture();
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
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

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