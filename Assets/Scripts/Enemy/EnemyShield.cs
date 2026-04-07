using UnityEngine;
using System.Collections;

public class EnemyShield : MonoBehaviour
{
    [Header("Visual")]
    public GameObject shieldVisual;

    public bool IsActive { get; private set; } = false;

    public System.Action OnShieldActivated;
    public System.Action OnShieldDeactivated;

    public void Activate(float duration)
    {
        StartCoroutine(ShieldCoroutine(duration));
    }

    private IEnumerator ShieldCoroutine(float duration)
    {
        IsActive = true;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        OnShieldActivated?.Invoke();
        Debug.Log($"Враг активировал щит на {duration} сек");

        yield return new WaitForSeconds(duration);

        IsActive = false;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        OnShieldDeactivated?.Invoke();
    }
}