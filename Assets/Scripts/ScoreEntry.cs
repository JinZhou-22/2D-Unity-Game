[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
    public float time;

    public ScoreEntry(string playerName, int score, float time)
    {
        this.playerName = playerName;
        this.score = score;
        this.time = time;
    }
}