using UnityEngine;
using UnityEngine.InputSystem;

public class PauseGame : MonoBehaviour
{
    private PlayerInput _playerInput;
    private InputAction _pauseAction;

    // public Player player;
    public bool isPaused = false;
    public GameObject pauseMenu;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _pauseAction = _playerInput.actions["Pause"];
    }

    private void Update()
    {
        if (_pauseAction.IsPressed())
        {
            isPaused = true;
            pauseMenu.SetActive(true);
        }

        if (isPaused == true)
        {
            //player.canMove = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (isPaused == false)
        {
            pauseMenu.SetActive(false);
            //player.canMove = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
