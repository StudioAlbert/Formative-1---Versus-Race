using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarPause : MonoBehaviour
{
    [SerializeField] private PauseMenu _pauseMenu;

    private void Start()
    {
        _pauseMenu = FindFirstObjectByType<PauseMenu>();
    }

    public void OnPause(InputAction.CallbackContext ctx)
    {
        if (_pauseMenu && ctx.canceled)
        {
            _pauseMenu.SwitchPause();
        }
    }
}