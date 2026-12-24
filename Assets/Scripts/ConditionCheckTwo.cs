using UnityEngine;
using UnityEngine.SceneManagement;

public class PositionChecker : MonoBehaviour
{
    // The object whose position we are monitoring
    public GameObject monitoredObject;

    // Fields to directly assign the winText and loseText objects
    public GameObject winText;
    public GameObject loseText;

    private bool isRestarting = false;
    private bool isLoadingNextScene = false;

    private void Start()
    {
        // Ensure winText and loseText are disabled at the start
        if (winText != null) winText.SetActive(false);
        if (loseText != null) loseText.SetActive(false);

        // Ensure the monitored object is assigned
        if (monitoredObject == null)
        {
            Debug.LogError("Monitored object is not assigned!");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartScene();
            return;  // Skip the rest of the update if the scene is restarting
        }
        if (monitoredObject == null || isRestarting) return;

        // Check the X position for the win condition
        if (monitoredObject.transform.position.x > 119.5)
        {
            if (winText != null)
            {
                winText.SetActive(true);
            }
            if (!isLoadingNextScene)
            {
                isLoadingNextScene = true;
                Invoke("LoadNextScene", 4f);  // Calls LoadNextScene() after 4 seconds
            }
        }

        // Check the Y position for the lose condition
        if (monitoredObject.transform.position.y < -14)
        {
            if (loseText != null)
            {
                loseText.SetActive(true);
            }

            // Restart the scene after 2 seconds
            if (!isRestarting)
            {
                isRestarting = true;
                Invoke("RestartScene", 2f);
            }
        }
    }

    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void LoadNextScene()
    {
        // Load the next scene by index or name (change the scene name accordingly)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
