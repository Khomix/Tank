using UnityEngine;

/// <summary>Speed and movement parameters of the player tank.</summary>
[CreateAssetMenu(fileName = "TankMovementConfig", menuName = "Tank/Configs/Movement")]
public class TankMovementConfig : ScriptableObject
{
    [Header("Speed")]
    public float moveSpeed = 7f;
    public float reverseSpeed = 4f;
    public float turnSpeed = 110f;
    public float acceleration = 12f;

    [Header("Ground check")]
    public LayerMask groundMask = ~0;
    public float groundCheckDistance = 0.35f;
}
