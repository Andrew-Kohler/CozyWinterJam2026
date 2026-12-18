using System.Collections.Generic;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    [SerializeField] private UISwap _humanToySelect;
    [SerializeField] private UISwap _alienToySelect;

    private string _combinedID;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

        CheckCombos(_humanToySelect.currentSelection._ID, _alienToySelect.currentSelection._ID);

    }

    public void CheckCombos(int humanID, int alienID)
    {
        if (humanID == 0) 
        {
            if (alienID == 0)
            {
                // first obj;
            }
            else if (alienID == 1)
            {
                // second obj
            }
            else if (alienID == 2)
            {
                // third obj;
            }
        }
        else if(humanID == 1)
        {

        }
    }
}
