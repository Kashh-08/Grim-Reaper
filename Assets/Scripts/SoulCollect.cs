using UnityEngine;

public class SoulCollect : MonoBehaviour
{
    private GameGoal gameGoal;
    public AudioClip collectSound;
    private AudioSource audioSource;

    void Start()
    {
        gameGoal = FindObjectOfType<GameGoal>();

        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.instance.AddPoint();
             GetComponent<Collider2D>().enabled = false; // Prevent re-trigger

             if (collectSound != null)
            {
                audioSource.PlayOneShot(collectSound);
            }
            
            if (gameGoal != null)
            {
              gameGoal.AddSoul();
            }

            if (GetComponent<SoulDisappear>() == null)
            {
                gameObject.AddComponent<SoulDisappear>();
            }
        }
    }
}
