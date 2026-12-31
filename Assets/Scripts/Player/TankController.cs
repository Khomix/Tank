using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Tank driving (WASD / arrows) and turret/barrel aiming (mouse or Q/E, R/F).
/// Requires a Rigidbody on the root and a GroundCheck transform for ground detection.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class TankController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform turretPivot;
    [SerializeField] private Transform barrelPivot;
    [SerializeField] private Transform groundCheck;

    [Header("Driving")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float reverseSpeed = 4f;
    [SerializeField] private float turnSpeed = 110f;
    [SerializeField] private float acceleration = 12f;

    [Header("Aiming")]
    [SerializeField] private float turretSpeed = 90f;
    [SerializeField] private float barrelSpeed = 45f;
    [SerializeField] private float mouseSensitivity = 0.35f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 25f;

    [Header("Ground check")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundCheckDistance = 0.35f;

    private Rigidbody rb;
    private float currentSpeed;
    private float barrelPitch;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        if (turretPivot == null) turretPivot = transform.Find("TurretPivot");
        if (barrelPivot == null && turretPivot != null) barrelPivot = turretPivot.Find("BarrelPivot");
        if (groundCheck == null) groundCheck = transform.Find("GroundCheck");
    }

    private void Update()
    {
        float yawDegrees = 0f;
        float pitchDegrees = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            float yawKeys = (keyboard.eKey.isPressed ? 1f : 0f) - (keyboard.qKey.isPressed ? 1f : 0f);
            float pitchKeys = (keyboard.rKey.isPressed ? 1f : 0f) - (keyboard.fKey.isPressed ? 1f : 0f);
            yawDegrees += yawKeys * turretSpeed * Time.deltaTime;
            pitchDegrees += pitchKeys * barrelSpeed * Time.deltaTime;
        }

        // Right mouse button is reserved for orbiting the follow camera
        Mouse mouse = Mouse.current;
        if (mouse != null && !mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            yawDegrees += delta.x * mouseSensitivity;
            pitchDegrees += delta.y * mouseSensitivity;
        }

        RotateTurret(yawDegrees, pitchDegrees);
    }

    private void FixedUpdate()
    {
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
                     Physics.Raycast(groundCheck.position, Vector3.down, groundCheckDistance, groundMask);

        float targetSpeed = throttle >= 0f ? moveSpeed * throttle : reverseSpeed * throttle;
        if (!isGrounded) targetSpeed = 0f;

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

        Vector3 horizontalVelocity = transform.forward * currentSpeed;
        rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);

        if (!Mathf.Approximately(steer, 0f))
        {
            Quaternion turn = Quaternion.Euler(0f, steer * turnSpeed * Time.fixedDeltaTime, 0f);
            rb.MoveRotation(rb.rotation * turn);
        }
    }

    private void RotateTurret(float yawDegrees, float pitchDegrees)
    {
        if (turretPivot != null && !Mathf.Approximately(yawDegrees, 0f))
            turretPivot.Rotate(Vector3.up, yawDegrees, Space.Self);

        if (barrelPivot != null && !Mathf.Approximately(pitchDegrees, 0f))
        {
            barrelPitch = Mathf.Clamp(barrelPitch + pitchDegrees, minPitch, maxPitch);
            barrelPivot.localRotation = Quaternion.Euler(-barrelPitch, 0f, 0f);
        }
    }

    public bool IsGrounded => isGrounded;
}
