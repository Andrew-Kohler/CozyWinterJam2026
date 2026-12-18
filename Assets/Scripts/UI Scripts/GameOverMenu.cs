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
    void Start()
    {
        
    }

    private void OnEnable()
    {
        strikeManager.SetActive(false);
        timeManager.SetActive(false);
        firingManager.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
