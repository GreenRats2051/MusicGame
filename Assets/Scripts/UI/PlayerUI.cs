using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    public Player player;
    public PlayerShield playerShield;

    [Header("Health")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;

    [Header("Shield")]
    public Image shieldIcon;
    public TextMeshProUGUI shieldStatusText;
    public Image shieldCooldownOverlay;

    void Start()
    {
        if (player != null)
        {
            playerShield = player.GetComponent<PlayerShield>();
            player.OnHealthChanged += UpdateHealthUI;
        }
    }

    void Update()
    {
        UpdateShieldUI();
    }

    void UpdateHealthUI(float current, float max)
    {
        if (healthSlider != null)
            healthSlider.value = current / max;

        if (healthText != null)
            healthText.text = $"{current:F0}/{max:F0}";
    }

    void UpdateShieldUI()
    {
        if (playerShield != null)
            return;

        if (shieldStatusText != null)
        {
            if (playerShield.IsShieldActive)
                shieldStatusText.text = "SHIELD ACTIVE";
            else if (playerShield.IsOnCooldown)
                shieldStatusText.text = "SHIELD COOLDOWN";
            else
                shieldStatusText.text = "SHIELD READY";
        }

        if (shieldIcon != null)
        {
            Color color = shieldIcon.color;

            if (playerShield.IsShieldActive)
                color.a = 1f;
            else if (playerShield.IsOnCooldown)
                color.a = 0.3f;
            else
                color.a = 0.6f;

            shieldIcon.color = color;
        }

        if (shieldCooldownOverlay != null && playerShield.IsOnCooldown)
            shieldCooldownOverlay.gameObject.SetActive(true);
        else if (shieldCooldownOverlay != null)
            shieldCooldownOverlay.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (player != null)
            player.OnHealthChanged -= UpdateHealthUI;
    }
}