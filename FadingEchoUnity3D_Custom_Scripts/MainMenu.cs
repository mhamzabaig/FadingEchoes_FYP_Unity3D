using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

    public void ResumeGame()
    {
        // Load the game scene
        SceneManager.LoadScene("FE_CountrySide");

        // Register callback for when the scene has loaded
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Ensure it's the correct scene
        if (scene.name == "FE_CountrySide")
        {
            // Unregister the callback
            SceneManager.sceneLoaded -= OnSceneLoaded;

            // Load the player position
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.LoadPlayerPosition();
            }
        }
    }
}
