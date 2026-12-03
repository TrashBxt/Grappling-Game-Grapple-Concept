using UnityEngine;

public class Kunai : MonoBehaviour
{
    // Reference to the kunai prefab that will be spawned
    [SerializeField] private GameObject kunaiPrefab;

    // Position where the kunai will spawn, normally at eye level
    [SerializeField] private Transform throwPoint;

    // Speed at which the kunai travels
    [SerializeField] private float throwSpeed = 15f;

    // Minimum time between each kunai throw
    [SerializeField] private float cooldown = 3f;

    // Stores the earliest time the player can throw another kunai
    private float nextThrowTime = 0f;

    void Update()
    {
        // Check if the player pressed F and the cooldown is finished
        if (Input.GetKeyDown(KeyCode.F) &&
            Time.time >= nextThrowTime)
        {
            // Spawn and throw a kunai
            ThrowKunai();

            // Set the time when the next kunai can be thrown
            nextThrowTime = Time.time + cooldown;
        }
    }

    // Handles spawning and launching the kunai
    private void ThrowKunai()
    {
        // Determine which direction the player is facing
        // Positive X scale means right (1)
        // Negative X scale means left (-1)
        float direction = transform.localScale.x > 0 ? 1f : -1f;

        // Create a copy of the kunai prefab at the throw point
        // Quaternion.identity spawns it without additional rotation
        GameObject kunai = Instantiate(
            kunaiPrefab, throwPoint.position, Quaternion.identity);

        // Get the Rigidbody2D attached to the spawned kunai
        Rigidbody2D rb = kunai.GetComponent<Rigidbody2D>();

        // Apply horizontal velocity in the player's facing direction
        // Y is set to zero so there is no initial vertical velocity
        rb.linearVelocity = new Vector2(direction * throwSpeed, 0f);

        // Check if the player is facing left
        if (direction < 0)
        {
            // Rotate the kunai by 180 degrees around the Z-axis
            // so it visually faces the left direction
            kunai.transform.Rotate(0f, 0f, 180f);
        }

        // Automatically destroy the kunai after 5 seconds
        // Prevents unused projectiles from accumulating in the scene
        Destroy(kunai, 5f);
    }
}
