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

    private RectTransform _selectedRectTransform;
    [SerializeField] private float _largerToySize = 250f;
    private float _smallerToySize = 150f;

    [SerializeField] private int SelectedToyIdx = 1;

    private void Start()
    {
        // display toys in default order
        DisplayToys();

        // current selection should be middle toy, will always start as second toy
        currentSelection = toys[SelectedToyIdx];

        // Set middle toy size to larger, get smallertoysize value initially
        //_selectedRectTransform = toyDisplay[SelectedToyIdx].GetComponent<RectTransform>();
        //_smallerToySize = _selectedRectTransform.rect.width;

        //_selectedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _largerToySize);
        //_selectedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _largerToySize);
    }

    public void NextToy()
    {
        // restore size of current middle toy
        //RestoreMiddleToySize();

        // move last item in list to front
        Toy lastItem = toys[toys.Count - 1];
        toys.RemoveAt(toys.Count - 1);
        toys.Insert(0, lastItem);

        // set current selection to be the current new middle index
        currentSelection = toys[SelectedToyIdx];

        // make middle toy larger
        //SetMiddleToyLarger();

        DisplayToys();

        Debug.Log("SCROLL");
    }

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

    private void SetMiddleToyLarger()
    {
        _selectedRectTransform = toyDisplay[SelectedToyIdx].GetComponent<RectTransform>();
        _selectedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _largerToySize);
        _selectedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _largerToySize);
    }

    private void RestoreMiddleToySize()
    {
        _selectedRectTransform = toyDisplay[SelectedToyIdx].GetComponent<RectTransform>();
        _selectedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _smallerToySize);
        _selectedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _smallerToySize);
    }

    private void Update()
    {
        if(SwapDirection.ToInputAction().WasPressedThisFrame())
        {
            NextToy();
        }

     }
}
