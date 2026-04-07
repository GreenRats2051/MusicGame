using UnityEngine;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class RhythmFeedbackUI : MonoBehaviour
{
    public static RhythmFeedbackUI Instance { get; private set; }

    [Header("Hit Feedback")]
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI comboText;
    public TextMeshProUGUI damageText;

    [Header("Rhythm Indicator")]
    public Image rhythmIndicator;
    public Color normalColor = new Color(1f, 1f, 1f, 0.3f);
    public Color beatColor = new Color(1f, 1f, 1f, 1f);
    public Color strongBeatColor = new Color(1f, 0.5f, 0f, 1f);
    public float beatFlashDuration = 0.1f;

    [Header("Rhythm Meter")]
    public Slider rhythmMeterSlider;
    public Image rhythmMeterFill;
    public Gradient rhythmGradient;

    [Header("Animation")]
    public Animator rhythmIndicatorAnimator;
    public string beatTriggerName = "OnBeat";
    public string strongBeatTriggerName = "OnStrongBeat";

    private Coroutine flashCoroutine;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (RhythmManager.Instance != null)
            RhythmManager.Instance.OnBeat += OnBeat;

        if (rhythmIndicator != null)
            rhythmIndicator.color = normalColor;
    }

    private void Update()
    {
        UpdateRhythmMeter();
    }

    private void OnBeat(int beatNumber, bool isStrong)
    {
        if (rhythmIndicator != null)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(FlashIndicator(isStrong));
        }

        if (rhythmIndicatorAnimator != null)
        {
            if (isStrong)
                rhythmIndicatorAnimator.SetTrigger(strongBeatTriggerName);
            else
                rhythmIndicatorAnimator.SetTrigger(beatTriggerName);
        }
    }

    private IEnumerator FlashIndicator(bool isStrong)
    {
        Color targetColor = isStrong ? strongBeatColor : beatColor;
        rhythmIndicator.color = targetColor;

        float elapsed = 0f;

        while (elapsed < beatFlashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / beatFlashDuration;
            rhythmIndicator.color = Color.Lerp(targetColor, normalColor, t);

            yield return null;
        }

        rhythmIndicator.color = normalColor;
    }

    public void ShowAttackResult(PlayerAttacker.HitResult result)
    {
        if (feedbackText != null)
        {
            if (result.inRhythm)
            {
                if (result.isPerfect)
                {
                    feedbackText.text = "PERFECT!";
                    feedbackText.color = new Color(1f, 0.8f, 0f);
                }
                else
                {
                    feedbackText.text = "GOOD!";
                    feedbackText.color = Color.green;
                }
            }
            else
            {
                feedbackText.text = "MISS!";
                feedbackText.color = Color.red;
            }

            if (damageText != null)
            {
                damageText.text = $"-{result.totalDamage:F0}";
                damageText.color = result.inRhythm ? Color.yellow : Color.white;

                damageText.transform.localScale = Vector3.one;
                StartCoroutine(AnimateDamageText());
            }

            UpdateComboDisplay(result.combo);

            if (result.inRhythm && rhythmIndicator != null)
                StartCoroutine(PulseIndicator());

            CancelInvoke(nameof(ClearFeedback));
            Invoke(nameof(ClearFeedback), 0.8f);
        }
    }

    IEnumerator AnimateDamageText()
    {
        Vector3 originalScale = damageText.transform.localScale;
        float elapsed = 0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = 1f + (1f - t) * 0.5f;
            damageText.transform.localScale = new Vector3(scale, scale, 1f);

            yield return null;
        }

        damageText.transform.localScale = originalScale;
    }

    IEnumerator PulseIndicator()
    {
        if (rhythmIndicator == null)
            yield break;

        Color originalColor = rhythmIndicator.color;
        float elapsed = 0f;
        float duration = 0.15f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float alpha = Mathf.Lerp(1f, normalColor.a, t);
            rhythmIndicator.color = new Color(beatColor.r, beatColor.g, beatColor.b, alpha);

            yield return null;
        }

        rhythmIndicator.color = originalColor;
    }

    public void UpdateComboDisplay(int combo)
    {
        if (comboText != null)
        {
            if (combo > 1)
                comboText.text = $"x{combo} COMBO!";
            else
                comboText.text = "";
        }
    }

    void UpdateRhythmMeter()
    {
        if (rhythmMeterSlider != null && RhythmManager.Instance != null)
        {
            float progress = RhythmManager.Instance.GetBeatProgress();
            rhythmMeterSlider.value = progress;

            if (rhythmMeterFill != null && rhythmGradient != null)
                rhythmMeterFill.color = rhythmGradient.Evaluate(progress);
        }
    }

    void ClearFeedback()
    {
        if (feedbackText != null)
            feedbackText.text = "";
    }

    void OnDestroy()
    {
        if (RhythmManager.Instance != null)
            RhythmManager.Instance.OnBeat -= OnBeat;
    }
}