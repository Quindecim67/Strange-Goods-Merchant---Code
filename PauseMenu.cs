using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;

    public void OnClickPauseButton()
    {
        AudioManager.instance.ButtonClick();
        pauseMenu.SetActive(true);
    }

    public void OnClickResumeButton()
    {
        AudioManager.instance.ButtonClick();
        pauseMenu.SetActive(false);
    }

    public void OnClickRestartButton()
    {
        AudioManager.instance.ButtonClick();
        pauseMenu.SetActive(false);
        GameManager.instance.InitializeGame();
    }

    public void OnClickMainMenuButton()
    {
        AudioManager.instance.ButtonClick();
        Invoke("LoadScene", 0.2f);
    }

    private void LoadScene()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
