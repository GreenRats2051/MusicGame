using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerShield : MonoBehaviour
{
    [Header("Shield Settings")]
    public float shieldDuration = 2f;
    public bool breaksOnHit = true;
    public float damageReduction = 0f;
    public GameObject shieldVisual;

    [Header("Cooldown")]
    public float cooldown = 3f;
    public Image cooldownImage;

    public bool IsShieldActive { get; private set; }
    public bool IsOnCooldown { get; private set; }

    private Player player;
    private Coroutine shieldCoroutine;

    void Start()
    {
        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.LeftShift))
            ActivateShield();
    }

    public void ActivateShield()
    {
        if (!IsShieldActive && !IsOnCooldown)
        {
            if (shieldCoroutine != null)
                StopCoroutine(shieldCoroutine);

            shieldCoroutine = StartCoroutine(ShieldRoutine());
        }
    }

    IEnumerator ShieldRoutine()
    {
        IsShieldActive = true;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        Debug.Log("Игрок активировал щит!");

        float elapsed = 0f;

        while (elapsed < shieldDuration)
        {
            if (breaksOnHit && !IsShieldActive)
                break;

            elapsed += Time.deltaTime;

            yield return null;
        }

        IsShieldActive = false;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        Debug.Log("Щит игрока деактивирован");

        StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        IsOnCooldown = true;
        float elapsed = 0f;

        while (elapsed < cooldown)
        {
            elapsed += Time.deltaTime;

            if (cooldownImage != null)
                cooldownImage.fillAmount = 1f - (elapsed / cooldown);

            yield return null;
        }

        IsOnCooldown = false;

        if (cooldownImage != null)
            cooldownImage.fillAmount = 0f;
    }

    public float ProcessDamage(float incomingDamage)
    {
        if (IsShieldActive)
            return incomingDamage;

        float reducedDamage = incomingDamage * (1f - damageReduction);

        if (breaksOnHit)
        {
            IsShieldActive = false;

            if (shieldVisual != null)
                shieldVisual.SetActive(false);

            Debug.Log($"Щит заблокировал {incomingDamage - reducedDamage} урона и разрушился");

            if (shieldCoroutine != null)
                StopCoroutine(shieldCoroutine);

            StartCoroutine(CooldownRoutine());
        }
        else
        {
            Debug.Log($"Щит поглотил {incomingDamage - reducedDamage} урона");
        }

        return reducedDamage;
    }
}