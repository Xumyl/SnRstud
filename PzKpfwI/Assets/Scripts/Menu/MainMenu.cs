using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public int gameScene;

    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _settingMenu;


    public void Settings()
    {
        _mainMenu.SetActive(false);
        _settingMenu.SetActive(true);
    }
    

    public void SelectEasy()
    {
        LoadGame(DifficultyManager.DifficultyLevel.Easy);
    }

    public void SelectNormal()
    {
        LoadGame(DifficultyManager.DifficultyLevel.Normal);
    }

    public void SelectHard()
    {
        LoadGame(DifficultyManager.DifficultyLevel.Hard);
    }
    public void ExitGame()
    {
        Application.Quit();
    }


    private void LoadGame(DifficultyManager.DifficultyLevel selectedLevel)
    {
        if (DifficultyManager.Instance != null)
        {
            DifficultyManager.Instance.SetDifficulty(selectedLevel);
        }
        else
        {
            Debug.Log("Net Sceni");
            return;
        }

        SceneManager.LoadScene(gameScene);
    }
}
