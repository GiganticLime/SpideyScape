using UnityEngine;

public class SpiderMoving1 : MonoBehaviour
{
    // Reference to the RectTransform of the image
    public RectTransform imageRect;

    // Speed of movement
    public float speed = 5f;

    // Starting and target Y positions
    private float startY = 300f;
    private float targetY = 243f;

    private bool movingDown = true;

    private void Start()
    {
        if (imageRect == null)
        {
            Debug.LogError("Image RectTransform is not assigned!");
        }
        else
        {
            // Set the initial Y position
            Vector3 initialPosition = imageRect.anchoredPosition;
            imageRect.anchoredPosition = new Vector2(initialPosition.x, startY);
        }
    }

    private void Update()
    {
        if (imageRect == null) return;

        // Get the current position
        Vector3 currentPosition = imageRect.anchoredPosition;

        // Calculate the next Y position based on the movement direction
        float nextY = currentPosition.y + (movingDown ? -speed : speed) * Time.deltaTime;

        // Clamp the Y position to ensure it stays between startY and targetY
        if (movingDown && nextY <= targetY)
        {
            nextY = targetY;
            movingDown = false;
        }
        else if (!movingDown && nextY >= startY)
        {
            nextY = startY;
            movingDown = true;
        }

        // Update the RectTransform's Y position
        imageRect.anchoredPosition = new Vector2(currentPosition.x, nextY);
    }
}
