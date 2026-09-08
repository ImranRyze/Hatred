using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    // This function will load a scene based on the name you type in the inspector
    public void StartGame(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // This function will close the game
    public void QuitGame()
    {
        Debug.Log("Quit Button Pressed"); // This shows in the console while testing
        Application.Quit(); // This works in the final build
    }
}