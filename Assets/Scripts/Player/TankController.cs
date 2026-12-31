using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Drives the tank (WASD / arrows) and aims the turret/barrel (mouse or Q/E, R/F).
/// All numeric parameters come from TankMovementConfig and TankAimConfig.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class TankController : MonoBehaviour
{
    [Header("Configs")]
    [SerializeField] private TankMovementConfig movementConfig;
    [SerializeField] private TankAimConfig aimConfig;

    [Header("References")]
    [SerializeField] private Transform turretPivot;
    [SerializeField] private Transform barrelPivot;
    [SerializeField] private Transform groundCheck;

    private Rigidbody rb;
    private float currentSpeed;
    private float barrelPitch;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.None;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        if (turretPivot == null) turretPivot = transform.Find("TurretPivot");
        if (barrelPivot == null && turretPivot != null) barrelPivot = turretPivot.Find("BarrelPivot");
        if (groundCheck == null) groundCheck = transform.Find("GroundCheck");
    }

    private void Update()
    {
        if (aimConfig == null) return;

        float yawDegrees = 0f;
        float pitchDegrees = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            float yawKeys = (keyboard.eKey.isPressed ? 1f : 0f) - (keyboard.qKey.isPressed ? 1f : 0f);
            float pitchKeys = (keyboard.rKey.isPressed ? 1f : 0f) - (keyboard.fKey.isPressed ? 1f : 0f);
            yawDegrees += yawKeys * aimConfig.turretSpeed * Time.deltaTime;
            pitchDegrees += pitchKeys * aimConfig.barrelSpeed * Time.deltaTime;
        }

        // Right mouse button is reserved for orbiting the follow camera
        Mouse mouse = Mouse.current;
        if (mouse != null && !mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            yawDegrees += delta.x * aimConfig.mouseSensitivity;
            pitchDegrees += delta.y * aimConfig.mouseSensitivity;
        }

        RotateTurret(yawDegrees, pitchDegrees);
    }

    private void FixedUpdate()
    {
        if (movementConfig == null) return;

        float throttle = 0f;
        float steer = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) throttle += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) throttle -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) steer -= 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) steer += 1f;
        }

        isGrounded = groundCheck != null &&
                     Physics.Raycast(groundCheck.position, Vector3.down,
                         movementConfig.groundCheckDistance, movementConfig.groundMask);

        float targetSpeed = throttle >= 0f
            ? movementConfig.moveSpeed * throttle
            : movementConfig.reverseSpeed * throttle;
        if (!isGrounded) targetSpeed = 0f;

        currentSpeed = Mathf.MoveTowards(
            currentSpeed, targetSpeed, movementConfig.acceleration * Time.fixedDeltaTime);

        Vector3 horizontalVelocity = transform.forward * currentSpeed;
        rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);

        if (!Mathf.Approximately(steer, 0f))
        {
            Quaternion turn = Quaternion.Euler(0f, steer * movementConfig.turnSpeed * Time.fixedDeltaTime, 0f);
            rb.MoveRotation(rb.rotation * turn);
        }
    }

    private void RotateTurret(float yawDegrees, float pitchDegrees)
    {
        if (turretPivot != null && !Mathf.Approximately(yawDegrees, 0f))
            turretPivot.Rotate(Vector3.up, yawDegrees, Space.Self);

        if (barrelPivot != null && !Mathf.Approximately(pitchDegrees, 0f))
        {
            barrelPitch = Mathf.Clamp(barrelPitch + pitchDegrees, aimConfig.minPitch, aimConfig.maxPitch);
            barrelPivot.localRotation = Quaternion.Euler(-barrelPitch, 0f, 0f);
        }
    }

    public bool IsGrounded => isGrounded;
    public TankMovementConfig MovementConfig => movementConfig;
    public TankAimConfig AimConfig => aimConfig;
}
