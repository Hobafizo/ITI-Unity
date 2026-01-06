using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharController : MonoBehaviour
{
    private CharacterController controller;

    [SerializeField]
    private Transform cameraTransform;

    [SerializeField]
    private GameObject firstPersonCam;

    [SerializeField]
    private GameObject thirdPersonCam;

    private NewInputSystem inputs;
    private Vector2 moveDistance;
    private Vector2 lookDelta;
    private float xRotation = 0f;
    float verticalVelocity;

    public CameraMode cameraMode = CameraMode.FirstPerson;
    public float moveSpeed = 3.0f;
    public float sensitivity = 0.1f;
    public float maxLookAngle = 90f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Awake()
    {
        inputs = new NewInputSystem();

        inputs.Player.Move.performed += OnMove_Complete;
        inputs.Player.Move.canceled += OnMove_Cancel;
        inputs.Player.Look.performed += OnLook_Complete;
        inputs.Player.Look.canceled += OnLook_Cancel;

        inputs.Player.SwitchCam.performed += OnCameraSwitch_Click;
    }

    void OnEnable()
    {
        if (inputs != null)
            inputs.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        if (inputs != null)
            inputs.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;
        verticalVelocity += Physics.gravity.y * Time.deltaTime;

        if (controller == null)
            return;
        
        Move();
        RotateCamera();
    }

    void Move()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = forward * moveDistance.y + right * moveDistance.x;

        Vector3 movement =
            moveDir * moveSpeed * Time.deltaTime;

        // Apply gravity separately
        Vector3 gravityMove =
            Vector3.up * verticalVelocity * Time.deltaTime;

        controller.Move(movement + gravityMove);
    }

    void RotateCamera()
    {
        
        float mouseX = lookDelta.x * sensitivity;
        float mouseY = lookDelta.y * sensitivity;

        // PLAYER (Yaw)
        transform.Rotate(Vector3.up * mouseX);

        // CAMERA (Pitch)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void OnMove_Complete(InputAction.CallbackContext context)
    {
        moveDistance = context.ReadValue<Vector2>();
    }

    void OnMove_Cancel(InputAction.CallbackContext context)
    {
        moveDistance = Vector2.zero;
    }

    void OnLook_Complete(InputAction.CallbackContext context)
    {
        lookDelta = context.ReadValue<Vector2>();
    }

    void OnLook_Cancel(InputAction.CallbackContext context)
    {
        lookDelta = Vector2.zero;
    }

    void OnCameraSwitch_Click(InputAction.CallbackContext context)
    {
        cameraMode = cameraMode == CameraMode.FirstPerson ? CameraMode.ThirdPerson : CameraMode.FirstPerson;
        LoadCamera();
    }

    private void LoadCamera()
    {
        if (cameraMode == CameraMode.FirstPerson)
        {
            firstPersonCam.SetActive(true);
            thirdPersonCam.SetActive(false);
        }

        else
        {
            firstPersonCam.SetActive(false);
            thirdPersonCam.SetActive(true);
        }
    }
}
