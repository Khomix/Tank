using UnityEngine;

/// <summary>Turret/barrel aiming sensitivity and rotation limits.</summary>
[CreateAssetMenu(fileName = "TankAimConfig", menuName = "Tank/Configs/Aim Sensitivity")]
public class TankAimConfig : ScriptableObject
{
    [Header("Mouse sensitivity")]
    public float mouseSensitivity = 0.35f;

    [Header("Keyboard rotation speed (deg/s)")]
    public float turretSpeed = 90f;
    public float barrelSpeed = 45f;

    [Header("Barrel elevation limits (deg)")]
    public float minPitch = -10f;
    public float maxPitch = 25f;
}
