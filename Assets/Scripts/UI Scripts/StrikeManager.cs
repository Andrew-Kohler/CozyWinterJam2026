using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StrikeManager : MonoBehaviour
{
    [SerializeField, Tooltip("The X icons to show")]
    private List<GameObject> strikeIcons;

    private int currentStrike;
    void Start()
    {
        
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
        if (currentStrike >= strikeIcons.Count)
        {
            SceneManager.LoadScene(0);
        }

    }
}
