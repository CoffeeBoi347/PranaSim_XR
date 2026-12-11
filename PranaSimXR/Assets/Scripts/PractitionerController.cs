using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PractitionerController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Transform _cameraMain;
    [SerializeField] private float mouseSensitivity = 1.15f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;
    [SerializeField] private bool lockCursorOnStart = true;

    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 2.2f;
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Collider Bounds")]
    [SerializeField] private float capsuleRadius = 0.22f;
    [SerializeField] private float stepOffset = 0.2f;

    private CharacterController cc;
    private float _verticalVelocity;
    private float _pitch; // up down movement

    /// <summary>
    /// Setup character controller. 
    /// </summary>
    void Start()
    {
        cc = GetComponent<CharacterController>();
        cc.radius = capsuleRadius;
        cc.stepOffset = stepOffset; // y-axis offset for small obstacles
        cc.skinWidth = capsuleRadius * 0.1f; // Set skin width to 10% of the capsule radius

        if (_cameraMain == null && Camera.main != null)
            _cameraMain = Camera.main.transform;

        if (_cameraMain != null) // Initialize pitch based on camera's current rotation
        {
            float startX = _cameraMain.localEulerAngles.x;
            if (startX > 180f) startX -= 360f; // Convert to range [-180, 180]
            _pitch = Mathf.Clamp(startX, minPitch, maxPitch);
        }

        if (lockCursorOnStart)
            SetCursorLocked(true);
    }

    void Update()
    {
        //HandleCursorLocked();
        HandleMove();
        HandleLook();
    }

    private void HandleCursorLocked()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab))
        {
            bool shouldLock = Cursor.lockState != CursorLockMode.Locked;
            SetCursorLocked(shouldLock);
        }
    }

    private void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void HandleMove()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 move = (transform.right * h + transform.forward * v).normalized;
        float speed = Input.GetKey(KeyCode.LeftShift) ? walkSpeed * sprintMultiplier : walkSpeed;

        if (cc.isGrounded && _verticalVelocity < 0)
        {
            _verticalVelocity = -2f; // Small negative value to keep the character grounded
        }

        _verticalVelocity += gravity * Time.deltaTime; // Apply gravity
        
        Vector3 velocity = move * speed + Vector3.up * _verticalVelocity;
        cc.Move(velocity * Time.deltaTime);
    }

    /// <summary>
    /// This method processes the x and y mouse input to rotate the player and camera.
    /// Camera should be a child of the player.
    /// We rotate (0,1,0) with the mouse x input and rotate the camera with the mouse y input subtracted by the pitch value. 
    /// The pitch value is clamped to prevent the camera from rotating too far up or down.
    /// </summary>
    private void HandleLook()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);
        _pitch = Mathf.Clamp(_pitch - mouseY, minPitch, maxPitch);

        if (_cameraMain != null)
            _cameraMain.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }
}
