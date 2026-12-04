using TMPro;
using UnityEngine;

public class TitleScreenDisplay : MonoBehaviour
{
    // number displays
    public TextMeshProUGUI coinCount;
    public TextMeshProUGUI boonCount;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;

    // updated text to the data stored
    void Start()
    {
        if (PlayerPrefs.GetInt("startedGame", 0) == 1)
        {
            if (coinCount != null) coinCount.SetText("Coins: " + PlayerPrefs.GetInt("coincount", 0).ToString());
            if (boonCount != null) boonCount.SetText("Boons: " + PlayerPrefs.GetInt("booncount", 0).ToString());
            if (scoreText != null) scoreText.SetText("Score: " + PlayerPrefs.GetInt("score", 0).ToString());
            if (timeText != null) timeText.SetText("Elapsed time: " + PlayerPrefs.GetInt("time", 0).ToString());
        } else // display default slogan text or whatever if game hasn't started
        {
            if (coinCount != null) coinCount.SetText("Collect coins!");
            if (boonCount != null) boonCount.SetText("Get buffed with Boons!");
            if (scoreText != null) scoreText.SetText("Increase your score!");
            if (timeText != null) timeText.SetText("Play now!");
        }
    }
}
