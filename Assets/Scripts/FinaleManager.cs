using UnityEngine;
using System.Collections;

public class CameraAndPlayerMover : MonoBehaviour
{
    public Camera camera; // Drag your camera into this field
    public GameObject playerObject; // Drag your playerObject into this field
    public GameObject objectToActivate; // The object to activate when camera reaches Y -8.42
    public GameObject movingObject; // New object to activate and move when player reaches X 3.52
    public float cameraMoveSpeed = 1f; // Control the speed of the camera movement
    public float playerMoveSpeed = 1f; // Control the speed of the player movement
    public float movingObjectMoveSpeed = 1f; // Speed for the new object to move

    private Animator playerAnimator;

    void Start()
    {
        if (camera == null || playerObject == null || objectToActivate == null || movingObject == null)
        {
            Debug.LogError("Please assign Camera, PlayerObject, ObjectToActivate, and MovingObject in the Inspector.");
            return;
        }

        // Get the Animator component from the player object
        playerAnimator = playerObject.GetComponent<Animator>();

        // Start the sequence of movements and actions
        StartCoroutine(MoveSequence());
    }

    IEnumerator MoveSequence()
    {
        // Step 1: Move Camera to X 4.25 and PlayerObject to X 3, and stop the animator
        float cameraStartX = camera.transform.position.x;
        float playerStartX = playerObject.transform.position.x;

        Vector3 cameraTarget = new Vector3(4.25f, camera.transform.position.y, camera.transform.position.z);
        Vector3 playerTarget = new Vector3(3f, playerObject.transform.position.y, playerObject.transform.position.z);

        float timeToMoveCamera = Mathf.Abs(cameraTarget.x - cameraStartX) / cameraMoveSpeed;
        float timeToMovePlayer = Mathf.Abs(playerTarget.x - playerStartX) / playerMoveSpeed;

        float elapsedTime = 0f;
        while (elapsedTime < Mathf.Max(timeToMoveCamera, timeToMovePlayer))
        {
            camera.transform.position = Vector3.Lerp(new Vector3(cameraStartX, camera.transform.position.y, camera.transform.position.z),
                cameraTarget, elapsedTime / timeToMoveCamera);
            playerObject.transform.position = Vector3.Lerp(new Vector3(playerStartX, playerObject.transform.position.y, playerObject.transform.position.z),
                playerTarget, elapsedTime / timeToMovePlayer);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final position is set
        camera.transform.position = cameraTarget;
        playerObject.transform.position = playerTarget;

        // Stop the player's animator
        if (playerAnimator != null)
        {
            playerAnimator.enabled = false;
        }

        // Step 2: Wait for 2 seconds
        yield return new WaitForSeconds(2f);

        // Step 3: Move PlayerObject to X 3.52
        float playerStartX2 = playerObject.transform.position.x;
        Vector3 playerTarget2 = new Vector3(3.52f, playerObject.transform.position.y, playerObject.transform.position.z);
        float timeToMovePlayer2 = Mathf.Abs(playerTarget2.x - playerStartX2) / playerMoveSpeed;

        float elapsedTime2 = 0f;
        while (elapsedTime2 < timeToMovePlayer2)
        {
            playerObject.transform.position = Vector3.Lerp(new Vector3(playerStartX2, playerObject.transform.position.y, playerObject.transform.position.z),
                playerTarget2, elapsedTime2 / timeToMovePlayer2);
            elapsedTime2 += Time.deltaTime;
            yield return null;
        }

        // Ensure the player reaches the final position
        playerObject.transform.position = playerTarget2;

        // Step 4: Activate the moving object once the player reaches X 3.52
        movingObject.SetActive(true);

        // Now move the new object to Y -0.45 while the player moves
        Vector3 movingObjectTarget = new Vector3(movingObject.transform.position.x, -0.45f, movingObject.transform.position.z);
        float timeToMoveMovingObject = Mathf.Abs(movingObjectTarget.y - movingObject.transform.position.y) / movingObjectMoveSpeed;

        float elapsedTime3 = 0f;
        while (elapsedTime3 < timeToMoveMovingObject)
        {
            movingObject.transform.position = Vector3.Lerp(movingObject.transform.position, movingObjectTarget, elapsedTime3 / timeToMoveMovingObject);
            elapsedTime3 += Time.deltaTime;
            yield return null;
        }

        // Ensure final position is set for the moving object
        movingObject.transform.position = movingObjectTarget;

        // Step 5: Wait for another 1 second
        yield return new WaitForSeconds(1f);

        // Step 6: Move Camera to Y -13.26 and show object when camera reaches Y -8.42
        float cameraStartY = camera.transform.position.y;
        Vector3 cameraTargetY = new Vector3(camera.transform.position.x, -13.26f, camera.transform.position.z);
        float timeToMoveCameraY = Mathf.Abs(cameraTargetY.y - cameraStartY) / cameraMoveSpeed;

        elapsedTime = 0f;
        while (elapsedTime < timeToMoveCameraY)
        {
            camera.transform.position = Vector3.Lerp(new Vector3(camera.transform.position.x, cameraStartY, camera.transform.position.z),
                cameraTargetY, elapsedTime / timeToMoveCameraY);
            elapsedTime += Time.deltaTime;

            // Activate the object when camera reaches Y -8.42
            if (camera.transform.position.y <= -8.42f && !objectToActivate.activeSelf)
            {
                objectToActivate.SetActive(true);
            }

            yield return null;
        }

        // Ensure final position is set
        camera.transform.position = cameraTargetY;
    }
}
