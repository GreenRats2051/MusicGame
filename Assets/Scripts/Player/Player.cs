using UnityEngine;

public class Player : MonoBehaviour, IDamageable
{
    [Header("Player Stats")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Components")]
    public PlayerShield playerShield;
    public PlayerAttacker playerAttacker;

    public float Health => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsAlive => currentHealth > 0;

    public System.Action<float, float> OnHealthChanged;
    public System.Action OnDeath;
    public System.Action<float> OnDamageTaken;

    void Start()
    {
        currentHealth = maxHealth;

        if (playerShield == null)
            playerShield = GetComponent<PlayerShield>();
        if (playerAttacker == null)
            playerAttacker = GetComponent<PlayerAttacker>();

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (IsAlive)
        {
            float finalDamage = damage;
            bool wasBlocked = false;

            if (playerShield != null && playerShield.IsShieldActive)
            {
                finalDamage = playerShield.ProcessDamage(damage);

                if (finalDamage <= 0)
                {
                    wasBlocked = true;
                    Debug.Log("Щит полностью заблокировал урон!");
                }
            }

            if (finalDamage <= 0 && wasBlocked)
                return;

            currentHealth -= finalDamage;
            currentHealth = Mathf.Max(0, currentHealth);

            Debug.Log($"Игрок получил {finalDamage} урона. Осталось HP: {currentHealth}/{maxHealth}");

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnDamageTaken?.Invoke(finalDamage);

            if (currentHealth <= 0)
                Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsAlive)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log($"Игрок восстановил {amount} HP. Текущее HP: {currentHealth}");
        }
    }

    private void Die()
    {
        Debug.Log("Игрок погиб!");
        OnDeath?.Invoke();

        enabled = false;

        if (playerAttacker != null)
            playerAttacker.enabled = false;
        if (playerShield != null)
            playerShield.enabled = false;
    }
}