using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem.EnhancedTouch;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TrashSpawner spawner;
    public GameObject hudPanel, gameOverPanel, pausePanel;
    public TMP_Text scoreText, timerText, feedbackText, finalScoreText;
    public Image flashOverlay;

    public float timeLimit = 60f;
    public float bonusTimePerCorrect = 2f;   // set to 0 for a strict countdown

    int score;
    int correctCount, wrongCount;
    float timeLeft;
    bool running;

    public bool IsPaused { get; private set; }

    void Awake()
    {
        Instance = this;
        EnhancedTouchSupport.Enable();
        Time.timeScale = 1f;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        EnhancedTouchSupport.Disable();
    }

    public void StartGame()
    {
        score = 0; correctCount = 0; wrongCount = 0;
        timeLeft = timeLimit;
        running = true;
        IsPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        hudPanel.SetActive(true);
        feedbackText.text = "";
        timerText.color = Color.white;
        UpdateUI();
        spawner.SpawnNext();
    }

    void Update()
    {
        if (!running || IsPaused) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) { timeLeft = 0f; EndGame(); }

        timerText.text = " " + Mathf.CeilToInt(timeLeft);
        timerText.color = timeLeft <= 10f ? new Color(0.96f, 0.26f, 0.21f) : Color.white;
    }

    public void Submit(TrashItem item, Bin bin)
    {
        if (!running || IsPaused) return;

        if (item.type == bin.type)
        {
            score += 10;
            correctCount++;
            timeLeft += bonusTimePerCorrect;
            feedbackText.text = "Correct! " + item.tip;
            AudioManager.Instance.PlayCorrect();
            StartCoroutine(Flash(new Color(0.30f, 0.69f, 0.31f, 0.35f)));   // green
        }
        else
        {
            score = Mathf.Max(0, score - 5);
            wrongCount++;
            feedbackText.text = "Oops! " + item.itemName + " goes in " + item.type + ". " + item.tip;
            AudioManager.Instance.PlayWrong();
            StartCoroutine(Flash(new Color(0.96f, 0.26f, 0.21f, 0.35f)));   // red
        }

        UpdateUI();
        spawner.SpawnNext();
    }

    void UpdateUI() { scoreText.text = " " + score; }

    void EndGame()
    {
        running = false;
        IsPaused = false;
        Time.timeScale = 1f;
        spawner.ClearCurrent();
        hudPanel.SetActive(false);
        pausePanel.SetActive(false);
        finalScoreText.text = "Final Score: " + score +
                              "\nCorrect: " + correctCount +
                              "   Wrong: " + wrongCount;
        gameOverPanel.SetActive(true);
    }

    // ---------- Pause ----------

    // Hook to the Pause button. Pauses immediately so no time is lost.
    public void PauseGame()
    {
        if (!running || IsPaused) return;
        IsPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    // Hook to the Resume button. Short delay so the bounce shows.
    public void ResumeGame()
    {
        StartCoroutine(After(() =>
        {
            pausePanel.SetActive(false);
            IsPaused = false;
            Time.timeScale = 1f;
        }));
    }

    // Auto-pause when the player leaves the app
    void OnApplicationPause(bool paused)
    {
        if (paused) PauseGame();
    }

    // ---------- Other ----------

    IEnumerator Flash(Color c)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.4f;
            flashOverlay.color = new Color(c.r, c.g, c.b, Mathf.Lerp(c.a, 0f, t));
            yield return null;
        }
    }

    public void PlayAgain() { StartCoroutine(After(StartGame)); }

    public void BackToMainMenu()
    {
        StartCoroutine(After(() =>
        {
            Time.timeScale = 1f;   // important: reset before reloading
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }));
    }

    IEnumerator After(System.Action a)
    {
        yield return new WaitForSecondsRealtime(0.25f);
        a();
    }
}