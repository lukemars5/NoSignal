using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
	public bool CanMove { get; set; } = true;
	public PlayerInput PlayerInput { get; private set; }

	[SerializeField] private float acceleration;
	[SerializeField] private float crouchHeight;
	[SerializeField] private float walkSpeed = 4.0f;
	[SerializeField] private float crouchSpeed = 2.0f;

	private float _currentSpeed;
	private float _defaultHeight;
	private Vector3 _velocity;
	private CharacterController characterController;
	private InputAction _moveAction;
	private InputAction _crouchAction;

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

		_currentSpeed = walkSpeed;
		_defaultHeight = characterController.height;
	}

	private void Update()
	{
		if (CanMove)
		{
			if (_crouchAction.IsPressed())
			{
				characterController.height = crouchHeight;
				_currentSpeed = crouchSpeed;
			}
			else
			{
				characterController.height = _defaultHeight;
				_currentSpeed = walkSpeed;
			}

			Vector2 moveInput = _moveAction.ReadValue<Vector2>();
			Vector3 moveVelocity = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized * _currentSpeed;

			float accelerationFactor = acceleration * Time.deltaTime;
			_velocity.x = Mathf.Lerp(_velocity.x, moveVelocity.x, accelerationFactor);
			_velocity.z = Mathf.Lerp(_velocity.z, moveVelocity.z, accelerationFactor);

			if (moveVelocity.magnitude / _currentSpeed < 0.1f && _velocity.magnitude < 0.1f)
			{
				_velocity = Vector3.zero;
			}

			characterController.Move(_velocity * Time.deltaTime);
		}
		
		HandleGravity();
	}
	
	private void HandleGravity()
	{
		if (characterController.isGrounded && _velocity.y < 0)
		{
			_velocity.y = -2.0f;
		}
        
		_velocity.y += Physics.gravity.y * Time.deltaTime;
		characterController.Move(_velocity * Time.deltaTime);
	}
}