using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public Text healthText;
    public Text livesText;
    public Text scoreText;
    public Text timerText;

    public GameObject player;

    private PlayerMovement playerScript;

    public float time = 60f;

    void Start()
    {
        if (player != null)
        {
            playerScript = player.GetComponent<PlayerMovement>();
        }

        if (playerScript == null)
        {
            Debug.LogError("PlayerMovement script is missing on Player!");
        }
    }

    void Update()
    {
        if (playerScript == null)
        {
            Debug.LogError("playerScript is NULL!");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager is NULL!");
            return;
        }

        if (healthText != null)
        {
            healthText.text = "Health: " + playerScript.health;
        }

        if (livesText != null)
        {
            livesText.text = "Lives: " + playerScript.lives;
        }

        if (scoreText != null)
        {
            scoreText.text = "Score: " + GameManager.Instance.score;
        }

        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.Ceil(time);
        }

        time -= Time.deltaTime;
    }
}