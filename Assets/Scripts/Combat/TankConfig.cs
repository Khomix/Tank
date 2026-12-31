using UnityEngine;

/// <summary>Combat parameters: burst, reload, and projectile characteristics.</summary>
[CreateAssetMenu(fileName = "TankConfig", menuName = "Tank/Configs/Combat")]
public class TankConfig : ScriptableObject
{
    [Header("Projectile")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 35f;
    public int damage = 25;
    public float projectileLifetime = 3f;

    [Header("Burst & reload")]
    [Min(1)] public int burstSize = 5;
    public float fireRate = 5f;
    public float reloadTime = 2.5f;
}
