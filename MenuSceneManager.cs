using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); // replace with your level scene name
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}