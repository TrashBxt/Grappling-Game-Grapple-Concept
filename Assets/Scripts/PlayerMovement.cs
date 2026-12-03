using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Controls the player's horizontal movement speed
    public float moveSpeed = 8f;

    // Controls the player's initial upward velocity when jumping
    public float jumpForce = 12f;

    // Reference to a position underneath the player's feet
    public Transform groundCheck;

    // Determines which Unity layers are considered ground
    public LayerMask groundLayer;

    // Reference to the player's Rigidbody2D component
    private Rigidbody2D rb;

    // Reference to the player's Grappling script
    private Grappling grappling;

    // Stores the player's horizontal input
    private float horizontal;

    void Start()
    {
        // Get the Rigidbody2D attached to the player
        rb = GetComponent<Rigidbody2D>();

        // Get the Grappling script attached to the player
        grappling = GetComponent<Grappling>();
    }
    void Update()
    {
        // Get horizontal keyboard input
        // A or Left Arrow returns -1
        // D or Right Arrow returns 1
        // No input returns 0
        horizontal = Input.GetAxisRaw("Horizontal");

        // Allow jumping only when:
        // 1. The player presses Space
        // 2. The player is touching the ground
        // 3. The player is not currently grappling
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded()
            && !grappling.IsGrappling)
        {
            // Keep the current horizontal velocity
            // and apply upward velocity to make the player jump
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }
    }

    void FixedUpdate()
    {
        // If the player is grappling, exit this method
        // This prevents normal movement from overriding grapple velocity
        if (grappling.IsGrappling)
            return;

        // Check if the player is pressing a movement key
        if (horizontal != 0)
        {
            // Apply horizontal velocity based on the input direction
            // Keep the existing vertical velocity for jumping and falling
            rb.linearVelocity = new Vector2(
                horizontal * moveSpeed,
                rb.linearVelocity.y
            );
        }
        else if (IsGrounded())
        {
            // Stop horizontal movement if no movement key is pressed
            // and the player is standing on the ground
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }

        // If the player is airborne and no key is pressed,
        // their horizontal momentum is maintained
    }

    // Returns whether the player is currently touching the ground
    bool IsGrounded()
    {
        // Create a small detection circle underneath the player's feet
        // Only detect colliders that belong to the ground layer
        // Return true if ground is detected, otherwise false
        return Physics2D.OverlapCircle(
            groundCheck.position,
            0.2f,
            groundLayer
        );
    }
}
