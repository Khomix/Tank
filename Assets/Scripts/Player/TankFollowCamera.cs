using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Instant third-person chase camera that rotates together with the tank.
/// No smoothing or delay: position and rotation are applied directly every frame.
/// RMB drag orbits, wheel zooms, C toggles rotation-follow.
/// </summary>
public class TankFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 8f, -12f);
    [SerializeField] private float lookHeight = 1f;
    [SerializeField] private float orbitSensitivity = 0.25f;
    [SerializeField] private float zoomSensitivity = 1.5f;
    [SerializeField] private float minDistance = 5f;
    [SerializeField] private float maxDistance = 30f;
    [SerializeField] private float minPitch = 8f;
    [SerializeField] private float maxPitch = 75f;

    private float orbitYaw;
    private float orbitPitch;
    private float distance;
    private bool followRotation = true;

    public Transform Target
    {
        get => target;
        set => target = value;
    }

    private void Awake()
    {
        distance = Mathf.Clamp(offset.magnitude, minDistance, maxDistance);
        Vector3 dir = offset.normalized;
        orbitPitch = Mathf.Clamp(
            Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg, minPitch, maxPitch);
        orbitYaw = 0f;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        HandleInput();

        Vector3 anchor = target.position + Vector3.up * lookHeight;
        Quaternion baseRotation = followRotation ? target.rotation : Quaternion.identity;
        Quaternion orbitRotation = baseRotation * Quaternion.Euler(0f, orbitYaw, 0f);
        Vector3 direction = orbitRotation * (Quaternion.Euler(orbitPitch, 0f, 0f) * Vector3.back);

        transform.position = anchor + direction * distance;
        transform.rotation = Quaternion.LookRotation(anchor - transform.position);
    }

    private void HandleInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                orbitYaw += delta.x * orbitSensitivity;
                orbitPitch = Mathf.Clamp(orbitPitch + delta.y * orbitSensitivity, minPitch, maxPitch);
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (!Mathf.Approximately(scroll, 0f))
                distance = Mathf.Clamp(distance - scroll * zoomSensitivity, minDistance, maxDistance);
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.cKey.wasPressedThisFrame)
            followRotation = !followRotation;
    }
}
