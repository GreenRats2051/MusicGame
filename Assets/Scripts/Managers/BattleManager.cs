using UnityEngine;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    [Header("References")]
    public Player player;
    public Enemy enemy;

    [Header("UI Panels")]
    public GameObject battleResultsPanel;
    public TMPro.TextMeshProUGUI resultTitleText;
    public TMPro.TextMeshProUGUI battleStatsText;

    [Header("Battle Settings")]
    public bool endBattleWhenMusicEnds = true;
    public float resultsDisplayTime = 5f;

    private bool battleEnded = false;
    private BattleResult battleResult;
    private float battleStartTime;
    private float musicDuration;

    public class BattleResult
    {
        public bool playerWon;
        public string winnerName;
        public float battleDuration;
        public float playerFinalHealth;
        public float enemyFinalHealth;
        public int playerTotalAttacks;
        public int playerPerfectHits;
        public int playerGoodHits;
        public int playerMisses;
        public int enemyShotsFired;
        public int enemyShieldsActivated;
        public float maxComboAchieved;
    }

    void Start()
    {
        battleStartTime = Time.time;

        if (RhythmManager.Instance != null && RhythmManager.Instance.musicSource != null)
            musicDuration = RhythmManager.Instance.musicSource.clip.length;

        battleResultsPanel?.SetActive(false);

        if (player != null)
        {
            player.OnDeath += OnPlayerDeath;
            player.playerAttacker.OnAttackPerformed += OnAttackPerformed;
        }

        if (enemy != null)
        {
            enemy.OnDeath += OnEnemyDeath;

            if (enemy.shooter != null)
                enemy.shooter.OnShotFired += OnEnemyShot;
            if (enemy.shield != null)
                enemy.shield.OnShieldActivated += OnEnemyShield;
        }

        if (RhythmManager.Instance != null && endBattleWhenMusicEnds)
            RhythmManager.Instance.OnSongLoopComplete += OnMusicEnd;
    }

    void Update()
    {
        if (!battleEnded)
        {
            if (player != null && !player.IsAlive)
                EndBattle(false);
            else if (enemy != null && !enemy.IsAlive)
                EndBattle(true);
        }
    }

    void OnPlayerDeath()
    {
        if (!battleEnded)
            EndBattle(false);
    }

    void OnEnemyDeath()
    {
        if (!battleEnded)
            EndBattle(true);
    }

    void OnMusicEnd()
    {
        if (!battleEnded)
            EndBattle(player != null && player.IsAlive && (enemy == null || !enemy.IsAlive || player.Health >= enemy.Health));
    }

    void OnAttackPerformed(PlayerAttacker.HitResult result)
    {
        battleResult.playerTotalAttacks++;

        if (result.inRhythm)
        {
            if (result.isPerfect)
                battleResult.playerPerfectHits++;
            else
                battleResult.playerGoodHits++;
        }
        else
        {
            battleResult.playerMisses++;
        }

        if (result.combo > battleResult.maxComboAchieved)
            battleResult.maxComboAchieved = result.combo;
    }

    void OnEnemyShot()
    {
        battleResult.enemyShotsFired++;
    }

    void OnEnemyShield()
    {
        battleResult.enemyShieldsActivated++;
    }

    void EndBattle(bool playerWon)
    {
        if (!battleEnded)
        {
            battleEnded = true;

            battleResult = new BattleResult();
            battleResult.playerWon = playerWon;
            battleResult.winnerName = playerWon ? "Игрок" : "Враг";
            battleResult.battleDuration = Time.time - battleStartTime;
            battleResult.playerFinalHealth = player != null ? player.Health : 0;
            battleResult.enemyFinalHealth = enemy != null ? enemy.Health : 0;

            if (RhythmManager.Instance != null && RhythmManager.Instance.musicSource != null)
                RhythmManager.Instance.musicSource.Stop();

            ShowBattleResults();

            Time.timeScale = 0.2f;

            StartCoroutine(ResetTimeScaleAfterDelay(1f));
        }
    }

    void ShowBattleResults()
    {
        battleResultsPanel?.SetActive(true);

        if (resultTitleText != null)
        {
            resultTitleText.text = battleResult.playerWon ? "ПОБЕДА!" : "ПОРАЖЕНИЕ!";
            resultTitleText.color = battleResult.playerWon ? Color.green : Color.red;
        }

        if (battleStatsText != null)
            battleStatsText.text = GenerateStatsText();
    }

    string GenerateStatsText()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        sb.AppendLine($"<b>Длительность боя:</b> {battleResult.battleDuration:F1} сек");
        sb.AppendLine();
        sb.AppendLine($"<b>Здоровье игрока:</b> {battleResult.playerFinalHealth:F0}/{player?.MaxHealth ?? 100}");
        sb.AppendLine($"<b>Здоровье врага:</b> {battleResult.enemyFinalHealth:F0}/{enemy?.MaxHealth ?? 100}");
        sb.AppendLine();
        sb.AppendLine($"<b>Статистика атак игрока:</b>");
        sb.AppendLine($"  Всего атак: {battleResult.playerTotalAttacks}");
        sb.AppendLine($"  PERFECT: {battleResult.playerPerfectHits}");
        sb.AppendLine($"  GOOD: {battleResult.playerGoodHits}");
        sb.AppendLine($"  MISS: {battleResult.playerMisses}");
        sb.AppendLine($"  Макс. комбо: x{battleResult.maxComboAchieved}");
        sb.AppendLine();
        sb.AppendLine($"<b>Статистика врага:</b>");
        sb.AppendLine($"  Выстрелов: {battleResult.enemyShotsFired}");
        sb.AppendLine($"  Щитов активировано: {battleResult.enemyShieldsActivated}");

        float accuracy = battleResult.playerTotalAttacks > 0 ? (float)(battleResult.playerPerfectHits + battleResult.playerGoodHits) / battleResult.playerTotalAttacks * 100f : 0f;
        sb.AppendLine();
        sb.AppendLine($"<b>Точность:</b> {accuracy:F1}%");

        return sb.ToString();
    }

    IEnumerator ResetTimeScaleAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Time.timeScale = 0f; // Полная остановка для просмотра результатов
    }

    public void RestartBattle()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        Debug.Log("Возврат в меню");
    }

    void OnDestroy()
    {
        if (player != null)
        {
            player.OnDeath -= OnPlayerDeath;

            if (player.playerAttacker != null)
                player.playerAttacker.OnAttackPerformed -= OnAttackPerformed;
        }

        if (enemy != null)
        {
            enemy.OnDeath -= OnEnemyDeath;

            if (enemy.shooter != null)
                enemy.shooter.OnShotFired -= OnEnemyShot;
            if (enemy.shield != null)
                enemy.shield.OnShieldActivated -= OnEnemyShield;
        }

        if (RhythmManager.Instance != null)
            RhythmManager.Instance.OnSongLoopComplete -= OnMusicEnd;
    }
}