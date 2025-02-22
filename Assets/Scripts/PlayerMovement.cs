using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public PlayerInput PlayerInput { get; private set; }
    
    public float walkSpeed = 6f;
    public float defaultHeight = 1f;
    public float crouchHeight = 0.5f;
    public float crouchSpeed = 3f;
    public float gravity = 10f;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private CharacterController characterController;
    private InputAction _moveAction;
    private InputAction _crouchAction;

    public bool canMove = true;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        PlayerInput = GetComponent<PlayerInput>();
        _moveAction = PlayerInput.actions["Move"];
        _crouchAction = PlayerInput.actions["Crouch"];
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (canMove)
        {
            Vector2 moveInput = _moveAction.ReadValue<Vector2>();
            moveDirection = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized * walkSpeed;

            if (_crouchAction.IsPressed())
            {
                characterController.height = crouchHeight;
                walkSpeed = crouchSpeed;
            }
            else
            {
                characterController.height = defaultHeight;
                walkSpeed = 6f;
            }

            characterController.Move(moveDirection * Time.deltaTime);
        }
    }
}