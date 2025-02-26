using UnityEngine;
using UnityEngine.InputSystem;

public class PauseScript : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    
    private bool _isPaused;
    private PlayerMovement _player;
    private InputAction _pauseAction;

    private void Awake()
    {
        _player = GetComponent<PlayerMovement>();
        _pauseAction = GetComponent<PlayerInput>().actions["Pause"];
    }

    private void Update()
    {
        if (!_pauseAction.WasPressedThisFrame()) return;

        if (!_isPaused)
        {
            PauseGame();
        }
        else
        {
            UnpauseGame();
        }
    }

    private void PauseGame()
    {
        _isPaused = true;
        pauseMenu.SetActive(true);
        _player.SetCanMove(false);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void UnpauseGame()
    {
        _isPaused = false;
        pauseMenu.SetActive(false);
        _player.SetCanMove(true);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
