using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Instant third-person camera driven entirely by CameraConfig.
/// Does nothing in Edit mode, so the camera can be freely positioned in the Scene view.
/// Detects live changes to the config during Play mode.
/// </summary>
public class TankFollowCamera : MonoBehaviour
{
    [SerializeField] private CameraConfig config;
    [SerializeField] private Transform target;

    private float orbitYaw;
    private float orbitPitch;
    private float distance;
    private Vector3 lastOffset;

    public Transform Target
    {
        get => target;
        set => target = value;
    }

    public CameraConfig Config
    {
        get => config;
        set => config = value;
    }

    private void Awake()
    {
        lastOffset = config != null ? config.offset : Vector3.zero;
        ResetOrbit();
    }

    private void LateUpdate()
    {
        // Never override the camera outside Play mode or without a config
        if (!Application.isPlaying || config == null || target == null) return;

        // Live-sync when offset is edited at runtime
        if (config.offset != lastOffset)
        {
            lastOffset = config.offset;
            ResetOrbit();
        }

        distance = Mathf.Clamp(distance, config.minDistance, config.maxDistance);
        orbitPitch = Mathf.Clamp(orbitPitch, config.minPitch, config.maxPitch);

        HandleInput();

        Vector3 anchor = target.position + Vector3.up * config.lookHeight;
        Quaternion baseRotation = config.followRotation ? target.rotation : Quaternion.identity;
        Quaternion orbitRotation = baseRotation * Quaternion.Euler(0f, orbitYaw, 0f);
        Vector3 direction = orbitRotation * (Quaternion.Euler(orbitPitch, 0f, 0f) * Vector3.back);

        transform.position = anchor + direction * distance;
        transform.rotation = Quaternion.LookRotation(anchor - transform.position);
    }

    public void ResetOrbit()
    {
        if (config == null) return;
        distance = Mathf.Clamp(config.offset.magnitude, config.minDistance, config.maxDistance);
        Vector3 dir = config.offset.normalized;
        orbitPitch = Mathf.Clamp(
            Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg, config.minPitch, config.maxPitch);
        orbitYaw = 0f;
    }

    private void HandleInput()
    {
        if (!config.allowOrbitAndZoom) return;

        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                orbitYaw += delta.x * config.orbitSensitivity;
                orbitPitch = Mathf.Clamp(
                    orbitPitch + delta.y * config.orbitSensitivity, config.minPitch, config.maxPitch);
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (!Mathf.Approximately(scroll, 0f))
                distance = Mathf.Clamp(
                    distance - scroll * config.zoomSensitivity, config.minDistance, config.maxDistance);
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.cKey.wasPressedThisFrame)
            config.followRotation = !config.followRotation;
    }
}
