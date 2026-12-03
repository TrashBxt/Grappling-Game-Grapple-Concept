using UnityEngine;

public class Grappling : MonoBehaviour
{
    // Reference to the object used to visually represent the rope
    public Transform rope;

    // Controls the thickness of the rope
    public float ropeWidth = 0.08f;

    // Maximum speed the player can reach while grappling
    public float grappleSpeed = 20f;

    // Controls how quickly the player reaches maximum grapple speed
    public float grappleAcceleration = 60f;

    // Reference to the player's Rigidbody2D
    private Rigidbody2D rb;

    // Stores the collider of the selected grapple point
    private Collider2D grapplePoint;

    // Tracks whether the player is currently grappling
    private bool isGrappling = false;

    // Allows other scripts to check if the player is grappling
    // without allowing them to directly change the value
    public bool IsGrappling => isGrappling;

    // Stores the player's current grappling speed
    private float currentGrappleSpeed = 0f;

    // Stores the original direction toward the grapple point
    private Vector2 grappleDirection;

    void Start()
    {
        // Get the Rigidbody2D attached to the player
        rb = GetComponent<Rigidbody2D>();

        // Hide the rope at the beginning of the game
        rope.gameObject.SetActive(false);
    }

    void Update()
    {
        // Check if the left mouse button was pressed
        if (Input.GetMouseButtonDown(0))
        {
            // Convert the mouse's screen position into a world position
            Vector2 mousePosition =
                Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Find all 2D colliders underneath the mouse cursor
            Collider2D[] hits = Physics2D.OverlapPointAll(mousePosition);

            // Loop through every collider that was found
            foreach (Collider2D hit in hits)
            {
                // Only allow grappling onto objects tagged GrapplePoint
                if (hit.CompareTag("GrapplePoint"))
                {
                    // Store the selected grapple point
                    grapplePoint = hit;

                    // Calculate the direction from the player
                    // toward the grapple point
                    grappleDirection =
                        (Vector2)grapplePoint.transform.position
                        - rb.position;

                    // Make sure the player is not already at the point
                    // sqrMagnitude checks squared distance
                    if (grappleDirection.sqrMagnitude > 0.0001f)
                    {
                        // Normalize the direction so its length is 1
                        // while keeping the same direction
                        grappleDirection.Normalize();

                        // Activate the grappling mechanic
                        isGrappling = true;

                        // Start grappling at zero speed
                        currentGrappleSpeed = 0f;

                        // Make the rope visible
                        rope.gameObject.SetActive(true);
                    }

                    // Stop searching after finding a grapple point
                    break;
                }
            }
        }

        // Check if the player released the left mouse button
        if (Input.GetMouseButtonUp(0))
        {
            // Disconnect the player from the grapple point
            StopGrapple();
        }
    }

    void FixedUpdate()
    {
        // Only pull the player when grappling is active
        if (isGrappling)
        {
            PullPlayer();
        }
    }

    // Handles the player's movement toward the grapple point
    void PullPlayer()
    {
        // Check if the grapple point no longer exists
        if (grapplePoint == null)
        {
            // Stop grappling to prevent errors
            StopGrapple();

            // Exit this method
            return;
        }

        // Calculate the current direction from the player
        // toward the grapple point
        Vector2 direction =
            (Vector2)grapplePoint.transform.position - rb.position;

        // Use the dot product to check whether the player
        // has reached or passed the grapple point
        if (Vector2.Dot(direction, grappleDirection) <= 0f)
        {
            // Automatically disconnect the player
            StopGrapple();

            return;
        }

        // Gradually increase the player's grappling speed
        // until it reaches the maximum grapple speed
        currentGrappleSpeed = Mathf.MoveTowards(
            currentGrappleSpeed,
            grappleSpeed,
            grappleAcceleration * Time.fixedDeltaTime
        );

        // Apply velocity toward the grapple point
        // Normalizing the direction prevents distance from affecting speed
        rb.linearVelocity =
            direction.normalized * currentGrappleSpeed;
    }

    // Handles disconnecting the player from the grapple point
    void StopGrapple()
    {
        // Disable grappling
        isGrappling = false;

        // Reset grappling speed for the next use
        currentGrappleSpeed = 0f;

        // Hide the rope
        rope.gameObject.SetActive(false);

        // Clear the reference to the previous grapple point
        grapplePoint = null;

        // Rigidbody velocity is not reset, allowing the player
        // to maintain momentum after releasing the grapple
    }

    void LateUpdate()
    {
        // Only draw the rope when grappling is active
        // and the grapple point still exists
        if (isGrappling && grapplePoint != null)
        {
            DrawRope();
        }
    }

    // Handles the visual appearance of the rope
    void DrawRope()
    {
        // The rope starts at the player's position
        Vector2 start = transform.position;

        // The rope ends at the grapple point
        Vector2 end = grapplePoint.transform.position;

        // Calculate the direction and distance between both points
        Vector2 direction = end - start;

        // Calculate the midpoint between the player and grapple point
        Vector2 middle = (start + end) / 2f;

        // Position the rope at the midpoint
        // Keep its original Z position for rendering
        rope.position = new Vector3(
            middle.x,
            middle.y,
            rope.position.z
        );

        // Calculate the angle of the rope using its X and Y direction
        // Convert the angle from radians into degrees
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        // Rotate the rope so it connects both points
        rope.rotation = Quaternion.Euler(0, 0, angle);

        // Stretch the rope based on the distance between both points
        // X controls length, Y controls thickness
        rope.localScale = new Vector3(
            direction.magnitude,
            ropeWidth,
            1f
        );
    }
}
