//using UnityEngine;
//using System.Collections.Generic;  // For using Queue

//public class PlayerMovement : MonoBehaviour
//{
//    public float speed = 5f;
//    public float jumpForce = 10f;
//    public LayerMask groundLayer;
//    public Transform ground;

//    public AudioClip jumpSound;

//    private Rigidbody2D body;
//    private Animator animator;
//    private AudioSource audioSource;

//    public Camera mainCamera;
//    public LineRenderer _lineRenderer;
//    public DistanceJoint2D _distanceJoint;

//    public LineRenderer ClineRenderer;
//    public DistanceJoint2D CdistanceJoint;

//    public GameObject child;
//    public GameObject parent;

//    private FixedJoint2D fixedJoint;

//    // Queue to store LineRenderers
//    private Queue<LineRenderer> lineQueue = new Queue<LineRenderer>();

//    void Start()
//    {
//        if (child && parent)
//        {
//            Rigidbody2D parentRb = parent.GetComponent<Rigidbody2D>();
//            Rigidbody2D childRb = child.GetComponent<Rigidbody2D>();

//            if (parentRb != null && childRb != null)
//            {
//                fixedJoint = child.AddComponent<FixedJoint2D>();
//                fixedJoint.connectedBody = parentRb;
//                fixedJoint.enableCollision = false;
//            }
//        }
//    }

//    private void Awake()
//    {
//        body = GetComponent<Rigidbody2D>();
//        animator = GetComponent<Animator>();
//        audioSource = GetComponent<AudioSource>();
//        _distanceJoint.enabled = false;
//        CdistanceJoint.enabled = false;
//    }

//    private void Update()
//    {
//        // Horizontal movement
//        float moveInput = Input.GetAxis("Horizontal");
//        body.velocity = new Vector2(moveInput * speed, body.velocity.y);

//        // Flip sprite based on movement direction
//        if (moveInput != 0)
//            transform.localScale = new Vector3(Mathf.Sign(moveInput), 1, 1);

//        // Jump input
//        if (Input.GetKeyDown(KeyCode.W) && IsGrounded())
//        {
//            body.velocity = new Vector2(body.velocity.x, jumpForce);
//            if (jumpSound != null && audioSource != null)
//            {
//                audioSource.PlayOneShot(jumpSound);
//            }
//        }
//    }
//}

