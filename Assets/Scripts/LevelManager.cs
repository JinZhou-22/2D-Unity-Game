using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("UI")]
    public GameObject winPanel;
    public GameObject losePanel;
    public TMP_Text loseText;

    [Header("Leaderboard UI")]
    public LeaderboardUI leaderboardUI;
    public bool showLeaderboardOnWin = true;
    public bool onlyShowLeaderboardInLevel2 = true;

    [Header("Scene Names")]
    public string nextSceneName = "Level2";
    public string mainMenuSceneName = "MainMenu";

    [Header("Init Settings")]
    public float initialScanDelay = 0.2f;

    [Header("Enemy System Reference")]
    public EnemySpawner enemySpawner;

    [Header("Win Condition")]
    public bool useKillTargetToWin = true;
    public int targetKillCount = 10;

    [Header("Time Limit")]
    public bool enableTimeLimit = true;
    public float levelTimeLimit = 60f;

    [Header("Leaderboard Save")]
    public string defaultPlayerName = "Player";
    public bool saveResultToLeaderboard = true;

    private int totalEnemies = 0;
    private int killedEnemies = 0;
    private bool levelCompleted = false;
    private bool levelFailed = false;
    private bool levelInitialized = false;
    private bool resultSaved = false;

    private float remainingTime;

    void Awake()
    {
        Time.timeScale = 1f;
        PlayerMovement.ResetPauseState();

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        PlayerMovement.ResetPauseState();

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (losePanel != null)
        {
            losePanel.SetActive(false);
        }

        if (enemySpawner == null)
        {
            enemySpawner = FindObjectOfType<EnemySpawner>();
        }

        if (leaderboardUI == null)
        {
            leaderboardUI = FindObjectOfType<LeaderboardUI>(true);
        }

        remainingTime = levelTimeLimit;
        resultSaved = false;

        StartCoroutine(InitializeLevelAfterSpawn());
    }

    void Update()
    {
        if (!levelInitialized)
        {
            return;
        }

        if (levelCompleted || levelFailed)
        {
            return;
        }

        if (!enableTimeLimit)
        {
            return;
        }

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            ShowLosePanel("Time's up, you failed!");
        }
    }

    IEnumerator InitializeLevelAfterSpawn()
    {
        yield return new WaitForSecondsRealtime(initialScanDelay);

        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        totalEnemies = enemies.Length;
        killedEnemies = 0;
        levelCompleted = false;
        levelFailed = false;
        levelInitialized = true;
        resultSaved = false;

        Debug.Log("LevelManager.InitializeLevelAfterSpawn: totalEnemies = " + totalEnemies);
    }

    public void NotifyEnemyKilled()
    {
        if (!levelInitialized)
        {
            return;
        }

        if (levelCompleted || levelFailed)
        {
            return;
        }

        killedEnemies++;

        Debug.Log("LevelManager.NotifyEnemyKilled: killedEnemies = " + killedEnemies +
                  ", targetKillCount = " + targetKillCount);

        CheckWinCondition();
    }

    void CheckWinCondition()
    {
        if (levelCompleted || levelFailed)
        {
            return;
        }

        if (useKillTargetToWin)
        {
            if (killedEnemies >= targetKillCount && targetKillCount > 0)
            {
                ShowWinPanel();
            }
        }
    }

    public float GetRemainingTime()
    {
        return remainingTime;
    }

    public float GetUsedTime()
    {
        return Mathf.Max(0f, levelTimeLimit - remainingTime);
    }

    public int GetKilledEnemyCount()
    {
        return killedEnemies;
    }

    public int GetTargetKillCount()
    {
        return targetKillCount;
    }

    public void ShowWinPanel()
    {
        if (levelCompleted || levelFailed)
        {
            return;
        }

        levelCompleted = true;

        EnsureLeaderboardManagerExists();
        SaveResultIfNeeded();

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (ShouldShowLeaderboardNow() && leaderboardUI != null)
        {
            if (LeaderboardManager.Instance != null)
            {
                LeaderboardManager.Instance.LoadData();
            }

            leaderboardUI.RefreshUI();
        }

        Time.timeScale = 0f;
        Debug.Log("Level Complete!");
    }

    bool ShouldShowLeaderboardNow()
    {
        if (!showLeaderboardOnWin)
        {
            return false;
        }

        if (!onlyShowLeaderboardInLevel2)
        {
            return true;
        }

        return SceneManager.GetActiveScene().name == "Level2";
    }

    public void ShowLosePanel()
    {
        ShowLosePanel("You die!");
    }

    public void ShowLosePanel(string message)
    {
        if (levelCompleted || levelFailed)
        {
            return;
        }

        levelFailed = true;

        EnsureLeaderboardManagerExists();
        SaveResultIfNeeded();

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }

        if (loseText != null)
        {
            loseText.text = message;
        }

        Time.timeScale = 0f;
        Debug.Log("Level Failed! " + message);
    }

    void EnsureLeaderboardManagerExists()
    {
        if (LeaderboardManager.Instance != null)
        {
            return;
        }

        LeaderboardManager existingManager = FindObjectOfType<LeaderboardManager>(true);
        if (existingManager != null)
        {
            return;
        }

        GameObject managerObject = new GameObject("LeaderboardManager");
        managerObject.AddComponent<LeaderboardManager>();

        Debug.Log("LevelManager: Created missing LeaderboardManager automatically.");
    }

    void SaveResultIfNeeded()
    {
        if (!saveResultToLeaderboard)
        {
            Debug.LogWarning("LevelManager: saveResultToLeaderboard is disabled.");
            return;
        }

        if (resultSaved)
        {
            return;
        }

        if (LeaderboardManager.Instance == null)
        {
            Debug.LogWarning("LevelManager: LeaderboardManager.Instance is null. Result not saved.");
            return;
        }

        int finalScore = 0;
        if (GameManager.Instance != null)
        {
            finalScore = GameManager.Instance.score;
        }

        float usedTime = GetUsedTime();

        LeaderboardManager.Instance.AddEntry(defaultPlayerName, finalScore, usedTime);
        resultSaved = true;

        Debug.Log("LevelManager: Result saved to leaderboard. " +
                  "Name = " + defaultPlayerName +
                  ", Score = " + finalScore +
                  ", Time = " + usedTime);
    }

    public void LoadNextLevel()
    {
        PrepareSceneTransition();
        SceneManager.LoadScene(nextSceneName);
    }

    public void ReturnToMainMenu()
    {
        PrepareSceneTransition();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void RestartCurrentLevel()
    {
        PrepareSceneTransition();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void PrepareSceneTransition()
    {
        Time.timeScale = 1f;
        PlayerMovement.ResetPauseState();

        totalEnemies = 0;
        killedEnemies = 0;
        levelCompleted = false;
        levelFailed = false;
        levelInitialized = false;
        resultSaved = false;
        remainingTime = levelTimeLimit;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}