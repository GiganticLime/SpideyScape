using UnityEngine;
using UnityEngine.UI;

public class PlayControls : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;
    public LayerMask groundLayer;
    public Transform ground;

    public AudioClip jumpSound;

    private Rigidbody2D body;
    private Animator animator;
    private AudioSource audioSource;

    private bool isMovingLeft = false;
    private bool isMovingRight = false;
    private bool isJumping = false;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        // Horizontal movement
        float moveInput = 0f;

        if (isMovingLeft) moveInput = -1f;
        if (isMovingRight) moveInput = 1f;

        body.linearVelocity = new Vector2(moveInput * speed, body.linearVelocity.y);

        // Flip sprite based on movement direction
        if (moveInput != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveInput), 1, 1);

        // Jump input handling
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W))  // Detect jump button press
        {
            Jump();  // Call the Jump method
        }
        if (Input.GetKeyDown(KeyCode.A))  // Detect jump button press
        {
            MoveLeft(true);  // Call the Jump method

        }
        if (Input.GetKeyUp(KeyCode.A))
        {
            MoveLeft(false);
        }
        if (Input.GetKeyDown(KeyCode.D))  // Detect jump button press
        {
           MoveRight(true);  // Call the Jump method
            
        }
        if (Input.GetKeyUp(KeyCode.D))
        {
            MoveRight(false);
        }
        // Update animator
        animator.SetFloat("Speed", Mathf.Abs(moveInput));
    }

    private bool IsGrounded()
    {
        // Raycast to check for ground
        return Physics2D.OverlapCircle(ground.position, 0.1f, groundLayer);
    }

    public void MoveLeft(bool isPressed)
    {
        Debug.Log("MoveLeft called with: " + isPressed);
        isMovingLeft = isPressed;
    }

    public void MoveRight(bool isPressed)
    {
        Debug.Log("MoveRight called with: " + isPressed);
        isMovingRight = isPressed;
    }

    public void Jump()
    {
        if (IsGrounded())  // Only jump if grounded
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);  // Apply jump force
            if (jumpSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(jumpSound);  // Play jump sound
            }
        }
    }
}
