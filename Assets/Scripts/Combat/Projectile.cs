using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float speed = 10f;
    private float damage = 20f;
    private bool isEnemyProjectile = true;

    public void Initialize(float damageAmount, bool fromEnemy, float projectileSpeed = 10f)
    {
        damage = damageAmount;
        isEnemyProjectile = fromEnemy;
        speed = projectileSpeed;
    }

    void Update()
    {
        Vector3 direction = isEnemyProjectile ? Vector3.left : Vector3.right;
        transform.Translate(direction * speed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x) > 15f)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isEnemyProjectile && other.CompareTag("Player"))
        {
            IDamageable damageable = other.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);
                Debug.Log($"Снаряд попал в игрока, урон: {damage}");
            }

            Destroy(gameObject);
        }
        else if (!isEnemyProjectile && other.CompareTag("Enemy"))
        {
            IDamageable damageable = other.GetComponent<IDamageable>();

            if (damageable != null)
                damageable.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}