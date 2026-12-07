using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour {


    [Header("----- Horizontal Movement Settings -----")]
    [SerializeField] private float maxHorizontalSpeed;
    [SerializeField] private float horizontalAcceleration;
    [SerializeField] private float horizontalDeceleration;

    [Header("----- Vertical Movement Settings -----")]
    [SerializeField] private float maxVerticalSpeed;
    [SerializeField] private float verticalAcceleration;
    [SerializeField] private float verticalDeceleration;

    [Header("----- Rotation Settings -----")]
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float rotationSpeed;


    private new Rigidbody rigidbody;

    private GameInputManager gameInputManager;

    private Vector2 horizontalInput;
    private float verticalInput;

    private float targetYaw;


    private void Awake() {
        rigidbody = GetComponent<Rigidbody>();

        targetYaw = rigidbody.rotation.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Start() {
        gameInputManager = GameInputManager.Instance;
    }

    private void Update() {
        GetMovementInput();
        GetRotationInput();
    }

    private void FixedUpdate() {
        HandleHorizontalMovement();
        HandleVerticalMovement();
        HandleRotation();
    }

    private void GetMovementInput() {
        horizontalInput = gameInputManager.GetDroneHorizontalMovement();
        verticalInput = gameInputManager.GetDroneVerticalMovement();

        horizontalInput = Vector2.ClampMagnitude(horizontalInput, 1f);
    }

    private void GetRotationInput() {
        float mouseX = gameInputManager.GetDroneRotation();

        targetYaw += mouseX * mouseSensitivity;
    }

    private void HandleHorizontalMovement() {
        Vector3 moveDirection = transform.forward * horizontalInput.y + transform.right * horizontalInput.x;

        Vector3 targetVelocity = moveDirection * maxHorizontalSpeed;

        Vector3 currentVelocity = rigidbody.linearVelocity;
        currentVelocity.y = 0f;

        float acceleration = horizontalInput.sqrMagnitude > 0f ? horizontalAcceleration : horizontalDeceleration;

        Vector3 requiredAcceleration = (targetVelocity - currentVelocity) / Time.fixedDeltaTime;
        requiredAcceleration = Vector3.ClampMagnitude(requiredAcceleration, acceleration);

        rigidbody.AddForce(requiredAcceleration, ForceMode.Acceleration);
    }

    private void HandleVerticalMovement() {
        float targetVelocity = verticalInput * maxVerticalSpeed;

        float currentVelocity = rigidbody.linearVelocity.y;

        float acceleration = verticalInput != 0 ? verticalAcceleration : verticalDeceleration;

        float requiredAcceleration = (targetVelocity - currentVelocity) / Time.fixedDeltaTime;
        requiredAcceleration = Mathf.Clamp(requiredAcceleration, -acceleration, acceleration);

        rigidbody.AddForce(Vector3.up * requiredAcceleration, ForceMode.Acceleration);
    }

    private void HandleRotation() {
        Quaternion targetRotation = Quaternion.Euler(0f, targetYaw, 0f);

        Quaternion nextRotation = Quaternion.RotateTowards(rigidbody.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        rigidbody.MoveRotation(nextRotation);
    }


}