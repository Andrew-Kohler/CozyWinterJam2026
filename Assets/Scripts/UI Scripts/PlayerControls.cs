using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerControls : MonoBehaviour
{
    private JamInputSystem jamInputSystem; 

    private InputAction _scrollRight;
    public InputAction ScrollRight => _scrollRight;
    private InputAction _scrollLeft;
    public InputAction ScrollLeft => _scrollLeft;
    private InputAction _combineToys;
    public InputAction CombineToys => _combineToys;
    private InputAction _shootPresent;
    public InputAction ShootPresent => _shootPresent;
    private InputAction _followMouse;
    public InputAction FollowMouse => _followMouse;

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
        _shootPresent = jamInputSystem.Player.ShootPresent;
        _shootPresent.Enable();
        _followMouse = jamInputSystem.Player.MouseTrack;
        _followMouse.Enable();
    }

}
