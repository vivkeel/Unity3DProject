using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    static private UIManager instance; // singleton
    public Spinball spinball; // player

    // text on ui
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI boonCountText;
    public TextMeshProUGUI coinCountText;
    public TextMeshProUGUI speedBuffText;
    public TextMeshProUGUI jumpBuffText;
    public TextMeshProUGUI scoreText;

    // stored values for score and time elapsed
    private int score;
    private int startTime;

    // starting... gets int values from player prefs
    void Start()
    {
        score = PlayerPrefs.GetInt("score", 0);
        startTime = PlayerPrefs.GetInt("time", 0);
    }

    // singleton
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        } else
        {
            Destroy(gameObject);
        }
    }

    // every frame, update data to match what is stored
    void Update()
    {
        if (timeText      != null) timeText.SetText(Mathf.FloorToInt(Time.timeSinceLevelLoad + startTime).ToString());
        if (coinCountText != null) coinCountText.SetText(PlayerPrefs.GetInt("coincount", 0).ToString());
        if (boonCountText != null) boonCountText.SetText(PlayerPrefs.GetInt("booncount", 0).ToString());
        if (scoreText != null) scoreText.SetText(score.ToString());

        if (spinball != null)
        {
            if (speedBuffText != null)
                speedBuffText.SetText('+' + Mathf.FloorToInt(spinball.getTotalSpeedBuff() * 100).ToString() + "% Move Speed");


            if (jumpBuffText != null)
                jumpBuffText.SetText('+' + Mathf.FloorToInt(spinball.getTotalJumpBuff() * 100).ToString() + "% Jump Height");
        }
    }

    // return time elapsed
    static public int getTimeElapsed()
    {
        return Mathf.FloorToInt(Time.timeSinceLevelLoad + instance.startTime);
    }

    // set time elapsed (when loading a game)
    static public void setTimeElapsed()
    {
        PlayerPrefs.SetInt("time", Mathf.FloorToInt(Time.timeSinceLevelLoad + instance.startTime));
    }

    // get score for display or whatnot
    static public int getScore()
    {
        return instance.score;
    }

    static public void addScore(int points)
    {
        instance.score += points;
        PlayerPrefs.SetInt("score", instance.score);
    }
}
