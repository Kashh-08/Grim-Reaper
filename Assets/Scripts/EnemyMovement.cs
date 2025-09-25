using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }


    void Update()
    {
        // Move right
        float horizontalMove = moveSpeed * Time.deltaTime;

        // Add sine wave floating on Y-axis
        float floatOffset = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;

        transform.position = new Vector3(
            transform.position.x + horizontalMove,
            startPos.y + floatOffset,
            transform.position.z
        );

        // Destroy when off screen on the right
        if (transform.position.x > 15f)
        {
            Destroy(gameObject);
        }
    }
}
