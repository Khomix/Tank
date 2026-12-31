using UnityEngine;
using UnityEngine.UI;

/// <summary>Handles target health and updates the world-space HP slider above the target.</summary>
public class DamageableTarget : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Canvas healthBarCanvas;
    [SerializeField] private bool destroyOnDeath = true;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
        UpdateBar();
    }

    private void Update()
    {
        if (healthBarCanvas != null && Camera.main != null)
            healthBarCanvas.transform.rotation = Camera.main.transform.rotation;
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        UpdateBar();
        Debug.Log($"[DamageableTarget] {name}: -{amount} HP ({currentHealth}/{maxHealth})");

        if (currentHealth <= 0 && destroyOnDeath)
            Destroy(gameObject);
    }

    private void UpdateBar()
    {
        if (healthSlider == null) return;

        float ratio = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        healthSlider.value = ratio;

        if (healthSlider.fillRect != null)
        {
            Image fill = healthSlider.fillRect.GetComponent<Image>();
            if (fill != null) fill.color = Color.Lerp(Color.red, Color.green, ratio);
        }
    }

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public Slider HealthSlider => healthSlider;
}
