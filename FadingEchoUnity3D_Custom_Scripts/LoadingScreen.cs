using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    public GameObject LoadingScreen1;
    public Slider LoadingBar;
    public float loadingDuration = 3f; // Total time to simulate loading (seconds)
    public float delayBeforeActivation = 2f; // Time to wait in seconds before activating the scene
    public string sceneName; // Name of the scene to load

    public void LoadScene(string sceneName)
    {
        this.sceneName = sceneName;
        StartCoroutine(LoadSceneWithDelay());
    }

    IEnumerator LoadSceneWithDelay()
    {
        LoadingScreen1.SetActive(true);

        float elapsedTime = 0f;

        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.deltaTime;
            LoadingBar.value = Mathf.Clamp01(elapsedTime / loadingDuration);
            yield return null;
        }

        // Ensure the slider shows 100%
        LoadingBar.value = 1f;
        Debug.Log("Loading complete, waiting for manual delay");

        // Wait for the specified delay before activating the scene
        yield return new WaitForSeconds(delayBeforeActivation);

        Debug.Log("Delay complete, activating scene");
        SceneManager.LoadScene(sceneName);  // Activate the scene
    }
}
