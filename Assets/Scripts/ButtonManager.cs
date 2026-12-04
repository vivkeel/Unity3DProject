using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    // various button functions to load scenes 
    static public void TitleScreen()
    {
        SceneManager.LoadScene("Title");
    }

    static public void Objective()
    {
        SceneManager.LoadScene("Quest");
    }
    static public void EndGame()
    {
        SceneManager.LoadScene("End");
    }

    static public void CreditScreen()
    {
        SceneManager.LoadScene("Credits");
    }

    static public void SampleScene()
    {
        PlayerPrefs.SetInt("startedGame", 1); // making sure the game now it's started
        SceneManager.LoadScene("SampleScene");
    }

    static public void Controls()
    {
        SceneManager.LoadScene("HowToPlay");
    }

    static public void NewGame()
    {
        PlayerPrefs.SetInt("startedGame", 1); // making sure the game now it's started
        SceneManager.LoadScene("Level");
    }

    static public void Continue()
    {
        if (PlayerPrefs.GetInt("startedGame", 0) != 1) return; // only perform if game has been started
        else NewGame();
    }

    // quit application
    static public void QuitGame()
    {
        Application.Quit();
    }

    // reset player prefs for when starting a new game
    static public void ResetPlayerPrefs()
    {
        PlayerPrefs.SetInt("score", 0);
        PlayerPrefs.SetInt("time", 0);
        PlayerPrefs.SetInt("booncount", 0);
        PlayerPrefs.SetInt("coincount", 0);
        PlayerPrefs.SetFloat("moveSpeed", 0);
        PlayerPrefs.SetFloat("jumpHeight", 0);
    }
}
