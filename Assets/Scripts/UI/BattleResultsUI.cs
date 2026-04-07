using UnityEngine;
using UnityEngine.UI;

public class BattleResultsUI : MonoBehaviour
{
    public Button restartButton;
    public Button menuButton;

    void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartBattle);

        if (menuButton != null)
            menuButton.onClick.AddListener(ReturnToMenu);
    }

    void RestartBattle()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    void ReturnToMenu()
    {
        Time.timeScale = 1f;
        Debug.Log("Возврат в главное меню");
    }
}