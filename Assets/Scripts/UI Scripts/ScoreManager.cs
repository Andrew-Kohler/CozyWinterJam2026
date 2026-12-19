using UnityEngine;
using TMPro;
using UnityEngine.UI;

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

    void Start()
    {
        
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
}
