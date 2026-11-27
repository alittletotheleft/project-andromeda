using System;
using UnityEngine;

public enum MenuScreens
{
    PAUSE,
    SETTINGS,
    EXIT
}

public class MenuScreenManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject exitMenu;

    public void Start()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(true);
        exitMenu.SetActive(false);
    }
    
    public void ActivatePauseMenu()
    {
        pauseMenu.SetActive(true);
        settingsMenu.SetActive(false);
        exitMenu.SetActive(false);
    }

    public void ActivateSettingsMenu()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(true);
        exitMenu.SetActive(false);
    }

    public void ActivateExitMenu()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(false);
        exitMenu.SetActive(true);
    }

    public void QuitGame()
    {
        exitMenu.SetActive(false);
        Debug.Log("Quit Game");
    }
}
