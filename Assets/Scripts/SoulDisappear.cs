using UnityEngine;

public class SoulDisappear : MonoBehaviour
{
    public float disappearTime = 0.5f;
    
    private SpriteRenderer sr;
    private Vector3 originalScale;
    private float timer;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = timer / disappearTime;

        // Fade out alpha
        Color color = sr.color;
        color.a = Mathf.Lerp(1f, 0f, t);
        sr.color = color;

        // Shrink the soul
        transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);

        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }
}
