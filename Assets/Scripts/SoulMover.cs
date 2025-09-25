using UnityEngine;

public class SoulMover : MonoBehaviour
{
    public float moveSpeed = 2f;

    void Update()
    {
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        // Destroy if off-screen
        if (transform.position.x < -12f) // adjust based on your screen size
        {
            Destroy(gameObject);
        }
    }
}
