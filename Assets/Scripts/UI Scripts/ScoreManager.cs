using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    private int currentScore;

    [SerializeField, Tooltip("The text that displays the score")]
    private TextMeshProUGUI scoreDisplay;


    void Start()
    {
        
    }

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
        
    }

    private void UpdateScore(int points)
    {
        currentScore += points;
        scoreDisplay.text = currentScore.ToString();
    }
}
