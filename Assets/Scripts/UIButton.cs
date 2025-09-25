using UnityEngine;
using UnityEngine.SceneManagement;

public class UIButton : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public GameObject nextLevelPanel;
    public GameObject pausePanel;

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }

    public void ShowWin()
    {
        winPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene"); // replace with your actual game scene
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ShowNextLevel()
    {
        nextLevelPanel.SetActive(true);
    }

    public void ShowPaused()
    {
        pausePanel.SetActive(true);
    }
    
    public void HidePaused()
    {
        pausePanel.SetActive(false);
    }

}
