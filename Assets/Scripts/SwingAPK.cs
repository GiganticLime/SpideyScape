using UnityEngine;

public class Swing : MonoBehaviour
{
    public Camera mainCamera;
    public LineRenderer lineRenderer;
    public DistanceJoint2D distanceJoint;
    public LayerMask groundLayer; // To detect swingable objects or ground
    [Range(0.1f, 1f)] public float swingZoneThreshold = 0.45f; // Top 75% of the screen

    private void Awake()
    {
        distanceJoint.enabled = false; // Initially disabled
        lineRenderer.enabled = false; // Initially disabled
    }

    private void Update()
    {
        // Detect touch or input to start swinging
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                // Check if the touch starts in the upper 75% of the screen
                if (touch.phase == TouchPhase.Began && touch.position.y > Screen.height * swingZoneThreshold)
                {
                    Vector2 touchPos = mainCamera.ScreenToWorldPoint(touch.position);

                    // Raycast to detect if touch hits a valid object to swing from
                    RaycastHit2D hit = Physics2D.Raycast(touchPos, Vector2.zero, Mathf.Infinity, groundLayer);

                    if (hit.collider != null)
                    {
                        // Enable the swinging functionality
                        distanceJoint.connectedAnchor = hit.point;
                        distanceJoint.enabled = true;

                        // Set the LineRenderer positions (show the swing line)
                        lineRenderer.SetPosition(0, hit.point);
                        lineRenderer.SetPosition(1, transform.position);
                        lineRenderer.enabled = true;
                    }
                }
                else if (touch.phase == TouchPhase.Ended)
                {
                    // Disable swinging when touch ends
                    distanceJoint.enabled = false;
                    lineRenderer.enabled = false;
                }
            }
        }

        // Update the line renderer to follow the swinging object
        if (distanceJoint.enabled)
        {
            lineRenderer.SetPosition(1, transform.position);
        }
    }
}
