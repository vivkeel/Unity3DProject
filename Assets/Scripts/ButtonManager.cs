using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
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
        PlayerPrefs.SetInt("startedGame", 1);
        SceneManager.LoadScene("SampleScene");
    }

    static public void Controls()
    {
        SceneManager.LoadScene("HowToPlay");
    }

    static public void NewGame()
    {
        PlayerPrefs.SetInt("startedGame", 1);
        //SceneManager.LoadScene(scenename);
    }

    static public void Continue()
    {
        if (PlayerPrefs.GetInt("startedGame", 0) != 1) return;

        else SampleScene();
        //else NewGame();
    }

    static public void QuitGame()
    {
        Application.Quit();
    }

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
