using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public float fadeDuration = 1f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Die()
    {
        StartCoroutine(FadeOut());
    }

    private System.Collections.IEnumerator FadeOut()
    {
        float elapsed = 0f;
        Color color = spriteRenderer.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            spriteRenderer.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }

        // You can either destroy or disable the player after fading
        gameObject.SetActive(false);
        // Destroy(gameObject);
    }
}
