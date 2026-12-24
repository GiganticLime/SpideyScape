using UnityEngine;

public class FlowerMoving : MonoBehaviour
{
    [SerializeField] private float offset = 0.1f;      // Maximum Y offset for oscillation
    [SerializeField] private float speed = 1f;         // Speed of the oscillation
    [SerializeField] private float followSpeed = 2f;   // Speed at which the flower follows the target
    [SerializeField] private float followRange = 5f;   // Range within which the flower starts following
    [SerializeField] private GameObject targetObject;  // Drag the object to follow in the Inspector

    private Vector3 initialPosition;

    void Start()
    {
        // Save the starting position of the flower
        initialPosition = transform.position;

        // Debug to ensure the targetObject is assigned
        if (targetObject == null)
        {
            Debug.LogError("No target object assigned to the FlowerMoving script.");
        }
    }

    void Update()
    {
        if (targetObject == null)
        {
            return; // Exit if no target is assigned
        }

        // Calculate the distance to the target object
        float distanceToTarget = Vector3.Distance(transform.position, targetObject.transform.position);

        // Boolean to check if the flower should follow the target
        bool isFollowing = distanceToTarget <= followRange;

        // Follow the target object in X, Y, and Z axes if within range
        if (isFollowing)
        {
            Vector3 targetPosition = new Vector3(targetObject.transform.position.x, targetObject.transform.position.y, targetObject.transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, followSpeed * Time.deltaTime);
        }

        // If not following, apply the Y oscillation
        if (!isFollowing)
        {
            // Calculate the new Y position with oscillation based on the initial position
            float oscillationY = initialPosition.y + Mathf.Sin(Time.time * speed) * offset;
            transform.position = new Vector3(transform.position.x, oscillationY, transform.position.z);
        }
    }
}
