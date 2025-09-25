using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject creditsPanel;
    public GameObject controlsPanel;

     public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");  // Replace with your actual game scene name
    }

    public void ShowCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void HideCredits()
    {
        creditsPanel.SetActive(false);
    }

    public void ShowControls()

   {
    controlsPanel.SetActive(true);
   }

public void HideControls()
{
    controlsPanel.SetActive(false);
}

    
}
