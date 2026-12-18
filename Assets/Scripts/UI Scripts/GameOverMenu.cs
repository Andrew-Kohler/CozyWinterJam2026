using System.Collections.Generic;
using UnityEngine;

public class GameOverMenu : MonoBehaviour
{
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject strikeManager;
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject timeManager;
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject firingManager;
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject uiSwapLeft;
    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject uiSwapRight;

    [SerializeField, Tooltip("Utilities to disable when the game ends (strikes, time, firing)")]
    private GameObject gameManager;
    void Start()
    { 
    }

    private void OnEnable()
    {
        strikeManager.SetActive(false);
        timeManager.SetActive(false);
        firingManager.SetActive(false);
        uiSwapLeft.SetActive(false);
        uiSwapRight.SetActive(false);
        gameManager.GetComponent<SelectionManager>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
