using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    private int currentScore = 0;
    private int successCount;

    [SerializeField, Tooltip("The text that displays the score")]
    private TextMeshProUGUI scoreDisplay;
    [SerializeField, Tooltip("The text that displays the multiplier you currently have")]
    private TextMeshProUGUI scoreMultDisplay;
    [SerializeField, Tooltip("The amount of time after scoring 1 present that you have to score another for more points")]
    private float secondsForCombo;

    private float comboDurationLeft;
    private int currentMultiplier = 1;
    private AudioSource audioSource;

    public int[] HighScores; 
    void Start()
    {
        HighScores = new int[5] { 0, 0, 0, 0, 0 };
        audioSource = GetComponent<AudioSource>();
    }

    // Listen for the delegate event signaling that we got some points
    private void OnEnable()
    {
        PlanetRequestSpot.onRequestFulfilled += UpdateScore;
    }

    private void OnDisable()
    {
        PlanetRequestSpot.onRequestFulfilled -= UpdateScore;
    }

    // Update is called once per frame
    void Update()
    {
        if(comboDurationLeft > 0)
        {
            comboDurationLeft -= Time.deltaTime;
            scoreMultDisplay.text = "x" + currentMultiplier.ToString();
        }
        else if(comboDurationLeft <= 0) // If duration is 0, restart the combo
        {
            currentMultiplier = 1;
            scoreMultDisplay.text = "";
        }
    }

    private void UpdateScore(int points)
    {

        if(currentMultiplier == 1)
        {
            if (comboDurationLeft > 0) // If we have an active combo now, ++ to our mult
            {
                ++currentMultiplier;
            }
            comboDurationLeft = secondsForCombo;
        }
        else if(currentMultiplier > 1) // If the combo is already active, just extend it
        {
            comboDurationLeft = secondsForCombo;
            ++currentMultiplier;
        }

        currentScore += points * currentMultiplier;
        ++successCount;
        scoreDisplay.text = currentScore.ToString();
        audioSource.Play();
    }

    public int RetrieveScore()
    {
        return currentScore;
    }

    public int RetrieveSuccessCount()
    {
        return successCount;
    }

    public void ResetScore()
    {
        scoreDisplay.text = "0";
        successCount = 0;
        currentScore = 0;
    }

    public bool AddHighScore(int score)
    {
        bool isHigh = false;
        for (int i = 4; i >= 0; i--)
        {
            if (score > HighScores[i])
            {
                isHigh = true;
                if (i == 4)
                {
                    HighScores[i] = score;
                }
                else
                {
                    HighScores[i + 1] = HighScores[i];
                    HighScores[i] = score;
                }
            }
        }
        return isHigh;
    }
}
