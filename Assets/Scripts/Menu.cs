using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject settingsMenu;
    public GameObject audioMenu;
    public GameObject windowMenu;
    public string sceneToSwitchTo;
    public GameObject pauseMenu;
    public PauseGame pauseGame;

    public void returnToGame()
    {
        pauseGame.isPaused = false;
    }

    public void switchScene()
    {
        SceneManager.LoadScene(sceneToSwitchTo);
    }

    public void SwitchToMain()
    {
        mainMenu.SetActive(true);
        settingsMenu.SetActive(false);
    }

    public void switchToSettings()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
        audioMenu.SetActive(false);
        windowMenu.SetActive(false);
    }

    public void switchToAudio()
    {
        settingsMenu.SetActive(false);
        audioMenu.SetActive(true);
    }

    public void switchToWindow()
    {
        settingsMenu.SetActive(false);
        windowMenu.SetActive(true);
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
