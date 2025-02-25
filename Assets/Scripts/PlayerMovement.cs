using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
	public bool CanMove { get; private set; } = true;
	public PlayerInput PlayerInput { get; private set; }

	[SerializeField] private float acceleration;
	[SerializeField] private float crouchHeight;
	[SerializeField] private float walkSpeed = 2.0f;
	[SerializeField] private float crouchSpeed = 1.0f;

	private float _currentSpeed;
	private float _defaultHeight;
	private Vector3 _velocity;
	private CharacterController _characterController;
	private InputAction _moveAction;
	private InputAction _crouchAction;

	private void Awake()
	{
		_characterController = GetComponent<CharacterController>();
		PlayerInput = GetComponent<PlayerInput>();
		_moveAction = PlayerInput.actions["Move"];
		_crouchAction = PlayerInput.actions["Crouch"];
	}

	private void Start()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;

		_currentSpeed = walkSpeed;
		_defaultHeight = _characterController.height;
	}

	private void Update()
	{
		if (CanMove)
		{
			if (_crouchAction.IsPressed())
			{
				_characterController.height = crouchHeight;
				_currentSpeed = crouchSpeed;
			}
			else
			{
				_characterController.height = _defaultHeight;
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

			_characterController.Move(_velocity * Time.deltaTime);
		}
		
		HandleGravity();
	}

	private void HandleGravity()
	{
		if (_characterController.isGrounded && _velocity.y < 0)
		{
			_velocity.y = -2.0f;
		}
        
		_velocity.y += Physics.gravity.y * Time.deltaTime;
		_characterController.Move(_velocity * Time.deltaTime);
	}
	
	public void SetCanMove(bool canMove)
	{
		CanMove = canMove;
	}
}