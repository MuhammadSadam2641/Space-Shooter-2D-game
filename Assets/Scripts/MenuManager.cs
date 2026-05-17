using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public string gameplaySceneName = "Gameplay";

    public void OnStartPressed()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }
    public void OnPRessRafterdeath()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(0);
            Debug.Log("Loading Scene");

        }
    }
    // public void OnQuitPressed()
    // {
    //     Application.Quit();

    // }
}
