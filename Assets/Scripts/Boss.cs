using UnityEngine;
using System.Collections;

public class Boss : MonoBehaviour
{
    // Headers organize variables into sections in the Inspector
    [Header("Health")]

    // Number of kunai hits required to defeat the boss
    public int health = 10;

    [Header("Movement")]

    // Movement speed while normally patrolling
    public float patrolSpeed = 2f;

    // Distance the boss patrols from its starting position
    public float patrolDistance = 5f;

    // Movement speed while chasing the player
    public float chaseSpeed = 4f;

    // Maximum distance at which the boss can detect the player
    public float detectionRange = 10f;

    [Header("Lunge Attack")]

    // Speed of the boss during a lunge attack
    public float lungeSpeed = 18f;

    // Distance the player must be within to trigger a lunge
    public float lungeRange = 6f;

    // Amount of time the boss spends lunging
    public float lungeDuration = 0.4f;

    // Minimum time between completed lunge attacks and the next wind-up
    public float lungeCooldown = 4f;

    // Time the boss waits before performing a lunge
    // Gives the player an opportunity to dodge
    public float windUpTime = 0.5f;

    // Reference to the boss's Rigidbody2D
    private Rigidbody2D rb;

    // Reference to the player's Transform
    private Transform player;

    // Stores the boss's original spawn position
    private Vector2 startPosition;

    // Stores the boss's current patrol destination
    private Vector2 targetPosition;

    // Tracks whether the boss is currently performing an attack
    private bool isAttacking = false;

    // Stores the earliest time the boss can perform another lunge
    private float nextLungeTime = 0f;

    void Start()
    {
        // Get the Rigidbody2D attached to the boss
        rb = GetComponent<Rigidbody2D>();

        // Find the GameObject tagged Player
        // and store its Transform to track its position
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // Save the boss's original position
        startPosition = rb.position;

        // Set the first patrol destination to the right
        targetPosition = startPosition + Vector2.right * patrolDistance;
    }

    void FixedUpdate()
    {
        // Do not perform normal movement if the player no longer exists
        // or if the boss is currently performing an attack
        if (player == null || isAttacking)
            return;

        // Calculate the distance between the boss and player
        float distance = Vector2.Distance(
            rb.position, player.position);

        // Check if the player is within lunge range
        // and the lunge cooldown has finished
        if (distance <= lungeRange &&
            Time.time >= nextLungeTime)
        {
            // Start the lunge attack coroutine
            StartCoroutine(Lunge());
        }

        // If the player is within detection range,
        // chase them instead of patrolling
        else if (distance <= detectionRange)
        {
            Chase();
        }

        // If the player is too far away, patrol normally
        else
        {
            Patrol();
        }
    }

    // Handles the boss's regular patrol movement
    void Patrol()
    {
        // Determine whether the patrol destination
        // is to the left or right of the boss
        float direction = Mathf.Sign(
            targetPosition.x - rb.position.x);

        // Move horizontally toward the patrol destination
        // Preserve vertical velocity so gravity still affects the boss
        rb.linearVelocity = new Vector2(
            direction * patrolSpeed,
            rb.linearVelocity.y);

        // Check if the boss has reached its patrol destination
        // Mathf.Abs makes the distance positive regardless of direction
        if (Mathf.Abs(rb.position.x - targetPosition.x) < 0.1f)
        {
            // If the boss has returned to its starting position,
            // set the destination to the right again
            if (targetPosition == startPosition)
            {
                targetPosition = startPosition +
                    Vector2.right * patrolDistance;
            }
            else
            {
                // Otherwise, return to the starting position
                targetPosition = startPosition;
            }
        }
    }

    // Handles chasing the player
    void Chase()
    {
        // Determine whether the player is to the left or right
        // Mathf.Sign returns -1 for negative values
        // and 1 for zero or positive values
        float direction = Mathf.Sign(
            player.position.x - transform.position.x);

        // Move horizontally toward the player at chase speed
        // Preserve the boss's vertical velocity
        rb.linearVelocity = new Vector2(
            direction * chaseSpeed,
            rb.linearVelocity.y);
    }

    // Coroutine that performs the boss's timed lunge attack
    // Coroutines allow methods to pause and resume over multiple frames
    IEnumerator Lunge()
    {
        // Mark the boss as attacking
        // Prevents patrolling or chasing during the attack
        isAttacking = true;

        // Stop horizontal movement before performing the attack
        rb.linearVelocity = new Vector2(
            0f, rb.linearVelocity.y);

        // Display a warning message in the console
        Debug.Log("Boss preparing to lunge!");

        // Wait for the wind-up period to finish
        // Gives the player time to react to the upcoming attack
        yield return new WaitForSeconds(windUpTime);

        // Check if the player still exists after the waiting period
        if (player == null)
        {
            // Cancel the attack
            isAttacking = false;

            // Exit the coroutine completely
            yield break;
        }

        // Determine the player's direction after the wind-up
        // This allows the boss to aim at the player's updated position
        float direction = Mathf.Sign(
            player.position.x - transform.position.x);

        // Apply a large horizontal velocity toward the player
        // This creates the fast lunge attack
        rb.linearVelocity = new Vector2(
            direction * lungeSpeed,
            rb.linearVelocity.y);

        // Wait for the lunge duration to finish
        yield return new WaitForSeconds(lungeDuration);

        // Stop horizontal movement after the attack
        rb.linearVelocity = new Vector2(
            0f, rb.linearVelocity.y);

        // Set the earliest time the next attack can begin
        nextLungeTime = Time.time + lungeCooldown;

        // Allow the boss to return to normal movement
        isAttacking = false;
    }

    // Called when another collider enters a trigger interaction
    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the boss has been hit by a kunai
        if (other.CompareTag("Kunai"))
        {
            // Destroy the kunai after it hits the boss
            Destroy(other.gameObject);

            // Decrease the boss's health by one
            health--;

            // Display the boss's remaining health in the console
            Debug.Log("Boss Health: " + health);

            // Check if the boss has run out of health
            if (health <= 0)
            {
                // Display a victory message in the console
                Debug.Log("Boss Defeated!");

                // Remove the boss from the game
                Destroy(gameObject);
            }
        }
    }

    // Called when the boss physically collides with another object
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the boss collided with the player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Instantly kill the player 
            Destroy(collision.gameObject);

            // Freeze the game's scaled time
            Time.timeScale = 0f;

            Debug.Log("Game Over!");
        }
    }
}
