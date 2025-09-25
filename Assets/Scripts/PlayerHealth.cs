using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public AudioClip damageSound;

    public LiveUI liveUI;
    public int lives = 2;
    public GameObject gameOverScreen;
    public float invincibilityDuration = 1f;

    
    private AudioSource audioSource;
    private bool isInvincible = false;
    

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        audioSource = GetComponent<AudioSource>();

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && !isInvincible)
        {
            lives--;

            liveUI.UpdateHearts(lives);

            CameraShake.instance.StartCoroutine(CameraShake.instance.Shake(0.2f, 0.1f));

            if (damageSound != null)
            {
                audioSource.PlayOneShot(damageSound);
            }


            if (lives <= 0)
            {
                GetComponent<PlayerDeath>().Die();
                ShowGameOver();
            }

            else
            {
                StartCoroutine(DamageEffect());
            }
        }
    }

    System.Collections.IEnumerator DamageEffect()
    {
        isInvincible = true;

    float blinkTime = 0.1f;
    float totalBlinkDuration = invincibilityDuration;
    float elapsed = 0f;

    while (elapsed < totalBlinkDuration)
    {
        spriteRenderer.enabled = false;
        yield return new WaitForSeconds(blinkTime);
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(blinkTime);

        elapsed += blinkTime * 2;
    }

    isInvincible = false;
    }

    void ShowGameOver()
    {
        // Disable player
        gameObject.SetActive(false);

        // Show Game Over UI
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }
    }
}
