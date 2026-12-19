using UnityEngine;
using TMPro;

//Script writing assisted by ChatGPT.
//ChatGPT was asked to refine certain aspects of the script,
//this was done for the making of PointsEarned (the floating text that tells you how many points you got).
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

    //The scene is initialized on start.
    private void Awake()
    {
        Instance = this;
    }

    //All variables are initialized on start.
    private void Start()
    {
        timeRemaining = timeLimit;
        IsGameActive = false;

        UpdateUI();

        if (gameOverText != null)
            gameOver.gameObject.SetActive(false);
    }

    //Every update, the code checks the timer to see if it has reached 0.
    //If it has reached 0, the EndGame() function is triggered.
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

    //If the game is not active, this code starts it, along with setting IsGameActive to true.
    public void StartGame()
    {
        if (IsGameActive)
            return;

        timeRemaining = timeLimit;
        IsGameActive = true;
        score = 0;
        UpdateUI();
    }

    //Depending on the donut's tag, a different number of points will be awarded.
    //This switch case is used for the text that appears to tell you how many points you got.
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

    //This switch case is used for the actual score value which shows up in the UI and when the game ends.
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
    }

    //IsGameActive is set to false, and the GameOverPanel is shown.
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

    //This sets up the formatting for the time and score UI.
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

