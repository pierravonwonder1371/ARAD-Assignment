using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private float timeLimit = 60f;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private TMP_Text gameOverText;

    private float timeRemaining;
    private int score = 0;

    public bool IsGameActive { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        timeRemaining = timeLimit;
        IsGameActive = false;

        UpdateUI();

        if (gameOverText != null)
            gameOver.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!IsGameActive)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
        }

        UpdateUI();
    }

    public void StartGame()
    {
        if (IsGameActive)
            return;

        timeRemaining = timeLimit;
        IsGameActive = true;
        score = 0;
        Debug.Log("Game Started!");

        UpdateUI();
    }

    public int GetPoints(string donutTag)
    {
        switch (donutTag)
        {
            case "Regular":
                return 1;

            case "Choco":
                return 2;

            case "Rainbow":
                return 5;

            default:
                return 0;
        }
    }

    public void AddPoint(string donutTag)
    {
        if (!IsGameActive)
            return;

        switch (donutTag)
        {
            case "Regular":
                score += 1;
                break;

            case "Choco":
                score += 2;
                break;

            case "Rainbow":
                score += 5;
                break;
        }

        UpdateUI();

        Debug.Log("Current Score: " + score);
    }

    private void EndGame()
    {
        IsGameActive = false;

        Debug.Log("Game Over! Final Score: " + score);

        if (gameOverText != null)
        {
            gameOverText.text = "Game Over!\nHere's your score: " + score;
            gameOver.gameObject.SetActive(true);
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.CeilToInt(timeRemaining % 60f);

            if (seconds >= 60)
            {
                minutes++;
                seconds = 0;
            }

            timerText.text =
                string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}

