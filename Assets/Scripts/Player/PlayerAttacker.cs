using UnityEngine;

public class PlayerAttacker : MonoBehaviour
{
    [Header("Damage Settings")]
    public float baseDamage = 10f;
    public float inRhythmMultiplier = 2f;
    public float perfectHitMultiplier = 1.5f;

    [Header("Hit Windows")]
    public float rhythmWindow = 0.15f;
    public float perfectWindow = 0.05f;

    [Header("Combo")]
    public int combo = 0;
    public float comboDamageMultiplier = 0.1f;

    [Header("Visual")]
    public GameObject attackFlashEffect;

    private Enemy targetEnemy;
    private Player player;

    public System.Action<HitResult> OnAttackPerformed;

    public struct HitResult
    {
        public bool inRhythm;
        public bool isPerfect;
        public float totalDamage;
        public int combo;
        public float accuracy;
    }

    void Start()
    {
        player = GetComponent<Player>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            PerformRhythmAttack();

        FindTarget();
    }

    void FindTarget()
    {
        targetEnemy = FindObjectOfType<Enemy>();
    }

    void PerformRhythmAttack()
    {
        if (targetEnemy == null)
        {
            Debug.Log("Нет цели для атаки!");

            return;
        }

        if (attackFlashEffect != null)
        {
            GameObject effect = Instantiate(attackFlashEffect, transform.position, Quaternion.identity);
            Destroy(effect, 0.2f);
        }

        float distanceToBeat = RhythmManager.Instance.GetDistanceToNearestBeat();
        float accuracy = RhythmManager.Instance.GetRhythmAccuracy();
        bool inRhythm = distanceToBeat <= rhythmWindow;
        bool isPerfect = distanceToBeat <= perfectWindow;

        HitResult result = new HitResult();
        result.inRhythm = inRhythm;
        result.isPerfect = isPerfect;
        result.accuracy = accuracy;

        float finalDamage = baseDamage;

        if (inRhythm)
        {
            finalDamage *= inRhythmMultiplier;

            if (isPerfect)
            {
                finalDamage *= perfectHitMultiplier;
                combo++;
                Debug.Log($"PERFECT! Атака в такт с идеальным попаданием!");
            }
            else
            {
                combo = Mathf.Max(0, combo - 1);
                Debug.Log($"GOOD! Атака в такт!");
            }

            float comboBonus = 1f + (combo * comboDamageMultiplier);
            finalDamage *= comboBonus;
        }
        else
        {
            finalDamage = baseDamage;
            combo = 0;

            Debug.Log($"Обычная атака! Попадание не в такт");
        }

        result.totalDamage = finalDamage;
        result.combo = combo;

        targetEnemy.TakeDamage(finalDamage);
        OnAttackPerformed?.Invoke(result);

        if (RhythmFeedbackUI.Instance != null)
            RhythmFeedbackUI.Instance.ShowAttackResult(result);

        Debug.Log($"Урон: {finalDamage:F0} (база {baseDamage} x ритм {inRhythmMultiplier} x комбо {1f + combo * comboDamageMultiplier:F1})");
    }
}