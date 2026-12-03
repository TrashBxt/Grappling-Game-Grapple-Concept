using UnityEngine;

public class ArmAim : MonoBehaviour
{
    void Update()
    {
        // Get the mouse position in the game world
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(
            Input.mousePosition);

        // Find the direction from the arm to the mouse
        Vector2 direction = mousePosition - (Vector2)transform.position;

        // Calculate the angle in degrees
        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg;

        // Rotate the arm towards the mouse
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}