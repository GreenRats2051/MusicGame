using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Settings")]
    public EnemyPattern pattern;
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Components")]
    public EnemyShooter shooter;
    public EnemyShield shield;

    public float Health => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsAlive => currentHealth > 0;

    public System.Action<float, float> OnHealthChanged;
    public System.Action OnDeath;
    public System.Action<float> OnDamageTaken;

    private void Start()
    {
        currentHealth = maxHealth;

        if (pattern == null)
            pattern = EnemyPattern.CreateDefaultPattern();

        RhythmManager.Instance.OnBeat += OnBeat;
        RhythmManager.Instance.OnSongLoopComplete += OnSongLoop;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void OnBeat(int beatNumber, bool isStrong)
    {
        if (IsAlive)
        {
            foreach (var action in pattern.actions)
            {
                if (action.beatNumber == beatNumber)
                {
                    ExecuteAction(action);
                    break;
                }
            }
        }
    }

    private void ExecuteAction(EnemyAction action)
    {
        switch (action.type)
        {
            case EnemyAction.ActionType.Shoot:
                shooter?.Shoot();
                break;
            case EnemyAction.ActionType.Shield:
                shield?.Activate(action.shieldDuration);
                break;
        }
    }

    public void TakeDamage(float damage)
    {
        if (IsAlive)
        {
            if (shield != null && shield.IsActive)
            {
                Debug.Log("Щит врага заблокировал урон!");
                OnDamageTaken?.Invoke(0);
                return;
            }

            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);

            Debug.Log($"Враг получил {damage} урона. Осталось HP: {currentHealth}/{maxHealth}");

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnDamageTaken?.Invoke(damage);

            if (currentHealth <= 0)
                Die();
        }
    }

    private void Die()
    {
        Debug.Log("Враг побеждён!");
        OnDeath?.Invoke();

        if (RhythmManager.Instance != null)
            RhythmManager.Instance.OnBeat -= OnBeat;

        enabled = false;

        if (shooter != null)
            shooter.enabled = false;
        if (shield != null)
            shield.enabled = false;
    }

    private void OnSongLoop()
    {
        Debug.Log("Паттерн врага перезапущен");
    }

    private void OnDestroy()
    {
        if (RhythmManager.Instance != null)
            RhythmManager.Instance.OnBeat -= OnBeat;
    }
}