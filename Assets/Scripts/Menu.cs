using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public SceneAsset gameScene;
    public GameObject mainMenu;
    public GameObject settingsMenu;
    public GameObject audioMenu;
    string gameSceneName;

    private void Awake()
    {
        gameSceneName = gameScene.name;
    }

    public void switchScene()
    {
        SceneManager.LoadScene(gameSceneName);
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
    }

    public void switchToAudio()
    {
        settingsMenu.SetActive(false);
        audioMenu.SetActive(true);
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
