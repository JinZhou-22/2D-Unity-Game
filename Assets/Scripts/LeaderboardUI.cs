using UnityEngine;
using TMPro;

public class LeaderboardUI : MonoBehaviour
{
    public TMP_Text leaderboardText;
    public int maxDisplayCount = 5;

    public void RefreshUI()
    {
        if (leaderboardText == null)
        {
            Debug.LogWarning("LeaderboardUI.RefreshUI: leaderboardText is not assigned.");
            return;
        }

        if (LeaderboardManager.Instance == null)
        {
            leaderboardText.text = "Leaderboard\nNo records yet.";
            Debug.LogWarning("LeaderboardUI.RefreshUI: LeaderboardManager.Instance is null.");
            return;
        }

        var list = LeaderboardManager.Instance.leaderboard;

        if (list == null || list.Count == 0)
        {
            leaderboardText.text = "Leaderboard\nNo records yet.";
            Debug.Log("LeaderboardUI.RefreshUI: leaderboard is empty.");
            return;
        }

        string display = "Leaderboard\n\n";

        for (int i = 0; i < list.Count && i < maxDisplayCount; i++)
        {
            display += "#"+ (i + 1)
                    + "  " + list[i].playerName
                    + "   Score: " + list[i].score
                    + "   Time: " + list[i].time.ToString("F1") + "s\n";
        }

        leaderboardText.text = display;

        Debug.Log("LeaderboardUI.RefreshUI:\n" + display);
    }
}