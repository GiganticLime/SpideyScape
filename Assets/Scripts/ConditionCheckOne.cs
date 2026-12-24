using UnityEngine;
using UnityEngine.SceneManagement;

public class WinConditionChecker : MonoBehaviour
{
    // The object whose position we are monitoring
    public GameObject monitoredObject;

    // Field to assign the winText object
    public GameObject winText;

    private bool isLoadingNextScene = false;

    private void Start()
    {
        // Ensure winText is disabled at the start
        if (winText != null) winText.SetActive(false);

        // Ensure the monitored object is assigned
        if (monitoredObject == null)
        {
            Debug.LogError("Monitored object is not assigned!");
        }
    }

    private void Update()
    {
        // Restart the scene if R is pressed
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartScene();
            return;  // Skip the rest of the update if the scene is restarting
        }

        // If the scene is already restarting or loading the next one, skip the checks
        if (monitoredObject == null || isLoadingNextScene) return;

        // Check the win condition: y > 9 and x > 11
        if (monitoredObject.transform.position.y > 9 && monitoredObject.transform.position.x > 11)
        {
            if (winText != null)
            {
                winText.SetActive(true);
            }

            // Start loading the next scene after 4 seconds
            if (!isLoadingNextScene)
            {
                isLoadingNextScene = true;
                Invoke("LoadNextScene", 4f);  // Calls LoadNextScene() after 4 seconds
            }
        }
    }

    private void LoadNextScene()
    {
        // Load the next scene by index or name (change the scene name accordingly)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void RestartScene()
    {
        // Restart the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
