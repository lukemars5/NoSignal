using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed = 6f;
    public float lookSpeed = 0.1f;
    public float lookXLimit = 45;
    public float defaultHeight = 1f;
    public float crouchHeight = 0.5f;
    public float crouchSpeed = 3f;
    public float gravity = 10f;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private CharacterController characterController;
    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _lookAction;
    private InputAction _crouchAction;

    public bool canMove = true;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        _playerInput = GetComponent<PlayerInput>();
        _moveAction = _playerInput.actions["Move"];
        _lookAction = _playerInput.actions["Look"];
        _crouchAction = _playerInput.actions["Crouch"];
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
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

            if (_lookAction.ReadValue<Vector2>() != Vector2.zero)
            {
                rotationX += -_lookAction.ReadValue<Vector2>().y * lookSpeed;
                rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
                playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
                transform.rotation *= Quaternion.Euler(0, _lookAction.ReadValue<Vector2>().x * lookSpeed, 0);
            }
        }
    }
}