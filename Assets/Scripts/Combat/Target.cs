using UnityEngine;

/// <summary>Simple destructible target for testing projectile collisions.</summary>
public class Target : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth = Mathf.Max(0, currentHealth - amount);
        Debug.Log($"[Target] {name}: -{amount} HP ({currentHealth}/{maxHealth})");

        if (currentHealth <= 0)
            Destroy(gameObject);
    }

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
}
