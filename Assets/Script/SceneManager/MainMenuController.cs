
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    public void OpenSettings()
    {
        Debug.Log("Open Settings");
    }

    public void OpenStationery()
    {
        Debug.Log("Open Stationery");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
