using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField, Tooltip("Always-on manager to give commands to about hiding or showing our crucial pieces")]
    private ResetManager resetManager;

    [Header("Setting Elements")]
    [SerializeField, Tooltip("Starry BG")]
    private StarScrollTexture starScroll;
    [SerializeField, Tooltip("Planet")]
    private Planet planet;

    [Header("Menu Tabs")]
    [SerializeField, Tooltip("Main menu tab")]
    private GameObject mainTab;
    [SerializeField, Tooltip("Credits menu tab")]
    private GameObject creditsTab;
    [SerializeField, Tooltip("High score menu tab")]
    private GameObject highScoreTab;
    [SerializeField, Tooltip("High score fields")]
    private List<TextMeshProUGUI> highScores;

    [Header("Scores Ref")]
    [SerializeField]
    private ScoreManager scoreManager;

    Animator anim;
    private AudioSource audioSource;

    void Start()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayButton()
    {
        resetManager.ResetAllUtilities();

        // Do the motion transition
        starScroll.PlayAgainTransition();
        planet.DestroyAllRequests();
        planet.MainMenuStartTransition();
        audioSource.Play();
        resetManager.SwapSongToTechno();
        resetManager.EnableAllUtilities(3f);

        anim.Play("Leave", 0, 0);
    }

    public void TutorialButton()
    {
        resetManager.ResetAllUtilities();

        // Do the motion transition
        starScroll.PlayAgainTransition();
        planet.DestroyAllRequests();
        planet.MainMenuStartTransition();
        audioSource.Play();
        resetManager.EnableTutorialUtilities(3f);

        anim.Play("Leave", 0, 0);
    }

    public void CreditsButton()
    {
        mainTab.SetActive(false);
        creditsTab.SetActive(true);
        audioSource.Play();
    }

    public void CreditsBackButton()
    {
        mainTab.SetActive(true);
        creditsTab.SetActive(false);
        audioSource.Play();
    }

    public void HighScoreButton()
    {
        mainTab.SetActive(false);
        highScoreTab.SetActive(true);
        for (int i = 0; i < highScores.Count; i++)
        {
            highScores[i].text = (i + 1).ToString() + ". " + scoreManager.HighScores[i].ToString();
        }
        audioSource.Play();
    }

    public void HighScoreBackButton()
    {
        mainTab.SetActive(true);
        highScoreTab.SetActive(false);
        audioSource.Play();
    }

    public void Quit()
    {
        Application.Quit();
    }
}
