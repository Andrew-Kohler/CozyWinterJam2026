using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

public class SelectionManager : MonoBehaviour
{
    [SerializeField] private UISwap _humanToySelect;
    [SerializeField] private UISwap _alienToySelect;
    [SerializeField] private GameObject firingManager;

    // For displaying the thing we just made
    [SerializeField] private Animator displayAnim;
    [SerializeField] private Image displayImage;
    [SerializeField] private Inventory inven;

    public string _combinedID;

    private CombinedToyManager CombinedToyManager;

    private PlayerControls _playerControls;

    public delegate void OnPresentCreated(string ID);
    [NoAutoStaticsCleanup]
    public static event OnPresentCreated onPresentCreated;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CombinedToyManager = FindAnyObjectByType<CombinedToyManager>();
        _playerControls = FindAnyObjectByType<PlayerControls>();
    }

    /// <summary>
    /// Combine currently selected toys
    /// </summary>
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

        CheckAndDisplayCombo(_combinedID);

    }

    /// <summary>
    /// Ensure combined toys are valid and display them on screen
    /// </summary>
    /// <param name="ID"></param>
    public void CheckAndDisplayCombo(string ID)
    {
        CombinedToyManager._combinedToys.TryGetValue(ID, out Sprite sprite);

        if (sprite != null && inven.GetItemCount() < 5)
        {
            // display sprite on screen 
            Debug.Log(_humanToySelect.currentSelection._ID + " + " + _alienToySelect.currentSelection._ID + " = " + ID);

            onPresentCreated(ID);

            // TODO: display present on screen
            displayImage.sprite = sprite;
            displayAnim.Play("Show", 0, 0);
        }

    }

    private void Update()
    {
        // if player presses combine toy button
        if (_playerControls != null && firingManager.activeSelf)
        {
            if (_playerControls.CombineToys.WasPressedThisFrame())
            {
                // make toy of combined id
                CombineObjects();
            }
        }
    }
}
