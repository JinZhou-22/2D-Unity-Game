using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject tutorialPanel;

    void Start()
    {
        PlayerMovement.ResetPauseState();
        Time.timeScale = 1f;

        if (mainPanel != null)
            mainPanel.SetActive(true);

        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    public void OnClickStartGame()
    {
        PlayerMovement.ResetPauseState();
        Time.timeScale = 1f;

        Debug.Log("Start Game button clicked");

        if (mainPanel != null)
            mainPanel.SetActive(false);

        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);
    }

    public void OnClickBack()
    {
        PlayerMovement.ResetPauseState();
        Time.timeScale = 1f;

        Debug.Log("Back button clicked");

        if (mainPanel != null)
            mainPanel.SetActive(true);

        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    public void OnClickStartLevel1()
    {
        PlayerMovement.ResetPauseState();
        Time.timeScale = 1f;

        Debug.Log("Start Level1 button clicked");

        SceneManager.LoadScene("Level1");
    }
}