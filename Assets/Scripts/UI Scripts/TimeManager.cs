using System.Configuration;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeManager : MonoBehaviour
{
    private float secondsLeft = 1;

    [SerializeField, Tooltip("The text that displays the time")]
    private TextMeshProUGUI timeDisplay;
    [SerializeField, Tooltip("Seconds in a round")]
    private int roundLengthSeconds = 120;

    [SerializeField, Tooltip("The score menu signaling a game over")]
    private GameObject gameOverMenu;

    void Start()
    {
        secondsLeft = roundLengthSeconds;
    }

    // Update is called once per frame
    void Update()
    {
        secondsLeft -= Time.deltaTime;
        timeDisplay.text = ((int)secondsLeft / 60).ToString() + ":";
        if((int)secondsLeft % 60 < 10)
        {
            timeDisplay.text += "0" + ((int)secondsLeft % 60).ToString();
        }
        else
        {
            timeDisplay.text += ((int)secondsLeft % 60).ToString();
        }
        if(secondsLeft < 0)
        {
            gameOverMenu.SetActive(true);
        }

    }

    public void ResetTime()
    {
        secondsLeft = roundLengthSeconds;
    }
}
