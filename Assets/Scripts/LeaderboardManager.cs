using System.Collections.Generic;
using UnityEngine;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    private const string SaveKey = "LEADERBOARD_DATA";

    public List<ScoreEntry> leaderboard = new List<ScoreEntry>();

    [System.Serializable]
    private class LeaderboardWrapper
    {
        public List<ScoreEntry> entries = new List<ScoreEntry>();
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        LoadData();
    }

    public void AddEntry(string playerName, int score, float time)
    {
        ScoreEntry newEntry = new ScoreEntry(playerName, score, time);
        leaderboard.Add(newEntry);

        leaderboard.Sort((a, b) =>
        {
            int scoreCompare = b.score.CompareTo(a.score);
            if (scoreCompare != 0)
            {
                return scoreCompare;
            }

            return a.time.CompareTo(b.time);
        });

        SaveData();

        Debug.Log("LeaderboardManager.AddEntry: " +
                  playerName + ", score=" + score + ", time=" + time +
                  ", total entries=" + leaderboard.Count);
    }

    public void SaveData()
    {
        LeaderboardWrapper wrapper = new LeaderboardWrapper();
        wrapper.entries = leaderboard;

        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();

        Debug.Log("LeaderboardManager.SaveData: " + json);
    }

    public void LoadData()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
        {
            leaderboard = new List<ScoreEntry>();
            Debug.Log("LeaderboardManager.LoadData: no saved leaderboard found.");
            return;
        }

        string json = PlayerPrefs.GetString(SaveKey);

        if (string.IsNullOrEmpty(json))
        {
            leaderboard = new List<ScoreEntry>();
            Debug.LogWarning("LeaderboardManager.LoadData: saved json is empty.");
            return;
        }

        LeaderboardWrapper wrapper = JsonUtility.FromJson<LeaderboardWrapper>(json);

        if (wrapper != null && wrapper.entries != null)
        {
            leaderboard = wrapper.entries;
            Debug.Log("LeaderboardManager.LoadData: loaded entries = " + leaderboard.Count);
        }
        else
        {
            leaderboard = new List<ScoreEntry>();
            Debug.LogWarning("LeaderboardManager.LoadData: wrapper is null or entries missing.");
        }
    }

    public void ClearLeaderboard()
    {
        leaderboard.Clear();
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();

        Debug.Log("LeaderboardManager.ClearLeaderboard: leaderboard cleared.");
    }
}