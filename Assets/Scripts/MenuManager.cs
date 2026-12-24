using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneAndExitManager : MonoBehaviour
{
    public void LoadNextScene()
    {
        Debug.Log("Clicked Next.");
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Check if the next scene index is within the range of available scenes
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.LogWarning("No more scenes in the build order.");
        }
    }


    public void QuitGame()
    {
        Debug.Log("Quit");
        Debug.Log("Quit Game called. This will close the application.");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
