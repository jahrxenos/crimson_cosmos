using UnityEngine;

public class GameControllerScript : MonoBehaviour
{
    public UnityEngine.UI.Text scoreText;
    public UnityEngine.UI.Text shieldText;
    public UnityEngine.UI.Text bonusTimerText;
    public UnityEngine.UI.Text gameTimeText;
    public UnityEngine.UI.Button startButton;
    public GameObject menu;

    int score = 0;
    public bool isStarted = false;
    public static GameControllerScript instance;

    float gameStartTime;

    void Start()
    {
        instance = this;
        if (gameTimeText != null) gameTimeText.gameObject.SetActive(false);
        startButton.onClick.AddListener(delegate
        {
            menu.SetActive(false);
            isStarted = true;
            score = 0;
            scoreText.text = "Score: 0";
            gameStartTime = Time.time;
        });
    }

    public void increaseScore(int increment)
    {
        score += increment;
        scoreText.text = "Score: " + score;
    }

    public void UpdateShields(int shields)
    {
        if (shieldText != null)
            shieldText.text = "Щиты: " + shields;
    }

    public void UpdateBonusTimer(float secondsLeft)
    {
        if (bonusTimerText != null)
            bonusTimerText.text = "Следующий бонус: " + Mathf.CeilToInt(secondsLeft) + "с";
    }

    public void OnPlayerDied()
    {
        isStarted = false;
        float duration = Time.time - gameStartTime;
        int minutes = (int)(duration / 60);
        int seconds = (int)(duration % 60);
        if (gameTimeText != null)
        {
            gameTimeText.gameObject.SetActive(true);
            gameTimeText.text = "Время игры: " + minutes + ":" + seconds.ToString("D2");
        }
    }
}
