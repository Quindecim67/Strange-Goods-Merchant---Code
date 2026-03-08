using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void NewGameButton()
    {
        AudioManager.instance.ButtonClick();
        Invoke("LoadScene", 0.2f);
    }

    public void QuitGameButton()
    {
        AudioManager.instance.ButtonClick();
        Invoke("Quit", 0.2f);
    }

    private void LoadScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    private void Quit()
    {
        Application.Quit();
    }
}
