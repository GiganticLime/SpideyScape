using UnityEngine;
public class Swinging : MonoBehaviour

{
    public float speed = 5f;
    public float jumpForce = 10f;
    public LayerMask groundLayer;
    public Transform ground;

    public AudioClip jumpSound;

    private Rigidbody2D body;
    private Animator animator;
    private AudioSource audioSource;

    public Camera mainCamera;
    public LineRenderer _lineRenderer;
    public DistanceJoint2D _distanceJoint;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        _distanceJoint.enabled = false;
    }

    private void Update()
    {
        // Horizontal movement
        float moveInput = Input.GetAxis("Horizontal");
        body.linearVelocity = new Vector2(moveInput * speed, body.linearVelocity.y);

        // Flip sprite based on movement direction
        if (moveInput != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveInput), 1, 1);

        // Jump input
        if (Input.GetKeyDown(KeyCode.W) && IsGrounded())
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            if (jumpSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }

        // Grappling logic
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero, Mathf.Infinity, groundLayer);

            if (hit.collider != null)
            {
                _lineRenderer.SetPosition(0, hit.point);
                _lineRenderer.SetPosition(1, transform.position);
                _distanceJoint.connectedAnchor = hit.point;
                _distanceJoint.enabled = true;
                _lineRenderer.enabled = true;
            }
        }
        else if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            _distanceJoint.enabled = false;
            _lineRenderer.enabled = false;
        }

        if (_distanceJoint.enabled)
        {
            _lineRenderer.SetPosition(1, transform.position);
        }

        // Update animator
        animator.SetFloat("Speed", Mathf.Abs(moveInput));
    }

    private bool IsGrounded()
    {
        // Raycast to check for ground
        return Physics2D.OverlapCircle(ground.position, 0.1f, groundLayer);
    }
}