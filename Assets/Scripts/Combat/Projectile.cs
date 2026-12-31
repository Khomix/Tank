using UnityEngine;

/// <summary>Shell created by TankShooter. Moves forward and applies damage on collision.</summary>
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    private float speed;
    private int damage;
    private bool configured;

    public void Configure(float projectileSpeed, int projectileDamage, float projectileLifetime)
    {
        speed = projectileSpeed;
        damage = projectileDamage;
        configured = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, projectileLifetime);
    }

    private void FixedUpdate()
    {
        if (!configured) return;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        DamageableTarget target = collision.gameObject.GetComponentInParent<DamageableTarget>();
        if (target != null)
            target.TakeDamage(damage);

        Destroy(gameObject);
    }
}
