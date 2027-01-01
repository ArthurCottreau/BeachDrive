using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public void reloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Singleton.instance.AudioManager.stopMusic();
        Singleton.instance.AudioManager.stopSFX();
    }

    public void loadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        Singleton.instance.AudioManager.stopMusic();
        Singleton.instance.AudioManager.stopSFX();
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
