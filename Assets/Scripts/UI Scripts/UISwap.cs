using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class UISwap : MonoBehaviour
{
    public Toy currentSelection;

    // always will be 3 toys
    [SerializeField] private List<Toy> toys;

    public InputActionReference SwapDirection;

    // slots where toys will be visible
    // ALWAYS will have 3 slots
    [SerializeField] private List<GameObject> toyDisplay;

    [SerializeField] private int SelectedToyIdx = 1;

    private AudioSource audioSource;

    private void Start() 
    {
        // display toys in default order
        DisplayToys();

        // current selection should be middle toy, will always start as second toy
        currentSelection = toys[SelectedToyIdx];

        audioSource = GetComponent<AudioSource>();
    }

    public void NextToy()
    {
        // move last item in list to front
        Toy lastItem = toys[toys.Count - 1];
        toys.RemoveAt(toys.Count - 1);
        toys.Insert(0, lastItem);

        // set current selection to be the current new middle index
        currentSelection = toys[SelectedToyIdx];

        // update toy display
        DisplayToys();

        audioSource.Play();

        Debug.Log("SCROLL");
    }

    /// <summary>
    /// Update the toy selection UI
    /// </summary>
    private void DisplayToys()
    {
        // display all toys in list
        int currIdx = 0;
        foreach (Toy toy in toys)
        {
            toyDisplay[currIdx].GetComponent<Image>().sprite = toy._image;
            currIdx++;
        }
    }

    private void Update()
    {
        // Go to next toy in list, cycle toys
        if(SwapDirection.ToInputAction().WasPressedThisFrame())
        {
            NextToy();
        }

     }
}
