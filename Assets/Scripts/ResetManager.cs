using System.Collections;
using UnityEngine;

public class ResetManager : MonoBehaviour
{
    [Header("Utilities")]
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject strikeManager;
    [SerializeField]
    private GameObject timeManager;
    [SerializeField]
    private GameObject firingManager;
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject uiSwapLeft;
    [SerializeField]
    private GameObject uiSwapRight;
    [SerializeField]
    private GameObject scoreManager;
    [SerializeField]
    private GameObject requestSpawner;
    [SerializeField]
    private GameObject inventory;
    [SerializeField]
    private GameObject gameManager;
    [SerializeField]
    private Animator countdown;
    [SerializeField]
    private Animator inventoryAnimated;
    [SerializeField]
    private PlayerAnimation gleep;

    [Header("Tutorial Utilities")]
    [SerializeField]
    private GameObject tutorialText;

    private AudioSource audioSource;
    [SerializeField]
    private AudioSource musicManager;
    [SerializeField]
    private AudioClip synth;
    [SerializeField]
    private AudioClip techno;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwapSongToDreamy()
    {
        StartCoroutine(DoFadeToClip(synth));
    }

    public void SwapSongToTechno()
    {
        StartCoroutine(DoFadeToClip(techno));
    }

    public void DisableAllUtilities()
    {
        strikeManager.SetActive(false);
        scoreManager.SetActive(false);
        timeManager.SetActive(false);
        firingManager.SetActive(false);
        requestSpawner.SetActive(false);
        tutorialText.SetActive(false);
        gameManager.GetComponent<SelectionManager>().enabled = false;
        gleep.ExitDeliveryMode();

        StartCoroutine(DoDisableUtilitesSequence());
    }

    public void ResetAllUtilities()
    {
        DisableAllUtilities();

        // Reset our score
        scoreManager.GetComponent<ScoreManager>().ResetScore();
        // Reset our strikes
        strikeManager.GetComponent<StrikeManager>().ResetStrikes();
        // Reset our inventory
        for (int i = 0; i < 6; ++i)
        {
            inventory.GetComponent<Inventory>().ShootProjectile();
        }
        // Reset the timer
        timeManager.GetComponent<TimeManager>().ResetTime();
        // Reset shot count
        firingManager.GetComponent<FiringManager>().ResetShotCount();

    }

    public void EnableAllUtilities(float timeToWait)
    {
        StartCoroutine(DoEnableAllUtilities(timeToWait));
    }

    // Enables only things we need for the tutorial
    public void EnableTutorialUtilities(float timeToWait)
    {
        StartCoroutine(DoEnableTutorialUtilities(timeToWait));
    }

    private IEnumerator DoDisableUtilitesSequence()
    {
        inventoryAnimated.Play("LEave", 0, 0);
        yield return new WaitForSeconds(.5f);

        uiSwapLeft.SetActive(false);
        uiSwapRight.SetActive(false);
        inventory.SetActive(false);
    }

    private IEnumerator DoEnableAllUtilities(float timeToWait)
    {
        yield return new WaitForSeconds(timeToWait);

        gameManager.SetActive(true);
        gameManager.GetComponent<SelectionManager>().enabled = true;
        // Set these active before they're animated
        uiSwapLeft.SetActive(true);
        uiSwapRight.SetActive(true);
        inventory.SetActive(true);

        countdown.Play("Count", 0, 0);
        inventoryAnimated.Play("Appear", 0, 0);
        audioSource.Play();
        yield return new WaitForSeconds(3.3f);

        strikeManager.SetActive(true);
        scoreManager.SetActive(true);
        timeManager.SetActive(true);
        firingManager.SetActive(true);
        requestSpawner.SetActive(true);
        gleep.EnterDeliveryMode();
    }

    private IEnumerator DoEnableTutorialUtilities(float timeToWait)
    {
        yield return new WaitForSeconds(timeToWait);


        // Set these active before they're animated
        gameManager.SetActive(true);
        gameManager.GetComponent<SelectionManager>().enabled = true;
        uiSwapLeft.SetActive(true);
        uiSwapRight.SetActive(true);
        inventory.SetActive(true);

        countdown.Play("Count", 0, 0);
        inventoryAnimated.Play("Appear", 0, 0);
        audioSource.Play();
        yield return new WaitForSeconds(3.3f);

        firingManager.SetActive(true);
        scoreManager.SetActive(true);        

        requestSpawner.SetActive(true);

        tutorialText.SetActive(true);
        gleep.EnterDeliveryMode();
    }

    private IEnumerator DoFadeToClip(AudioClip clip)
    {
        if(musicManager.clip != clip)
        {
            while (musicManager.volume > 0)
            {
                musicManager.volume -= Time.deltaTime;
                yield return null;
            }
            musicManager.clip = clip;
            musicManager.Play();

            float targetVol = 1;
            if (clip == techno) targetVol = .17f;
            while (musicManager.volume < targetVol)
            {
                musicManager.volume += Time.deltaTime;
                yield return null;
            }
            musicManager.volume = targetVol;
        }

    }
}
