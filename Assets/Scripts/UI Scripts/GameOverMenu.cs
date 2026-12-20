using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameOverMenu : MonoBehaviour
{
    [SerializeField, Tooltip("Always-on manager to give commands to about hiding or showing our crucial pieces")]
    private ResetManager resetManager;

    [Header("Managers for Score Calc")]
    [SerializeField, Tooltip("Strike manager UI script")]
    private StrikeManager strikeManager;
    [SerializeField, Tooltip("Score manager UI script")]
    private ScoreManager scoreManager;
    [SerializeField, Tooltip("Firing manager world script")]
    private FiringManager firingManager;


    [Header("UI Elements")]
    [SerializeField, Tooltip("Initial score number text")]
    private TextMeshProUGUI initialScore;
    [SerializeField, Tooltip("Strikes left text")]
    private TextMeshProUGUI strikesLeft;
    [SerializeField, Tooltip("Success multiplier text")]
    private TextMeshProUGUI successMultiplier;
    [SerializeField, Tooltip("Wholly Night game object")]
    private GameObject whollyNight;
    [SerializeField, Tooltip("Final score text")]
    private TextMeshProUGUI finalScore;

    [Header("Play Again / Main Menu Elements")]
    [SerializeField, Tooltip("Starry BG")]
    private StarScrollTexture starScroll;
    [SerializeField, Tooltip("Planet")]
    private Planet planet;
    [SerializeField] AudioClip clip;


    AudioSource audioSource;
    void Start()
    { 
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        resetManager.DisableAllUtilities();

        StartCoroutine(DoScoreTally());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAgain()
    {
        resetManager.ResetAllUtilities();

        // Do the motion transition
        starScroll.PlayAgainTransition();
        planet.DestroyAllRequests();
        planet.PlayAgainTransition();
        audioSource.Play();
        resetManager.EnableAllUtilities(4f);

        StartCoroutine(DoCloseMenu());

    }

    public void MainMenu()
    {
        resetManager.ResetAllUtilities();
        resetManager.SwapSongToDreamy();
        // Do the motion transition
        starScroll.PlayAgainTransition();
        planet.DestroyAllRequests();
        planet.MainMenuReturnTransition();
        resetManager.GetComponent<AudioSource>().PlayOneShot(clip);
        StartCoroutine(DoCloseMenu());
    }

    private IEnumerator DoScoreTally()
    {
        Animator anim = this.GetComponent<Animator>();
        // Score appears anim
        anim.Play("AnimStart", 0, 0);

        yield return new WaitForSeconds(1f);

        // Get score from manager
        int startScore = scoreManager.GetComponent<ScoreManager>().RetrieveScore();
        int tempScore = 0;

        // Score appears anim
        anim.Play("AnimOne", 0, 0);

        // Tally score
        while (tempScore < startScore)
        {
            if (tempScore < (2 * startScore / 3) && startScore >= 1000)
            {
                tempScore += 1000;
            }
            else if (tempScore < (7 * startScore / 8) && startScore >= 500)
            {
                tempScore += 500;
            }
            else if (tempScore > 250)
            {
                tempScore += 250;
            }
            else if (startScore - tempScore < 250)
            {
                tempScore = startScore;
            }
            initialScore.text = tempScore.ToString();
            yield return new WaitForSeconds(.02f);
        }
        initialScore.text = startScore.ToString();

        yield return new WaitForSeconds(1.3f);

        // Calculate value of remaining strikes
        int remainingStrikes = 3 - strikeManager.GetComponent<StrikeManager>().GetCurrentStrikes();
        startScore += remainingStrikes * 5000;
        strikesLeft.text = remainingStrikes.ToString() + " x 5000";

        // Remaining strikes appears
        anim.Play("AnimTwo", 0, 0);

        yield return new WaitForSeconds(1.3f);

        // Calculate success multiplier
        float totalShots = (float)firingManager.GetComponent<FiringManager>().GetShotCount();
        if (totalShots == 0)
        {
            startScore = 0;
            successMultiplier.text = "x0 - no presents fired!";
        }
        else
        {
            float successRate = (float)scoreManager.GetComponent<ScoreManager>().RetrieveSuccessCount() / totalShots;
            float multiplier = Unity.Mathematics.math.remap(0, 1, 1, 4, successRate);
            startScore = (int)(startScore * multiplier);
            successMultiplier.text = "x" + multiplier.ToString();
        }



        // Success multiplier appears
        anim.Play("AnimThree", 0, 0);

        yield return new WaitForSeconds(1.3f);

        // Handle the "no strikes" bonus
        if(remainingStrikes == 3)
        {
            whollyNight.GetComponent<Animator>().Play("AnimFour", 0, 0);
            startScore *= 2;
            yield return new WaitForSeconds(1.3f);
        }

        // Total score is now accurate; play final anim and sum it up
        anim.Play("AnimFive", 0, 0);

        // Tally score
        tempScore = 0;
        while (tempScore < startScore)
        {
            if (tempScore < (2 * startScore / 3) && startScore >= 2000)
            {
                tempScore += 2000;
            }
            else if (tempScore < (7 * startScore / 8) && startScore >= 1000)
            {
                tempScore += 1000;
            }
            else if (tempScore > 500)
            {
                tempScore += 500;
            }
            else if(startScore-tempScore < 500)
            {
                tempScore = startScore;
            }
            finalScore.text = tempScore.ToString();
            yield return new WaitForSeconds(.02f);
        }
        finalScore.text = startScore.ToString();

        scoreManager.GetComponent<ScoreManager>().AddHighScore(startScore);

        yield return new WaitForSeconds(1f);
        anim.Play("AnimSix", 0, 0);

    }

    private IEnumerator DoCloseMenu()
    {
        Animator anim = this.GetComponent<Animator>();
        anim.Play("AnimReset", 0, 0);

        yield return new WaitForSeconds(1f);

        whollyNight.transform.localScale = Vector3.zero;
        this.gameObject.SetActive(false);   
    }
}
