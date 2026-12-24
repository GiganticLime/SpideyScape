using UnityEngine;

public class SpiderManRace : MonoBehaviour
{
    public float speed = 5f;  // Horizontal movement speed
    public float jumpForce = 5f;  // Jump height
    public Transform ground;  // Reference to the ground check position
    public LayerMask groundLayer;  // Layer mask for the ground layer

    private Rigidbody2D rb;  // Reference to the Rigidbody2D component
    private bool isGrounded;  // Whether Spider-Man is on the ground or not

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();  // Get the Rigidbody2D component
    }

    private void Update()
    {
        // Move Spider-Man along the x-axis
        transform.position += Vector3.right * speed * Time.deltaTime;

        // Check if Spider-Man is grounded
        isGrounded = IsGrounded();

        // If grounded, apply jump force automatically
        if (isGrounded && rb.linearVelocity.y == 0)  // Only jump when vertical velocity is zero (not already in the air)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);  // Apply vertical jump force
        }
    }

    // Ground check function
    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(ground.position, 0.1f, groundLayer);
    }
}
