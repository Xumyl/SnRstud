using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    public static bool isPaused;

    [SerializeField] private GameObject _pauseUI;
    [SerializeField] private GameObject _inGameUI;

    private int loadMenu = 0;

    public void Resume()
    {
        _pauseUI.SetActive(false);
        _inGameUI.SetActive(true);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void Pause()
    {
        _pauseUI.SetActive(true);
        _inGameUI.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene(loadMenu);
        isPaused = false;
        Time.timeScale = 1f;
    }

}
