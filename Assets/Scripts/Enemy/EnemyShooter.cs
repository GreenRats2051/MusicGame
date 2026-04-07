using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("Shoot Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shootDamage = 20f;
    public float projectileSpeed = 10f;

    public System.Action OnShotFired;

    public void Shoot()
    {
        if (projectilePrefab != null && firePoint != null)
        {
            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Projectile projectile = proj.GetComponent<Projectile>();

            if (projectile != null)
                projectile.Initialize(shootDamage, true, projectileSpeed);

            OnShotFired?.Invoke();
            Debug.Log("Враг стреляет!");
        }
    }
}