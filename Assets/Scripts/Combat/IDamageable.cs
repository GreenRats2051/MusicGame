using UnityEngine;

public interface IDamageable
{
    float Health { get; }
    float MaxHealth { get; }
    void TakeDamage(float damage);
    bool IsAlive { get; }
}