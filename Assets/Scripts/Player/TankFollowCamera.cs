using UnityEngine;

/// <summary>
/// Smooth third-person camera that follows and stays behind the tank.
/// </summary>
public class TankFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 8f, -12f);
    [SerializeField] private float lookHeight = 1f;
    [SerializeField] private float positionSmoothTime = 0.25f;
    [SerializeField] private float rotationSmoothSpeed = 6f;

    private Vector3 velocity;
    private bool hasInitialRotation;

    public Transform Target
    {
        get => target;
        set => target = value;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + target.rotation * offset;
        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPosition, ref velocity, positionSmoothTime);

        Vector3 lookTarget = target.position + Vector3.up * lookHeight;
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position);

        if (!hasInitialRotation)
        {
            transform.rotation = desiredRotation;
            hasInitialRotation = true;
        }
        else
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation, desiredRotation, rotationSmoothSpeed * Time.deltaTime);
        }
    }
}
