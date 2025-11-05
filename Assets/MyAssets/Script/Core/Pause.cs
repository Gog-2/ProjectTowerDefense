using UnityEngine;
using System;

public class Pause : MonoBehaviour
{ 
    private bool _isPaused = false;
    [SerializeField]private GameObject _pausePanel;
    [SerializeField]private Wave _wave;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !_wave._deadMode)
        {
            if (!_isPaused)
            {
                _pausePanel.SetActive(true);
                Time.timeScale = 0;
                _isPaused = true;
            }
            else
            {
                _pausePanel.SetActive(false);
                Time.timeScale = 1;
                _isPaused = false;
            }
        }
    }

    public void Resume()
    {
        _pausePanel.SetActive(false);
        Time.timeScale = 1;
        _isPaused = false;
    }
}
