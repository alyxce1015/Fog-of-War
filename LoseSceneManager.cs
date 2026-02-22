using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseSceneManager : MonoBehaviour
{
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene"); // replace with your main scene name
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}