using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StrikeManager : MonoBehaviour
{
    [SerializeField, Tooltip("The X icons to show")]
    private List<GameObject> strikeIcons;

    [SerializeField, Tooltip("The score menu signaling a game over")]
    private GameObject gameOverMenu;

    private int currentStrike;
    private AudioSource audioSource;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        PlanetRequestSpot.onRequestFailed += AddStrike ;
    }

    private void OnDisable()
    {
        PlanetRequestSpot.onRequestFailed -= AddStrike;
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    private void AddStrike()
    {
        strikeIcons[currentStrike].SetActive(true);
        ++currentStrike;
        audioSource.Play();
        if (currentStrike >= strikeIcons.Count)
        {
            gameOverMenu.SetActive(true);
        }

    }

    public int GetCurrentStrikes()
    {
        return currentStrike;
    }

    public void ResetStrikes()
    {
        currentStrike = 0;
        strikeIcons[0].SetActive(false);
        strikeIcons[1].SetActive(false);
        strikeIcons[2].SetActive(false);
    }
}
