using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerControls : MonoBehaviour
{
    public JamInputSystem jamInputSystem;


    private InputAction _scrollRight;
    public InputAction ScrollRight => _scrollRight;
    private InputAction _scrollLeft;
    public InputAction ScrollLeft => _scrollLeft;
    private InputAction _combineToys;
    public InputAction CombineToys => _combineToys;

    private void Awake()
    {
        jamInputSystem = new JamInputSystem();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // enable input actions
        _scrollRight = jamInputSystem.UI.ScrollRight;
        _scrollRight.Enable();
        _scrollLeft = jamInputSystem.UI.ScrollLeft;
        _scrollLeft.Enable();
        _combineToys = jamInputSystem.UI.CreateToy;
        _combineToys.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
