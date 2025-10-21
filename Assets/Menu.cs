using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public static void playGame()
    {
        SceneManager.LoadScene("Game");
    }
    public void settingsMenu()
    {
        SceneManager.LoadScene("HowToPlay");
    }
    public void gameMenu()
    {
        SceneManager.LoadScene("Menu");
    }
    public void quitGame()
    {
        Application.Quit();
    }
}
