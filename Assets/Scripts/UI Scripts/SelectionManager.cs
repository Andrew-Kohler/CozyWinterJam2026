using System.Collections.Generic;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    [SerializeField] private UISwap _humanToySelect;
    [SerializeField] private UISwap _alienToySelect;

    public string _combinedID;

    private CombinedToyManager CombinedToyManager;

    private PlayerControls _playerControls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CombinedToyManager = FindAnyObjectByType<CombinedToyManager>();
        _playerControls = FindAnyObjectByType<PlayerControls>();
    }

    public void CombineObjects()
    {
        // if either toy (human or alien) is not selected, ignore request
        if(_humanToySelect.currentSelection == null || _alienToySelect.currentSelection == null)
        {
            return;
        }

        // ensure human ui has selected human object
        if(_humanToySelect.currentSelection._ID < 0)
        {
            return;
        }

        // ensure alien ui has selected alien object
        if (_alienToySelect.currentSelection._ID < 0)
        {
            return;
        }

        // make id
        _combinedID = _humanToySelect.currentSelection._ID.ToString() + _alienToySelect.currentSelection._ID.ToString();

        CheckCombos(_combinedID);

    }

    public void CheckCombos(string ID)
    {
        CombinedToyManager._combinedToys.TryGetValue(ID, out Sprite sprite);

        if (sprite != null)
        {
            // display sprite on screen and 
            Debug.Log(sprite.name);
        }
    }

    private void Update()
    {
        // if player presses combine toy button
        if (_playerControls != null)
        {
            if (_playerControls.CombineToys.WasPressedThisFrame())
            {
                // make toy of combined id
                CombineObjects();
            }
        }
    }
}
