using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Speed at which the enemy moves
    public float speed = 2f;

    // Distance the enemy travels before turning around
    public float patrolDistance = 3f;

    // Stores the enemy's original spawn position
    private Vector2 startPosition;

    // Stores the position the enemy is currently moving toward
    private Vector2 targetPosition;

    void Start()
    {
        // Save the enemy's starting position
        startPosition = transform.position;

        // Set the first patrol destination to the right
        targetPosition = startPosition + Vector2.right * patrolDistance;
    }

    void Update()
    {
        // Gradually move the enemy toward its target position
        // Time.deltaTime keeps movement consistent across frame rates
        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        // Check if the enemy has reached its destination
        if (Vector2.Distance(transform.position, targetPosition) < 0.01f)
        {
            // If the enemy has returned to its starting position,
            // make it move toward the right again
            if (targetPosition == startPosition)
            {
                targetPosition = startPosition + Vector2.right * patrolDistance;
            }
            else
            {
                // Otherwise, return to the starting position
                targetPosition = startPosition;
            }
        }
    }

    // Called when another collider enters a trigger interaction
    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object that hit the enemy is a kunai
        if (other.CompareTag("Kunai"))
        {
            // Destroy the kunai
            Destroy(other.gameObject);

            // Destroy the enemy after one kunai hit
            Destroy(gameObject);
        }
    }

    // Called when the enemy physically collides with another object
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the enemy collided with the player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Destroy the player
            Destroy(collision.gameObject);

            // Freeze the game's scaled time
            Time.timeScale = 0f;

            Debug.Log("Game Over!");
        }
    }
}
