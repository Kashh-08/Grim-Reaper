using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameGoal : MonoBehaviour
{
   public int soulTarget = 10;
    public float totalTime = 60f;
    public Text soulText;
    public Text timerText;
    public GameObject winPanel;
    public GameObject gameOverPanel;

    public AudioClip winSound;
    public AudioClip loseSound;

    private AudioSource audioSource;
    private int soulsCollected = 0;
    private float timeLeft;
    private bool gameEnded = false;

    void Start()
    {
        timeLeft = totalTime;
        UpdateUI();

         audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (gameEnded) return;

        timeLeft -= Time.deltaTime;
        UpdateUI();


        if (timeLeft <= 0)
        {
            EndGame(false); // Time ran out
        }
    }

     public void AddSoul()
    {
        if (gameEnded) return;

        soulsCollected++;
        UpdateUI();

        if (soulsCollected >= soulTarget)
        {
            EndGame(true); // Goal met
        }
    }

     void UpdateUI()
    {
        soulText.text = "Souls: " + soulsCollected + " / " + soulTarget;
        timerText.text = "Time Left: " + Mathf.CeilToInt(timeLeft);
    }

    void EndGame(bool won)
    {
        gameEnded = true;

        if (won)
        {
            if (winSound != null) audioSource.PlayOneShot(winSound);
            winPanel.SetActive(true);
        }

        else
        {
             if (loseSound != null) audioSource.PlayOneShot(loseSound);
            gameOverPanel.SetActive(true);
        }
        
    }
}
