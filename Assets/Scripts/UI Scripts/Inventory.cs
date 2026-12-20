using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Linq;

public class Inventory : MonoBehaviour
{
    //private List<string> _inventory = new List<string>();
    private Queue<string> _inventory = new Queue<string>();
    [SerializeField] private GameObject[] InventoryDisplay;

    private int _maxInvSize = 5;

    private CombinedToyManager CombinedToyManager;

    private Sprite _blankInventorySprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        CombinedToyManager = FindAnyObjectByType<CombinedToyManager>();
        Debug.Log("SIZE IS " + _inventory.Count);

        _blankInventorySprite = InventoryDisplay[2].GetComponent<Image>().sprite;
    }

    // Update is called once per frame
    void Update()
    {
        // TODO: REMOVE LATER
        // Debug key to "shoot" projectiles
/*        if(Keyboard.current.oKey.wasPressedThisFrame)
        {
            ShootProjectile();
        }*/
    }

    private void AddToInventory(string ID)
    {
       
        // as long as inventory is smaller than 5, you can add to queue
        if(_inventory.Count <= _maxInvSize-1)
        {
            // add id to queue
            _inventory.Enqueue(ID);
            Debug.Log("ADDING " + ID + ", SIZE IS " + _inventory.Count);

            // update display
            UpdateInventoryDisplay();
        }
        else
        {
            // play bad noise
            Debug.Log("BUZZER NOISE");
        }

    }

    /// <summary>
    /// Update the inventory's UI
    /// </summary>
    private void UpdateInventoryDisplay()
    {
        int currIdx = 0;

        // ensure inventory display is up to date with current inventory
        foreach (string ID in _inventory)
        {
            if (CombinedToyManager != null)
            {
                // get sprite from CombinedToyManager for appropriate toy
                CombinedToyManager._combinedToys.TryGetValue(ID, out Sprite sprite);

                if(sprite != null)
                {
                    // set the inventory display's sprite
                    InventoryDisplay[currIdx].gameObject.GetComponent<Image>().sprite = sprite;
                    currIdx++;
                }
            }
        }
    }

    /// <summary>
    /// Shoots present and removes it from queue + updates UI
    /// </summary>
    /// <returns> RETURNS string for the projectile to match with requested gifts </returns>
    public string ShootProjectile()
    {
        // if there is anything in our inventory
        if (_inventory.Count > 0)
        {
            // save the string we are removing to return it
            string removedToyID = _inventory.Peek();
            Debug.Log("REMOVING: " + removedToyID);

            // dequeue the toy
            _inventory.Dequeue();

            GameObject removedToy = InventoryDisplay[_inventory.Count];

            // set last image in display to null, since we will be updating entire display anyway
            if (removedToy != null)
            {
                if(_blankInventorySprite != null)
                {
                    removedToy.gameObject.GetComponent<Image>().sprite = _blankInventorySprite;
                }else
                {
                    removedToy.gameObject.GetComponent<Image>().sprite = null;
                }
            }

            // update inventory ui
            UpdateInventoryDisplay();

            return removedToyID;
        }

        return null;
    }

    public int GetItemCount()
    {
        return _inventory.Count;
    }

    private void OnEnable()
    {
        SelectionManager.onPresentCreated += AddToInventory;
    }

    private void OnDisable()
    {
        SelectionManager.onPresentCreated -= AddToInventory;
    }

}
