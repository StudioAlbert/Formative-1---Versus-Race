using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{

    [SerializeField] private GameObject _panel;

    private bool _isPaused = false;

    private void Start()
    {
        _panel.SetActive(false);
    }

    public void SwitchPause()
    {
        _isPaused = !_isPaused;
        _panel.SetActive(_isPaused);
        Time.timeScale = _isPaused ? 0 : 1;
    }
    
}