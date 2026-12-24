using UnityEngine;
using UnityEngine.SceneManagement;

public class ConditionCheckFour : MonoBehaviour
{
    // The object whose position we are monitoring
    public GameObject monitoredObject;

    // Fields to directly assign the winText and loseText objects
    public GameObject winText;

    private bool isRestarting = false;
    private bool isLoadingNextScene = false;

    private void Start()
    {
        // Ensure winText and loseText are disabled at the start
        if (winText != null) winText.SetActive(false);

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
        if (monitoredObject.transform.position.x > 28 && monitoredObject.transform.position.y < -3.5)
        {
            if (winText != null)
            {
                winText.SetActive(true);
            }
            if (!isLoadingNextScene)
            {
                isLoadingNextScene = true;
                Invoke("LoadNextScene", 5f);  // Calls LoadNextScene() after 4 seconds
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
