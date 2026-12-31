using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player Input -> TankShooter -> TankConfig -> Projectile -> Collision.
/// Fires bursts of shots; after the burst is spent, reloads before firing again.
/// </summary>
public class TankShooter : MonoBehaviour
{
    [SerializeField] private TankConfig config;
    [SerializeField] private Transform firePoint;

    private int shotsLeftInBurst;
    private float fireTimer;
    private float reloadTimer;

    private void Awake()
    {
        if (firePoint == null)
            firePoint = transform.Find("TurretPivot/BarrelPivot/FirePoint");

        shotsLeftInBurst = config != null ? config.burstSize : 0;
    }

    private void Update()
    {
        if (config == null || firePoint == null || config.projectilePrefab == null) return;

        if (reloadTimer > 0f)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0f)
            {
                reloadTimer = 0f;
                shotsLeftInBurst = config.burstSize;
            }
            return;
        }

        bool wantsToFire = false;
        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;
        if (mouse != null) wantsToFire |= mouse.leftButton.isPressed;
        if (keyboard != null) wantsToFire |= keyboard.spaceKey.isPressed;

        fireTimer -= Time.deltaTime;
        if (wantsToFire && shotsLeftInBurst > 0 && fireTimer <= 0f)
        {
            Fire();
            shotsLeftInBurst--;
            fireTimer = 1f / Mathf.Max(0.01f, config.fireRate);

            if (shotsLeftInBurst <= 0)
            {
                reloadTimer = config.reloadTime;
                Debug.Log($"[TankShooter] Reloading for {config.reloadTime}s");
            }
        }
    }

    private void Fire()
    {
        GameObject shell = Instantiate(config.projectilePrefab, firePoint.position, firePoint.rotation);
        Projectile projectile = shell.GetComponent<Projectile>();
        if (projectile != null)
            projectile.Configure(config.projectileSpeed, config.damage, config.projectileLifetime);
    }

    public bool IsReloading => reloadTimer > 0f;
    public int ShotsLeftInBurst => shotsLeftInBurst;
    public TankConfig CombatConfig => config;
}
