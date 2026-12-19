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
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject uiSwapRight;
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject scoreManager;
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject requestSpawner;
    [SerializeField]
    private GameObject inventory;
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject gameManager;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisableAllUtilities()
    {
        strikeManager.SetActive(false);
        scoreManager.SetActive(false);
        timeManager.SetActive(false);
        firingManager.SetActive(false);
        uiSwapLeft.SetActive(false);
        uiSwapRight.SetActive(false);
        requestSpawner.SetActive(false);
        inventory.SetActive(false);
        gameManager.GetComponent<SelectionManager>().enabled = false;
    }

    public void ResetAllUtilities()
    {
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

    private IEnumerator DoEnableAllUtilities(float timeToWait)
    {
        yield return new WaitForSeconds(timeToWait);

        strikeManager.SetActive(true);
        scoreManager.SetActive(true);
        timeManager.SetActive(true);
        firingManager.SetActive(true);
        uiSwapLeft.SetActive(true);
        uiSwapRight.SetActive(true);
        requestSpawner.SetActive(true);
        inventory.SetActive(true);
        gameManager.SetActive(true);
        gameManager.GetComponent<SelectionManager>().enabled = true;
    }
}
